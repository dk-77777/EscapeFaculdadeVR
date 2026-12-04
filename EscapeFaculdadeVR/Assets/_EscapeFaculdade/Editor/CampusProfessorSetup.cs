using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EscapeFaculdade.EditorTools
{
    public static class CampusProfessorSetup
    {
        private const string Folder = "Assets/_EscapeFaculdade/Prefabs";
        private static readonly string[] Corridor =
        {
            "entrada", "lab_hub", "biblioteca_hub", "professor_hub", "refeitorio_hub", "hall"
        };

        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath, OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade").transform;
            if (root.GetComponentInChildren<CampusProfessor>(true) != null)
                throw new InvalidOperationException("Professor already configured.");
            var oldProxy = root.Find("Environment/Campus_PropsProxy/Professor_Proxy");
            oldProxy.gameObject.SetActive(false);
            var network = root.GetComponentInChildren<TeleportNetwork>();
            var route = Corridor.Select(name => network.Points.Single(x => x.NodeId == name)).ToArray();
            ValidateRoute(route);
            var prefab = MakeProxy();
            var proxy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.Find("Gameplay/Campaign"));
            var start = route.Last().Destination.position;
            proxy.transform.position = new Vector3(start.x, 0, start.z);
            var agent = proxy.GetComponent<CampusProfessor>();
            var data = new SerializedObject(agent);
            var manager = root.GetComponentInChildren<GameManager>();
            var gaze = root.GetComponentInChildren<VRGazeInteractor>();
            data.FindProperty("player").objectReferenceValue = gaze.transform;
            data.FindProperty("manager").objectReferenceValue = manager;
            data.FindProperty("lighting").objectReferenceValue = root.GetComponentInChildren<CampusLighting>();
            data.FindProperty("gaze").objectReferenceValue = gaze;
            data.FindProperty("network").objectReferenceValue = network;
            var points = data.FindProperty("route");
            points.arraySize = route.Length;
            for (int i = 0; i < route.Length; i++)
                points.GetArrayElementAtIndex(i).objectReferenceValue = route[i];
            data.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(agent);
            UnityEventTools.AddPersistentListener(manager.onCardCollected, agent.StartAfterFirstCard);
            UnityEventTools.AddPersistentListener(manager.onVictory, agent.Finish);
            UnityEventTools.AddPersistentListener(manager.onGameOver, agent.Finish);
            UnityEventTools.AddPersistentListener(network.onNodeChanged, agent.OnNodeChanged);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Could not save the professor proxy.");
            AssetDatabase.SaveAssets();
            ProductionBaselineAudit.RunProfessor();
        }

        private static void ValidateRoute(VRTeleportPoint[] route)
        {
            Physics.SyncTransforms();
            int mask = LayerMask.GetMask("Default");
            for (int i = 1; i < route.Length; i++)
            {
                Vector3 from = route[i - 1].Destination.position;
                Vector3 to = route[i].Destination.position;
                if (to.z <= from.z || Mathf.Abs(to.x - from.x) > .001f)
                    throw new InvalidOperationException("Professor route must follow the corridor axis.");
                Vector3 direction = (to - from).normalized;
                var feet = new Vector3(from.x, .35f, from.z);
                var shoulders = new Vector3(from.x, 1.36f, from.z);
                if (Physics.CapsuleCast(feet, shoulders, .23f, direction, out var hit,
                    Vector3.Distance(from, to), mask, QueryTriggerInteraction.Ignore))
                    throw new InvalidOperationException($"Blocked corridor: {route[i - 1].NodeId} -> {route[i].NodeId}: {hit.collider.name}");
            }
        }

        private static GameObject MakeProxy()
        {
            var root = new GameObject("ProfessorProvisorio");
            var model = new GameObject("ModeloSubstituivel").transform;
            model.SetParent(root.transform, false);
            AddPrimitive(model, "Capsula", PrimitiveType.Capsule, new Vector3(0, .89f, 0),
                new Vector3(.48f, .88f, .48f), MakeMaterial("Professor_Proxy_Azul", new Color(.10f, .22f, .33f)));
            AddPrimitive(model, "Marcador", PrimitiveType.Cube, new Vector3(0, 1.17f, .23f),
                new Vector3(.20f, .075f, .035f), MakeMaterial("Professor_Proxy_Ambar", new Color(.63f, .32f, .09f)));
            var agent = root.AddComponent<CampusProfessor>();
            var data = new SerializedObject(agent);
            data.FindProperty("model").objectReferenceValue = model;
            data.FindProperty("geometry").intValue = LayerMask.GetMask("Default");
            data.FindProperty("stepA").objectReferenceValue = CampusAudioSetup.NewEffect(root.transform, "PassoA", .42f, true);
            data.FindProperty("stepB").objectReferenceValue = CampusAudioSetup.NewEffect(root.transform, "PassoB", .42f, true);
            data.ApplyModifiedPropertiesWithoutUndo();
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, Folder + "/ProfessorProvisorio.prefab");
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static Material MakeMaterial(string name, Color color)
        {
            string path = Folder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, color = color };
            material.SetFloat("_Smoothness", .22f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void AddPrimitive(Transform parent, string name, PrimitiveType type, Vector3 position,
            Vector3 scale, Material material)
        {
            var piece = GameObject.CreatePrimitive(type);
            piece.name = name;
            UnityEngine.Object.DestroyImmediate(piece.GetComponent<Collider>());
            piece.transform.SetParent(parent, false);
            piece.transform.localPosition = position;
            piece.transform.localScale = scale;
            piece.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
