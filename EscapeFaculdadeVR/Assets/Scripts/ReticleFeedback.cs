using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ReticleFeedback : MonoBehaviour
{
    private static readonly int ColorId=Shader.PropertyToID("_Color");
    private static readonly int InnerId=Shader.PropertyToID("_InnerDiameter");
    private static readonly int OuterId=Shader.PropertyToID("_OuterDiameter");
    private static readonly int DistanceId=Shader.PropertyToID("_DistanceInMeters");
    private static readonly int ProgressId=Shader.PropertyToID("_Progress");

    [SerializeField] private VRGazeInteractor gaze;
    [SerializeField] private Renderer openingProfessor;
    private Renderer ring;
    private Material ringMaterial;
    private MaterialPropertyBlock properties;

    public string CurrentState { get; private set; }="Neutro";

    private void Start()
    {
        ring=GetComponent<Renderer>();
        ringMaterial=ring.material;
        properties=new MaterialPropertyBlock();
    }

    private void LateUpdate()
    {
        if (gaze==null || ringMaterial==null) return;
        // Keep the pause target usable even while the professor is speaking.
        ring.forceRenderingOff = openingProfessor != null && openingProfessor.enabled && !gaze.FocusAvailable;
        float outer=ringMaterial.GetFloat(OuterId);
        float inner=ringMaterial.GetFloat(InnerId);
        Color color=Color.white;
        float scale=.68f;
        CurrentState="Neutro";
        float confirmed=Time.unscaledTime-gaze.LastSuccessfulConfirmation;
        if (confirmed>=0f && confirmed<.16f)
        {
            CurrentState="Confirmado";
            inner*=.47f;
            color=new Color(.72f,1f,.8f);
        }
        else if (gaze.Focused!=null && gaze.FocusAvailable)
        {
            CurrentState="Foco";
            scale=.56f;
            color=new Color(.60f,.91f,1f);
        }
        else if (gaze.Focused!=null)
        {
            // World targets behind a menu or the opening shouldn't obscure its text.
            var manager = GameManager.Instance;
            if (manager == null || (!manager.IsGameplaySuspended && !manager.IsFinished))
            {
                CurrentState="Bloqueado";
                color=new Color(1f,.79f,.49f);
            }
            inner*=.28f;
            scale=.32f;
        }
        ring.GetPropertyBlock(properties);
        // Keep the ring at the same angular size when the pointer moves from a
        // distant wall to a nearby control, including the frame of confirmation.
        float distance = Mathf.Max(.45f, ringMaterial.GetFloat(DistanceId));
        float radius = Mathf.Clamp(outer * scale, .0055f * distance, .012f * distance);
        properties.SetFloat(DistanceId, distance);
        properties.SetFloat(ProgressId, gaze.DwellProgress);
        properties.SetColor(ColorId,color);
        properties.SetFloat(InnerId, radius * (outer > 0f ? inner / outer : 0f));
        properties.SetFloat(OuterId, radius);
        ring.SetPropertyBlock(properties);
    }
}
