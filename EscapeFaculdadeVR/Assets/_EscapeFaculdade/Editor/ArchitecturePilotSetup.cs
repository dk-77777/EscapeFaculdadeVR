using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace EscapeFaculdade.EditorTools
{
    public static class ArchitecturePilotSetup
    {
        public const string Art = "Assets/_EscapeFaculdade/Art/Environment/Architecture";
        public const string Prefabs = "Assets/_EscapeFaculdade/Prefabs/Environment/Architecture";
        public const string ScenePath = "Assets/_EscapeFaculdade/Scenes/Game_ArtPilot.unity";
        private const string Materials = "Assets/_EscapeFaculdade/Art/Environment/Materials";

        [Serializable] private class CollisionBox { public float[] center; public float[] size; }
        [Serializable] private class Module { public string name; public int triangles; public CollisionBox[] colliders; }
        [Serializable] private class Kit { public Module[] modules; }
        [Serializable] private class ImportResult
        {
            public string module;
            public int meshes;
            public int triangles;
            public Vector3 size;
            public int boxColliders;
            public bool hasUV0;
            public bool hasUV1;
        }
        [Serializable] private class KitReport { public List<ImportResult> modules = new List<ImportResult>(); }

        [Serializable]
        private class AxisReport
        {
            public Vector3 actualCenter;
            public Vector3 actualSize;
            public Vector3 expectedCenter = new Vector3(.25f, .5f, .75f);
            public Vector3 expectedSize = new Vector3(.5f, 1f, 1.5f);
            public string rootTransform;
        }

        public static void ImportAndMeasure()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (string path in Directory.GetFiles(Art, "*.fbx"))
            {
                var importer = (ModelImporter)AssetImporter.GetAtPath(path.Replace('\\', '/'));
                importer.globalScale = 1f;
                importer.useFileScale = true;
                importer.bakeAxisConversion = true;
                importer.importCameras = false;
                importer.importLights = false;
                importer.importAnimation = false;
                importer.generateSecondaryUV = true;
                importer.isReadable = false;
                importer.SaveAndReimport();
            }
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Art + "/UnitCalibration.fbx");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            var renderers = instance.GetComponentsInChildren<Renderer>();
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            var report = new AxisReport { actualCenter = bounds.center, actualSize = bounds.size,
                rootTransform = instance.transform.localToWorldMatrix.ToString() };
            File.WriteAllText("Docs/Production/Evidence/05_axis_import.json", JsonUtility.ToJson(report, true));
            UnityEngine.Object.DestroyImmediate(instance);
            Debug.Log("ARCHITECTURE_IMPORT_MEASURED: " + JsonUtility.ToJson(report));
            if (Vector3.Distance(report.actualCenter, report.expectedCenter) > .001f ||
                Vector3.Distance(report.actualSize, report.expectedSize) > .001f)
                throw new InvalidOperationException("FBX axis/scale calibration failed; no pilot assembly permitted.");
        }

        public static void BuildPilot()
        {
            if (File.Exists(ScenePath)) throw new InvalidOperationException("Pilot exists; refusing to overwrite.");
            ImportAndMeasure();
            CreatePrefabs();
            if (!AssetDatabase.CopyAsset(CampusGrayboxBuilder.ScenePath, ScenePath)) throw new IOException("Pilot copy failed.");
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Transform root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade").transform;
            Transform environment = root.Find("Environment");
            Remove(environment.Find("Campus_Corredor"));
            Remove(environment.Find("Campus_laboratorio"));
            Transform classroom = environment.Find("Classroom");
            Remove(classroom.Find("Walls"));
            Remove(classroom.Find("Floor"));
            Remove(classroom.Find("Ceiling"));
            var pilot = new GameObject("Architecture_Pilot").transform;
            pilot.SetParent(environment, false);
            BuildInitialRoom(pilot);
            BuildCorridor(pilot);
            BuildLab(pilot);
            var door = root.GetComponentsInChildren<DoorController>().Single(x => x.name == "Door_01");
            Transform pivot = door.transform.Find("DoorPivot");
            Remove(pivot.Find("DoorMesh"));
            Place("GlassDoorLeaf_0_9m", pivot, Vector3.zero, 0f, Vector3.one, false);
            Place("DoorFrame_0_9m", pilot, new Vector3(0f,0f,3.2f));
            foreach (var renderer in environment.Find("Campus_PropsProxy").GetComponentsInChildren<Renderer>())
                if (renderer.name.StartsWith("Bancada_")) renderer.sharedMaterial = GetMaterial("CeilingPanel");
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.80f,.81f,.82f);
            RenderSettings.ambientEquatorColor = new Color(.64f,.65f,.65f);
            RenderSettings.ambientGroundColor = new Color(.42f,.40f,.37f);
            foreach (var light in UnityEngine.Object.FindObjectsByType<Light>())
                if (light.type == LightType.Directional) { light.intensity = .8f; light.shadows = LightShadows.Soft; }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            CapturePilot();
            ProductionBaselineAudit.RunPilot();
            Debug.Log("ARCHITECTURE_PILOT_CREATED");
        }

        private static void CreatePrefabs()
        {
            Directory.CreateDirectory(Prefabs);
            Directory.CreateDirectory(Materials);
            AssetDatabase.Refresh();
            var kit = JsonUtility.FromJson<Kit>(File.ReadAllText(Art + "/architecture_colliders.json"));
            var report = new KitReport();
            foreach (var module in kit.modules.Where(x => x.name != "UnitCalibration"))
            {
                var root = new GameObject(module.name);
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(Art + "/" + module.name + ".fbx");
                var child = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
                var renderers = child.GetComponentsInChildren<MeshRenderer>();
                foreach (var renderer in renderers)
                {
                    string name = MaterialNames.Single(x => renderer.name.EndsWith("_" + x, StringComparison.Ordinal));
                    renderer.sharedMaterial = GetMaterial(name);
                    if (name == "Glass") renderer.shadowCastingMode = ShadowCastingMode.Off;
                }
                foreach (var box in module.colliders)
                {
                    var collider = root.AddComponent<BoxCollider>();
                    collider.center = V(box.center); collider.size = V(box.size);
                }
                var bounds = renderers[0].bounds;
                foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
                var meshes = child.GetComponentsInChildren<MeshFilter>().Select(x => x.sharedMesh).ToArray();
                var result = new ImportResult { module = module.name, meshes = meshes.Length,
                    triangles = meshes.Sum(x => (int)x.GetIndexCount(0)/3), size = bounds.size,
                    boxColliders = root.GetComponents<BoxCollider>().Length,
                    hasUV0 = meshes.All(x => x.HasVertexAttribute(VertexAttribute.TexCoord0)),
                    hasUV1 = meshes.All(x => x.HasVertexAttribute(VertexAttribute.TexCoord1)) };
                if (!result.hasUV0 || !result.hasUV1 || result.triangles != module.triangles)
                    throw new InvalidOperationException("Mesh/UV import mismatch: " + module.name);
                report.modules.Add(result);
                PrefabUtility.SaveAsPrefabAsset(root, Prefabs + "/" + module.name + ".prefab");
                UnityEngine.Object.DestroyImmediate(root);
            }
            File.WriteAllText("Docs/Production/Evidence/05_unity_kit.json", JsonUtility.ToJson(report, true));
        }

        private static readonly string[] MaterialNames = { "Plaster", "Aluminium", "Glass", "RedBand", "Skirting", "OchreFloor", "CeilingPanel", "CeilingRail", "LightLens" };
        public static Material GetMaterial(string name)
        {
            string path = Materials + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            string hex;
            switch (name)
            {
                case "Plaster": hex = "#E4DFD2"; break;
                case "Aluminium": hex = "#B8BDBF"; break;
                case "Glass": hex = "#B8D5D8"; break;
                case "RedBand": hex = "#CE2028"; break;
                case "Skirting": hex = "#727879"; break;
                case "OchreFloor": hex = "#BC946B"; break;
                case "CeilingPanel": hex = "#F2F0E9"; break;
                case "CeilingRail": hex = "#C4C8C7"; break;
                default: hex = "#F3F5EE"; break;
            }
            ColorUtility.TryParseHtmlString(hex, out Color color);
            if (name == "Glass") color.a = .12f;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", name == "Aluminium" ? .75f : 0f);
            material.SetFloat("_Smoothness", name == "OchreFloor" ? .55f : name == "Aluminium" ? .62f : .18f);
            if (name == "Glass")
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.SetOverrideTag("RenderType", "Transparent");
                material.SetShaderPassEnabled("ShadowCaster", false);
                material.renderQueue = (int)RenderQueue.Transparent;
            }
            if (name == "LightLens")
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", Color.white * .4f);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void BuildInitialRoom(Transform parent)
        {
            Surface(parent, new Vector2(0,0), 8f, 6f);
            WallLine(parent, -4f, -3f, 3f, true);
            WallLine(parent, 4f, -3f, 3f, true);
            WallLine(parent, -3f, -4f, 4f, false);
            Segments(parent, "WallPlain_3m", new Vector3(-2.27f,0,3.1f), 3.46f, 0f);
            Segments(parent, "WallPlain_3m", new Vector3(2.27f,0,3.1f), 3.46f, 0f);
            // Header is a scaled architectural module; no collider crosses the doorway.
            var header = Place("WallPlain_3m", parent, new Vector3(0,2.26f,3.1f), 0f, new Vector3(.36f,.84f/3.1f,1f));
            header.name = "InitialDoorHeader";
            foreach (var renderer in header.GetComponentsInChildren<Renderer>())
                if (renderer.name.EndsWith("_Skirting")) renderer.enabled = false;
            for (float z = -1.8f; z < 3.2f; z += .6f) Place("TactileBars_0_6m", parent, new Vector3(.9f,0,z));
            Place("TactileDots_0_6m", parent, new Vector3(.9f,0,2.3f));
        }

        private static void BuildLab(Transform parent)
        {
            Surface(parent, new Vector2(-6.3f,9f), 9.6f, 7.2f);
            WallLine(parent, -11.1f, 5.4f, 12.6f, true);
            WallLine(parent, 5.4f, -11.1f, -1.5f, false);
            WallLine(parent, 12.6f, -11.1f, -1.5f, false);
        }

        private static void BuildCorridor(Transform parent)
        {
            Surface(parent, new Vector2(0f,14.6f), 3f, 22.8f);
            CorridorSpan(parent,-1.5f,3.2f,5.4f,false);
            CorridorSpan(parent,-1.5f,5.4f,8.2f,true);
            Portal(parent,-1.5f,9f,1.4f);
            CorridorSpan(parent,-1.5f,9.8f,12.6f,true);
            CorridorSpan(parent,-1.5f,12.6f,19.7f,false);
            Portal(parent,-1.5f,20.5f,1.4f);
            CorridorSpan(parent,-1.5f,21.3f,26f,false);
            CorridorSpan(parent,1.5f,3.2f,10.8f,false);
            CorridorSpan(parent,1.5f,10.8f,13.2f,true);
            Portal(parent,1.5f,14f,1.4f);
            CorridorSpan(parent,1.5f,14.8f,17.2f,true);
            float halfSpan = 1.8f/1.4f*.8f;
            CorridorSpan(parent,1.5f,17.2f,22.5f-halfSpan,false);
            Portal(parent,1.5f,22.5f,1.8f);
            CorridorSpan(parent,1.5f,22.5f+halfSpan,26f,false);
            for (float z = 3.5f; z < 25.8f; z += .6f)
                Place("TactileBars_0_6m", parent, new Vector3(.75f,0,z));
            foreach (float z in new[] {9f,14f,20.5f,22.5f})
                Place("TactileDots_0_6m", parent, new Vector3(.75f,.001f,z));
        }

        private static void Portal(Transform parent, float x, float z, float width)
        {
            Place("WallDoor_1_4m",parent,new Vector3(x,0,z),90f,new Vector3(width/1.4f,1,1));
        }

        private static void CorridorSpan(Transform parent, float x, float from, float to, bool window)
        {
            Segments(parent,window ? "WallWindow_3m" : "WallPlain_3m",new Vector3(x,0,(from+to)*.5f),to-from,90f);
        }

        private static void WallLine(Transform parent, float fixedAxis, float from, float to, bool alongZ)
        {
            for (float start = from; start < to-.001f; start += 3f)
            {
                float length = Mathf.Min(3f,to-start);
                Vector3 pos = alongZ ? new Vector3(fixedAxis,0,start+length*.5f) : new Vector3(start+length*.5f,0,fixedAxis);
                string module = alongZ && length > 2.5f ? "WallWindow_3m" : "WallPlain_3m";
                Place(module,parent,pos,alongZ ? 90f : 0f,new Vector3(length/3f,1,1));
            }
        }

        internal static void Segments(Transform parent, string module, Vector3 center, float length, float rotation)
        {
            int count = Mathf.CeilToInt(length/3f);
            float segment = length/count;
            for (int i=0; i<count; i++)
            {
                Vector3 offset = Quaternion.Euler(0,rotation,0)*Vector3.right*((i+.5f)*segment-length*.5f);
                Place(module,parent,center+offset,rotation,new Vector3(segment/3f,1,1));
            }
        }

        internal static void Surface(Transform parent, Vector2 center, float width, float depth, Material floorFinish = null)
        {
            for (float x=0; x<width-.001f; x+=3f)
                for (float z=0; z<depth-.001f; z+=3f)
                {
                    float w=Mathf.Min(3,width-x), d=Mathf.Min(3,depth-z);
                    var tile = Place("Floor_3m",parent,new Vector3(center.x-width*.5f+x+w*.5f,0,center.y-depth*.5f+z+d*.5f),0,new Vector3(w/3f,1,d/3f));
                    if (floorFinish != null)
                    {
                        var visible = tile.GetComponentInChildren<MeshRenderer>();
                        visible.sharedMaterial = floorFinish;
                        PrefabUtility.RecordPrefabInstancePropertyModifications(visible);
                    }
                }
            for (float x=0; x<width-.001f; x+=.6f)
                for (float z=0; z<depth-.001f; z+=.6f)
                {
                    float w=Mathf.Min(.6f,width-x), d=Mathf.Min(.6f,depth-z);
                    Place("Ceiling_0_6m",parent,new Vector3(center.x-width*.5f+x+w*.5f,3.1f,center.y-depth*.5f+z+d*.5f),0,new Vector3(w/.6f,1,d/.6f));
                }
            for (float x=1.5f; x<width; x+=3f)
                for (float z=1.5f; z<depth; z+=3f)
                    Place("Luminaire_1_2m",parent,new Vector3(center.x-width*.5f+x,3.08f,center.y-depth*.5f+z));
        }

        internal static GameObject Place(string module, Transform parent, Vector3 position, float rotation=0f, Vector3? scale=null, bool isStatic=true)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"/"+module+".prefab");
            if (prefab == null) throw new InvalidOperationException("Missing module "+module);
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);
            instance.transform.localPosition=position;
            instance.transform.localRotation=Quaternion.Euler(0,rotation,0);
            instance.transform.localScale=scale ?? Vector3.one;
            foreach (var item in instance.GetComponentsInChildren<Transform>()) item.gameObject.isStatic=isStatic;
            return instance;
        }

        public static void CapturePilot()
        {
            EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            ProductionBaselineAudit.CaptureView("05_initial_lab.png", new Vector3(-2.8f,1.65f,-1.8f), new Vector3(1.2f,1.5f,2.3f));
            ProductionBaselineAudit.CaptureView("05_laboratory.png", new Vector3(-3f,1.65f,9f), new Vector3(-9f,1.55f,9.5f));
            ProductionBaselineAudit.CaptureView("05_corridor.png", new Vector3(.1f,1.65f,5.5f), new Vector3(0,1.65f,20f));
            ProductionBaselineAudit.CaptureView("05_door_detail.png", new Vector3(-.6f,1.6f,1.7f), new Vector3(.1f,1.35f,3.2f));
        }

        public static void ReviewPilot()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var pilot = GameObject.Find("Architecture_Pilot").transform;
            foreach (Transform child in pilot)
                if (child.name == "InitialDoorHeader" || Vector3.Distance(child.localPosition, new Vector3(0,2.29f,3.1f)) < .001f)
                {
                    child.name = "InitialDoorHeader";
                    child.localPosition = new Vector3(0,2.26f,3.1f);
                    child.localScale = new Vector3(.36f,.84f/3.1f,1f);
                }
            if (pilot.Find("CeilingCollisions") == null)
            {
                var ceilings = new GameObject("CeilingCollisions");
                ceilings.transform.SetParent(pilot,false);
                foreach (var area in new[] { new Vector4(0,0,8,6), new Vector4(0,14.6f,3,22.8f), new Vector4(-6.3f,9,9.6f,7.2f) })
                {
                    var collider = ceilings.AddComponent<BoxCollider>();
                    collider.center = new Vector3(area.x,3.135f,area.y);
                    collider.size = new Vector3(area.z,.07f,area.w);
                }
                ceilings.isStatic = true;
            }
            // Even neutral fill for the architecture gate, before the lighting pass.
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.72f,.72f,.72f);
            EditorSceneManager.SaveScene(scene);
            CapturePilot();
            CapturePilot();
            ProductionBaselineAudit.RunPilot();
        }

        public static void UpdateKitReview()
        {
            ImportAndMeasure();
            CreatePrefabs();
            ReviewPilot();
        }

        private static Vector3 V(float[] v) => new Vector3(v[0],v[1],v[2]);
        private static void Remove(Transform target)
        {
            if (target != null) UnityEngine.Object.DestroyImmediate(target.gameObject);
        }
    }
}
