using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.PackageManager.UI;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Unity.XR.CoreUtils.Editor;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace EscapeFaculdade.EditorTools
{
    public static class CardboardAndroidSetup
    {
        private const string SampleScene = "Assets/Samples/Google Cardboard XR Plugin for Unity/1.36.0/Hello Cardboard/Scenes/HelloCardboard.unity";

        public static void Configure()
        {
            if (!File.Exists(SampleScene))
            {
                var sample = Sample.FindByPackage("com.google.xr.cardboard", "1.36.0").Single();
                if (!sample.Import()) throw new InvalidOperationException("HelloCardboard sample import failed.");
                AssetDatabase.Refresh();
            }
            if (!File.Exists(SampleScene))
                throw new FileNotFoundException("Expected official sample scene not found", SampleScene);

            var android = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
            if (android == null || android.Manager == null)
                throw new InvalidOperationException("Existing Android XR settings missing. Preserve baseline and inspect.");
            foreach (var loader in android.Manager.activeLoaders.ToArray())
                if (!android.Manager.TryRemoveLoader(loader))
                    throw new InvalidOperationException("Cannot detach Android loader: " + loader.name);
            if (!XRPackageMetadataStore.AssignLoader(android.Manager, "Google.XR.Cardboard.XRLoader", BuildTargetGroup.Android))
                throw new InvalidOperationException("Cannot assign Cardboard loader.");
            android.InitManagerOnStart = true;
            android.Manager.automaticLoading = true;
            android.Manager.automaticRunning = true;
            EditorUtility.SetDirty(android);
            EditorUtility.SetDirty(android.Manager);

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.optimizedFramePacing = false;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.forceInternetPermission = true;
            PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.escapefaculdadevr.prototype");
            EditorUserBuildSettings.buildAppBundle = false;

            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tags.FindProperty("layers");
            int interactive = -1;
            for (int i = 8; i < layers.arraySize; i++)
                if (layers.GetArrayElementAtIndex(i).stringValue == "Interactive") interactive = i;
            if (interactive < 0)
                for (int i = 8; i < layers.arraySize; i++)
                    if (string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue))
                    {
                        interactive = i;
                        layers.GetArrayElementAtIndex(i).stringValue = "Interactive";
                        break;
                    }
            if (interactive < 0) throw new InvalidOperationException("No free Interactive layer.");
            tags.ApplyModifiedPropertiesWithoutUndo();
            var scene = EditorSceneManager.OpenScene(SampleScene, OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                {
                    if (transform.name == "Treasure")
                        foreach (var child in transform.GetComponentsInChildren<Transform>(true))
                            child.gameObject.layer = interactive;
                    foreach (var component in transform.GetComponents<MonoBehaviour>())
                        if (component != null && component.GetType().Name == "CardboardReticlePointer")
                        {
                            var settings = new SerializedObject(component);
                            var mask = settings.FindProperty("ReticleInteractionLayerMask");
                            if (mask == null) throw new InvalidOperationException("Cardboard reticle mask changed.");
                            mask.intValue = 1 << interactive;
                            settings.ApplyModifiedPropertiesWithoutUndo();
                        }
                }
            }
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("CARDBOARD_ANDROID_CONFIGURED: official sample only; original scenes preserved.");
        }

        public static void BuildSmoke()
        {
            Build(SampleScene, "HelloCardboard-1.36.0-smoke.apk", "02_build_result.json");
        }

        public static void BuildPrototype()
        {
            const string scene = "Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity";
            EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
            ValidatePrototype();
            Build(scene, "EscapeFaculdadeVR-Cardboard-prototype.apk", "02_prototype_build_result.json");
        }

        public static void BuildVerticalSlice()
        {
            const string scene = "Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity";
            ProductionBaselineAudit.RunVerticalSlice();
            Validate("03_project_validation.json");
            Build(scene, "EscapeFaculdadeVR-VerticalSlice.apk", "03_build_result.json");
        }

        public static void BuildCampaignQA()
        {
            ValidateCampaign("14_project_validation.json");
            Build(CampusIntegrationSetup.ScenePath, "EscapeFaculdadeVR-QA.apk", "14_build_result.json");
        }

        public static void BuildCampaignDelivery()
        {
            var version = PlayerSettings.bundleVersion;
            ValidateCampaign($"entrega-{version}-validacao-xr.json");
            Build(CampusIntegrationSetup.ScenePath, $"EscapeFaculdadeVR-{version}.apk",
                $"entrega-{version}-build.json", BuildOptions.None);
        }

        private static void ValidateCampaign(string validationFile)
        {
            const string scene = CampusIntegrationSetup.ScenePath;
            var enabledScenes = EditorBuildSettings.scenes.Where(x => x.enabled).Select(x => x.path);
            if (!enabledScenes.SequenceEqual(new[] { scene }))
                throw new InvalidOperationException("The Android campaign must contain Game.unity as its only enabled scene.");
            EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
            Validate(validationFile);
        }

        private static void Build(string scene, string filename, string reportName, BuildOptions options = BuildOptions.Development)
        {
            string output = Path.GetFullPath("Builds/Android/" + filename);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            if (!File.Exists(scene)) throw new FileNotFoundException(scene);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { scene },
                locationPathName = output,
                target = BuildTarget.Android,
                options = options
            });
            Directory.CreateDirectory("Docs/Production/Evidence");
            File.WriteAllText("Docs/Production/Evidence/" + reportName,
                "{\"result\":\"" + report.summary.result + "\",\"errors\":" + report.summary.totalErrors +
                ",\"warnings\":" + report.summary.totalWarnings + ",\"reportTotalBytes\":" + report.summary.totalSize +
                ",\"apkBytes\":" + (File.Exists(output) ? new FileInfo(output).Length : 0) + "}");
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Cardboard smoke build: " + report.summary.result);
            Debug.Log("CARDBOARD_BUILD_SUCCEEDED " + output);
        }

        [Serializable]
        private class ValidationReport
        {
            public int activeCameras;
            public int activeAudioListeners;
            public string[] androidLoaders;
            public string[] standaloneLoaders;
            public string architectures;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public static void PreparePrototype()
        {
            const string original = "Assets/_EscapeFaculdade/Scenes/PrototipoInicial.unity";
            const string copy = "Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity";
            if (File.Exists(copy))
                throw new InvalidOperationException("Prototype already exists; refusing to overwrite work.");
            if (!AssetDatabase.CopyAsset(original, copy))
                throw new InvalidOperationException("Cannot duplicate original prototype.");
            var destination = EditorSceneManager.OpenScene(copy, OpenSceneMode.Single);
            var root = destination.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade");
            var oldXR = root.transform.Find("XR");
            if (oldXR == null) throw new InvalidOperationException("Existing XR group missing.");
            oldXR.name = "XR_Template_Inactive";
            oldXR.gameObject.SetActive(false);

            var sample = EditorSceneManager.OpenScene(SampleScene, OpenSceneMode.Additive);
            var sourcePlayer = sample.GetRootGameObjects().Single(x => x.name == "Player");
            var player = UnityEngine.Object.Instantiate(sourcePlayer);
            SceneManager.MoveGameObjectToScene(player, destination);
            player.name = "Player_Cardboard";
            player.transform.SetParent(root.transform, false);
            player.transform.localPosition = new Vector3(0f, 1.6f, -1.5f);
            player.transform.localRotation = Quaternion.identity;
            EditorSceneManager.CloseScene(sample, true);

            // Keep Inspector events and source rig intact while removing competing input.
            foreach (var key in root.GetComponentsInChildren<KeypadButton>(true))
            {
                var xri = key.GetComponent<XRSimpleInteractable>();
                if (xri != null) xri.enabled = false;
                key.gameObject.layer = LayerMask.NameToLayer("Interactive");
            }
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(copy, true) };
            EditorSceneManager.SetActiveScene(destination);
            EditorSceneManager.SaveScene(destination);
            AssetDatabase.SaveAssets();
            ValidatePrototype();
            Debug.Log("CARDBOARD_PROTOTYPE_PREPARED " + copy);
        }

        public static void ValidatePrototype()
        {
            Validate("02_project_validation.json");
        }

        private static void Validate(string reportName)
        {
            var report = new ValidationReport
            {
                activeCameras = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Count(c => c.isActiveAndEnabled),
                activeAudioListeners = UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(c => c.isActiveAndEnabled),
                androidLoaders = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android)
                    .Manager.activeLoaders.Select(x => x.GetType().FullName).ToArray(),
                standaloneLoaders = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone)
                    .Manager.activeLoaders.Select(x => x.GetType().FullName).ToArray(),
                architectures = PlayerSettings.Android.targetArchitectures.ToString()
            };
            // The Project Validation drawer uses this internal entry point in Core Utils 2.6.
            var failures = new HashSet<BuildValidationRule>();
            var method = typeof(BuildValidator).GetMethod("GetCurrentValidationIssues", BindingFlags.Static | BindingFlags.NonPublic);
            if (method == null) throw new MissingMethodException("Project Validation API changed.");
            method.Invoke(null, new object[] { failures, BuildTargetGroup.Android });
            foreach (var failure in failures)
                (failure.Error ? report.errors : report.warnings).Add(failure.GetDisplayString());
            if (report.activeCameras != 1) report.errors.Add("Expected exactly one active camera.");
            if (report.activeAudioListeners != 1) report.errors.Add("Expected exactly one active audio listener.");
            Directory.CreateDirectory("Docs/Production/Evidence");
            File.WriteAllText("Docs/Production/Evidence/" + reportName, JsonUtility.ToJson(report, true));
            if (report.errors.Count != 0) throw new InvalidOperationException("Project Validation has errors; inspect report.");
        }
    }
}
