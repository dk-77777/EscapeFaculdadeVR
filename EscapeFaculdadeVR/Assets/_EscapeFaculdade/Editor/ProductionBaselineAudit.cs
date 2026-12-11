using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EscapeFaculdade.EditorTools
{
    // Read-only scene audit. Never regenerates or saves the production scenes.
    public static class ProductionBaselineAudit
    {
        [Serializable]
        private class SceneReport
        {
            public string path;
            public int objects;
            public int cameras;
            public int colliders;
            public int missingScripts;
            public List<string> scripts = new List<string>();
            public List<string> missingReferences = new List<string>();
            public List<string> invalidMaterials = new List<string>();
            public List<string> eventMethods = new List<string>();
        }

        [Serializable]
        private class Report
        {
            public string unityVersion;
            public string activeBuildTarget;
            public string graphicsDevice;
            public List<SceneReport> scenes = new List<SceneReport>();
        }

        public static void Run()
        {
            RunScenes(new[] { "Assets/Scenes/BasicScene.unity", "Assets/Scenes/SampleScene.unity",
                "Assets/_EscapeFaculdade/Scenes/PrototipoInicial.unity" }, "01");
        }

        public static void RunCardboard()
        {
            RunScenes(new[] { "Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity" }, "02");
        }

        public static void RunVerticalSlice()
        {
            RunScenes(new[] { "Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity" }, "03");
        }

        public static void RunCampus()
        {
            RunScenes(new[] { CampusGrayboxBuilder.ScenePath }, "04");
        }

        public static void RunPilot()
        {
            RunScenes(new[] { ArchitecturePilotSetup.ScenePath }, "05");
        }

        public static void RunFurniture()
        {
            RunScenes(new[] { ArchitecturePilotSetup.ScenePath }, "06");
        }

        public static void RunSurfaces()
        {
            RunScenes(new[] { ArchitecturePilotSetup.ScenePath }, "07");
        }

        public static void RunGame()
        {
            RunScenes(new[] { CampusIntegrationSetup.ScenePath }, "08");
        }

        public static void RunCurrentQA()
        {
            RunScenes(new[] { CampusIntegrationSetup.ScenePath }, "qa");
        }

        public static void RunCampaign()
        {
            RunScenes(new[] { CampusIntegrationSetup.ScenePath }, "09");
        }

        public static void RunLighting()
        {
            RunScenes(new[] { CampusIntegrationSetup.ScenePath }, "10");
        }

        public static void RunMenus()
        {
            RunScenes(new[] { CampusIntegrationSetup.ScenePath }, "11");
        }

        public static void RunAudio()
        {
            RunScenes(new[] { CampusIntegrationSetup.ScenePath }, "12");
        }

        public static void RunProfessor()
        {
            RunScenes(new[] { CampusIntegrationSetup.ScenePath }, "13");
        }

        private static void RunScenes(string[] paths, string prefix)
        {
            var report = new Report
            {
                unityVersion = Application.unityVersion,
                activeBuildTarget = EditorUserBuildSettings.activeBuildTarget.ToString(),
                graphicsDevice = SystemInfo.graphicsDeviceType.ToString()
            };
            string output = Path.GetFullPath("Docs/Production/Evidence");
            Directory.CreateDirectory(output);
            foreach (string path in paths)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var item = new SceneReport { path = path };
                foreach (var root in scene.GetRootGameObjects())
                {
                    foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                    {
                        var go = transform.gameObject;
                        item.objects++;
                        item.missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                        item.cameras += go.GetComponents<Camera>().Length;
                        item.colliders += go.GetComponents<Collider>().Length;
                        foreach (var component in go.GetComponents<MonoBehaviour>())
                        {
                            if (component == null) continue;
                            string script = component.GetType().FullName;
                            if (!item.scripts.Contains(script)) item.scripts.Add(script);
                            var property = new SerializedObject(component).GetIterator();
                            while (property.Next(true))
                            {
                                if (property.propertyType == SerializedPropertyType.ObjectReference &&
                                    property.objectReferenceValue == null && property.objectReferenceEntityIdValue != default)
                                    item.missingReferences.Add(go.name + "/" + script + "/" + property.propertyPath);
                                if (property.propertyType == SerializedPropertyType.String &&
                                    property.name == "m_MethodName" && !string.IsNullOrEmpty(property.stringValue))
                                    item.eventMethods.Add(go.name + "/" + property.propertyPath + " -> " + property.stringValue);
                            }
                        }
                        foreach (var renderer in go.GetComponents<Renderer>())
                            foreach (var material in renderer.sharedMaterials)
                                if (material == null || material.shader == null || !material.shader.isSupported)
                                    item.invalidMaterials.Add(go.name + "/" + (material == null ? "null" : material.name));
                    }
                }
                item.scripts.Sort(StringComparer.Ordinal);
                report.scenes.Add(item);
                if (path.Contains("_EscapeFaculdade/Scenes/") &&
                    SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                    Capture(output, prefix + "_prototype_baseline.png");
            }
            File.WriteAllText(Path.Combine(output, prefix + "_editor_audit.json"), JsonUtility.ToJson(report, true));
            Debug.Log("PRODUCTION_BASELINE_AUDIT_COMPLETE " + output);
        }

        private static void Capture(string output, string filename)
        {
            CaptureAt(output, filename, new Vector3(0f,1.6f,-1.5f), new Vector3(0f,1.5f,3f));
        }

        public static void CaptureView(string filename, Vector3 position, Vector3 lookAt)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            CaptureAt(Path.GetFullPath("Docs/Production/Evidence"), filename, position, lookAt);
        }

        private static void CaptureAt(string output, string filename, Vector3 position, Vector3 lookAt)
        {
            // Temporary review camera; production rig and scene files remain untouched.
            var review = new GameObject("Baseline review camera");
            var camera = review.AddComponent<Camera>();
            camera.transform.position = position;
            camera.transform.LookAt(lookAt);
            camera.nearClipPlane = 0.05f;
            camera.stereoTargetEye = StereoTargetEyeMask.None;
            var target = new RenderTexture(1280, 720, 24);
            target.antiAliasing = 4;
            var previous = RenderTexture.active;
            var texture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                camera.Render();
                // Warm the SRP camera/material state before reading the texture.
                camera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                texture.Apply();
                File.WriteAllBytes(Path.Combine(output, filename), texture.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous;
                camera.targetTexture = null;
                UnityEngine.Object.DestroyImmediate(texture);
                UnityEngine.Object.DestroyImmediate(target);
                UnityEngine.Object.DestroyImmediate(review);
            }
        }
    }
}
