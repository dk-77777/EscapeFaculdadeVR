using System;
using System.Collections.Generic;
using Google.XR.Cardboard;
using TMPro;
using UnityEngine;
#if UNITY_EDITOR || UNITY_ANDROID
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
    [SerializeField] private bool gazeOnly;
    public const float DwellSeconds = 3f;
    private double focusStarted;
    private bool consumed;
    private bool interrupted;
    private TMP_Text activeLabel;
    private Vector3 labelScale;
    private Color labelColor;
    public float DwellProgress => gazeOnly && focusAvailable && !consumed && !interrupted
        ? Mathf.Clamp01((float)((Time.unscaledTimeAsDouble - focusStarted) / DwellSeconds)) : 0f;

    private readonly RaycastHit[] hits = new RaycastHit[32];
    private VRInteractable focused;
    private bool focusAvailable;
    private bool showingPrompt;
    private int lastConfirmationFrame = -1;
    private int lastTouchId;
    private double lastTouchStart = double.NegativeInfinity;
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
        if (gazeOnly)
        {
            if (activeLabel != null)
            {
                float emphasis = Mathf.SmoothStep(0, 1, DwellProgress * 5f);
                activeLabel.transform.localScale = labelScale * (1f + .075f * emphasis);
                activeLabel.color = Color.Lerp(labelColor, new Color(.46f,1f,.92f), emphasis);
            }
            if (DwellProgress >= 1f)
                TryConfirm();
            return;
        }
#if UNITY_ANDROID && !UNITY_EDITOR
        // Use the same touch slot as Cardboard. The API also filters its
        // on-screen close and settings buttons out of the game input.
        if (Api.IsTriggerPressed)
        {
            var touch = Touchscreen.current.touches[0];
            TryConfirmTouch(touch.touchId.ReadValue(), touch.startTime.ReadValue());
        }
#elif UNITY_EDITOR
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            TryConfirm();
#endif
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
        if (next != focused) consumed = false;
        ResetLabel();
        focusStarted = Time.unscaledTimeAsDouble;
        if (focused != null)
            focused.SetFocused(false, false);
        focused = next;
        focusAvailable = available;
        if (gazeOnly && available && focused is VRActionTarget)
        {
            activeLabel = focused.GetComponentInChildren<TMP_Text>();
            if (activeLabel != null)
            {
                labelScale = activeLabel.transform.localScale;
                labelColor = activeLabel.color;
            }
        }
        if (focused != null)
            focused.SetFocused(true, available);
        if (GameManager.Instance != null && (GameManager.Instance.IsGameplaySuspended || GameManager.Instance.IsFinished))
            SetFeedback(string.Empty);
        else if (focused != null)
        {
            SetFeedback(available ? focused.Prompt : "Bloqueado ou fora de alcance");
            showingPrompt = true;
        }
        else if (showingPrompt)
            SetFeedback(string.Empty);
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
        consumed = true;
        bool collectingCard = focused is VRKeycardTarget;
        bool result = focused.Confirm(player);
        if (result)
            LastSuccessfulConfirmation=Time.unscaledTime;
        if (!result)
            SetFeedback("Acao bloqueada: confira o caminho e o destino.");
        // In the campaign CampusMenus owns the timed pickup notice.
        if (result && collectingCard && !gazeOnly && GameManager.Instance != null)
            SetFeedback("Cartoes: " + GameManager.Instance.CollectedCards + "/" + GameManager.Instance.TotalCardsRequired);
        return result;
    }

    private bool TryConfirmTouch(int id, double startTime)
    {
        if (id == lastTouchId && startTime == lastTouchStart)
            return false;
        lastTouchId = id;
        lastTouchStart = startTime;
        return TryConfirm();
    }

    public void SetFeedback(string message)
    {
        showingPrompt = false;
        if (feedbackText != null)
            feedbackText.text = message;
    }

    private void ResetLabel()
    {
        if (activeLabel == null) return;
        activeLabel.transform.localScale = labelScale;
        activeLabel.color = labelColor;
        activeLabel = null;
    }

    private void OnApplicationPause(bool paused)
    {
        interrupted = paused;
        focusStarted = Time.unscaledTimeAsDouble;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        focusStarted = Time.unscaledTimeAsDouble;
    }

    private void OnDisable()
    {
        ResetLabel();
        if (focused != null)
            focused.SetFocused(false, false);
        focused = null;
        focusAvailable = false;
        consumed = false;
    }
}
