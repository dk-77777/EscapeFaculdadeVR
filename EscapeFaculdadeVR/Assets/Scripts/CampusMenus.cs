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
    [SerializeField] private GameObject announcement;
    [SerializeField] private AudioSource classroomSpeaker;
    [SerializeField] private AudioSource labSpeaker;
    [SerializeField] private AudioSource librarySpeaker;
    [SerializeField] private AudioSource exitSpeaker;
    [SerializeField] private GameObject captionPanel;
    [SerializeField] private AudioClip latch;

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
    private bool introduced;
    private bool leftLab;
    private bool leftLibrary;
    private AudioSource speaking;
    private bool secondIntroCaption;
    private float monitorUntil;

    public Page CurrentPage { get; private set; }=Page.Home;
    public bool IsPlaying => CurrentPage==Page.Playing;
    public int VolumePercent => volume;
    public string CurrentObjective => objective!=null ? objective.text : "";

    private void Awake()
    {
        gaze = view.GetComponent<VRGazeInteractor>();
        volume=Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey,80),0,100);
        AudioListener.volume=volume/100f;
        Show(Page.Home,true);
        UpdatePreferences();
    }

    public void Begin() => Show(Page.Intro,false);
    public void FinishIntro()
    {
        if (CurrentPage != Page.Intro || manager.IsFinished) return;
        Show(Page.Playing, false);
        if (introduced || initialOpened || classroomSpeaker == null) return;
        introduced = true;
        announcement.SetActive(true);
        monitorUntil = Time.time + 12f;
        Speak(classroomSpeaker, "Se vocês realmente aprenderam\nalguma coisa durante o semestre,");
        classroomSpeaker.PlayOneShot(latch, .6f);
    }
    public void OpenPause() => Show(Page.Pause,true);
    public void Resume() => Show(Page.Playing, false, preserveWorldControls: true);

    public void OpenControls()
    {
        StoreReturn();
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
        if (IsPlaying) MoveWorldControls();
        RefreshObjective();
        if (!IsPlaying || manager.IsFinished) return;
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
        HideCaption();
        if (manager.CollectedCards==1)
            ShowCaption("Você não deveria estar aqui.\nEu sei onde vocês estão.",7f);
    }

    public void OnInitialDoorOpened()
    {
        if (announcement != null) announcement.SetActive(false);
        RefreshObjective();
    }

    public void EnterOutcome()
    {
        CurrentPage=Page.Outcome;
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
        if (IsPlaying && !secondIntroCaption && speaking != null &&
            speaking == classroomSpeaker && speaking.time >= 4.35f)
        {
            secondIntroCaption = true;
            caption.text = "vão conseguir sair.";
        }
        if (monitorUntil > 0f && Time.time >= monitorUntil)
        {
            announcement.SetActive(false);
            monitorUntil = 0f;
        }
        if (showCaptionUntil>0f && Time.time>=showCaptionUntil)
            HideCaption();
    }

    private void LateUpdate()
    {
        if (!IsPlaying || showCaptionUntil <= 0f) return;
        // Give the pursuit warning priority over announcements in the corridor.
        if (lighting.CurrentMood == CampusLighting.Mood.Alert)
        {
            HideCaption();
            return;
        }
        // Follow elevated speakers, but leave floor markers clear when looking down.
        Vector3 heading = view.forward;
        heading.y = Mathf.Max(0f, heading.y);
        if (Vector3.Cross(heading, Vector3.up).sqrMagnitude < .001f) return;
        Quaternion facing = Quaternion.LookRotation(heading, Vector3.up);
        caption.transform.SetPositionAndRotation(view.position + facing * new Vector3(0f, -.45f, 1.18f), facing);
    }

    private void Show(Page page, bool reposition, bool preserveWorldControls = false)
    {
        if (manager.IsFinished) return;
        bool leavingGameplay = IsPlaying && page != Page.Playing;
        CurrentPage=page;
        bool inGame=page==Page.Playing;
        if (leavingGameplay && speaking == null)
            HideCaption();
        if (leavingGameplay && speaking != null)
            speaking.Pause();
        gaze?.SetFeedback(string.Empty);
        if (!inGame && reposition) Place(surface,1.92f,0f,0f);
        for (int i=0;i<pages.Length;i++) SetVisible(pages[i],!inGame && i==(int)page-1);
        SetVisible(pauseControl.gameObject,inGame);
        SetVisible(guidance.gameObject,inGame);
        manager.SetGameplaySuspended(!inGame);
        network.RefreshMarkers();
        if (inGame)
        {
            ReleasePause();
            if (speaking != null) speaking.UnPause();
            if (!preserveWorldControls)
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

    private void UpdatePreferences()
    {
        preferencesText.text="Volume: "+volume+"%\nVariação de luz: "+
            (lighting.ReduceLightingChanges ? "reduzida" : "padrão");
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
            case 2: task="Investigue a sala do professor"; break;
            default: task="Apresente os cartões no hall"; break;
        }
        objective.text=task+"\nCartões: "+manager.CollectedCards+"/"+manager.TotalCardsRequired;
    }

    [SerializeField] private DoorController initialDoor;
    private bool initialOpened => initialDoor!=null && initialDoor.IsOpen;

    private void Speak(AudioSource speaker, string text)
    {
        if (speaker == null) return;
        HideCaption();
        speaking = speaker;
        speaker.Play();
        ShowCaption(text, speaker.clip.length + .45f);
    }

    private void ShowCaption(string text,float seconds)
    {
        caption.text = text;
        if (captionPanel != null) captionPanel.SetActive(true);
        showCaptionUntil=Time.time+seconds;
    }

    private void HideCaption()
    {
        if (speaking != null) speaking.Stop();
        speaking = null;
        if (captionPanel != null) captionPanel.SetActive(false);
        showCaptionUntil=0f;
        caption.text="";
    }

    private void MoveWorldControls()
    {
        Place(guidance,1.75f,-.62f,.46f);
        Place(pauseControl,1.45f,.61f,network.CurrentNode == "start" ? .48f : .27f);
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
