using System;
using System.Collections.Generic;
using Google.XR.Cardboard;
using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Camera))]
public class VRGazeInteractor : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float maxDistance = 8f;
    [SerializeField] private LayerMask raycastLayers = Physics.DefaultRaycastLayers;
    [SerializeField] private LayerMask interactiveLayers = 1 << 8;
    [SerializeField] private TMP_Text feedbackText;

    private readonly RaycastHit[] hits = new RaycastHit[32];
    private VRInteractable focused;
    private bool focusAvailable;
    private int lastConfirmationFrame = -1;
    private const float ConfirmationCooldown = .35f;
    private float nextConfirmationTime;
    private static readonly HitComparer Comparer = new HitComparer();

    private sealed class HitComparer : IComparer<RaycastHit>
    {
        public int Compare(RaycastHit a, RaycastHit b)
        {
            return a.distance.CompareTo(b.distance);
        }
    }

    public VRInteractable Focused => focused;
    public bool FocusAvailable => focusAvailable;
    public float LastSuccessfulConfirmation { get; private set; } = float.NegativeInfinity;

    private void Awake()
    {
        if (player == null)
            player = transform.parent;
    }

    private void Update()
    {
#if UNITY_EDITOR
        AimInEditor();
#endif
        RefreshFocus();
        bool confirm = false;
#if UNITY_ANDROID && !UNITY_EDITOR
        confirm = Api.IsTriggerPressed;
#elif UNITY_EDITOR
        confirm = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#endif
        if (confirm)
            TryConfirmFromInput();
    }

#if UNITY_EDITOR
    private void AimInEditor()
    {
        if (UnityEngine.XR.XRSettings.isDeviceActive)
            return;

        Vector2 look = Vector2.zero;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            look.x = (keyboard.rightArrowKey.isPressed ? 1f : 0f) -
                (keyboard.leftArrowKey.isPressed ? 1f : 0f);
            look.y = (keyboard.upArrowKey.isPressed ? 1f : 0f) -
                (keyboard.downArrowKey.isPressed ? 1f : 0f);
            look *= 90f * Time.unscaledDeltaTime;
        }

        var mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
            look += mouse.delta.ReadValue() * .18f;
        if (look == Vector2.zero)
            return;

        Vector3 angles = transform.localEulerAngles;
        float pitch = Mathf.DeltaAngle(0f, angles.x) - look.y;
        transform.localRotation = Quaternion.Euler(Mathf.Clamp(pitch, -80f, 80f), angles.y + look.x, 0f);
    }
#endif

    public void RefreshFocus()
    {
        VRInteractable next = FindTarget(out bool available);
        if (next == focused && available == focusAvailable)
            return;
        if (focused != null)
            focused.SetFocused(false, false);
        focused = next;
        focusAvailable = available;
        if (focused != null)
        {
            focused.SetFocused(true, available);
            SetFeedback(available ? focused.Prompt : "Bloqueado ou fora de alcance");
        }
    }

    private VRInteractable FindTarget(out bool available)
    {
        available = false;
        int count = Physics.RaycastNonAlloc(transform.position, transform.forward, hits,
            maxDistance, raycastLayers, QueryTriggerInteraction.Collide);
        // A full buffer may omit the nearest blocker: fail closed instead of reaching through it.
        if (count == hits.Length)
            return null;
        Array.Sort(hits, 0, count, Comparer);
        for (int i = 0; i < count; i++)
        {
            var target = hits[i].collider.GetComponentInParent<VRInteractable>();
            if (target != null)
            {
                available = target.isActiveAndEnabled &&
                    (interactiveLayers.value & (1 << hits[i].collider.gameObject.layer)) != 0 &&
                    target.IsAvailable && hits[i].distance <= target.MaxDistance;
                return target;
            }
            if (!hits[i].collider.isTrigger)
                return null;
        }
        return null;
    }

    public bool TryConfirm()
    {
        if (lastConfirmationFrame == Time.frameCount)
            return false;
        lastConfirmationFrame = Time.frameCount;
        // Recheck physics on confirmation; a cached focus never authorizes an action.
        RefreshFocus();
        if (focused == null || !focusAvailable || player == null)
            return false;
        bool collectingCard = focused is VRKeycardTarget;
        bool result = focused.Confirm(player);
        if (result)
            LastSuccessfulConfirmation=Time.unscaledTime;
        if (!result)
            SetFeedback("Acao bloqueada: confira o caminho e o destino.");
        if (result && collectingCard && GameManager.Instance != null)
            SetFeedback("Cartoes: " + GameManager.Instance.CollectedCards + "/" + GameManager.Instance.TotalCardsRequired);
        return result;
    }

    private void TryConfirmFromInput()
    {
        if (Time.unscaledTime < nextConfirmationTime)
            return;

        // Consume every physical press, including a blocked target, so a noisy touch
        // cannot send several actions while the user is still aiming at one control.
        nextConfirmationTime = Time.unscaledTime + ConfirmationCooldown;
        TryConfirm();
    }

    public void SetFeedback(string message)
    {
        if (feedbackText != null)
            feedbackText.text = message;
    }

    private void OnDisable()
    {
        if (focused != null)
            focused.SetFocused(false, false);
        focused = null;
    }
}
