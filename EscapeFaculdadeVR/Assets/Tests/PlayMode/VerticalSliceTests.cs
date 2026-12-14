using System.Collections;
using System.Linq;
using System.Reflection;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Predefined Assembly-CSharp cannot be referenced by an asmdef. Reflection keeps
// these black-box tests separate without moving or renaming existing scripts/GUIDs.
[PrebuildSetup(typeof(ProductionTestScenes))]
[PostBuildCleanup(typeof(ProductionTestScenes))]
public class VerticalSliceTests
{
    private MonoBehaviour gaze;
    private MonoBehaviour door;
    private MonoBehaviour keypad;
    private MonoBehaviour manager;
    private Transform player;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        yield return SceneManager.LoadSceneAsync("Escape_Cardboard_Prototype");
        yield return null;
        gaze = Find("VRGazeInteractor");
        door = Find("DoorController");
        keypad = Find("KeypadController");
        manager = Find("GameManager");
        player = (Transform)Field(gaze, "player");
    }


    [UnityTest]
    public IEnumerator FocusEmptyClickAndClosedDoorDoNotAct()
    {
        var start = player.position;
        Aim(GameObject.Find("Teleport_Painel"));
        Assert.NotNull(Property(gaze, "Focused"));
        yield return null;
        Assert.AreEqual(start, player.position, "Focus must not teleport.");
        gaze.transform.rotation = Quaternion.LookRotation(Vector3.up);
        Assert.IsFalse(Confirm(), "Empty/ceiling click must do nothing.");
        yield return null;
        var corridor = Target(GameObject.Find("Teleport_Corredor"), "VRTeleportPoint");
        Assert.IsFalse((bool)Call(corridor, "Confirm", player), "Closed door must deny route.");
        Assert.IsFalse((bool)Property(door, "IsOpen"));
        Assert.AreEqual(start, player.position);
        Assert.AreEqual(0, Property(manager, "CollectedCards"));
    }

    [UnityTest]
    public IEnumerator KeypadWrongClearCorrectAndRepeat()
    {
        Aim(GameObject.Find("Teleport_Painel"));
        Assert.IsTrue(Confirm());
        yield return null;
        Press("1");
        Assert.IsFalse(Confirm(), "A second confirmation in the same frame must be rejected.");
        Assert.AreEqual("1---", Display());
        yield return null;
        for (int i = 0; i < 3; i++)
        {
            Press("1");
            yield return null;
        }
        Press("OK");
        Assert.AreEqual("----", Display());
        Assert.IsFalse((bool)Property(door, "IsOpen"));
        yield return null;
        Press("4");
        yield return null;
        Press("3");
        Assert.AreEqual("43--", Display(), "Clear must remove only the most recent digit.");
        yield return null;
        Press("LIM");
        Assert.AreEqual("4---", Display());
        yield return null;
        Press("LIM");
        Assert.AreEqual("----", Display());
        yield return null;
        foreach (char digit in "4362")
        {
            Press(digit.ToString());
            yield return null;
        }
        Press("OK");
        Assert.AreEqual("OK", Display());
        yield return new WaitForSeconds(0.85f);
        Assert.IsTrue((bool)Property(door, "IsOpen"));
        Press("OK");
        yield return null;
        Press("9");
        Assert.AreEqual("OK", Display(), "Solved keypad must remain solved.");
    }

    [UnityTest]
    public IEnumerator DistinctFastTouchesConfirmOnceEach()
    {
        Aim(GameObject.Find("Teleport_Painel"));
        Assert.IsTrue(Confirm());
        yield return null;

        var confirmTouch = gaze.GetType().GetMethod("TryConfirmTouch", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(confirmTouch);
        AimKey("4");
        Assert.IsTrue((bool)confirmTouch.Invoke(gaze, new object[] { 1, 10d }));
        Assert.AreEqual("4---", Display());
        yield return null;

        AimKey("3");
        Assert.IsFalse((bool)confirmTouch.Invoke(gaze, new object[] { 1, 10d }));
        Assert.AreEqual("4---", Display());

        // Drivers may reuse a touch ID. A new start time still counts as a new touch.
        Assert.IsTrue((bool)confirmTouch.Invoke(gaze, new object[] { 1, 10.06d }));
        Assert.AreEqual("43--", Display());
    }

    [UnityTest]
    public IEnumerator RangeLayerSolidBlockerAndTriggerVolume()
    {
        var auxiliary = Object.Instantiate(GameObject.Find("Cartao_Teste"));
        auxiliary.name = "Auxiliary range test card";
        auxiliary.transform.position = new Vector3(0.7f, 1.1f, 1.5f);
        Physics.SyncTransforms();
        Aim(auxiliary);
        Assert.IsFalse(Confirm(), "Object beyond its own interaction range must not activate.");
        Assert.AreEqual(0, Property(manager, "CollectedCards"));
        yield return null;
        auxiliary.transform.position = new Vector3(0.7f, 1.1f, -0.1f);
        auxiliary.layer = 0;
        Physics.SyncTransforms();
        Aim(auxiliary);
        Assert.IsFalse(Confirm(), "Wrong layer must not activate.");
        yield return null;
        auxiliary.layer = LayerMask.NameToLayer("Interactive");
        var blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        blocker.transform.position = new Vector3(0.35f, 1.35f, -0.8f);
        blocker.transform.localScale = new Vector3(0.6f, 0.6f, 0.1f);
        blocker.GetComponent<Renderer>().enabled = false; // Invisible glass-like solid collider.
        Physics.SyncTransforms();
        Aim(auxiliary);
        Assert.IsFalse(Confirm(), "A solid blocker must occlude even if not on Interactive.");
        Assert.AreEqual(0, Property(manager, "CollectedCards"));
        Object.Destroy(blocker);
        yield return null;
        var trigger = new GameObject("Non-interactive event volume");
        trigger.transform.position = new Vector3(0.35f, 1.35f, -0.8f);
        var volume = trigger.AddComponent<BoxCollider>();
        volume.size = new Vector3(0.6f, 0.6f, 0.1f);
        volume.isTrigger = true;
        Physics.SyncTransforms();
        Aim(auxiliary);
        Assert.IsTrue(Confirm(), "An unrelated event trigger must not occlude a real target.");
        Assert.AreEqual(1, Property(manager, "CollectedCards"));
        Object.Destroy(trigger);
        yield return null;
    }

    [UnityTest]
    public IEnumerator FullRouteClearanceCollectionAndRestart()
    {
        var marker = GameObject.Find("Teleport_Painel");
        var point = Target(marker, "VRTeleportPoint");
        var destination = (Transform)Property(point, "Destination");
        var obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obstacle.transform.position = destination.position - Vector3.up * 0.5f;
        obstacle.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
        Physics.SyncTransforms();
        var start = player.position;
        Aim(marker);
        Assert.IsFalse(Confirm(), "Occupied destination must reject teleport.");
        Assert.AreEqual(start, player.position);
        Object.Destroy(obstacle);
        yield return null;
        Aim(marker);
        var orientation = gaze.transform.rotation;
        Assert.IsTrue(Confirm());
        Assert.That(Vector3.Distance(player.position, destination.position), Is.LessThan(0.001f));
        Assert.That(Quaternion.Angle(orientation, gaze.transform.rotation), Is.LessThan(0.001f));
        yield return null;
        foreach (char digit in "4362")
        {
            Press(digit.ToString());
            yield return null;
        }
        Press("OK");
        yield return new WaitForSeconds(0.85f);
        Assert.IsTrue((bool)Property(door, "IsOpen"));
        marker = GameObject.Find("Teleport_Corredor");
        Capture("03_door_open.png", new Vector3(0f, 1.6f, 1.1f), new Vector3(0f, 1.4f, 3.5f));
        point = Target(marker, "VRTeleportPoint");
        destination = (Transform)Property(point, "Destination");
        obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obstacle.transform.position = new Vector3(0f, 1.3f, 3.7f);
        obstacle.transform.localScale = new Vector3(0.5f, 1.5f, 0.2f);
        Physics.SyncTransforms();
        Aim(marker);
        start = player.position;
        Assert.IsFalse(Confirm(), "The complete teleport route must respect an intervening wall.");
        Assert.AreEqual(start, player.position);
        Object.Destroy(obstacle);
        yield return null;
        Aim(marker);
        orientation = gaze.transform.rotation;
        Assert.IsTrue(Confirm());
        Assert.That(Vector3.Distance(player.position, destination.position), Is.LessThan(0.001f));
        Assert.That(Quaternion.Angle(orientation, gaze.transform.rotation), Is.LessThan(0.001f));
        Assert.IsFalse(Confirm(), "Teleport cannot execute twice in a frame.");
        yield return null;
        var card = GameObject.Find("Cartao_Teste");
        var cardTarget = Target(card, "VRKeycardTarget");
        var collectible = Target(card, "KeycardCollectible");
        Aim(card);
        Assert.IsTrue(Confirm());
        Assert.AreEqual(1, Property(manager, "CollectedCards"));
        Assert.IsFalse((bool)Call(cardTarget, "Confirm", player));
        Call(collectible, "Collect");
        Assert.AreEqual(1, Property(manager, "CollectedCards"), "Repeated collection must not increase count.");
        Assert.AreEqual("Cartoes: 1/3", Property(Field(Find("CardCounterText"), "textField"), "text"));
        yield return null;
        Assert.IsFalse(Confirm());
        Capture("03_card_collected.png", new Vector3(0f, 1.6f, 5.5f), new Vector3(0f, 1.35f, 7f));
        marker = GameObject.Find("Teleport_Voltar");
        yield return null;
        Aim(marker);
        Assert.IsTrue(Confirm(), "Return route must remain usable.");
        Call(manager, "RestartScene");
        yield return null;
        yield return null;
        Assert.AreEqual(0, Property(Find("GameManager"), "CollectedCards"));
        Assert.IsFalse((bool)Property(Find("DoorController"), "IsOpen"));
        Assert.NotNull(GameObject.Find("Cartao_Teste"));
    }

    private void Aim(GameObject target)
    {
        gaze.transform.LookAt(target.transform.position);
        Physics.SyncTransforms();
        Call(gaze, "RefreshFocus");
    }

    private bool Confirm()
    {
        return (bool)Call(gaze, "TryConfirm");
    }

    private void Press(string label)
    {
        AimKey(label);
        Assert.IsTrue(Confirm(), "Key must be reachable: " + label);
    }

    private void AimKey(string label)
    {
        var key = keypad.GetComponentsInChildren<MonoBehaviour>().Single(x =>
            x.GetType().Name == "VRKeypadTarget" && x.name == "Button_" + label);
        Aim(key.gameObject);
    }

    private string Display()
    {
        return (string)Property(Field(keypad, "displayText"), "text");
    }

    private static MonoBehaviour Find(string name)
    {
        return Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Single(x => x.GetType().Name == name);
    }

    private static MonoBehaviour Target(GameObject obj, string name)
    {
        return obj.GetComponents<MonoBehaviour>().Single(x => x.GetType().Name == name);
    }

    private static object Property(object target, string name)
    {
        return target.GetType().GetProperty(name).GetValue(target);
    }

    private static object Field(object target, string name)
    {
        return target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
    }

    private static object Call(object target, string name, params object[] args)
    {
        return target.GetType().GetMethod(name).Invoke(target, args);
    }

    public static void Capture(string name, Vector3 position, Vector3 lookAt)
    {
        string prefix = System.Environment.GetEnvironmentVariable("ESCAPE_TEST_EVIDENCE_PREFIX");
        if (!string.IsNullOrEmpty(prefix) && name.StartsWith("03_")) name = prefix + "_regression_" + name;
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            return;
        var obj = new GameObject("Temporary validation camera");
        var camera = obj.AddComponent<Camera>();
        var data = obj.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        data.requiresDepthTexture = true;
        camera.transform.position = position;
        camera.transform.LookAt(lookAt);
        camera.nearClipPlane = 0.05f;
        data.allowXRRendering = false;
        var target = new RenderTexture(1280, 720, 24);
        var texture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        var previous = RenderTexture.active;
        var veil = GameObject.Find("Penumbra")?.transform;
        Vector3 previousPosition = veil != null ? veil.position : default;
        try
        {
            // A free validation camera also needs the camera-centred night overlay.
            if (veil != null) veil.position = position;
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            texture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            texture.Apply();
            Directory.CreateDirectory("Docs/Production/Evidence");
            File.WriteAllBytes("Docs/Production/Evidence/" + name, texture.EncodeToPNG());
        }
        finally
        {
            if (veil != null) veil.position = previousPosition;
            camera.enabled = false;
            camera.targetTexture = null;
            RenderTexture.active = previous;
            Object.Destroy(obj);
            Object.Destroy(target);
            Object.Destroy(texture);
        }
    }
}
