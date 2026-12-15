using TMPro;
using UnityEngine;

public class CampusMenus : MonoBehaviour
{
    public enum Page { Playing, Home, Intro, Controls, Pause, Options, Credits, Outcome }

    [SerializeField] private Transform view;
    [SerializeField] private Transform surface;
    [SerializeField] private GameObject[] pages;
    [SerializeField] private Transform pauseControl;
    [SerializeField] private Transform guidance;
    [SerializeField] private TMP_Text objective;
    [SerializeField] private TMP_Text caption;
    [SerializeField] private TMP_Text preferencesText;
    [SerializeField] private GameManager manager;
    [SerializeField] private CampusLighting lighting;
    [SerializeField] private TeleportNetwork network;
    [SerializeField] private ClassroomOpening opening;
    [SerializeField] private AudioSource labSpeaker;
    [SerializeField] private AudioSource librarySpeaker;
    [SerializeField] private AudioSource exitSpeaker;
    [SerializeField] private AudioSource professorRadio;
    [SerializeField] private AudioClip[] wrongCodeLines;
    [SerializeField] private AudioClip openedDoorLine;
    [SerializeField] private AudioClip emptyHallLine;
    [SerializeField] private AudioClip waitingLine;

    private static readonly string[] WrongCodeCaptions =
    {
        "Errado.",
        "Não. Tenta de novo.",
        "Essa resposta eu espero que\nnão tenha vindo de uma IA.",
        "Talvez vocês deveriam ter prestado\num pouco mais de atenção nas aulas."
    };
    private int nextRemark;
    private float nextRemarkAt;
    private float timeInRoom;
    private bool warnedOnce;
    private bool heardHall;

    private const string VolumeKey="EscapeFaculdade.VolumePercent";
    private static readonly float[] PlacementAngles = { 0f, 34f, -34f, 68f, -68f, 110f, -110f, 180f };
    private static readonly Vector2[] MenuSightSamples =
    {
        Vector2.zero, new Vector2(-.59f, -.29f), new Vector2(0f, -.29f),
        new Vector2(.59f, -.29f), new Vector2(-.62f, .19f), new Vector2(.62f, .19f)
    };
    private readonly RaycastHit[] placementHits = new RaycastHit[32];
    private Page returnPage=Page.Home;
    private int volume;
    private float showCaptionUntil;
    private bool holdsPause;
    private float previousScale=1f;
    private VRGazeInteractor gaze;
    private CampusSound sound;
    private bool leftLab;
    private bool leftLibrary;
    private AudioSource speaking;

    public Page CurrentPage { get; private set; }=Page.Home;
    public bool IsPlaying => CurrentPage==Page.Playing;
    public bool AnnouncementPlaying => opening.Narrating || (speaking != null && speaking.isPlaying);
    private string pendingNotice;
    public int VolumePercent => volume;
    public string CurrentObjective => objective!=null ? objective.text : "";

    private CampusActivities activities;
    private int hintCount;
    private float hintProgress = -1;
    private bool hintOffered;
    private float allowHintAt;

    private bool background, lostFocus;
    private bool finished;
    public float Elapsed { get; private set; }
    public int Records { get; private set; }
    public int Mistakes => activities.Errors;
    public float Best { get; private set; }
    public string Profile => gaze.Classic ? "Clássica" : "Padrão";
    public AudioSource Farewell => exitSpeaker;
    public string RecordKey => "EscapeFaculdade.Record." + (gaze.Classic ? "Classic" : "Standard");

    private void OnApplicationFocus(bool value) => lostFocus = !value;
    private void OnApplicationPause(bool value) => background = value;

    private void Start()
    {
        if (replay)
        {
            replay = false;
            Begin();
        }
    }

    private static bool replay;
    public void Replay()
    {
        replay = true;
        Restart();
    }

