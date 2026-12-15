using UnityEngine;

public class TerminalReaderFeedback : MonoBehaviour
{
    [SerializeField] private Renderer reader;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
    private static readonly Color Idle = new Color(.07f, .26f, .25f);
    private static readonly Color Denied = new Color(.68f, .27f, .08f);
    private static readonly Color Granted = new Color(.13f, .54f, .20f);
    private MaterialPropertyBlock properties;
    private Color current = Idle;
    private Color target = Idle;
    private float restoreAt;

    private void Awake()
    {
        properties = new MaterialPropertyBlock();
        Apply();
    }

    public void ShowDenied()
    {
        target = Denied;
        restoreAt = Time.time + 1.5f;
    }

    public void ShowGranted()
    {
        StartCoroutine(Guide());
        target = Granted;
        restoreAt = 0f;
    }

    private System.Collections.IEnumerator Guide()
    {
        var lighting=FindAnyObjectByType<CampusLighting>();
        bool economy=FindAnyObjectByType<CampusMenus>().Economy;
        Light previous=null;
        for (int i=0; i<3; i++)
        {
            var lamp=new GameObject("Baliza da saída").AddComponent<Light>();
            if (economy && previous != null) previous.enabled=false;
            previous=lamp;
            lamp.transform.position=new Vector3(0,2.62f,24.8f+2.1f*i);
            lamp.type=LightType.Point;
            lamp.color=new Color(.61f,.94f,.79f);
            lamp.range=3.7f;
            lamp.shadows=LightShadows.None;
            for (float t=0; t<1; t+=Time.deltaTime*3.9f)
            {
                lamp.intensity=Mathf.SmoothStep(0,lighting.ReduceLightingChanges ? .35f : .72f,t);
                yield return null;
            }
        }
    }

    private void Update()
    {
        if (restoreAt > 0f && Time.time >= restoreAt)
        {
            target = Idle;
            restoreAt = 0f;
        }
        if (current == target)
            return;
        current = Color.Lerp(current, target, Time.deltaTime * 5f);
        Vector4 difference = current - target;
        if (difference.sqrMagnitude < .0001f)
            current = target;
        Apply();
    }

    private void Apply()
    {
        properties.SetColor(BaseColor, current);
        properties.SetColor(EmissionColor, current * .45f);
        reader.SetPropertyBlock(properties);
    }
}
