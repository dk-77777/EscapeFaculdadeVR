using UnityEngine;

[RequireComponent(typeof(KeypadButton))]
public class VRKeypadTarget : VRInteractable
{
    private KeypadButton key;
    protected override Color FocusColor => new Color(.045f, .43f, .52f);

    protected override void Awake()
    {
        base.Awake();
        key = GetComponent<KeypadButton>();
    }

    private float press;
    private Vector3 rest;
    private void LateUpdate()
    {
        if (press <= 0) return;
        press = Mathf.Max(0,press-Time.deltaTime);
        transform.localPosition = rest + Vector3.forward * (.012f * Mathf.Sin(press/.16f*Mathf.PI));
    }

    protected override bool OnInteract(Transform player)
    {
        if (key == null)
            return false;
        if (press <= 0) rest = transform.localPosition;
        press = .16f;
        key.Press();
        return true;
    }
}
