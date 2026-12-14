using UnityEngine;

public class CampusSound : MonoBehaviour
{
    public enum Area { Hall, Lab, Library, Office, Cafeteria, Courtyard }

    [SerializeField] private AudioClip[] areaClips;
    [SerializeField] private AudioSource ambienceA;
    [SerializeField] private AudioSource ambienceB;
    [SerializeField] private AudioSource suspense;
    [SerializeField] private AudioSource pursuit;
    [SerializeField] private CampusLighting lighting;
    [SerializeField] private GameManager manager;
    [SerializeField] private AudioOneShot notice;
    [SerializeField] private CampusMenus menus;
    [SerializeField] private AudioSource travel;
    [SerializeField] private AudioSource heartbeat;
    [SerializeField] private AudioSource knock;
    [SerializeField] private AudioClip erase;

    private AudioSource activeAmbience;
    private AudioOneShot[] worldEffects;
    private bool playing;
    private CampusLighting.Mood previousMood;
    private float nextKnock;

    public Area CurrentArea { get; private set; }
    public bool LoopsRunning => playing;

    private void Awake()
    {
        worldEffects = FindObjectsByType<AudioOneShot>(FindObjectsInactive.Include);
        activeAmbience = ambienceA;
        ambienceA.clip = areaClips[(int)Area.Lab];
        CurrentArea = Area.Lab;
    }

    public void EnterNode(string node)
    {
        if (manager.IsGameplaySuspended || manager.IsFinished) return;
        if (travel != null)
            travel.Play();
        if (knock != null && Time.time >= nextKnock && manager.CollectedCards > 0 &&
            (node == "biblioteca_puzzle" || node == "professor_puzzle"))
        {
            knock.panStereo = node == "biblioteca_puzzle" ? -.45f : .45f;
            knock.PlayDelayed(1.2f);
            nextKnock = Time.time + 32f;
        }
        Area area = AreaForNode(node);
        if (area == CurrentArea)
            return;

        CurrentArea = area;
        AudioClip clip = areaClips[(int)area];
        AudioSource other = activeAmbience == ambienceA ? ambienceB : ambienceA;
        if (other.clip != clip)
        {
            other.Stop();
            other.clip = clip;
            other.volume = 0f;
        }
        activeAmbience = other;
    }

    public void EraseDigit()
    {
        if (travel != null && erase != null) travel.PlayOneShot(erase, 1.36f);
    }

    public void SilenceWorldEffects()
    {
        // Short mechanical cues should not resume out of sync with their animation.
        foreach (var effect in worldEffects)
            if (effect != null) effect.Stop();
        if (travel != null) travel.Stop();
        if (knock != null) knock.Stop();
    }

    private void Update()
    {
        bool shouldPlay = !manager.IsGameplaySuspended && !manager.IsFinished;
        if (shouldPlay != playing)
        {
            playing = shouldPlay;
            if (!playing)
            {
                StopLoop(ambienceA);
                StopLoop(ambienceB);
                StopLoop(pursuit);
                if (heartbeat != null) StopLoop(heartbeat);
                if (travel != null) travel.Stop();
                if (knock != null) knock.Stop();
            }
        }
        if (!playing)
        {
            if (menus != null && menus.CurrentPage == CampusMenus.Page.Home)
                Fade(suspense, .19f, Time.unscaledDeltaTime * .14f);
            else if (menus != null && menus.IsPlaying && !manager.IsFinished)
                Fade(suspense, .044f, Time.unscaledDeltaTime * .26f);
            else
            {
                if (suspense.isPlaying) suspense.Pause();
                suspense.volume = 0;
            }
            return;
        }

        var mood = lighting.CurrentMood;
        if (mood == CampusLighting.Mood.Alert && previousMood != mood)
            notice.Play();
        previousMood = mood;
        float fade = Time.deltaTime * .11f;
        Fade(ambienceA, activeAmbience == ambienceA ? .25f : 0, fade);
        Fade(ambienceB, activeAmbience == ambienceB ? .25f : 0, fade);
        bool speaking = menus != null && menus.AnnouncementPlaying;
        float volume = mood == CampusLighting.Mood.Suspense ? .20f : .12f;
        Fade(suspense, speaking ? .045f : volume, speaking ? Time.deltaTime * 1.6f : fade);
        if (heartbeat != null)
            Fade(heartbeat, mood == CampusLighting.Mood.Alert ? .24f : 0f, Time.deltaTime * .56f);
        Fade(pursuit, mood == CampusLighting.Mood.Alert ? .22f : 0, fade);
    }

    private static void StopLoop(AudioSource source)
    {
        source.Stop();
        source.volume = 0f;
    }

    private static void Fade(AudioSource source, float target, float step)
    {
        if (target > 0f && !source.isPlaying)
        {
            source.UnPause();
            if (!source.isPlaying) source.Play();
        }
        source.volume = Mathf.MoveTowards(source.volume, target, step);
        if (target == 0f && source.volume == 0f && source.isPlaying)
            source.Stop();
    }

    private static Area AreaForNode(string node)
    {
        switch (node)
        {
            case "start":
            case "painel":
            case "lab_entrada":
            case "lab_puzzle":
                return Area.Lab;
            case "biblioteca_entrada":
            case "biblioteca_puzzle":
                return Area.Library;
            case "professor_entrada":
            case "professor_puzzle":
                return Area.Office;
            case "refeitorio_entrada":
            case "refeitorio_meio":
                return Area.Cafeteria;
            case "patio":
                return Area.Courtyard;
            default:
                return Area.Hall;
        }
    }
}
