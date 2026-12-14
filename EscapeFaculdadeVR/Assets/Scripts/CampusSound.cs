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

    private AudioSource activeAmbience;
    private bool playing;
    private CampusLighting.Mood previousMood;

    public Area CurrentArea { get; private set; }
    public bool LoopsRunning => playing;

    private void Awake()
    {
        activeAmbience = ambienceA;
        ambienceA.clip = areaClips[(int)Area.Lab];
        CurrentArea = Area.Lab;
    }

    public void EnterNode(string node)
    {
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
        float volume = mood == CampusLighting.Mood.Suspense ? .20f : .12f;
        if (menus != null && menus.AnnouncementPlaying) volume = .055f;
        Fade(suspense, volume, fade);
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
