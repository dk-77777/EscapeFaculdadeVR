using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;

namespace EscapeFaculdade.EditorTools
{
    public static class CampusQABenchmark
    {
        [Serializable]
        private sealed class Report
        {
            public string scene;
            public string unity;
            public int nodes;
            public int refreshesPerSample;
            public long[] allocatedBytes;
            public double[] elapsedMilliseconds;
            public int audioSources;
            public int audioClips;
            public long editorAudioClipBytes;
            public int enabledRenderers;
            public int lightmaps;
        }

        public static void Before() => Run("14_navigation_before.json");
        public static void After() => Run("14_navigation_after.json");
        public static void RunCurrentQA()
        {
            Run("qa_navigation.json");
            ProductionBaselineAudit.RunCurrentQA();
        }

        private static void Run(string file)
        {
            var scene = EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath, OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade");
            var network = root.GetComponentInChildren<TeleportNetwork>();
            const int samples = 7;
            const int refreshes = 400;
            var report = new Report
            {
                scene = scene.path,
                unity = Application.unityVersion,
                nodes = network.Points.Length,
                refreshesPerSample = refreshes,
                allocatedBytes = new long[samples],
                elapsedMilliseconds = new double[samples],
                audioSources = root.GetComponentsInChildren<AudioSource>(true).Length,
                enabledRenderers = root.GetComponentsInChildren<Renderer>().Count(x => x.enabled),
                lightmaps = LightmapSettings.lightmaps.Length
            };
            var assets = AssetDatabase.GetDependencies(scene.path)
                .Where(path => path.StartsWith(CampusAudioSetup.Folder, StringComparison.Ordinal) && path.EndsWith(".wav"))
                .Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray();
            report.audioClips = assets.Length;
            report.editorAudioClipBytes = assets.Sum(Profiler.GetRuntimeMemorySizeLong);

            // Alternate the same two adjacent nodes. This measures only the
            // update path, without head tracking, raycasts or rendering.
            RunRefreshes(network, 80);
            for (int i = 0; i < samples; i++)
            {
                long allocated = GC.GetAllocatedBytesForCurrentThread();
                long started = Stopwatch.GetTimestamp();
                RunRefreshes(network, refreshes);
                report.elapsedMilliseconds[i] = (Stopwatch.GetTimestamp() - started) * 1000.0 / Stopwatch.Frequency;
                report.allocatedBytes[i] = GC.GetAllocatedBytesForCurrentThread() - allocated;
            }

            var evidence = "Docs/Production/Evidence";
            Directory.CreateDirectory(evidence);
            File.WriteAllText(Path.Combine(evidence, file), JsonUtility.ToJson(report, true));
        }

        private static void RunRefreshes(TeleportNetwork network, int count)
        {
            for (int n = 0; n < count; n++)
                network.EnterNode(n % 2 == 0 ? "painel" : "start");
        }
    }
}
