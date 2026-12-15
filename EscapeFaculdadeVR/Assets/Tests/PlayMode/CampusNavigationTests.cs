using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

[PrebuildSetup(typeof(ProductionTestScenes))]
[PostBuildCleanup(typeof(ProductionTestScenes))]
public class CampusNavigationTests
{
    private MonoBehaviour gaze;
    private MonoBehaviour network;
    private Transform player;
    private string evidencePrefix;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        const string final = "Assets/_EscapeFaculdade/Scenes/Game.unity";
        const string pilot = "Assets/_EscapeFaculdade/Scenes/Game_ArtPilot.unity";
        string path = File.Exists(final) ? final : File.Exists(pilot) ? pilot : "Assets/_EscapeFaculdade/Scenes/Game_Graybox.unity";
        evidencePrefix = System.Environment.GetEnvironmentVariable("ESCAPE_TEST_EVIDENCE_PREFIX") ?? (path == final ? "08" : path == pilot ? "05" : "04");
        yield return SceneManager.LoadSceneAsync(Path.GetFileNameWithoutExtension(path));
        yield return null;
        gaze = Find("VRGazeInteractor");
        network = Find("TeleportNetwork");
        player = (Transform)gaze.GetType().GetField("player", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gaze);
        yield return MenuTestAccess.DismissIntro(gaze);
    }


    [UnityTest]
    public IEnumerator EveryAreaHasVisibleSafeRoutesAndReturn()
    {
        Assert.AreEqual("start", Property(network, "CurrentNode"));
        Assert.IsFalse((bool)Call(network, "CanTravelTo", "hall"), "Cannot skip directly to the exit.");
        yield return Travel("painel");
        var entry = Points().Single(x => (string)Property(x, "NodeId") == "entrada");
        Assert.IsFalse((bool)Call(entry, "Confirm", player), "The first closed door must still gate the map.");
        var keypad = GameObject.Find("Keypad_01").GetComponents<MonoBehaviour>().Single(x=>x.GetType().Name=="KeypadController");
        foreach (char digit in "4362")
        {
            var key = keypad.GetComponentsInChildren<MonoBehaviour>().Single(x =>
                x.GetType().Name == "VRKeypadTarget" && x.name == "Button_" + digit);
            gaze.transform.LookAt(key.transform.position);
            Physics.SyncTransforms();
            Assert.IsTrue((bool)Call(gaze, "TryConfirm"));
            yield return null;
        }
        var submit = keypad.GetComponentsInChildren<MonoBehaviour>().Single(x =>
            x.GetType().Name == "VRKeypadTarget" && x.name == "Button_OK");
        gaze.transform.LookAt(submit.transform.position);
        Assert.IsTrue((bool)Call(gaze, "TryConfirm"));
        yield return new WaitForSeconds(0.85f);
        var visited = new HashSet<string> { "painel" };
        string[] route = { "entrada", "lab_hub", "lab_entrada", "lab_puzzle", "lab_entrada", "lab_hub",
            "biblioteca_hub", "biblioteca_entrada", "biblioteca_puzzle", "biblioteca_entrada", "biblioteca_hub",
            "professor_hub", "professor_entrada", "professor_puzzle", "professor_entrada", "professor_hub",
            "refeitorio_hub", "refeitorio_entrada", "refeitorio_meio", "refeitorio_entrada", "refeitorio_hub", "hall",
            "refeitorio_hub", "professor_hub", "biblioteca_hub", "lab_hub", "entrada", "painel", "start" };
        var details = Find("CampusDetails");
        Assert.AreEqual(7,details.transform.childCount);
        Assert.AreEqual(0,details.GetComponentsInChildren<Collider>().Length);
        Assert.AreEqual(8348,Property(details,"Triangles"));
        var veil = GameObject.Find("Penumbra").GetComponent<Renderer>();
        var timings = new List<float>();
        using var draws = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Draw Calls Count");
        using var triangles = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Triangles Count");
        long calls = 0, tris = 0;
        foreach (string id in route)
        {
            yield return Travel(id);
            gaze.transform.rotation = Quaternion.identity;
            for (int n = 0; n < 12; n++)
            {
                yield return null;
                if (n < 3) continue;
                timings.Add(Time.unscaledDeltaTime * 1000);
                if (draws.Valid) calls += draws.LastValue;
                if (triangles.Valid) tris += triangles.LastValue;
            }
            bool firstVisit = visited.Add(id);
            if (firstVisit)
            {
                Vector3? aim = id switch
                {
                    "start" => new Vector3(-2.54f,.58f,.49f),
                    "lab_puzzle" => new Vector3(-4.3f,.9f,10.8f),
                    "biblioteca_puzzle" => new Vector3(6.5f,1.6f,16.9f),
                    "professor_puzzle" => new Vector3(-5.6f,.97f,22),
                    "refeitorio_meio" => new Vector3(10.5f,.88f,24),
                    "hall" => new Vector3(1,1,30),
                    "entrada" => new Vector3(.75f,1,8),
                    _ => null
                };
                if (aim.HasValue)
                {
                    veil.enabled = false;
                    foreach (bool after in new[]{false,true})
                    {
                        details.gameObject.SetActive(after);
                        VerticalSliceTests.Capture(evidencePrefix+(after?"_pos_":"_pre_")+id+".png",gaze.transform.position,aim.Value);
                    }
                    veil.enabled = true;
                }
            }
            if (firstVisit && id == "professor_hub")
                VerticalSliceTests.Capture(evidencePrefix+"_armarios.png", gaze.transform.position, new Vector3(1.3f, 1.27f, 21.24f));
            if (firstVisit && id == "biblioteca_entrada")
                VerticalSliceTests.Capture(evidencePrefix+"_estudo.png", gaze.transform.position, new Vector3(5.15f, .88f, 11.78f));
            if (firstVisit && id == "professor_puzzle")
                VerticalSliceTests.Capture(evidencePrefix+"_mesa.png", gaze.transform.position, new Vector3(-5.87f, 1.1f, 22f));
            if (id == "lab_puzzle") VerticalSliceTests.Capture(evidencePrefix+"_laboratorio.png", new Vector3(-3f, 1.6f, 9f), new Vector3(-7.5f, 1.2f, 9f));
            if (id == "biblioteca_puzzle") VerticalSliceTests.Capture(evidencePrefix+"_biblioteca.png", new Vector3(3f, 1.6f, 14f), new Vector3(7.5f, 1.2f, 15.5f));
            if (id == "professor_puzzle") VerticalSliceTests.Capture(evidencePrefix+"_professor.png", new Vector3(-3f, 1.6f, 20.5f), new Vector3(-6f, 1.2f, 22f));
            if (id == "refeitorio_meio") VerticalSliceTests.Capture(evidencePrefix+"_refeitorio.png", new Vector3(3f, 1.6f, 22.5f), new Vector3(10f, 1.2f, 22.5f));
            if (id == "hall") VerticalSliceTests.Capture(evidencePrefix+"_saida.png", player.position, new Vector3(0f, 1.5f, 30f));
        }
        timings.Sort();
        Debug.Log($"QA_ROUTE n={timings.Count} avgMs={timings.Average():F2} p95Ms={timings[(int)(timings.Count*.95f)]:F2} tris={tris/timings.Count} draws={calls/timings.Count} unityMB={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} gpu={SystemInfo.graphicsDeviceName}");
        Assert.AreEqual(Points().Length, visited.Count, "Every defined node must be visited.");
        Assert.AreEqual("start", Property(network, "CurrentNode"));
        Assert.AreEqual(0, Property(Find("GameManager"), "CollectedCards"), "Art proxies must not grant cards.");
    }

    private IEnumerator Travel(string id)
    {
        var point = Points().Single(x => (string)Property(x, "NodeId") == id);
        Assert.IsTrue((bool)Property(point, "IsAvailable"), "Neighbor is unavailable: " + id);
        Assert.IsTrue(point.GetComponent<Collider>().enabled, "Marker collider is hidden: " + id);
        gaze.transform.LookAt(point.transform.position);
        Physics.SyncTransforms();
        Call(gaze, "RefreshFocus");
        Assert.AreSame(point, Property(gaze, "Focused"), "Marker is occluded or out of ray range: " + id);
        var rotation = gaze.transform.rotation;
        Assert.IsTrue((bool)Call(gaze, "TryConfirm"), "Unsafe or blocked route: " + id);
        Assert.AreEqual(id, Property(network, "CurrentNode"));
        Assert.That(Vector3.Distance(player.position, ((Transform)Property(point, "Destination")).position), Is.LessThan(0.001f));
        Assert.That(Quaternion.Angle(rotation, gaze.transform.rotation), Is.LessThan(0.001f));
        yield return null;
    }

    private MonoBehaviour[] Points()
    {
        return (MonoBehaviour[])Property(network, "Points");
    }

    private static MonoBehaviour Find(string name)
    {
        return Object.FindObjectsByType<MonoBehaviour>().Single(x => x.GetType().Name == name);
    }

    private static object Property(object obj, string name)
    {
        return obj.GetType().GetProperty(name).GetValue(obj);
    }

    private static object Call(object obj, string name, params object[] args)
    {
        return obj.GetType().GetMethod(name).Invoke(obj, args);
    }
}