    private void Awake()
    {
        gaze = view.GetComponent<VRGazeInteractor>();
        sound = FindAnyObjectByType<CampusSound>();
        volume=Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey,80),0,100);
        AudioListener.volume=volume/100f;
        new GameObject("Detalhes do campus").AddComponent<CampusDetails>();
        activities = new GameObject("Atividades de ADS").AddComponent<CampusActivities>();
        GameObject.Find("Keypad_Professor").GetComponent<KeypadController>().onCorrectCode.AddListener(EndWrongAnswer);
        SetupOptions();
        surface.Find("MenuPausa/Menu_PausaAjuda").GetComponentInChildren<TMP_Text>(true).text="Dicas";
        Show(Page.Home,true);
        UpdatePreferences();
    }

    public void Begin()
    {
        if (CurrentPage != Page.Home) return;
        Show(Page.Playing, false);
        opening.Begin();
    }

    public void FinishIntro() => Begin();
    public void OpenPause()
    {
        if (IsPlaying) Show(Page.Pause, true);
    }

    public void Resume()
    {
        if (CurrentPage == Page.Pause) Show(Page.Playing, false);
    }

    public void OpenControls()
    {
        StoreReturn();
        UpdatePreferences();
        var title = surface.Find("MenuControles/Titulo").GetComponent<TMP_Text>();
        title.text="Controles";
        if (CurrentPage == Page.Pause && opening.Complete)
        {
            if (hintProgress != activities.LastChange) hintCount=0;
            hintProgress=activities.LastChange;
            title.text="Dica";
            controls.text=activities.Hint(hintCount++ > 0);
            pauseHint.text=hintCount==1 ? "Volte a Dicas para ver o próximo passo." : "O anel cheio confirma a ação.";
        }
        Show(Page.Controls,false);
    }

    public void OpenOptions()
    {
        StoreReturn();
        UpdatePreferences();
        Show(Page.Options,false);
    }

    public void OpenCredits()
    {
        StoreReturn();
        Show(Page.Credits,false);
    }

    public void Back() => Show(returnPage,false);

    public void Restart()
    {
        ReleasePause();
        manager.RestartScene();
    }

    public void ToggleLightComfort()
    {
        lighting.ToggleComfort();
        UpdatePreferences();
    }

    public void LowerVolume() => SetVolume(Mathf.Max(0,volume-20));
    public void RaiseVolume() => SetVolume(Mathf.Min(100,volume+20));

    public void OnNodeChanged(string node)
    {
        timeInRoom = 0f;
        hintOffered = false;
        allowHintAt = Time.time + 2f;
        if (opening.Complete) opening.TravelFade();
        RefreshObjective();
        if (!IsPlaying || manager.IsFinished) return;
        if (!heardHall && node == "lab_hub" && manager.CollectedCards == 0)
        {
            heardHall = TryRadio(emptyHallLine, "Corredores vazios, luzes apagadas...\nNenhuma pessoa por perto para ajudar.");
        }
        if (node == "lab_hub" && manager.CollectedCards == 1 && !leftLab)
        {
            leftLab = true;
            Speak(labSpeaker, "A faculdade fica diferente quando\ntodo mundo vai embora, não fica?");
        }
        if (node == "biblioteca_hub" && manager.CollectedCards == 2 && !leftLibrary)
        {
            leftLibrary = true;
            Speak(librarySpeaker, "Escolham bem para onde vão.");
        }
    }

    public void OnCardCollected()
    {
        RefreshObjective();
        string next = manager.CollectedCards switch
        {
            1 => "Biblioteca",
            2 => "Sala do professor",
            _ => "Terminal no hall"
        };
        string message = $"Cartão {manager.CollectedCards}/3  ·  {next}";
        if (AnnouncementPlaying && speaking != professorRadio)
        {
            pendingNotice = message;
            return;
        }
        HideCaption();
        ShowCaption(message, 2.6f);
    }

    private void EndWrongAnswer()
    {
        if (speaking == professorRadio && professorRadio != null && wrongCodeLines != null
            && System.Array.IndexOf(wrongCodeLines,professorRadio.clip) >= 0)
            HideCaption();
    }

    public void OnInitialDoorOpened()
    {
        EndWrongAnswer();
        RefreshObjective();
        TryRadio(openedDoorLine, "Uma porta aberta não significa que\nvocês estão perto da saída.");
    }

    public void OnWrongCode()
    {
        if (wrongCodeLines == null || wrongCodeLines.Length == 0 || Time.time < nextRemarkAt)
            return;
        if (TryRadio(wrongCodeLines[nextRemark], WrongCodeCaptions[nextRemark], true))
        {
            timeInRoom = 0f;
            nextRemarkAt = Time.time + professorRadio.clip.length + .5f;
            nextRemark = (nextRemark + 1) % Mathf.Min(wrongCodeLines.Length, WrongCodeCaptions.Length);
        }
    }

    private bool TryRadio(AudioClip clip, string text, bool priority = false)
    {
        if (!IsPlaying || manager.IsGameplaySuspended || manager.IsFinished ||
            lighting.CurrentMood == CampusLighting.Mood.Alert || professorRadio == null || clip == null)
            return false;
        if (AnnouncementPlaying && (!priority || speaking != professorRadio)) return false;
        Speak(professorRadio, text, clip);
        return true;
    }

    public void EnterOutcome()
    {
        if (finished) return;
        finished = true;
        if (manager.HasWon)
        {
            Best = Mathf.Min(Elapsed,PlayerPrefs.GetFloat(RecordKey,float.MaxValue));
            PlayerPrefs.SetFloat(RecordKey,Best);
            PlayerPrefs.Save();
            Records++;
        }
        pendingNotice = null;
        CurrentPage=Page.Outcome;
        if (!manager.HasWon) opening.SetMenuVisible(true);
        ReleasePause();
        for (int i=0;i<pages.Length;i++) SetVisible(pages[i],false);
        SetVisible(pauseControl.gameObject,false);
        SetVisible(guidance.gameObject,false);
        HideCaption();
        if (manager.HasWon && exitSpeaker != null)
            exitSpeaker.Play();
        manager.SetGameplaySuspended(false);
        network.RefreshMarkers();
    }

    private void Update()
    {
#if UNITY_EDITOR
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            if (IsPlaying) OpenPause();
            else if (CurrentPage == Page.Pause) Resume();
        }
