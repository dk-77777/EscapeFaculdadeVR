using UnityEngine;
using UnityEngine.Events;

public class VRActionTarget : VRInteractable
{
    [SerializeField] private bool locked;
    public UnityEvent onConfirmed = new UnityEvent();

    public override bool IsAvailable => base.IsAvailable && !locked;

    public void Unlock()
    {
        locked = false;
    }

    protected override bool OnInteract(Transform player)
    {
        onConfirmed?.Invoke();
        return true;
    }
}
