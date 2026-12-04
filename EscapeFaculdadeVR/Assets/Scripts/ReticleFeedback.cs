using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ReticleFeedback : MonoBehaviour
{
    private static readonly int ColorId=Shader.PropertyToID("_Color");
    private static readonly int InnerId=Shader.PropertyToID("_InnerDiameter");
    private static readonly int OuterId=Shader.PropertyToID("_OuterDiameter");

    [SerializeField] private VRGazeInteractor gaze;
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
        float outer=ringMaterial.GetFloat(OuterId);
        float inner=ringMaterial.GetFloat(InnerId);
        Color color=Color.white;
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
            color=new Color(.60f,.91f,1f);
        }
        else if (gaze.Focused!=null)
        {
            CurrentState="Bloqueado";
            inner*=.28f;
            outer*=.78f;
            color=new Color(1f,.79f,.49f);
        }
        ring.GetPropertyBlock(properties);
        properties.SetColor(ColorId,color);
        properties.SetFloat(InnerId,inner);
        properties.SetFloat(OuterId,outer);
        ring.SetPropertyBlock(properties);
    }
}
