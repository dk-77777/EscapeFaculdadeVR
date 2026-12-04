using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;

namespace EscapeFaculdade.EditorTools
{
    public static class CampusAudioSetup
    {
        internal const string Folder = "Assets/_EscapeFaculdade/Audio/Campus/";
        private static readonly string[] Areas =
        {
            "Corredor", "VentilacaoLab", "Biblioteca", "SalaProfessor", "Refeitorio", "Patio"
        };

        public static void Run()
        {
            ImportClips();
            var scene = EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath, OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade").transform;
            var nodes = root.GetComponentInChildren<TeleportNetwork>();
            var manager = root.GetComponentInChildren<GameManager>();
            var lighting = root.GetComponentInChildren<CampusLighting>();
            var audio = root.Find("Audio/CampaignFeedback");
            if (audio.GetComponent<CampusSound>() != null)
                throw new InvalidOperationException("Campaign audio already configured.");

            foreach (var player in audio.GetComponentsInChildren<AudioOneShot>())
                BindClip(player, player.name, player.GetComponent<AudioSource>());
            var denied = audio.Find("Denied").GetComponent<AudioOneShot>();

            foreach (var keypad in root.GetComponentsInChildren<KeypadController>())
            {
                var click = NewEffect(keypad.transform, "Keypad", .42f, true);
                keypad.onDigitAccepted = Attach(keypad.onDigitAccepted, click.Play);
                if (keypad.name != "Keypad_01")
                    keypad.onPrerequisiteMissing = Attach(keypad.onPrerequisiteMissing, denied.Play);
            }
            foreach (var door in root.GetComponentsInChildren<DoorController>())
                door.onMovementStarted = Attach(door.onMovementStarted,
                    NewEffect(door.transform, "Porta", .40f, true).Play);

            var keyboard = root.GetComponentsInChildren<VRActionTarget>().Single(x => x.name == "Keyboard_LabPuzzle");
            foreach (var slider in root.GetComponentsInChildren<SlidingObjectController>())
            {
                string cue = slider.gameObject == keyboard.gameObject ? "Papel" : "Gaveta";
                slider.onMovementStarted = Attach(slider.onMovementStarted,
                    NewEffect(slider.transform, cue, .36f, true).Play);
            }

            var terminal = root.GetComponentInChildren<ExitTerminal>();
            AddReaderFeedback(terminal);
            manager.onVictory = Attach(manager.onVictory, NewEffect(audio, "Victory", .48f, false).Play);
            manager.onGameOver = Attach(manager.onGameOver, NewEffect(audio, "Defeat", .40f, false).Play);

            var mix = audio.gameObject.AddComponent<CampusSound>();
            var wiring = new SerializedObject(mix);
            var clips = wiring.FindProperty("areaClips");
            clips.arraySize = Areas.Length;
            for (int i = 0; i < Areas.Length; i++)
                clips.GetArrayElementAtIndex(i).objectReferenceValue = Clip(Areas[i]);
            wiring.FindProperty("ambienceA").objectReferenceValue = Loop(audio, "AmbienceA");
            wiring.FindProperty("ambienceB").objectReferenceValue = Loop(audio, "AmbienceB");
            wiring.FindProperty("suspense").objectReferenceValue = Loop(audio, "Suspense", "Suspense");
            wiring.FindProperty("pursuit").objectReferenceValue = Loop(audio, "Pursuit", "Perseguicao");
            wiring.FindProperty("notice").objectReferenceValue = NewEffect(audio, "Aviso", .36f, false);
            wiring.FindProperty("manager").objectReferenceValue = manager;
            wiring.FindProperty("lighting").objectReferenceValue = lighting;
            wiring.ApplyModifiedPropertiesWithoutUndo();
            UnityEventTools.AddPersistentListener(nodes.onNodeChanged, mix.EnterNode);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Could not save campaign audio wiring.");
            AssetDatabase.SaveAssets();
            ProductionBaselineAudit.RunAudio();
        }

        internal static AudioOneShot NewEffect(Transform parent, string name, float gain, bool spatial)
        {
            var source = Source(parent, name);
            source.volume = gain;
            source.priority = 48;
            source.spatialBlend = spatial ? 1f : 0f;
            source.minDistance = 1.2f;
            source.maxDistance = 7f;
            source.rolloffMode = AudioRolloffMode.Linear;
            var player = source.gameObject.AddComponent<AudioOneShot>();
            BindClip(player, name, source);
            return player;
        }

        private static AudioSource Loop(Transform parent, string name, string clip = null)
        {
            var source = Source(parent, name);
            source.priority = 192;
            source.loop = true;
            source.volume = 0f;
            if (clip != null)
                source.clip = Clip(clip);
            return source;
        }

        private static AudioSource Source(Transform parent, string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.dopplerLevel = 0f;
            return source;
        }

        private static AudioClip Clip(string name)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + name + ".wav");
            return clip != null ? clip : throw new InvalidOperationException("Missing audio clip " + name);
        }

        private static void BindClip(AudioOneShot player, string name, AudioSource source)
        {
            var data = new SerializedObject(player);
            data.FindProperty("audioSource").objectReferenceValue = source;
            data.FindProperty("clip").objectReferenceValue = Clip(name);
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static UnityEvent Attach(UnityEvent listeners, UnityAction action)
        {
            listeners ??= new UnityEvent();
            UnityEventTools.AddPersistentListener(listeners, action);
            return listeners;
        }

        private static void AddReaderFeedback(ExitTerminal terminal)
        {
            var reader = terminal.transform.Find("TerminalCardSlot").GetComponentInChildren<Renderer>();
            var material = new Material(reader.sharedMaterial) { name = "Leitor_Marcador" };
            material.EnableKeyword("_EMISSION");
            AssetDatabase.CreateAsset(material, Folder + "Leitor_Marcador.mat");
            reader.sharedMaterial = material;
            var feedback = terminal.gameObject.AddComponent<TerminalReaderFeedback>();
            var data = new SerializedObject(feedback);
            data.FindProperty("reader").objectReferenceValue = reader;
            data.ApplyModifiedPropertiesWithoutUndo();
            terminal.onAccessDenied = Attach(terminal.onAccessDenied, feedback.ShowDenied);
            terminal.onAccessGranted = Attach(terminal.onAccessGranted, feedback.ShowGranted);
        }

        private static void ImportClips()
        {
            AssetDatabase.Refresh();
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { Folder.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = System.IO.Path.GetFileNameWithoutExtension(path);
                var importer = (AudioImporter)AssetImporter.GetAtPath(path);
                var settings = importer.defaultSampleSettings;
                bool loop = Areas.Contains(name) || name == "Suspense" || name == "Perseguicao";
                settings.loadType = loop ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = loop ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
                settings.quality = .50f;
                settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                importer.defaultSampleSettings = settings;
                importer.forceToMono = false; // The source WAVs are already mono.
                importer.SaveAndReimport();
            }
        }
    }
}
