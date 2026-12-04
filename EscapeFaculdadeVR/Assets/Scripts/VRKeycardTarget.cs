using UnityEngine;

[RequireComponent(typeof(KeycardCollectible))]
public class VRKeycardTarget : VRInteractable
{
    private KeycardCollectible card;
    private bool consumed;

    public override bool IsAvailable => base.IsAvailable && !consumed;

    protected override void Awake()
    {
        base.Awake();
        card = GetComponent<KeycardCollectible>();
    }

    protected override bool OnInteract(Transform player)
    {
        if (card == null || consumed)
            return false;
        consumed = true;
        card.Collect();
        return true;
    }
}
