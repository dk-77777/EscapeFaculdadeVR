using UnityEngine;

public abstract class VRInteractable : VRPointerMessageReceiver
{
    [SerializeField] private float maxDistance = 3f;
    [SerializeField] private string prompt = "Confirmar";
    [SerializeField] private Renderer focusRenderer;
    [SerializeField] private bool allowAfterCampaignEnd;
    [SerializeField] private bool allowWhileSuspended;

    private MaterialPropertyBlock properties;
    private Color originalColor;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    public float MaxDistance => maxDistance;
    public string Prompt => prompt;
    protected virtual Color FocusColor => new Color(.12f, .75f, .85f);
    public virtual bool IsAvailable => isActiveAndEnabled &&
        (GameManager.Instance == null ||
            ((allowAfterCampaignEnd || !GameManager.Instance.IsFinished) &&
            (allowWhileSuspended || !GameManager.Instance.IsGameplaySuspended)));

    protected virtual void Awake()
    {
        foreach (var collider in GetComponentsInChildren<Collider>(true))
            if (collider.GetComponent<VRPointerMessageReceiver>() == null)
                collider.gameObject.AddComponent<VRPointerMessageReceiver>();
        if (focusRenderer == null)
            focusRenderer = GetComponent<Renderer>();
        if (focusRenderer != null && focusRenderer.sharedMaterial != null)
        {
            properties = new MaterialPropertyBlock();
            originalColor = focusRenderer.sharedMaterial.HasProperty(BaseColor)
                ? focusRenderer.sharedMaterial.GetColor(BaseColor) : Color.white;
        }
    }

    public void SetFocused(bool focused, bool available)
    {
        if (focusRenderer == null || properties == null)
            return;
        focusRenderer.GetPropertyBlock(properties);
        properties.SetColor(BaseColor, focused
            ? (available ? FocusColor : new Color(0.9f, 0.25f, 0.12f))
            : originalColor);
        focusRenderer.SetPropertyBlock(properties);
    }

    public bool Confirm(Transform player)
    {
        return IsAvailable && OnInteract(player);
    }

    protected abstract bool OnInteract(Transform player);
}
