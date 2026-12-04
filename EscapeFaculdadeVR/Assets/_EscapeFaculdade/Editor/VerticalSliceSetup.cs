using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace EscapeFaculdade.EditorTools
{
    public static class VerticalSliceSetup
    {
        public const string ScenePath = "Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity";

        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            if (scene.GetRootGameObjects().Any(x => x.GetComponentInChildren<VRGazeInteractor>(true) != null))
                throw new InvalidOperationException("Vertical slice exists; refusing to overwrite changes.");
            var root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade");
            var camera = root.GetComponentsInChildren<Camera>(true).Single(x => x.gameObject.activeInHierarchy);
            var player = camera.transform.parent;
            var gaze = camera.gameObject.AddComponent<VRGazeInteractor>();
            int layer = LayerMask.NameToLayer("Interactive");
            var status = Label(root.transform, "Status", new Vector3(0f, 2.55f, 2.83f),
                "Olhe para um alvo e confirme com toque/botao.", new Vector2(5f, 0.35f), 1.1f);
            var settings = new SerializedObject(gaze);
            settings.FindProperty("player").objectReferenceValue = player;
            settings.FindProperty("interactiveLayers").intValue = 1 << layer;
            settings.FindProperty("feedbackText").objectReferenceValue = status;
            settings.ApplyModifiedPropertiesWithoutUndo();

            var manager = new GameObject("Managers");
            manager.transform.SetParent(root.transform, false);
            manager.AddComponent<GameManager>();
            foreach (var key in root.GetComponentsInChildren<KeypadButton>(true))
            {
                key.gameObject.layer = layer;
                key.gameObject.AddComponent<VRKeypadTarget>();
                var xri = key.GetComponent<XRSimpleInteractable>();
                if (xri != null) xri.enabled = false;
            }
            var keypad = root.GetComponentInChildren<KeypadController>();
            UnityEventTools.AddStringPersistentListener(keypad.onWrongCode, gaze.SetFeedback, "Senha incorreta. Tente novamente.");
            UnityEventTools.AddStringPersistentListener(keypad.onCorrectCode, gaze.SetFeedback, "Porta liberada. Mire no ponto do corredor.");
            var door = root.GetComponentInChildren<DoorController>();
            var navigation = new GameObject("TeleportPoints").transform;
            navigation.SetParent(root.transform, false);
            Teleport(navigation, "Teleport_Painel", new Vector3(-0.7f, 0.06f, 0.6f),
                new Vector3(0f, 1.6f, 1.1f), null, "Aproximar do painel", layer);
            Teleport(navigation, "Teleport_Corredor", new Vector3(0f, 0.06f, 4.3f),
                new Vector3(0f, 1.6f, 5.5f), door, "Ir para o corredor", layer);
            Teleport(navigation, "Teleport_Voltar", new Vector3(0.65f, 0.06f, 8f),
                new Vector3(0f, 1.6f, 1.1f), door, "Voltar para a sala", layer);

            var card = GameObject.CreatePrimitive(PrimitiveType.Cube);
            card.name = "Cartao_Teste";
            card.transform.SetParent(root.transform, false);
            card.transform.localPosition = new Vector3(0f, 1.1f, 7f);
            card.transform.localScale = new Vector3(0.25f, 0.15f, 0.04f);
            card.layer = layer;
            card.GetComponent<Renderer>().sharedMaterial = Material("CardTest", new Color(0.95f, 0.8f, 0.15f));
            card.AddComponent<KeycardCollectible>();
            var target = card.AddComponent<VRKeycardTarget>();
            SetTarget(target, 2.5f, "Coletar cartao de teste");
            Label(root.transform, "CardLabel", new Vector3(0f, 1.45f, 7f), "CARTAO DE TESTE", new Vector2(1.2f, 0.2f), 0.8f);
            ApplyFinalSettings(root);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("VERTICAL_SLICE_CONFIGURED");
        }

        public static void FinalizeScene()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade");
            ApplyFinalSettings(root);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("VERTICAL_SLICE_FINAL_SETTINGS_SAVED");
        }

        private static void ApplyFinalSettings(GameObject root)
        {
            foreach (var card in root.GetComponentsInChildren<KeycardCollectible>(true))
            {
                // Stock reticle requires OnPointerExit on an active object. Retire only
                // visuals/colliders; keep the lightweight receiver until scene unload.
                var settings = new SerializedObject(card);
                settings.FindProperty("destroyAfterCollect").boolValue = false;
                settings.FindProperty("preserveGazeReceiver").boolValue = true;
                settings.ApplyModifiedPropertiesWithoutUndo();
            }
            var label = root.transform.Find("CardLabel");
            if (label != null && label.GetComponent<CardCounterText>() == null)
                label.gameObject.AddComponent<CardCounterText>();
            var corridor = root.transform.Find("TeleportPoints/Teleport_Corredor");
            if (corridor != null) corridor.localPosition = new Vector3(0f, 0.06f, 4.3f);
            var back = root.transform.Find("TeleportPoints/Teleport_Voltar");
            if (back != null) back.localPosition = new Vector3(0.65f, 0.06f, 8f);
        }

        private static void Teleport(Transform parent, string name, Vector3 marker, Vector3 target,
            DoorController door, string prompt, int layer)
        {
            var destination = new GameObject("Destination_" + name).transform;
            destination.SetParent(parent, false);
            destination.localPosition = target;
            var point = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            point.name = name;
            point.transform.SetParent(parent, false);
            point.transform.localPosition = marker;
            point.transform.localScale = new Vector3(0.42f, 0.025f, 0.42f);
            point.layer = layer;
            point.GetComponent<Collider>().isTrigger = true;
            point.GetComponent<Renderer>().sharedMaterial = Material("TeleportTest", new Color(0.12f, 0.55f, 0.72f));
            var interaction = point.AddComponent<VRTeleportPoint>();
            SetTarget(interaction, 8f, prompt);
            var settings = new SerializedObject(interaction);
            settings.FindProperty("destination").objectReferenceValue = destination;
            settings.FindProperty("requiredDoor").objectReferenceValue = door;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetTarget(VRInteractable target, float range, string prompt)
        {
            var settings = new SerializedObject(target);
            settings.FindProperty("maxDistance").floatValue = range;
            settings.FindProperty("prompt").stringValue = prompt;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Material Material(string name, Color color)
        {
            const string folder = "Assets/_EscapeFaculdade/Materials/Graybox";
            string path = folder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static TMP_Text Label(Transform parent, string name, Vector3 position, string content, Vector2 size, float fontSize)
        {
            var obj = new GameObject(name, typeof(TextMeshPro));
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            var text = obj.GetComponent<TextMeshPro>();
            text.text = content;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = size;
            return text;
        }
    }
}
