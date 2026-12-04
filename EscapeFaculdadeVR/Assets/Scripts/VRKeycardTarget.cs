using UnityEngine;

[RequireComponent(typeof(KeycardCollectible))]
public class VRKeycardTarget : VRInteractable
{
    private KeycardCollectible card;
    private bool consumed;
    [SerializeField] private bool locked;

    public override bool IsAvailable => base.IsAvailable && !consumed && !locked;

    protected override void Awake()
    {
        base.Awake();
        card = GetComponent<KeycardCollectible>();
        if (locked) SetVisibility(false);
    }

    protected override bool OnInteract(Transform player)
    {
        if (card == null || consumed)
            return false;
        consumed = card.TryCollect();
        return consumed;
    }

    public void Reveal()
    {
        if (consumed) return;
        locked = false;
        SetVisibility(true);
    }

    private void SetVisibility(bool visible)
    {
        foreach (var collider in GetComponentsInChildren<Collider>(true))
            collider.enabled = visible;
        foreach (var renderer in GetComponentsInChildren<Renderer>(true))
            renderer.enabled = visible;
    }
}