#endif
        if (IsPlaying && !background && !lostFocus && !manager.IsFinished &&
            (opening.WaitingForLight || opening.Complete || opening.Restoring))
            Elapsed += Time.deltaTime;
        if (showCaptionUntil>0f && Time.time>=showCaptionUntil && !AnnouncementPlaying)
        {
            HideCaption();
            if (pendingNotice != null)
            {
                ShowCaption(pendingNotice, 2.6f);
                pendingNotice = null;
            }
        }
        if (AnnouncementPlaying || showCaptionUntil>0) allowHintAt=Time.time+1.25f;
        if (Time.time>=allowHintAt && !(gaze.Focused is VRKeypadTarget) && !hintOffered && IsPlaying && opening.Complete && !manager.IsFinished &&
            !AnnouncementPlaying && showCaptionUntil<=0 && (activities.Repeated>=2 ||
            (timeInRoom>=55 && Time.time-activities.LastChange>=55)))
        {
            hintOffered=true;
            ShowCaption("Precisa de uma pista? Olhe para baixo e escolha Dicas.",3f);
        }
        if (!warnedOnce && IsPlaying && opening.Complete && !initialOpened && !manager.IsFinished)
        {
            timeInRoom += Time.deltaTime;
            if (timeInRoom >= 65f)
                warnedOnce = TryRadio(waitingLine, "Tá difícil? Interessante... Achei que com\ninteligência artificial tudo fosse mais fácil.");
        }
    }

    private void LateUpdate()
    {
        if (!IsPlaying) return;
        MoveWorldControls();
        if (showCaptionUntil <= 0f && opening.Complete) return;
        // Give the pursuit warning priority over announcements in the corridor.
        if (lighting.CurrentMood == CampusLighting.Mood.Alert)
        {
            HideCaption();
            return;
        }
        // Follow elevated speakers, but leave floor markers clear when looking down.
        Vector3 heading = view.forward;
        bool atDesk = network.CurrentNode == "biblioteca_puzzle" || network.CurrentNode == "professor_puzzle";
        if (!atDesk) heading.y = Mathf.Max(0f, heading.y);
        if (Vector3.Cross(heading, Vector3.up).sqrMagnitude < .001f) return;
        Quaternion facing = Quaternion.LookRotation(heading, Vector3.up);
        // Keep speech off the book titles and drawer while aiming down at either desk.
        float height = atDesk ? -.53f : -.45f;
        caption.transform.SetPositionAndRotation(view.position + facing * new Vector3(0f, height, 1.18f), facing);
    }

    private void Show(Page page, bool reposition)
    {
        if (manager.IsFinished) return;
        bool leavingGameplay = IsPlaying && page != Page.Playing;
        if (leavingGameplay && sound != null) sound.SilenceWorldEffects();
        gaze.ResetDwell();
        CurrentPage=page;
        bool inGame=page==Page.Playing;
        if (leavingGameplay && speaking == null && opening.Complete)
            HideCaption();
        if (leavingGameplay && speaking != null)
            speaking.Pause();
        gaze?.SetFeedback(string.Empty);
        if (!inGame && reposition) Place(surface,1.92f,0f,0f);
        if (page == Page.Pause) RefreshObjective();
        for (int i=0;i<pages.Length;i++) SetVisible(pages[i],!inGame && i==(int)page-1);
        SetVisible(pauseControl.gameObject,inGame);
        SetVisible(guidance.gameObject,inGame);
        opening.SetMenuVisible(!inGame);
        manager.SetGameplaySuspended(!inGame || !opening.Complete);
        network.RefreshMarkers();
        if (inGame)
        {
            ReleasePause();
            if (speaking != null) speaking.UnPause();
            MoveWorldControls();
            RefreshObjective();
        }
        else if (!holdsPause)
        {
            previousScale=Time.timeScale;
            Time.timeScale=0f;
            holdsPause=true;
        }
    }

    private void ReleasePause()
    {
        if (!holdsPause) return;
        Time.timeScale=previousScale;
        holdsPause=false;
    }

    private void OnDestroy()
    {
        ReleasePause();
    }

    private void StoreReturn()
    {
        if (CurrentPage==Page.Home || CurrentPage==Page.Pause)
            returnPage=CurrentPage;
    }

    private void SetVolume(int percent)
    {
        volume=percent;
        AudioListener.volume=percent/100f;
        PlayerPrefs.SetInt(VolumeKey,percent);
        UpdatePreferences();
    }

    private TMP_Text profileLabel;
    private TMP_Text controls;
    private TMP_Text pauseHint;

    private const string EconomyKey="EscapeFaculdade.Economy";
    private TMP_Text qualityLabel;
    public bool Economy => PlayerPrefs.GetInt(EconomyKey,0)==1;

    private void ToggleQuality()
    {
        PlayerPrefs.SetInt(EconomyKey,Economy ? 0 : 1);
        PlayerPrefs.Save();
        UpdatePreferences();
    }

    private void SetupOptions()
    {
        var options = preferencesText.transform.parent;
        var light = options.Find("Menu_AlternarLuz");
        var profile = Instantiate(light, options);
        profile.name = "Menu_PerfilMira";
        var action = profile.GetComponent<VRActionTarget>();
        action.onConfirmed = new UnityEngine.Events.UnityEvent();
        action.onConfirmed.AddListener(ToggleGaze);
        profileLabel = profile.GetComponentInChildren<TMP_Text>(true);
        light.GetComponentInChildren<TMP_Text>(true).text = "Alternar luz";
        var back = options.Find("Menu_OpcoesVoltar");
        var quality = Instantiate(light,options);
        quality.name="Menu_Qualidade";
        var change=quality.GetComponent<VRActionTarget>();
        change.onConfirmed=new UnityEngine.Events.UnityEvent();
        change.onConfirmed.AddListener(ToggleQuality);
        qualityLabel=quality.GetComponentInChildren<TMP_Text>(true);
        foreach (var button in new[] { light, profile, quality, back })
        {
            float x = button == light ? -.636f : button == back ? .636f : button == quality ? .212f : -.212f;
            button.localPosition = new Vector3(x,-.39f,-.036f);
            button.GetComponent<BoxCollider>().size = new Vector3(.399f,.173f,.056f);
            var label = button.GetComponentInChildren<TMP_Text>(true);
            label.rectTransform.sizeDelta = new Vector2(.39f,.15f);
            label.fontSizeMax = 1.01f;
            label.fontSizeMin = .535f;
        }
        controls = surface.Find("MenuControles/Texto").GetComponent<TMP_Text>();
        pauseHint = surface.Find("MenuControles/AjudaMovimento").GetComponent<TMP_Text>();
    }

    private void ToggleGaze()
    {
        gaze.ToggleProfile();
        UpdatePreferences();
    }

    public static string Seconds(float value) => value.ToString("0.#",
        System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " s";

    private void UpdatePreferences()
    {
        preferencesText.text = "Volume  " + volume + "%   ·   " + (Economy ? "Econômico" : "Padrão") + "\n" +
            (lighting.ReduceLightingChanges ? "Iluminação suave" : "Iluminação dramática");
        qualityLabel.text=Economy ? "Econômico" : "Padrão";
        opening.Economy=Economy;
        var details=FindAnyObjectByType<CampusDetails>();
        if (details!=null) details.Economy=Economy;
        profileLabel.text = gaze.Classic ? "Mira clássica" : "Mira padrão";
        controls.text = $"Olhe até o anel fechar.\nTeleporte {Seconds(gaze.TravelTime)}   •   Dígito {Seconds(gaze.DigitTime)}\nDEL apaga um dígito. OK confirma.";
        pauseHint.text = $"Para pausar, olhe para baixo por {Seconds(gaze.PauseTime)}.";
    }

    private void RefreshObjective()
    {
        string task;
        switch (manager.CollectedCards)
        {
            case 0:
                task=initialOpened ? "Encontre o cartão do laboratório" : "Abra a porta da sala";
                break;
            case 1: task="Procure o cartão da biblioteca"; break;
            case 2: task=activities.OfficeObjective; break;
            default: task="Apresente os cartões no hall"; break;
        }
        if (!opening.Complete)
            task = opening.WaitingForLight ? "Ligue a lanterna" : "Ouça o professor";
        objective.text=task+"\nCartões: "+manager.CollectedCards+"/"+manager.TotalCardsRequired;
    }

    [SerializeField] private DoorController initialDoor;
    private bool initialOpened => initialDoor!=null && initialDoor.IsOpen;

    private void Speak(AudioSource speaker, string text, AudioClip clip = null)
    {
        if (speaker == null) return;
        HideCaption();
        if (clip != null) speaker.clip = clip;
        speaking = speaker;
        speaker.Play();
        ShowCaption(text, speaker.clip.length + .45f);
    }

    private void ShowCaption(string text,float seconds)
    {
        caption.text = text;
        showCaptionUntil=Time.time+seconds;
    }

    private void HideCaption()
    {
        if (speaking != null) speaking.Stop();
        speaking = null;
        showCaptionUntil=0f;
        caption.text="";
    }

    private void MoveWorldControls()
    {
        Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up);
        if (forward.sqrMagnitude < .001f) return;
        Vector3 direction = (forward.normalized * .42f - Vector3.up * .91f).normalized;
        pauseControl.SetPositionAndRotation(view.position + direction * 1.12f,
            Quaternion.LookRotation(direction, Vector3.up));
    }

    private void Place(Transform target,float requestedDistance,float lateral,float elevation)
    {
        Vector3 facing=Vector3.ProjectOnPlane(view.forward,Vector3.up);
        if (facing.sqrMagnitude<.0001f) facing=Vector3.forward;
        facing.Normalize();
        Vector3 best=facing;
        float available=.0f;
        foreach (float angle in PlacementAngles)
        {
            Vector3 candidate=Quaternion.Euler(0,angle,0)*facing;
            Vector3 right=Vector3.Cross(Vector3.up,candidate);
            Vector3 origin=view.position+right*lateral+Vector3.up*elevation;
            float clear=Physics.Raycast(origin,candidate,out var hit,requestedDistance+.19f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) ? hit.distance-.19f : requestedDistance;
            if (target==surface)
            {
                for (int edge=-1;edge<=1;edge+=2)
                {
                    Vector3 edgeOrigin=origin+right*(edge*.78f);
                    if (Physics.Raycast(edgeOrigin,candidate,out var edgeHit,requestedDistance+.19f,
                        Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                        clear=Mathf.Min(clear,edgeHit.distance-.19f);
                }
            }
            if (clear < .67f)
                continue;
            while (clear >= .67f && !HasClearSight(target, origin + candidate * clear, right))
                clear -= .24f;
            if (clear < .67f)
                continue;
            if (clear>available)
            {
                available=clear;
                best=candidate;
            }
            if (clear>=requestedDistance-.02f) break;
        }
        Vector3 side=Vector3.Cross(Vector3.up,best);
        target.SetPositionAndRotation(view.position+side*lateral+Vector3.up*elevation+
            best*Mathf.Clamp(available,.67f,requestedDistance),Quaternion.LookRotation(best,Vector3.up));
    }

    private bool HasClearSight(Transform target, Vector3 center, Vector3 right)
    {
        if (target != surface)
            return HasClearSightToPoint(target, center);
        foreach (var sample in MenuSightSamples)
            if (!HasClearSightToPoint(target, center + right * sample.x + Vector3.up * sample.y))
                return false;
        return true;
    }

    private bool HasClearSightToPoint(Transform target, Vector3 point)
    {
        var line = point - view.position;
        int count = Physics.RaycastNonAlloc(view.position, line.normalized, placementHits,
            line.magnitude - .07f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        if (count == placementHits.Length)
            return false;
        for (int i = 0; i < count; i++)
        {
            var collider = placementHits[i].collider;
            if (collider.transform.IsChildOf(target) || collider.transform.IsChildOf(pauseControl))
                continue;
            if (!collider.isTrigger || collider.GetComponentInParent<VRInteractable>() != null)
                return false;
        }
        return true;
    }

    private static void SetVisible(GameObject page,bool visible)
    {
        // Leave pointer receivers alive as the SDK emits the exit event next frame.
        foreach (var renderer in page.GetComponentsInChildren<Renderer>(true)) renderer.enabled=visible;
        foreach (var collider in page.GetComponentsInChildren<Collider>(true)) collider.enabled=visible;
    }
}
