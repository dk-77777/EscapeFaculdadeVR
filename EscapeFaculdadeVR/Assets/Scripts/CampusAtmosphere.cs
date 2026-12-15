using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

public sealed class CampusAtmosphere : MonoBehaviour
{
    [SerializeField] private int seed = 1204;
    private readonly AudioSource[] layers = new AudioSource[3];
    private readonly HashSet<string> heard = new HashSet<string>();
    private readonly string[] cues = { "AndarSuperior", "PortaDistante", "Cadeira", "Rele", "Estatica" };
    private readonly AudioClip[] clips = new AudioClip[5];
    private AudioSource emitter;
    private VRGazeInteractor eye;
    private Transform plant;
    private Light monitor;
    private string node;
    private float next, glow;
    private bool moved;
    public int Played { get; private set; }
    public int Seed => seed;
    public string LastCue { get; private set; }

    private void Awake()
    {
        eye = FindAnyObjectByType<VRGazeInteractor>();
        var mixer = Resources.Load<AudioMixer>("Noite/Faculdade");
        var voice = mixer.FindMatchingGroups("Voz")[0];
        var music = mixer.FindMatchingGroups("Musica")[0];
        var effects = mixer.FindMatchingGroups("Efeitos")[0];
        foreach (var source in FindObjectsByType<AudioSource>(FindObjectsInactive.Include))
        {
            string n = source.name;
            bool narration = n.StartsWith("Interfone_") || n == "RadioProfessor" || n == "Voz_Abertura";
            source.outputAudioMixerGroup = narration ? voice : n == "Suspense" ? music : effects;
        }
        for (int i = 0; i < layers.Length; i++)
        {
            var a = gameObject.AddComponent<AudioSource>();
            a.clip = Resources.Load<AudioClip>("Noite/Camada" + (i+1));
            a.playOnAwake = false;
            a.loop = true;
            a.volume = 0;
            a.outputAudioMixerGroup = music;
            layers[i] = a;
        }
        emitter = new GameObject("Ruídos do prédio").AddComponent<AudioSource>();
        emitter.transform.SetParent(transform, false);
        emitter.outputAudioMixerGroup = effects;
        emitter.playOnAwake = false;
        emitter.volume = .20f;
        emitter.spatialBlend = .78f;
        emitter.minDistance = 3.7f;
        emitter.dopplerLevel = 0;
        for (int i = 0; i < clips.Length; i++)
            clips[i] = Resources.Load<AudioClip>("Noite/" + cues[i]);
        foreach (var obj in FindObjectsByType<Transform>(FindObjectsInactive.Exclude))
        {
            if (obj.name == "PlantPot" && Vector3.Distance(obj.position,new Vector3(-1.18f,0,12.99f)) < .1f)
                plant = obj;
        }
        var screen = GameObject.Find("Monitor_LabPuzzle");
        if (screen != null)
        {
            monitor = new GameObject("Reflexo da tela").AddComponent<Light>();
            monitor.transform.SetParent(screen.transform,false);
            monitor.transform.localPosition = new Vector3(0,.245f,-.14f);
            monitor.type = LightType.Point;
            monitor.color = new Color(.34f,.75f,.94f);
            monitor.range = .96f;
            monitor.enabled = false;
        }
    }

    public void Arrive(string id)
    {
        node = id;
        if (id == "lab_hub" && !moved && plant != null && GameManager.Instance.CollectedCards > 0)
        {
            moved = true;
            plant.position -= Vector3.forward * .28f;
        }
    }

    public static int Cue(int key, string room, int count)
    {
        if (room == "lab_entrada") return 3;
        if (room == "biblioteca_entrada") return 2;
        if (room == "professor_entrada") return 4;
        int hash = key + count * 31;
        foreach (char c in room) hash = unchecked(hash * 31 + c);
        return (hash & 1);
    }

    public void Mix(GameManager state, CampusMenus menus, CampusLighting lighting)
    {
        bool active = !state.IsGameplaySuspended && !state.IsFinished && menus != null && menus.IsPlaying;
        bool talking = menus != null && menus.AnnouncementPlaying;
        for (int i = 0; i < layers.Length; i++)
        {
            var a = layers[i];
            if (!active)
            {
                if (state.IsFinished) a.Stop();
                else if (a.isPlaying) a.Pause();
                a.volume = 0;
                continue;
            }
            if (i >= state.CollectedCards) continue;
            if (!a.isPlaying)
            {
                a.UnPause();
                if (!a.isPlaying) a.Play();
            }
            a.volume = Mathf.MoveTowards(a.volume, (.061f - i * .012f) * (talking ? .56f : 1f),
                Time.deltaTime * (talking ? .13f : .022f));
        }
        bool busy = !active || talking || eye == null || (eye.Focused != null && !(eye.Focused is VRTeleportPoint));
        if (monitor != null)
        {
            monitor.enabled = !busy && !menus.Economy && glow > 0;
            monitor.intensity = Mathf.Min(1f,glow) * (lighting.ReduceLightingChanges ? .34f : .61f);
            if (!busy) glow = Mathf.Max(0,glow - Time.deltaTime);
        }
        if (busy)
        {
            if (emitter.isPlaying) emitter.Stop();
            return;
        }
        if (string.IsNullOrEmpty(node) || Time.time < next || heard.Contains(node) ||
            !(node.EndsWith("_hub") || node.EndsWith("_entrada") || node == "entrada" || node == "hall"))
            return;
        int index = Cue(seed,node,state.CollectedCards);
        if (index < 2 && LastCue == cues[index]) index = 1 - index;
        heard.Add(node);
        LastCue = cues[index];
        Played++;
        next = Time.time + 13f;
        emitter.transform.position = eye.transform.position + (index switch
        {
            0 => new Vector3(-1,3.8f,1),
            2 => Vector3.right * 3,
            3 when monitor != null => monitor.transform.position - eye.transform.position,
            4 => new Vector3(-1,1,0),
            _ => new Vector3(2,0,4)
        });
        if (index == 3) glow = 3;
        emitter.clip = clips[index];
        emitter.Play();
    }
}
