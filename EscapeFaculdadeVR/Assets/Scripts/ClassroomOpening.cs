using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ClassroomOpening : MonoBehaviour
{
    private enum Stage { Ready, Entrance, Accusation, Challenge, Blackout, Waiting, Restoring, Complete }

    [SerializeField] private Renderer veil;
    [SerializeField] private Renderer professor;
    [SerializeField] private AudioSource voice;
    [SerializeField] private AudioClip accusation;
    [SerializeField] private AudioClip challenge;
    [SerializeField] private AudioClip latch;
    [SerializeField] private AudioClip powerCut;
    [SerializeField] private VRActionTarget lightSwitch;
    [SerializeField] private Transform rocker;
    [SerializeField] private TMP_Text caption;
    [SerializeField] private CampusLighting lighting;
    [SerializeField] private GameManager manager;
    [SerializeField] private TeleportNetwork network;

    private MaterialPropertyBlock properties;
    private Stage stage;
    private float elapsed;
    private bool paused;
    private float danger;
    private AudioSource impact;
    private AudioSource mechanism;
    public bool Narrating => voice != null && voice.isPlaying;
    public bool IsPowerCutPlaying => impact != null && impact.isPlaying;
    private static readonly int NightId = Shader.PropertyToID("_Night");
    public bool Complete => stage == Stage.Complete;
    public bool Restoring => stage == Stage.Restoring;
    public void CloseScene(float amount) => SetDarkness(amount);
    private MaterialPropertyBlock portraitLight;
    public bool WaitingForLight => stage == Stage.Waiting;

    public bool Economy { get; set; }
    private VRGazeInteractor gaze;
    private float fadeUntil;
    public void TravelFade()
    {
        fadeUntil = Time.time + .19f;
    }

    private void LateUpdate()
    {
        if (Complete && !paused && fadeUntil > 0f)
        {
            float fade = Mathf.Clamp01((fadeUntil - Time.time) / .19f);
            SetDarkness(fade * fade * (lighting.ReduceLightingChanges ? .36f : .68f));
            if (fade == 0f) fadeUntil = 0f;
        }
        bool alert = lighting.CurrentMood == CampusLighting.Mood.Alert;
        danger = Mathf.MoveTowards(danger, alert ? 1f : 0f, Time.deltaTime * 1.4f);
        bool gentle = lighting.ReduceLightingChanges;
        float pulse = gentle ? 1f : 1f + Mathf.Sin(Time.time * 1.18f) * .025f;
        properties.SetVector(NightId, new Vector4(1f, danger * (gentle ? .45f : .85f), pulse, Complete && !paused && !Economy ? 1 : 0));
        veil.SetPropertyBlock(properties);
    }

    private void Awake()
    {
        portraitLight = new MaterialPropertyBlock();
        var eye = veil.GetComponentInParent<Camera>();
        gaze = eye.GetComponent<VRGazeInteractor>();
        eye.GetUniversalAdditionalCameraData().requiresDepthTexture = true;
        properties ??= new MaterialPropertyBlock();
        mechanism = gameObject.AddComponent<AudioSource>();
        mechanism.playOnAwake = false;
        impact = gameObject.AddComponent<AudioSource>();
        impact.playOnAwake = false;
        impact.clip = powerCut;
        impact.volume = .39f;
        professor.enabled = false;
        SetSwitchEnabled(false);
        SetDarkness(.98f);
    }

    private void SetSwitchEnabled(bool value)
    {
        lightSwitch.enabled = value;
        lightSwitch.GetComponent<Collider>().enabled = value;
    }

    public void Begin()
    {
        if (stage != Stage.Ready) return;
        stage = Stage.Entrance;
        SetDarkness(0f);
        mechanism.PlayOneShot(latch, .65f);
    }

    public void SetMenuVisible(bool visible)
    {
        paused = visible;
        if (paused)
        {
            voice.Pause();
            impact?.Pause();
            mechanism?.Pause();
            professor.enabled = false;
            SetDarkness(.98f);
        }
        else
        {
            voice.UnPause();
            impact?.UnPause();
            mechanism?.UnPause();
            professor.enabled = stage == Stage.Accusation || stage == Stage.Challenge;
            if (Complete || stage == Stage.Entrance) SetDarkness(0f);
        }
        SetSwitchEnabled(!paused && WaitingForLight);
    }

    public void TurnOnLights()
    {
        if (paused || !WaitingForLight) return;
        SetSwitchEnabled(false);
        rocker.localRotation = Quaternion.Euler(-14f, 0, 0);
        mechanism.PlayOneShot(latch, .54f);
        caption.text = "";
        stage = Stage.Restoring;
        elapsed = 0;
    }

    private void Update()
    {
        if (paused || stage == Stage.Ready || Complete) return;
        elapsed += Time.deltaTime;
        if (professor.enabled)
        {
            float end = stage == Stage.Challenge ? Mathf.Clamp01(1f-(challenge.length+.12f-elapsed)/.29f) : 0;
            portraitLight.SetVector("_Signal",new Vector4(elapsed,end,lighting.ReduceLightingChanges ? .32f : 1f,0));
            professor.SetPropertyBlock(portraitLight);
        }
        switch (stage)
        {
            case Stage.Entrance:
                if (elapsed >= .85f)
                {
                    professor.enabled = true;
                    StartLine(Stage.Accusation, accusation);
                }
                break;
            case Stage.Accusation:
                SetDarkness(Mathf.Lerp(.90f,.98f,Mathf.SmoothStep(0,1,elapsed / .52f)));
                if (elapsed < 2.45f) caption.text = "Então, vocês realmente acharam";
                else if (elapsed < 5.22f) caption.text = "que podiam usar inteligência artificial\npara fazer o trabalho";
                else caption.text = "e que ninguém perceberia?";
                if (elapsed >= accusation.length + .18f)
                    StartLine(Stage.Challenge, challenge);
                break;
            case Stage.Challenge:
                SetDarkness(.98f + .02f * Mathf.SmoothStep(0,1,elapsed - challenge.length + 1));
                caption.text = elapsed < 4.35f
                    ? "Se vocês realmente aprenderam\nalguma coisa durante o semestre,"
                    : "vão conseguir sair.";
                if (elapsed >= challenge.length + .12f)
                {
                    professor.enabled = false;
                    caption.text = "";
                    mechanism.PlayOneShot(latch, .8f);
                    if (powerCut != null) impact.Play();
                    stage = Stage.Blackout;
                    elapsed = 0;
                }
                break;
            case Stage.Blackout:
                SetDarkness(1f);
                if (elapsed >= .55f)
                {
                    caption.text = "";
                    stage = Stage.Waiting;
                    elapsed = 0;
                    SetSwitchEnabled(true);
                }
                break;
            case Stage.Waiting:
                SetDarkness(.995f, Mathf.Clamp01(elapsed * 2f));
                if (elapsed > 1f && caption.text.Length == 0)
                    caption.text = $"Ligue a lanterna.\nOlhe para o interruptor por {CampusMenus.Seconds(gaze.ObjectTime)}.";
                break;
            case Stage.Restoring:
                float duration = lighting.ReduceLightingChanges ? .95f : .48f;
                SetDarkness(1f - Mathf.SmoothStep(0, 1, elapsed / duration));
                if (elapsed >= duration)
                {
                    stage = Stage.Complete;
                    manager.SetGameplaySuspended(false);
                    network.RefreshMarkers();
                }
                break;
        }
    }

    private void StartLine(Stage next, AudioClip clip)
    {
        stage = next;
        elapsed = 0;
        voice.clip = clip;
        voice.Play();
    }

    private void SetDarkness(float amount, float beacon = 0)
    {
        // The menu may call this before ClassroomOpening.Awake.
        properties ??= new MaterialPropertyBlock();
        veil.enabled = true;
        Vector4 target = lightSwitch.transform.position;
        target.w = beacon;
        properties.SetVector("_Beacon", target);
        properties.SetFloat("_Darkness", amount);
        veil.SetPropertyBlock(properties);
    }
}
