using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace EscapeFaculdade.EditorTools
{
    public static class CampusGrayboxBuilder
    {
        public const string ScenePath = "Assets/_EscapeFaculdade/Scenes/Game_Graybox.unity";
        private const string Base = "Assets/_EscapeFaculdade/Materials/Graybox/";

        [Serializable]
        public class Room
        {
            public string id;
            public string label;
            public Vector3 center;
            public float width;
            public float depth;
            public string reference;
            public Room(string id, string label, float x, float z, float width, float depth, string reference)
            {
                this.id = id; this.label = label; center = new Vector3(x, 0f, z);
                this.width = width; this.depth = depth; this.reference = reference;
            }
        }

        [Serializable]
        public class Node
        {
            public string id;
            public Vector3 eye;
            public string gate;
            public Node(string id, float x, float z, string gate = "")
            {
                this.id = id; eye = new Vector3(x, 1.6f, z); this.gate = gate;
            }
        }

        [Serializable]
        public class Plan
        {
            public string disclaimer = "Planta ficticia de gameplay. Dimensoes estimadas em metros, nao levantamento real.";
            public Room[] rooms;
            public Node[] nodes;
            public TeleportNetwork.Edge[] edges;
        }

        public static readonly Room[] Rooms =
        {
            new Room("sala_inicial", "SALA INICIAL", 0f, 0f, 8f, 6f, "Laboratorio do video 21.21.48, adaptado"),
            new Room("corredor", "CORREDOR", 0f, 14.6f, 3f, 22.8f, "Linguagem do video 21.21.50; conexoes inventadas"),
            new Room("laboratorio", "LABORATORIO", -6.3f, 9f, 9.6f, 7.2f, "Segundo ambiente adaptado do mesmo laboratorio filmado"),
            new Room("biblioteca", "BIBLIOTECA", 6.3f, 14f, 9.6f, 6.4f, "Ambiente ficticio, sem video"),
            new Room("professor", "SALA DO PROFESSOR", -5.1f, 20.5f, 7.2f, 6f, "Ambiente ficticio, sem video"),
            new Room("refeitorio", "REFEITORIO", 7.5f, 22f, 12f, 6f, "Linguagem do video 21.21.55; conexao inventada e opcional"),
            new Room("hall", "SAIDA", 0f, 28f, 6f, 4f, "Hall/saida ficticios")
        };

        public static readonly Node[] Nodes =
        {
            new Node("start", 0f, -1.5f), new Node("painel", 0f, 1.1f),
            new Node("entrada", 0f, 5.5f, "Door_01 / 4362"), new Node("lab_hub", 0f, 9f),
            new Node("lab_entrada", -3f, 9f), new Node("lab_puzzle", -6.5f, 9f),
            new Node("biblioteca_hub", 0f, 14f), new Node("biblioteca_entrada", 3f, 14f),
            new Node("biblioteca_puzzle", 6.3f, 14f), new Node("professor_hub", 0f, 20.5f),
            new Node("professor_entrada", -3f, 20.5f), new Node("professor_puzzle", -5.5f, 20.5f),
            new Node("refeitorio_hub", 0f, 23f), new Node("refeitorio_entrada", 3f, 22.5f),
            new Node("refeitorio_meio", 7.5f, 22.5f), new Node("hall", 0f, 28f)
        };

        public static readonly string[][] Links =
        {
            new[] {"start", "painel"}, new[] {"painel", "entrada"}, new[] {"entrada", "lab_hub"},
            new[] {"lab_hub", "lab_entrada"}, new[] {"lab_entrada", "lab_puzzle"},
            new[] {"lab_hub", "biblioteca_hub"}, new[] {"biblioteca_hub", "biblioteca_entrada"},
            new[] {"biblioteca_entrada", "biblioteca_puzzle"}, new[] {"biblioteca_hub", "professor_hub"},
            new[] {"professor_hub", "professor_entrada"}, new[] {"professor_entrada", "professor_puzzle"},
            new[] {"professor_hub", "refeitorio_hub"}, new[] {"refeitorio_hub", "refeitorio_entrada"},
            new[] {"refeitorio_entrada", "refeitorio_meio"}, new[] {"refeitorio_hub", "hall"}
        };

        public static void Run()
        {
            if (File.Exists(ScenePath)) throw new InvalidOperationException("Graybox exists; refusing to overwrite.");
            if (!AssetDatabase.CopyAsset(VerticalSliceSetup.ScenePath, ScenePath)) throw new IOException("Scene copy failed.");
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade");
            Remove(root.transform.Find("XR_Template_Inactive"));
            Remove(root.transform.Find("TeleportPoints"));
            Remove(root.transform.Find("Cartao_Teste"));
            Remove(root.transform.Find("CardLabel"));
            Remove(root.transform.Find("Environment/Corridor"));
            foreach (var oldInput in root.GetComponentsInChildren<XRSimpleInteractable>(true))
                UnityEngine.Object.DestroyImmediate(oldInput);

            var environment = root.transform.Find("Environment");
            var floor = Mat("CampusFloor", new Color(0.40f, 0.40f, 0.40f));
            var wall = Mat("CampusWall", new Color(0.70f, 0.70f, 0.70f));
            var prop = Mat("CampusProps", new Color(0.48f, 0.48f, 0.48f));
            BuildCorridor(environment, floor, wall);
            foreach (var room in Rooms.Where(x => x.id != "sala_inicial" && x.id != "corredor"))
                BuildRoom(environment, room, floor, wall);
            BuildProxies(environment, prop);
            BuildNavigation(root, Mat("CampusTeleport", new Color(0.08f, 0.55f, 0.70f)));
            ExitDoor(root.transform, wall);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Docs/Production/Evidence");
            var plan = new Plan { rooms = Rooms, nodes = Nodes,
                edges = Links.Select(x => new TeleportNetwork.Edge { a = x[0], b = x[1] }).ToArray() };
            File.WriteAllText("Docs/Production/Evidence/04_campus_plan.json", JsonUtility.ToJson(plan, true));
            Debug.Log("CAMPUS_GRAYBOX_CREATED: 7 areas, 16 nodes, 15 bidirectional edges.");
        }

        private static void BuildCorridor(Transform parent, Material floor, Material wall)
        {
            var group = new GameObject("Campus_Corredor").transform;
            group.SetParent(parent, false);
            Cube("Floor", group, new Vector3(0f, -0.1f, 14.6f), new Vector3(3f, 0.2f, 22.8f), floor);
            Cube("Ceiling", group, new Vector3(0f, 3.1f, 14.6f), new Vector3(3.2f, 0.2f, 22.8f), wall);
            Side(group, -1.5f, new[] { 9f, 20.5f }, new[] { 1.4f, 1.4f }, wall);
            Side(group, 1.5f, new[] { 14f, 22.5f }, new[] { 1.4f, 1.8f }, wall);
        }

        private static void Side(Transform parent, float x, float[] openings, float[] widths, Material wall)
        {
            float start = 3.2f;
            for (int i = 0; i < openings.Length; i++)
            {
                float edge = openings[i] - widths[i] * 0.5f;
                Cube("Wall", parent, new Vector3(x, 1.5f, (start + edge) * 0.5f), new Vector3(0.16f, 3f, edge - start), wall);
                Cube("Lintel", parent, new Vector3(x, 2.6f, openings[i]), new Vector3(0.16f, 0.8f, widths[i]), wall);
                start = openings[i] + widths[i] * 0.5f;
            }
            Cube("Wall", parent, new Vector3(x, 1.5f, (start + 26f) * 0.5f), new Vector3(0.16f, 3f, 26f - start), wall);
        }

        private static void BuildRoom(Transform parent, Room room, Material floor, Material wall)
        {
            var group = new GameObject("Campus_" + room.id).transform;
            group.SetParent(parent, false);
            Vector3 c = room.center;
            Cube("Floor", group, c + new Vector3(0f, -0.1f, 0f), new Vector3(room.width, 0.2f, room.depth), floor);
            Cube("Ceiling", group, c + new Vector3(0f, 3.1f, 0f), new Vector3(room.width, 0.2f, room.depth), wall);
            if (room.id == "hall")
            {
                Cube("West", group, c + new Vector3(-3f, 1.5f, 0f), new Vector3(0.16f, 3f, 4f), wall);
                Cube("East", group, c + new Vector3(3f, 1.5f, 0f), new Vector3(0.16f, 3f, 4f), wall);
                EndWall(group, 26f, 6f, 3f, wall);
                EndWall(group, 30f, 6f, 1.4f, wall);
            }
            else
            {
                float side = c.x < 0f ? -1f : 1f;
                Cube("OuterWall", group, c + new Vector3(side * room.width * 0.5f, 1.5f, 0f),
                    new Vector3(0.16f, 3f, room.depth), wall);
                Cube("South", group, c + new Vector3(0f, 1.5f, -room.depth * 0.5f), new Vector3(room.width, 3f, 0.16f), wall);
                Cube("North", group, c + new Vector3(0f, 1.5f, room.depth * 0.5f), new Vector3(room.width, 3f, 0.16f), wall);
            }
            Label(group, room.label, c + new Vector3(0f, 2.45f, room.depth * 0.5f - 0.15f), 2.8f);
        }

        private static void EndWall(Transform parent, float z, float width, float opening, Material material)
        {
            float section = (width - opening) * 0.5f;
            foreach (float side in new[] { -1f, 1f })
                Cube("PortalSide", parent, new Vector3(side * (opening + section) * 0.5f, 1.5f, z), new Vector3(section, 3f, 0.16f), material);
            Cube("PortalLintel", parent, new Vector3(0f, 2.6f, z), new Vector3(opening, 0.8f, 0.16f), material);
        }

        private static void BuildProxies(Transform parent, Material material)
        {
            var group = new GameObject("Campus_PropsProxy").transform;
            group.SetParent(parent, false);
            foreach (float z in new[] { 7.2f, 10.8f })
                Cube("Bancada_Proxy", group, new Vector3(-6.3f, 0.38f, z), new Vector3(6f, 0.76f, 0.75f), material);
            Cube("MesaBiblioteca_Proxy", group, new Vector3(6.3f, 0.38f, 16f), new Vector3(5f, 0.76f, 0.8f), material);
            Cube("Estante_Proxy", group, new Vector3(6.3f, 1.1f, 17f), new Vector3(6f, 2.2f, 0.3f), material);
            Cube("MesaProfessor_Proxy", group, new Vector3(-5.3f, 0.38f, 22f), new Vector3(2.3f, 0.76f, 0.8f), material);
            foreach (float x in new[] { 4.5f, 7.5f, 10.5f })
                foreach (float z in new[] { 20.5f, 24f })
                    Cube("MesaRefeitorio_Proxy", group, new Vector3(x, 0.38f, z), new Vector3(2f, 0.76f, 0.8f), material);
            var card = Mat("CampusCardProxy", new Color(0.9f, 0.7f, 0.1f));
            Cube("Proxy_Cartao01", group, new Vector3(-7.5f, 1f, 10.7f), new Vector3(0.25f, 0.15f, 0.04f), card);
            Cube("Proxy_Cartao02", group, new Vector3(7f, 1.1f, 16f), new Vector3(0.25f, 0.15f, 0.04f), card);
            Cube("Proxy_Cartao03", group, new Vector3(-6f, 1f, 22f), new Vector3(0.25f, 0.15f, 0.04f), card);
            Cube("Terminal_Proxy", group, new Vector3(1.6f, 1.1f, 29.2f), new Vector3(0.7f, 0.6f, 0.2f), material);
            var proxy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            proxy.name = "Professor_Proxy";
            proxy.transform.SetParent(group, false);
            proxy.transform.localPosition = new Vector3(-2f, 0.85f, 28f);
            proxy.transform.localScale = new Vector3(0.42f, 0.85f, 0.42f);
            proxy.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void BuildNavigation(GameObject root, Material material)
        {
            var group = new GameObject("TeleportNetwork").transform;
            group.SetParent(root.transform, false);
            var network = group.gameObject.AddComponent<TeleportNetwork>();
            int layer = LayerMask.NameToLayer("Interactive");
            var points = new List<VRTeleportPoint>();
            var door = root.GetComponentsInChildren<DoorController>().Single(x => x.name == "Door_01");
            foreach (var node in Nodes)
            {
                var destination = new GameObject("Destination_" + node.id).transform;
                destination.SetParent(group, false);
                destination.localPosition = node.eye;
                var obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                obj.name = "Node_" + node.id;
                obj.transform.SetParent(group, false);
                obj.transform.localPosition = new Vector3(node.eye.x, 0.06f, node.eye.z);
                obj.transform.localScale = new Vector3(0.42f, 0.025f, 0.42f);
                obj.layer = layer;
                obj.GetComponent<Collider>().isTrigger = true;
                obj.GetComponent<Renderer>().sharedMaterial = material;
                var point = obj.AddComponent<VRTeleportPoint>();
                var settings = new SerializedObject(point);
                settings.FindProperty("destination").objectReferenceValue = destination;
                settings.FindProperty("network").objectReferenceValue = network;
                settings.FindProperty("nodeId").stringValue = node.id;
                settings.FindProperty("maxDistance").floatValue = 8f;
                settings.FindProperty("prompt").stringValue = NodePrompt(node.id);
                if (node.id == "entrada" || node.id == "painel")
                    settings.FindProperty("requiredDoor").objectReferenceValue = node.id == "entrada" ? door : null;
                settings.ApplyModifiedPropertiesWithoutUndo();
                points.Add(point);
            }
            var config = new SerializedObject(network);
            var serializedPoints = config.FindProperty("points");
            serializedPoints.arraySize = points.Count;
            for (int i = 0; i < points.Count; i++) serializedPoints.GetArrayElementAtIndex(i).objectReferenceValue = points[i];
            var edges = config.FindProperty("edges");
            edges.arraySize = Links.Length;
            for (int i = 0; i < Links.Length; i++)
            {
                edges.GetArrayElementAtIndex(i).FindPropertyRelative("a").stringValue = Links[i][0];
                edges.GetArrayElementAtIndex(i).FindPropertyRelative("b").stringValue = Links[i][1];
            }
            config.ApplyModifiedPropertiesWithoutUndo();
            if (door.onOpened == null) door.onOpened = new UnityEvent();
            UnityEventTools.AddPersistentListener(door.onOpened, network.RefreshMarkers);
            EditorUtility.SetDirty(door);
        }

        public static void FinalizeScene()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var duplicateSign = GameObject.Find("Sign_SAIDA");
            if (duplicateSign != null) UnityEngine.Object.DestroyImmediate(duplicateSign);
            foreach (var point in UnityEngine.Object.FindObjectsByType<VRTeleportPoint>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var settings = new SerializedObject(point);
                settings.FindProperty("prompt").stringValue = NodePrompt(point.NodeId);
                settings.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            ProductionBaselineAudit.RunCampus();
        }

        private static string NodePrompt(string id)
        {
            switch (id)
            {
                case "start": return "Voltar à sala inicial";
                case "painel": return "Aproximar do painel";
                case "entrada": return "Entrar no corredor";
                case "lab_entrada": return "Entrar no laboratório";
                case "lab_puzzle": return "Aproximar da bancada";
                case "biblioteca_entrada": return "Entrar na biblioteca";
                case "biblioteca_puzzle": return "Aproximar dos livros";
                case "professor_entrada": return "Entrar na sala do professor";
                case "professor_puzzle": return "Aproximar da mesa";
                case "refeitorio_entrada": return "Entrar no refeitório";
                case "refeitorio_meio": return "Explorar o refeitório";
                case "hall": return "Ir para a saída";
                default: return "Seguir pelo corredor";
            }
        }

        private static void ExitDoor(Transform parent, Material material)
        {
            var root = new GameObject("Door_Exit_Proxy").transform;
            root.SetParent(parent, false);
            root.localPosition = new Vector3(0f, 0f, 30f);
            var pivot = new GameObject("DoorPivot").transform;
            pivot.SetParent(root, false);
            pivot.localPosition = new Vector3(-0.7f, 0f, 0f);
            Cube("DoorMesh", pivot, new Vector3(0.7f, 1.1f, 0f), new Vector3(1.4f, 2.2f, 0.08f), material);
            var door = root.gameObject.AddComponent<DoorController>();
            var settings = new SerializedObject(door);
            settings.FindProperty("doorPivot").objectReferenceValue = pivot;
            settings.FindProperty("openAngle").floatValue = -90f;
            settings.ApplyModifiedPropertiesWithoutUndo();
            Label(parent, "SAIDA - ENCONTRE OS 3 CARTOES", new Vector3(0f, 2.5f, 29.85f), 1.1f);
        }

        private static void Remove(Transform target)
        {
            if (target != null) UnityEngine.Object.DestroyImmediate(target.gameObject);
        }

        private static Material Mat(string name, Color color)
        {
            string path = Base + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject Cube(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = size;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        private static void Label(Transform parent, string content, Vector3 position, float fontSize)
        {
            var obj = new GameObject("Sign_" + content, typeof(RectTransform), typeof(TextMeshPro));
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            var text = obj.GetComponent<TextMeshPro>();
            text.text = content; text.fontSize = fontSize; text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(5f, 0.5f);
        }
    }
}
