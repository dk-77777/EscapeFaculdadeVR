using UnityEngine;

[RequireComponent(typeof(KeypadButton))]
public class VRKeypadTarget : VRInteractable
{
    private KeypadButton key;

    protected override void Awake()
    {
        base.Awake();
        key = GetComponent<KeypadButton>();
    }

    protected override bool OnInteract(Transform player)
    {
        if (key == null)
            return false;
        key.Press();
        return true;
    }
}
