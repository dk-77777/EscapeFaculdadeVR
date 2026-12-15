using UnityEngine;

[RequireComponent(typeof(KeycardCollectible))]
public class VRKeycardTarget : VRInteractable
{
    private KeycardCollectible card;
    private bool consumed;
    private bool presenting;
    [SerializeField] private bool locked;
    [SerializeField] private GameObject badge;

    public override bool IsAvailable => base.IsAvailable && !consumed && !locked;

    protected override void Awake()
    {
        base.Awake();
        card = GetComponent<KeycardCollectible>();
        if (locked)
        {
            if (badge != null) badge.SetActive(false);
            SetVisibility(false);
        }
    }

    protected override bool OnInteract(Transform player)
    {
        if (card == null || consumed)
            return false;
        consumed = card.TryCollect();
        if (consumed && badge != null) badge.SetActive(false);
        return consumed;
    }

    public void Reveal()
    {
        if (consumed || !locked || presenting) return;
        SetVisibility(true);
        if (badge != null)
            StartCoroutine(Present());
        else
            locked = false;
    }

    private System.Collections.IEnumerator Present()
    {
        presenting = true;
        badge.SetActive(true);
        // Let the tray clear the casing before lifting the card from its front edge.
        Vector3 start = transform.localPosition;
        Quaternion flat = transform.localRotation;
        Vector3 raised = new Vector3(0f, .118f, -.054f);
        Quaternion upright = Quaternion.Euler(-59f, 0, 0);
        for (float elapsed = 0f; elapsed < .34f; elapsed += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.15f, .34f, elapsed));
            transform.localPosition = Vector3.Lerp(start, raised, t) + Vector3.up * (.014f * Mathf.Sin(t * Mathf.PI));
            transform.localRotation = Quaternion.Slerp(flat, upright, t);
            yield return null;
        }
        transform.localPosition = raised;
        transform.localRotation = upright;
        presenting = false;
        locked = false;
    }

    private void SetVisibility(bool visible)
    {
        foreach (var collider in GetComponentsInChildren<Collider>(true))
            collider.enabled = visible;
        foreach (var renderer in GetComponentsInChildren<Renderer>(true))
            renderer.enabled = visible;
    }
}
