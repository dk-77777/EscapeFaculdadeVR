using TMPro;
using UnityEngine;

public class CampusLighting : MonoBehaviour
{
    public enum Mood { Normal, Suspense, Alert }

    [SerializeField] private Light roomFill;
    [SerializeField] private Light routeGuide;
    [SerializeField] private TMP_Text comfortLabel;
    [SerializeField] private bool reduceLightingChanges = true;
    [SerializeField] private float transitionSeconds = 1.4f;

    private const string ComfortKey = "EscapeFaculdade.ReduceLightingChanges";
    private Mood mood;
    private float targetFill;
    private float targetGuide;
    private Color targetFillColor;
    private Color targetGuideColor;

    public Mood CurrentMood => mood;
    public bool ReduceLightingChanges => reduceLightingChanges;

    private void Awake()
    {
        reduceLightingChanges = PlayerPrefs.GetInt(ComfortKey,1)==1;
        Apply(Mood.Normal,true);
    }

    public void SetNormal() => Apply(Mood.Normal,false);
    public void SetSuspense() => Apply(Mood.Suspense,false);
    public void SetAlert() => Apply(Mood.Alert,false);

    public void EnterSuspenseOnFirstCard()
    {
        if (GameManager.Instance != null && GameManager.Instance.CollectedCards == 1)
            SetSuspense();
    }

    public void ToggleComfort()
    {
        SetReducedLightingChanges(!reduceLightingChanges);
    }

    public void SetReducedLightingChanges(bool value)
    {
        reduceLightingChanges = value;
        PlayerPrefs.SetInt(ComfortKey,value ? 1 : 0);
        Apply(mood,false);
    }

    public void Preview(Mood state,bool reduced)
    {
        reduceLightingChanges = reduced;
        Apply(state,true);
    }

    private void Apply(Mood state,bool immediate)
    {
        mood = state;
        if (state == Mood.Normal)
        {
            targetFill = .70f;
            targetGuide = .48f;
            targetFillColor = new Color(1f,.967f,.922f);
            targetGuideColor = new Color(.86f,.94f,1f);
        }
        else if (state == Mood.Suspense)
        {
            targetFill = reduceLightingChanges ? .53f : .31f;
            targetGuide = .65f;
            targetFillColor = new Color(.89f,.94f,1f);
            targetGuideColor = new Color(.92f,.96f,1f);
        }
        else
        {
            targetFill = reduceLightingChanges ? .51f : .30f;
            targetGuide = reduceLightingChanges ? .84f : 1.03f;
            targetFillColor = new Color(.94f,.92f,1f);
            targetGuideColor = new Color(1f,.66f,.43f);
        }
        if (comfortLabel != null)
            comfortLabel.text = reduceLightingChanges ? "Variação de luz: reduzida" : "Variação de luz: padrão";
        if (immediate) Blend(1f);
    }

    private void Update()
    {
        Blend(1f-Mathf.Exp(-4f*Time.unscaledDeltaTime/Mathf.Max(.1f,transitionSeconds)));
    }

    private void Blend(float fraction)
    {
        if (roomFill != null)
        {
            roomFill.intensity = Mathf.Lerp(roomFill.intensity,targetFill,fraction);
            roomFill.color = Color.Lerp(roomFill.color,targetFillColor,fraction);
        }
        if (routeGuide != null)
        {
            routeGuide.intensity = Mathf.Lerp(routeGuide.intensity,targetGuide,fraction);
            routeGuide.color = Color.Lerp(routeGuide.color,targetGuideColor,fraction);
        }
    }
}
