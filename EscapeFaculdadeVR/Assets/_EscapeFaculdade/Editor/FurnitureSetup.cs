using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace EscapeFaculdade.EditorTools
{
    public static class FurnitureSetup
    {
        public const string MeshFolder = "Assets/_EscapeFaculdade/Art/Environment/Furniture";
        public const string PrefabFolder = "Assets/_EscapeFaculdade/Prefabs/Environment/Furniture";
        private const string MaterialFolder = "Assets/_EscapeFaculdade/Art/Environment/Materials/Furniture";

        [Serializable] private class CollisionBox { public float[] center; public float[] size; }
        [Serializable] private class Module { public string name; public int triangles; public CollisionBox[] colliders; }
        [Serializable] private class Library { public Module[] modules; }
        [Serializable] private class PrefabStats
        {
            public string prefab;
            public Vector3 size;
            public int triangles;
            public int materialSlots;
            public int colliders;
            public bool uv0;
            public bool uv1;
        }
        [Serializable] private class Inventory { public List<PrefabStats> prefabs = new List<PrefabStats>(); }

        private static readonly Dictionary<string, string> Colors = new Dictionary<string, string>
        {
            { "Laminate", "#EDEBE4" }, { "Graphite", "#27292D" }, { "Steel", "#8A969A" },
            { "Blue", "#1754A4" }, { "Screen", "#263947" }, { "Paper", "#E1CA70" },
            { "BookRed", "#963E35" }, { "BookGreen", "#406859" }, { "Leaf", "#426338" }, { "Clay", "#9B5E42" }
        };

        public static void Run()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            CreatePrefabs();
            var scene = EditorSceneManager.OpenScene(ArchitecturePilotSetup.ScenePath, OpenSceneMode.Single);
            var environment = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade").transform.Find("Environment");
            if (environment.Find("Furniture_Pilot") != null)
                throw new InvalidOperationException("Furnished pilot already exists. Use Review rather than rebuilding placements.");
            var group = new GameObject("Furniture_Pilot").transform;
            group.SetParent(environment, false);
            foreach (Transform proxy in environment.Find("Campus_PropsProxy").Cast<Transform>().ToArray())
                if (proxy.name == "Bancada_Proxy") UnityEngine.Object.DestroyImmediate(proxy.gameObject);

            BuildLab(group);
            BuildInitialRoom(group);
            BuildCorridor(group);
            HideLabCardProxy(environment);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Review();
            Debug.Log("FURNITURE_PILOT_COMPLETE");
        }

        private static void CreatePrefabs()
        {
            Directory.CreateDirectory(PrefabFolder);
            Directory.CreateDirectory(MaterialFolder);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var kit = JsonUtility.FromJson<Library>(File.ReadAllText(MeshFolder + "/inventory.json"));
            var report = new Inventory();
            foreach (var item in kit.modules)
            {
                string modelPath = MeshFolder + "/" + item.name + ".fbx";
                var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
                importer.bakeAxisConversion = true;
                importer.useFileScale = true;
                importer.globalScale = 1f;
                importer.generateSecondaryUV = true;
                importer.importAnimation = false;
                importer.importCameras = false;
                importer.importLights = false;
                importer.isReadable = false;
                importer.SaveAndReimport();
                var root = new GameObject(item.name);
                var visual = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath), root.transform);
                var renderers = visual.GetComponentsInChildren<MeshRenderer>();
                foreach (var renderer in renderers)
                {
                    string key = renderer.name.Substring(renderer.name.LastIndexOf('_') + 1);
                    renderer.sharedMaterial = GetMaterial(key);
                }

                foreach (var box in item.colliders)
                {
                    var bounds = new GameObject("PhysicalBounds");
                    bounds.transform.SetParent(root.transform,false);
                    var collider = bounds.AddComponent<BoxCollider>();
                    collider.center = VectorFrom(box.center);
                    collider.size = VectorFrom(box.size);
                }
                if (new[] { "Keyboard", "LabMonitor", "StickyNote", "Whiteboard", "OfficeCabinet", "AccessCard", "BookBlue", "BookRed", "BookGreen" }.Contains(item.name))
                {
                    var anchor = new GameObject("InteractionAnchor").transform;
                    anchor.SetParent(root.transform, false);
                    anchor.localPosition = Anchor(item.name);
                }

                var stats = Measure(root);
                if (!stats.uv0 || !stats.uv1 || stats.triangles != item.triangles)
                    throw new InvalidOperationException("Mismatch in imported mesh " + item.name +
                        ": expected " + item.triangles + ", imported " + stats.triangles +
                        ", UV0 " + stats.uv0 + ", UV1 " + stats.uv1);
                report.prefabs.Add(stats);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/" + item.name + ".prefab");
                UnityEngine.Object.DestroyImmediate(root);
            }
            var tableGroup = new GameObject("CanteenTableSet");
            Place("CanteenTable", tableGroup.transform, Vector3.zero);
            foreach (float x in new[] { -.49f, .49f })
            {
                Place("MetalCanteenChair", tableGroup.transform, new Vector3(x,0,-.60f), 180f);
                Place("MetalCanteenChair", tableGroup.transform, new Vector3(x,0,.60f));
            }
            report.prefabs.Add(Measure(tableGroup));
            PrefabUtility.SaveAsPrefabAsset(tableGroup, PrefabFolder + "/CanteenTableSet.prefab");
            UnityEngine.Object.DestroyImmediate(tableGroup);
            File.WriteAllText("Docs/Production/Evidence/06_unity_inventory.json", JsonUtility.ToJson(report,true));
        }

        public static void ReimportAndReview()
        {
            CreatePrefabs();
            var scene = EditorSceneManager.OpenScene(ArchitecturePilotSetup.ScenePath, OpenSceneMode.Single);
            var group = GameObject.Find("Furniture_Pilot").transform;
            HideLabCardProxy(group.parent);
            var chairs = group.GetComponentsInChildren<Transform>()
                .Where(x => (x.name == "BlueLabChair" || x.name == "SwivelChair") &&
                    (x.parent == group || x.parent.name == "LabBench"));
            foreach (var chair in chairs)
            {
                float facing = chair.parent == group && chair.localPosition.z < 9f ? 0f : 180f;
                chair.localRotation = Quaternion.Euler(0f, facing + (chair.GetSiblingIndex() % 2 == 0 ? 3f : -5f),0f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(chair);
            }
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Review();
        }

        private static void HideLabCardProxy(Transform environment)
        {
            var proxy = environment.Find("Campus_PropsProxy/Proxy_Cartao01");
            if (proxy == null) return;
            proxy.GetComponent<Renderer>().enabled = false;
            proxy.GetComponent<Collider>().enabled = false;
        }

        private static PrefabStats Measure(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<MeshRenderer>();
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            var meshes = root.GetComponentsInChildren<MeshFilter>().Select(x => x.sharedMesh).ToArray();
            return new PrefabStats
            {
                prefab = root.name,
                size = bounds.size,
                triangles = meshes.Sum(mesh => Enumerable.Range(0,mesh.subMeshCount).Sum(index => (int)mesh.GetIndexCount(index) / 3)),
                materialSlots = renderers.SelectMany(x => x.sharedMaterials).Distinct().Count(),
                colliders = root.GetComponentsInChildren<BoxCollider>().Length,
                uv0 = meshes.All(x => x.HasVertexAttribute(VertexAttribute.TexCoord0)),
                uv1 = meshes.All(x => x.HasVertexAttribute(VertexAttribute.TexCoord1))
            };
        }

        private static Vector3 Anchor(string module)
        {
            switch (module)
            {
                case "LabMonitor": return new Vector3(0,.3f,-.045f);
                case "Keyboard": return new Vector3(0,.042f,0);
                case "Whiteboard": return new Vector3(0,.56f,-.043f);
                case "OfficeCabinet": return new Vector3(0,.184f,-.31f);
                default: return new Vector3(0,.006f,0);
            }
        }

        private static Material GetMaterial(string key)
        {
            string path = MaterialFolder + "/" + key + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            ColorUtility.TryParseHtmlString(Colors[key], out var color);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", key == "Steel" ? .48f : 0);
            material.SetFloat("_Smoothness", key == "Steel" || key == "Screen" ? .5f : .28f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void BuildLab(Transform group)
        {
            foreach (float z in new[] {7.2f,10.8f})
            {
                bool north = z > 9;
                float facing = north ? 0f : 180f;
                float inward = north ? -1f : 1f;
                foreach (float x in new[] {-8.3f,-6.3f,-4.3f})
                {
                    var table = Place("LabBench",group,new Vector3(x,0,z));
                    for (int station=0; station<2; station++)
                    {
                        float deskX = x + (station == 0 ? -.47f : .47f);
                        var monitor = Place("LabMonitor",table.transform,new Vector3(deskX-x,.766f,-inward*.10f),facing);
                        if (north && station==0 && x==-6.3f) monitor.name = "Monitor_LabPuzzle";
                        var keyboard = Place("Keyboard",table.transform,new Vector3(deskX-x,.766f,inward*.14f),facing);
                        if (north && station==0 && x==-6.3f)
                        {
                            keyboard.name = "Keyboard_LabPuzzle";
                            Place("StickyNote",table.transform,new Vector3(deskX-x-.30f,.77f,inward*.11f)).name = "Note_LabPuzzle";
                        }
                        Place("Mouse",table.transform,new Vector3(deskX-x+.29f,.766f,inward*.14f),facing);
                        var chairType = (north && station==1 && x==-4.3f) ? "SwivelChair" : "BlueLabChair";
                        Place(chairType,group,new Vector3(deskX+.035f*(station==0?1:-1),0,z+inward*.57f),
                            facing+180f+(station==0?3f:-5f));
                        if (station==0)
                        {
                            Place("ComputerTower",table.transform,new Vector3(deskX-x-.28f,.015f,0),facing);
                            Place("CableLoop",table.transform,new Vector3(deskX-x+.08f,.771f,-inward*.24f),facing);
                        }
                    }
                }
            }
            Place("Whiteboard",group,new Vector3(-6.15f,1.15f,12.47f)).name = "Whiteboard_LabPuzzle";
            Place("WallAC",group,new Vector3(-5.9f,2.62f,12.38f));
            Place("Projector",group,new Vector3(-6.1f,2.97f,10.35f));
            Place("OfficeCabinet",group,new Vector3(-9.88f,0,11.83f));
        }

        private static void BuildInitialRoom(Transform group)
        {
            foreach (float x in new[] {-2.75f,2.75f})
            {
                var table = Place("LabBench",group,new Vector3(x,0,-1.30f),90);
                for (int station=0; station<2; station++)
                {
                    float offset=station==0 ? -.47f : .47f;
                    Place("LabMonitor",table.transform,new Vector3(offset,.766f,.10f));
                    Place("Keyboard",table.transform,new Vector3(offset,.766f,-.14f));
                    Place("Mouse",table.transform,new Vector3(offset+.27f,.766f,-.13f));
                    Place("BlueLabChair",table.transform,new Vector3(offset,0,-.55f),station==0 ? 176f : 185f);
                }
            }
            Place("WallAC",group,new Vector3(2f,2.62f,-2.85f),180f);
        }

        private static void BuildCorridor(Transform group)
        {
            Place("PlantPot",group,new Vector3(-1.18f,0,12.99f));
            Place("PlantPot",group,new Vector3(1.18f,0,24.3f),25);
            Sign(group,"Laboratório",new Vector3(-1.33f,2.49f,9.0f),-90);
            Sign(group,"Biblioteca",new Vector3(1.33f,2.49f,14.0f),90);
            Sign(group,"Sala do professor",new Vector3(-1.33f,2.49f,20.5f),-90);
            Sign(group,"Refeitório",new Vector3(1.33f,2.49f,22.5f),90);
        }

        private static void Sign(Transform group, string content, Vector3 position, float rotation)
        {
            var backing = Place("SignBlank",group,position,rotation,new Vector3(1.35f,1,1));
            var label = new GameObject(content,typeof(RectTransform),typeof(TextMeshPro));
            label.transform.SetParent(backing.transform,false);
            label.transform.localPosition = new Vector3(0,.065f,-.012f);
            var text = label.GetComponent<TextMeshPro>();
            text.text = content;
            text.fontSize = .53f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(.98f,.97f,.92f);
            text.rectTransform.sizeDelta = new Vector2(.37f,.1f);
        }

        public static GameObject Place(string module, Transform parent, Vector3 position, float rotation=0, Vector3? scale=null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/" + module + ".prefab");
            if (prefab == null) throw new InvalidOperationException("Missing furniture prefab " + module);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);
            instance.transform.localPosition = position;
            instance.transform.localRotation = Quaternion.Euler(0,rotation,0);
            instance.transform.localScale = scale ?? Vector3.one;
            foreach (var item in instance.GetComponentsInChildren<Transform>()) item.gameObject.isStatic = true;
            return instance;
        }

        public static void Review()
        {
            ProductionBaselineAudit.RunFurniture();
            ProductionBaselineAudit.CaptureView("06_lab_workstations.png",new Vector3(-3.5f,1.65f,9f),new Vector3(-8.7f,1.31f,9.4f));
            ProductionBaselineAudit.CaptureView("06_classroom.png",new Vector3(-.75f,1.65f,-2.6f),new Vector3(2.5f,1.30f,.15f));
            ProductionBaselineAudit.CaptureView("06_corridor.png",new Vector3(.45f,1.65f,7.7f),new Vector3(-.10f,1.6f,20f));
            ProductionBaselineAudit.CaptureView("06_workstation_detail.png",new Vector3(-5.9f,1.48f,9.59f),new Vector3(-7.0f,.96f,10.72f));
            PreviewCanteen();
        }

        private static void PreviewCanteen()
        {
            var environment = GameObject.Find("Environment").transform;
            var tables = environment.Find("Campus_PropsProxy").Cast<Transform>()
                .Where(x => x.name == "MesaRefeitorio_Proxy").ToArray();
            var preview = new GameObject("Temporary canteen kit review");
            try
            {
                foreach (var proxy in tables)
                {
                    proxy.gameObject.SetActive(false);
                    Place("CanteenTableSet",preview.transform,new Vector3(proxy.position.x,0,proxy.position.z));
                }
                Place("WallFan",preview.transform,new Vector3(10.6f,2.39f,24.75f));
                Place("PlantPot",preview.transform,new Vector3(12.65f,0,23.55f));
                ProductionBaselineAudit.CaptureView("06_canteen_kit_preview.png",
                    new Vector3(3.5f,1.65f,22.3f),new Vector3(9.8f,1.43f,23.1f));
            }
            finally
            {
                foreach (var proxy in tables) proxy.gameObject.SetActive(true);
                UnityEngine.Object.DestroyImmediate(preview);
            }
        }

        private static Vector3 VectorFrom(float[] value) => new Vector3(value[0],value[1],value[2]);
    }
}
