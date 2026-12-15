using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

[PrebuildSetup(typeof(ProductionTestScenes))]
[PostBuildCleanup(typeof(ProductionTestScenes))]
public class CampaignPlayModeTests
{
    private MonoBehaviour gaze;
    private MonoBehaviour manager;
    private MonoBehaviour network;

    private const string ProfileKey = "EscapeFaculdade.ClassicGaze";
    private int previousProfile;
    private float previousRecord;
    private string recordKey;
    private int previousLight;
    private const string LightSetting="EscapeFaculdade.ReduceLightingChanges";
    private bool classic;
    private float inputBudget;

    [TearDown]
    public void RestoreProfile()
    {
        if (previousLight < 0) PlayerPrefs.DeleteKey(LightSetting);
        else PlayerPrefs.SetInt(LightSetting,previousLight);
        if (previousRecord < 0) PlayerPrefs.DeleteKey(recordKey);
        else PlayerPrefs.SetFloat(recordKey,previousRecord);
        if (previousProfile < 0) PlayerPrefs.DeleteKey(ProfileKey);
        else PlayerPrefs.SetInt(ProfileKey, previousProfile);
        PlayerPrefs.Save();
    }

    [UnitySetUp]
    public IEnumerator LoadCampaign()
    {
        previousProfile = PlayerPrefs.GetInt(ProfileKey,-1);
        string method = TestContext.CurrentContext.Test.MethodName;
        classic = method == nameof(ThreeSecondsWithoutClicksMovesTypesAndPauses)
            || method == nameof(ClassicCampaignByGaze);
        PlayerPrefs.SetInt(ProfileKey,classic ? 1 : 0);
        previousLight = PlayerPrefs.GetInt(LightSetting,-1);
        recordKey = "EscapeFaculdade.Record."+(classic?"Classic":"Standard");
        previousRecord = PlayerPrefs.GetFloat(recordKey,-1);
        PlayerPrefs.DeleteKey(recordKey);
        inputBudget = 0f;
        const string path = "Assets/_EscapeFaculdade/Scenes/Game.unity";
        Assert.That(File.Exists(path),Is.True);
        yield return SceneManager.LoadSceneAsync("Game");
        yield return null;
        gaze=FindComponent("VRGazeInteractor");
        manager=FindComponent("GameManager");
        network=FindComponent("TeleportNetwork");
        if (method != nameof(ClassicCampaignByGaze) && method != nameof(GazeProfilePersists) && TestContext.CurrentContext.Test.MethodName != nameof(ProfessorOpensOnceAndResumesAfterPause)
            && TestContext.CurrentContext.Test.MethodName != nameof(UninterruptedCampaignFromStartToVictoryByGazeOnly)
            && TestContext.CurrentContext.Test.MethodName != nameof(ThreeSecondsWithoutClicksMovesTypesAndPauses))
            yield return MenuTestAccess.DismissIntro(gaze);
    }

    private void AimAt(Transform target)
    {
        Physics.SyncTransforms();
        var collider = target.GetComponentInChildren<Collider>();
        Assert.NotNull(collider, target.name);
        gaze.transform.LookAt(collider.bounds.center);
        Call(gaze, "RefreshFocus");
        Assert.AreEqual(target.gameObject, ((MonoBehaviour)Get(gaze, "Focused"))?.gameObject, target.name);
        Assert.IsTrue((bool)Get(gaze, "FocusAvailable"),target.name);
    }

    [UnityTest]
    public IEnumerator ThreeSecondsWithoutClicksMovesTypesAndPauses()
    {
        var menus = FindComponent("CampusMenus");
        var opening = FindComponent("ClassroomOpening");
        var start = GameObject.Find("Menu_Iniciar").transform;
        var home = gaze.transform.position;
        yield return new WaitForSecondsRealtime(.45f);
        Capture("09_capa.png",home,home + Vector3.forward);
        Assert.IsTrue(GameObject.Find("Suspense").GetComponent<AudioSource>().isPlaying);
        AimAt(start);
        yield return new WaitForSecondsRealtime(2.45f);
        Assert.AreEqual("Home",Get(menus,"CurrentPage").ToString());
        gaze.transform.rotation = Quaternion.Euler(-35f,0,0);
        yield return null;
        Assert.AreEqual(0f, Get(gaze,"DwellProgress"));
        AimAt(start);
        yield return new WaitForSecondsRealtime(2.82f);
        Assert.AreEqual("Home",Get(menus,"CurrentPage").ToString());
        yield return new WaitForSecondsRealtime(.42f);
        Assert.IsTrue((bool)Get(menus,"IsPlaying"));
        gaze.transform.rotation = Quaternion.identity;
        yield return new WaitForSecondsRealtime(2f);
        Capture("09_sombra.png",home,home + Vector3.forward);
        var deadline = Time.realtimeSinceStartup + 20;
        while (!(bool)Get(opening,"WaitingForLight") && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.IsTrue((bool)Get(opening,"WaitingForLight"));
        yield return new WaitForSecondsRealtime(1.3f);
        Capture("09_escuro.png",home,home + Vector3.forward);
        AimAt(GameObject.Find("Interruptor_Sala").transform);
        yield return new WaitForSecondsRealtime(4.25f);
        Assert.IsTrue((bool)Get(opening,"Complete"));
        gaze.transform.rotation = Quaternion.identity;
        yield return new WaitForSecondsRealtime(.35f);
        Capture("09_noite.png",home,home + Vector3.forward);
        AimAt(GameObject.Find("Node_painel").transform);
        yield return new WaitForSecondsRealtime(1.6f);
        Assert.AreEqual("start",Get(network,"CurrentNode"));
        Capture("09_viagem.png",home,home + gaze.transform.forward);
        yield return new WaitForSecondsRealtime(1.7f);
        Assert.AreEqual("painel",Get(network,"CurrentNode"));
        var pad = GameObject.Find("Keypad_01").transform;
        AimAt(pad.Find("Button_4"));
        yield return new WaitForSecondsRealtime(1.55f);
        Assert.That((float)Get(gaze,"DwellProgress"),Is.InRange(.45f,.61f));
        Capture("09_anel.png",gaze.transform.position,gaze.transform.position+gaze.transform.forward);
        yield return new WaitForSecondsRealtime(4.9f);
        Assert.AreEqual("4---",LabelText("Keypad_01","Display"));
        AimAt(pad.Find("Button_3"));
        yield return new WaitForSecondsRealtime(1.8f);
        AimAt(pad.Find("Button_2"));
        yield return new WaitForSecondsRealtime(1.7f);
        Assert.AreEqual("4---",LabelText("Keypad_01","Display"));
        yield return new WaitForSecondsRealtime(1.65f);
        Assert.AreEqual("42--",LabelText("Keypad_01","Display"));
        AimAt(pad.Find("Button_LIM"));
        yield return new WaitForSecondsRealtime(3.25f);
        Assert.AreEqual("4---",LabelText("Keypad_01","Display"));
        AimAt(GameObject.Find("Abrir_Menu").transform);
        yield return new WaitForSecondsRealtime(3.3f);
        Assert.AreEqual("Pause",Get(menus,"CurrentPage").ToString());
        Assert.AreEqual(0f, Time.timeScale);
        AimAt(GameObject.Find("Menu_Continuar").transform);
        yield return new WaitForSecondsRealtime(3.3f);
        Assert.AreEqual("Playing",Get(menus,"CurrentPage").ToString());
        foreach (string key in new[] { "3","6","2","OK" })
            yield return Hold(pad.Find("Button_" + key));
        yield return new WaitForSeconds(.8f);
        Assert.IsTrue((bool)Get(Component("Door_01","DoorController"),"IsOpen"));
        foreach (string node in new[] { "entrada","lab_hub","lab_entrada","lab_puzzle" })
        {
            yield return Hold(GameObject.Find("Node_" + node).transform);
            Assert.AreEqual(node, Get(network,"CurrentNode"));
            if (node == "entrada")
            {
                gaze.transform.rotation = Quaternion.identity;
                yield return new WaitForSeconds(.3f);
                Capture("09_noturno.png", gaze.transform.position, gaze.transform.position + Vector3.forward);
            }
        }
        yield return Hold(GameObject.Find("Keyboard_LabPuzzle").transform);
        yield return new WaitForSeconds(.4f);
        yield return Hold(GameObject.Find("Pendrive_LAB").transform);
        yield return Hold(GameObject.Find("Entrada_USB").transform);
        yield return new WaitForSeconds(.45f);
        Assert.IsTrue(Solved("Keypad_Lab"));
        yield return Hold(GameObject.Find("Cartao_LAB").transform);
        Assert.AreEqual(1,Get(manager,"CollectedCards"));
    }

    private IEnumerator Hold(Transform target)
    {
        // A collinear point can come under the reticle on arrival. Start from
        // a fresh focus so elapsed time is measured from the first frame.
        gaze.transform.rotation = Quaternion.Euler(-70f,0f,0f);
        Call(gaze,"RefreshFocus");
        AimAt(target);
        Assert.AreEqual(0f, Get(gaze,"DwellProgress"),target.name);
        float duration = (float)Get(gaze,"FocusDuration");
        float expected = target.name switch
        {
            "Confirmar_Fuga" => 2f,
            "Abrir_Menu" => 2.5f,
            "Reiniciar" => 3f,
            "Button_OK" => 1.5f,
            _ when target.name.StartsWith("Button_") => 1.2f,
            _ when target.name.StartsWith("Menu_") => 3f,
            _ => 1.5f
        };
        Assert.AreEqual(classic ? 3f : expected, duration, target.name);
        inputBudget += duration;
        double start = Time.unscaledTimeAsDouble;
        yield return new WaitForSecondsRealtime(duration - .23f);
        Assert.Less((float)Get(gaze,"LastSuccessfulConfirmation"), (float)start, target.name);
        yield return new WaitForSecondsRealtime(.46f);
        if (gaze != null) Assert.GreaterOrEqual((float)Get(gaze,"LastSuccessfulConfirmation"),(float)start,target.name);

    }

    [UnityTest]
    public IEnumerator ProfessorOpensOnceAndResumesAfterPause()
    {
        var speaker = GameObject.Find("Voz_Abertura").GetComponent<AudioSource>();
        var professor = GameObject.Find("Professor_Abertura").GetComponent<Renderer>();
        var opening = FindComponent("ClassroomOpening");
        var lightSwitch = GameObject.Find("Interruptor_Sala");
        var origin = gaze.transform.position;
        var forward = origin + Vector3.forward;
        Assert.IsNull(GameObject.Find("ComunicadoProfessor"));
        Assert.IsNull(GameObject.Find("ConfortoDeLuz"));
        Capture("09_inicio.png",origin,forward);
        yield return MenuTestAccess.Click(gaze, "Menu_Iniciar");
        Assert.IsFalse(professor.enabled);
        gaze.transform.rotation = Quaternion.identity;
        yield return null;
        Capture("09_luzes.png",origin,forward);
        Assert.IsFalse((bool)Get(Component("Node_painel","VRTeleportPoint"),"IsAvailable"));
        Assert.IsFalse((bool)Get(Component("Door_01","DoorController"),"IsOpen"));
        yield return new WaitForSeconds(1.6f);
        Assert.IsTrue(professor.enabled);
        float peak = 0;
        var samples = new float[2048];
        for (int i=0; i<14; i++)
        {
            AudioListener.GetOutputData(samples, 0);
            peak = Mathf.Max(peak,samples.Max(x=>Mathf.Abs(x)));
            yield return null;
        }
        Debug.Log($"QA_MIX peak={peak:F5}");
        Assert.Less(peak,1f);
        Assert.IsTrue(speaker.isPlaying);
        Assert.That(ProfessorCaption(), Does.Contain("Então, vocês realmente acharam"));
        var ring = FindComponent("ReticleFeedback").GetComponent<Renderer>();
        Assert.IsTrue(ring.forceRenderingOff, "The idle pointer must not cover the portrait.");
        Capture("09_aparicao.png",origin,forward);
        Assert.IsFalse(lightSwitch.GetComponent<Collider>().enabled);
        yield return MenuTestAccess.Click(gaze, "Abrir_Menu");
        Assert.IsFalse(speaker.isPlaying);
        int cursor = speaker.timeSamples;
        yield return new WaitForSecondsRealtime(.35f);
        Assert.IsFalse(ring.forceRenderingOff, "Pause needs a visible pointer.");
        Assert.AreEqual(cursor,speaker.timeSamples);
        yield return MenuTestAccess.Click(gaze, "Menu_Continuar");
        Assert.IsTrue(speaker.isPlaying);
        Assert.GreaterOrEqual(speaker.timeSamples,cursor);
        yield return new WaitForSeconds(8f);
        Assert.AreEqual("ProfessorSala",speaker.clip.name);
        Assert.That(ProfessorCaption(),Does.Contain("aprenderam"));
        yield return new WaitForSeconds(6.9f);
        Assert.IsFalse(professor.enabled);
        Assert.IsFalse(speaker.isPlaying);
        Assert.IsTrue((bool)Get(opening,"IsPowerCutPlaying"));
        Assert.IsTrue((bool)Get(opening,"WaitingForLight"));
        Assert.IsFalse((bool)Get(Component("Node_painel","VRTeleportPoint"),"IsAvailable"));
        gaze.transform.rotation = Quaternion.identity;
        yield return null;
        Capture("09_apagao.png",origin,forward);
        Assert.IsFalse(ring.forceRenderingOff, "The player must be able to aim at the light switch.");
        yield return MenuTestAccess.Click(gaze, "Abrir_Menu");
        Assert.IsFalse((bool)Get(opening,"IsPowerCutPlaying"));
        Assert.IsFalse((bool)Get(Component("Interruptor_Sala","VRActionTarget"),"IsAvailable"));
        yield return MenuTestAccess.Click(gaze, "Menu_Continuar");
        Assert.IsTrue((bool)Get(opening,"IsPowerCutPlaying"));
        Assert.IsTrue((bool)Get(opening,"WaitingForLight"));
        yield return MenuTestAccess.RestoreLight(gaze);
        gaze.transform.rotation = Quaternion.identity;
        yield return new WaitForSeconds(.35f);
        Capture("09_sala.png",origin,forward);
        string prefix = System.Environment.GetEnvironmentVariable("ESCAPE_TEST_EVIDENCE_PREFIX") ?? "12";
        VerticalSliceTests.Capture(prefix+"_sem_depth.png",origin,forward,false);
        Assert.IsFalse(speaker.GetComponent<AudioReverbFilter>().enabled);
        Assert.AreEqual("Voz",speaker.outputAudioMixerGroup.name);
        Assert.IsFalse(lightSwitch.GetComponent<Collider>().enabled);
        yield return Travel("painel","start");
        Assert.IsFalse(speaker.isPlaying);
        Assert.That(ProfessorCaption(),Is.Empty);
        yield return Travel("painel");
        yield return EnterCode("Keypad_01","4362");
        yield return new WaitForSeconds(.85f);
        Assert.IsTrue((bool)Get(Component("Door_01","DoorController"),"IsOpen"));
        yield return MenuTestAccess.Click(gaze, "Abrir_Menu");
        yield return MenuTestAccess.Click(gaze, "Menu_Reiniciar");
        yield return null;
        AssertReset();
        yield return MenuTestAccess.Click(FindComponent("VRGazeInteractor"),"Menu_Iniciar");
        yield return new WaitForSeconds(1.4f);
        Assert.IsTrue(GameObject.Find("Professor_Abertura").GetComponent<Renderer>().enabled);
        Assert.That(ProfessorCaption(),Does.Contain("Então, vocês realmente acharam"));
    }

    [UnityTest]
    public IEnumerator PauseRejectsPendingEventsAndFreezesWorldEffects()
    {
        var menu = FindComponent("CampusMenus");
        yield return Travel("painel");
        var pad = GameObject.Find("Keypad_01").transform;
        Capture("09_primeiro_painel.png", gaze.transform.position, pad.position);
        yield return Click(pad.Find("Button_4").gameObject);
        var audio = pad.Find("Keypad").GetComponent<AudioSource>();
        Assert.IsTrue(audio.isPlaying);
        Call(menu, "OpenPause");
        yield return null;
        bool keyAudible = audio.isPlaying && !AudioListener.pause;
        Call(Component("Keypad_01", "KeypadController"), "PressDigit", "3");
        string digits = LabelText("Keypad_01", "Display");
        Call(network, "EnterNode", "start");
        string node = (string)Get(network,"CurrentNode");
        bool collected = (bool)Call(manager,"TryCollectCard","LAB");
        Call(menu,"Resume");
        yield return null;
        Debug.Log($"QA_PAUSE keyAudible={keyAudible} digits={digits} node={node} collected={collected}");
        Assert.IsFalse(keyAudible, "Key sound leaked into pause");
        Assert.AreEqual("4---", digits, "Queued digit accepted");
        Assert.AreEqual("painel", node, "Travel accepted");
        Assert.IsFalse(collected, "Pickup accepted");
    }

    [UnityTest]
    public IEnumerator FirstCardFeedbackExpiresAndKeyboardsMatch()
    {
        var padNames = new[] { "Keypad_01", "Keypad_Professor" };
        var labels = padNames.Select(n => LabelText(n,"Label_LIM")).ToArray();
        yield return Travel("painel");
        yield return EnterCode("Keypad_01","4362");
        yield return new WaitForSeconds(.86f);
        yield return Travel("entrada","lab_hub","lab_entrada","lab_puzzle");
        yield return Click(GameObject.Find("Keyboard_LabPuzzle"));
        yield return new WaitForSeconds(.4f);
        yield return Click(GameObject.Find("Pendrive_LAB"));
        yield return Click(GameObject.Find("Entrada_USB"));
        yield return new WaitForSeconds(.6f);
        var card = GameObject.Find("Cartao_LAB");
        yield return Click(card);
        gaze.transform.rotation = Quaternion.identity;
        yield return new WaitForSeconds(.35f);
        string notice = ProfessorCaption();
        Capture("09_coleta.png",gaze.transform.position,gaze.transform.position+Vector3.forward);
        yield return new WaitForSeconds(3.2f);
        var status = GameObject.Find("Status").GetComponents<MonoBehaviour>().Single(x=>x.GetType().Name=="TextMeshPro");
        Debug.Log($"QA_CARD labels={string.Join(",",labels)} caption={notice} status={Get(status,"text")}");
        Assert.That(labels, Is.All.EqualTo("DEL"));
        Assert.That(notice,Does.Contain("Biblioteca"));
        Assert.That(ProfessorCaption(),Is.Empty, "Pickup message must expire");
        Assert.That(Get(status,"text"),Is.Empty, "Stale HUD text");
    }

    private static string InterfaceSignature()
    {
        var components = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
        var events = components.SelectMany(c => c.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public)
                .Where(f => typeof(UnityEngine.Events.UnityEventBase).IsAssignableFrom(f.FieldType))
                .Select(f => f.GetValue(c) as UnityEngine.Events.UnityEventBase))
            .Where(e => e != null).ToArray();
        int controls = components.Count(c => c.GetType().Name == "VRActionTarget");
        int captions = components.Count(c => c.GetType().Name == "TextMeshPro" && c.name == "LegendaProfessor");
        int listeners = Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include).Length;
        int canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include).Length;
        int sources = Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include).Length;
        Assert.AreEqual(1, captions);
        Assert.AreEqual(1, listeners);
        return $"controls={controls} captions={captions} listeners={listeners} canvases={canvases} sources={sources} events={events.Length} persistent={events.Sum(e=>e.GetPersistentEventCount())}";
    }

    [UnityTest]
    public IEnumerator SeededMenuStressPreservesFocusAndProgress()
    {
        const int seed = 140726;
        var random = new System.Random(seed);
        var menu = FindComponent("CampusMenus");
        var pause = (System.Action)System.Delegate.CreateDelegate(typeof(System.Action),menu,menu.GetType().GetMethod("OpenPause"));
        var resume = (System.Action)System.Delegate.CreateDelegate(typeof(System.Action),menu,menu.GetType().GetMethod("Resume"));
        yield return Travel("painel");
        var pad = GameObject.Find("Keypad_01").transform;
        var target = pad.Find("Button_4");
        AimAt(target);
        yield return new WaitForSecondsRealtime(.44f);
        Assert.Greater((float)Get(gaze,"DwellProgress"),.05f);
        pause();
        yield return null;
        Assert.IsFalse((bool)Get(Component("Node_start","VRTeleportPoint"),"IsAvailable"));
        resume();
        yield return null;
        Assert.Less((float)Get(gaze,"DwellProgress"),.1f);
        string before = InterfaceSignature();
        string input = "";
        long memoryBefore = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
        for (int i=0; i<120; ++i)
        {
            switch (random.Next(5))
            {
                case 0:
                    yield return Click(pad.Find("Button_LIM").gameObject);
                    if (input.Length>0) input = input.Substring(0,input.Length-1);
                    break;
                case 1:
                    pause();
                    Call(menu,"OpenControls");
                    yield return null;
                    Call(menu,"Back");
                    Assert.AreEqual("Pause",Get(menu,"CurrentPage").ToString());
                    resume();
                    break;
                case 2:
                    pause();
                    pause();
                    resume();
                    resume();
                    break;
                case 3:
                    yield return Travel("start","painel");
                    break;
                default:
                    string digit = random.Next(10).ToString();
                    yield return Click(pad.Find("Button_"+digit).gameObject);
                    if (input.Length<4) input+=digit;
                    break;
            }
            Assert.AreEqual(input.PadRight(4,'-'),LabelText("Keypad_01","Display"),"Iteration "+i);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual("Playing",Get(menu,"CurrentPage").ToString());
            Assert.AreEqual(0,Get(manager,"CollectedCards"));
            yield return null;
        }
        gaze.transform.rotation = Quaternion.identity;
        yield return null;
        var timer = new System.Diagnostics.Stopwatch();
        pause();
        resume();
        long start = System.GC.GetAllocatedBytesForCurrentThread();
        timer.Start();
        for (int i=0; i<100; i++)
        {
            pause();
            resume();
        }
        timer.Stop();
        long allocated = System.GC.GetAllocatedBytesForCurrentThread()-start;
        long memoryAfter = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
        string after = InterfaceSignature();
        Debug.Log($"QA_STRESS seed={seed} before=[{before}] after=[{after}] cycles=100 ms={timer.Elapsed.TotalMilliseconds:F2} allocated={allocated} editorMemory={memoryBefore}/{memoryAfter}");
        Assert.AreEqual(before,after);
        Assert.AreEqual("painel",Get(network,"CurrentNode"));
        Assert.AreEqual(1f,Time.timeScale);
        Assert.IsTrue((bool)Get(menu,"IsPlaying"));
    }

    [UnityTest]
    public IEnumerator GazeProfilePersists()
    {
        foreach (bool expected in new[]{true,false})
        {
            yield return MenuTestAccess.Click(gaze,"Menu_Opcoes");
            yield return MenuTestAccess.Click(gaze,"Menu_PerfilMira");
            Assert.AreEqual(expected,Get(gaze,"Classic"));
            gaze.transform.rotation = Quaternion.identity;
            yield return null;
            Capture(expected ? "09_classico.png" : "09_padrao.png",gaze.transform.position,gaze.transform.position+Vector3.forward);
            yield return SceneManager.LoadSceneAsync("Game");
            yield return null;
            gaze = FindComponent("VRGazeInteractor");
            Assert.AreEqual(expected,Get(gaze,"Classic"));
        }
    }

    [UnityTest]
    public IEnumerator FocusDoesNotCarryOrRepeat()
    {
        yield return Hold(GameObject.Find("Node_painel").transform);
        var pad = GameObject.Find("Keypad_01").transform;
        AimAt(pad.Find("Button_4"));
        yield return new WaitForSecondsRealtime(.6f);
        AimAt(pad.Find("Button_3"));
        yield return new WaitForSecondsRealtime(.75f);
        Assert.AreEqual("----",LabelText("Keypad_01","Display"));
        yield return new WaitForSecondsRealtime(2.2f);
        Assert.AreEqual("3---",LabelText("Keypad_01","Display"));
        yield return Hold(pad.Find("Button_LIM"));
        yield return Hold(pad.Find("Button_3"));
        Assert.AreEqual("3---",LabelText("Keypad_01","Display"));
        yield return Hold(GameObject.Find("Abrir_Menu").transform);
        yield return Hold(GameObject.Find("Menu_Continuar").transform);
    }

    [UnityTest, Timeout(300000)]
    public IEnumerator ClassicCampaignByGaze()
    {
        yield return UninterruptedCampaignFromStartToVictoryByGazeOnly();
    }

    [UnityTest, Timeout(300000)]
    public IEnumerator UninterruptedCampaignFromStartToVictoryByGazeOnly()
    {
        var opening = FindComponent("ClassroomOpening");
        yield return Hold(GameObject.Find("Menu_Iniciar").transform);
        gaze.transform.rotation = Quaternion.identity;
        float timeout = Time.realtimeSinceStartup + 24f;
        while (!(bool)Get(opening, "WaitingForLight") && Time.realtimeSinceStartup < timeout)
            yield return null;
        Assert.IsTrue((bool)Get(opening, "WaitingForLight"));
        yield return Hold(GameObject.Find("Interruptor_Sala").transform);
        yield return new WaitForSeconds(1.1f);
        Assert.IsTrue((bool)Get(opening,"Complete"));
        Assert.That(gaze.transform.position.y, Is.InRange(1.5f,1.7f));
        yield return LookRoute("painel");
        yield return LookCode("Keypad_01","4362");
        yield return new WaitForSeconds(.9f);
        yield return LookRoute("entrada","lab_hub","lab_entrada","lab_puzzle");
        yield return Hold(GameObject.Find("Keyboard_LabPuzzle").transform);
        yield return new WaitForSeconds(.4f);
        yield return Hold(GameObject.Find("Pendrive_LAB").transform);
        yield return Hold(GameObject.Find("Entrada_USB").transform);
        yield return new WaitForSeconds(.6f);
        yield return Hold(GameObject.Find("Cartao_LAB").transform);
        Assert.AreEqual(1,Get(manager,"CollectedCards"));
        AssertNoPatrol();

        yield return LookRoute("lab_entrada","lab_hub","biblioteca_hub","biblioteca_entrada","biblioteca_puzzle");
        foreach (var name in new[]{"Java","Redes","Dados","IA"})
            yield return Hold(GameObject.Find("Livro_"+name).transform);
        yield return new WaitForSeconds(.6f);
        yield return Hold(GameObject.Find("Cartao_BIB").transform);
        Assert.AreEqual(2,Get(manager,"CollectedCards"));
        yield return LookRoute("biblioteca_entrada","biblioteca_hub","professor_hub","professor_entrada","professor_puzzle");
        yield return LookCode("Keypad_Professor","403");
        yield return Hold(GameObject.Find("Abrir_Gaveta_03").transform);
        yield return new WaitForSeconds(.6f);
        var lastCard = GameObject.Find("Cartao_PROF").transform;
        Capture("09_final_card.png", gaze.transform.position, lastCard.position);
        yield return Hold(lastCard);
        Assert.IsTrue((bool)Get(manager,"HasAllCards"));
        yield return LookRoute("professor_entrada","professor_hub","refeitorio_hub");
        if (classic)
        {
            yield return LookRoute("refeitorio_entrada","refeitorio_meio");
            Assert.That(LabelText("Micro","ProximoDestino"),Does.Contain("Dia 4"));
            yield return LookRoute("refeitorio_entrada","refeitorio_hub");
        }
        yield return LookRoute("hall");
        AssertNoPatrol();
        yield return new WaitForSecondsRealtime(7f);
        Assert.IsFalse((bool)Get(manager,"IsFinished"));
        yield return Hold(GameObject.Find("TerminalSaida").transform);
        yield return new WaitForSeconds(.9f);
        var confirmation = GameObject.Find("Confirmar_Fuga");
        yield return Hold(confirmation.transform);
        Assert.AreEqual("Ignore Raycast", LayerMask.LayerToName(confirmation.layer));
        Assert.IsTrue((bool)Get(manager,"HasWon"));
        AssertNoPatrol();
        Assert.IsNull(GameObject.Find("Confirmar_Fuga"));
        Debug.Log($"GAZE_ROUTE classic={classic} seconds={inputBudget:F1}");
        yield return new WaitForSeconds(3.55f);
        Assert.AreEqual(1,Get(FindComponent("CampusMenus"),"Records"));
        Capture("09_fuga.png",gaze.transform.position,GameObject.Find("CampaignOutcome").transform.position);
        yield return Hold(GameObject.Find("Reiniciar").transform);
        yield return null;
        AssertReset();
    }

    private IEnumerator LookRoute(params string[] nodes)
    {
        foreach (string id in nodes)
        {
            yield return Hold(GameObject.Find("Node_"+id).transform);
            Assert.AreEqual(id,Get(network,"CurrentNode"));
            Assert.IsFalse((bool)Get(manager,"IsFinished"),id);
            yield return new WaitForSeconds(.35f);
        }
    }

    private IEnumerator LookCode(string name, string digits)
    {
        var pad = GameObject.Find(name).transform;
        foreach (char digit in digits)
            yield return Hold(pad.Find("Button_"+digit));
        yield return Hold(pad.Find("Button_OK"));
        Assert.IsTrue(Solved(name),name);
        Debug.Log("QA_GAZE solved="+name);
    }

    [UnityTest]
    public IEnumerator WrongCodesPlayRadioAndPauseWithTheGame()
    {
        var radio = GameObject.Find("RadioProfessor").GetComponent<AudioSource>();
        var travel = GameObject.Find("TP").GetComponent<AudioSource>();
        var menu = FindComponent("CampusMenus");
        yield return Travel("painel");
        Assert.IsTrue(travel.isPlaying);
        Assert.AreEqual("Deslocamento",travel.clip.name);
        var keypad = GameObject.Find("Keypad_01").transform;
        var key = keypad.Find("Keypad").GetComponent<AudioSource>();
        yield return Click(keypad.Find("Button_8").gameObject);
        Assert.IsTrue(key.isPlaying);
        yield return new WaitForSeconds(.44f);
        yield return Click(keypad.Find("Button_LIM").gameObject);
        Assert.IsTrue(travel.isPlaying);
        for (int i = 1; i <= 4; i++)
        {
            yield return EnterCode("Keypad_01","8157");
            Assert.IsTrue(radio.isPlaying);
            Assert.AreEqual("ProfessorErro"+i,radio.clip.name);
            Assert.IsFalse(Solved("Keypad_01"));
            Assert.AreEqual("----",LabelText("Keypad_01","Display"));
            Assert.IsNotEmpty(ProfessorCaption());
            if (i == 1)
            {
                Assert.That(ProfessorCaption(), Does.Contain("Errado"));
                Assert.IsTrue(GameObject.Find("Denied").GetComponent<AudioSource>().isPlaying);
                yield return new WaitForSeconds(.26f);
                Call(menu,"OpenPause");
                int sample = radio.timeSamples;
                yield return new WaitForSecondsRealtime(.2f);
                Assert.IsFalse(radio.isPlaying);
                Assert.AreEqual(sample,radio.timeSamples);
                Call(menu,"Resume");
                Assert.IsTrue(radio.isPlaying);
            }
            gaze.transform.rotation = Quaternion.identity;
            yield return new WaitForSeconds(radio.clip.length + .61f);
            Assert.IsFalse(radio.isPlaying);
            Assert.IsEmpty(ProfessorCaption());
            if (i==2)
            {
                gaze.transform.rotation=Quaternion.Euler(-60,0,0);
                yield return new WaitForSeconds(1.55f);
                Assert.That(ProfessorCaption(),Does.Contain("Dicas"));
                Assert.IsFalse(radio.isPlaying);
                yield return new WaitForSeconds(3.1f);
                Assert.IsEmpty(ProfessorCaption());
            }
        }
        yield return EnterCode("Keypad_01","4362");
        yield return new WaitForSeconds(.86f);
        Assert.IsTrue(radio.isPlaying);
        Assert.AreEqual("ProfessorPorta",radio.clip.name);
        yield return new WaitForSeconds(radio.clip.length + .3f);
        yield return Travel("entrada","lab_hub");
        Assert.AreEqual("ProfessorVazio",radio.clip.name);
        Assert.IsTrue(radio.isPlaying);
    }

    [UnityTest]
    public IEnumerator CampaignRequiresDistinctCardsAndCompletesThroughGaze()
    {
        Assert.AreEqual(0,Get(manager,"CollectedCards"));
        Call(manager,"CollectCard");
        Assert.AreEqual(0,Get(manager,"CollectedCards"),"Anonymous legacy calls must not grant campaign cards.");
        Assert.IsFalse((bool)Call(manager,"TryCollectCard","unregistered"));
        Assert.That(LabelText("Micro","ProximoDestino"), Does.Contain("Laboratório"));
        Assert.That(LabelText("PuzzleClue","Clue"), Does.Contain("digitar?"));
        Assert.That(LabelText("PuzzleClue","OpcaoMonitor"), Does.Contain("MONITOR").And.Contain("8157"));
        Assert.That(LabelText("PuzzleClue","OpcaoTeclado"), Does.Contain("TECLADO").And.Contain("4362"));
        Capture("09_informatica.png",new Vector3(0,1.6f,1.1f),new Vector3(-2,1.7f,2.95f));
        Capture("09_cafe.png",new Vector3(7.5f,1.6f,22.5f),new Vector3(12.2f,1.04f,22.39f));
        Capture("09_consulta.png",new Vector3(7.5f,1.6f,22.5f),new Vector3(7.5f,1.05f,24f));
        Capture("09_cantina.png",new Vector3(7.5f,1.6f,22.5f),new Vector3(7.5f,1.54f,24.3f));
        Capture("09_escritorio.png",new Vector3(-5.5f,1.6f,20.5f),new Vector3(-5.6f,1.38f,22f));
        Capture("09_acervo.png",new Vector3(6.3f,1.6f,14f),new Vector3(6.65f,1.38f,16f));
        Capture("09_bancada.png",new Vector3(-6.5f,1.6f,9f),new Vector3(-6.66f,1.34f,10.75f));
        yield return Travel("painel");
        yield return EnterCode("Keypad_01","8157");
        Assert.IsFalse((bool)Get(Component("Door_01","DoorController"),"IsOpen"));
        yield return EnterCode("Keypad_01","4362");
        yield return new WaitForSeconds(.80f);
        yield return Travel("entrada");
        gaze.transform.rotation = Quaternion.identity;
        yield return new WaitForSeconds(.35f);
        Capture("09_noturno.png",gaze.transform.position,gaze.transform.position+Vector3.forward);
        yield return Travel("lab_hub","biblioteca_hub","professor_hub","refeitorio_hub","hall");
        yield return Click(GameObject.Find("TerminalSaida"));
        Assert.IsFalse((bool)Get(Component("Door_Exit_Proxy","DoorController"),"IsOpen"));
        yield return Travel("refeitorio_hub","professor_hub","biblioteca_hub","biblioteca_entrada","biblioteca_puzzle");
        var activities=FindComponent("CampusActivities");
        Assert.IsFalse(GameObject.Find("Keypad_Biblioteca").transform.Find("Button_1").gameObject.activeInHierarchy);
        Capture("09_lixeira.png",new Vector3(0,1.6f,15.3f),new Vector3(-1.19f,.6f,17.52f));
        var books = new[]{"Java","Redes","Dados","IA"}.Select(name => GameObject.Find("Livro_"+name)).ToArray();
        Color Cover(GameObject book)
        {
            var block=new MaterialPropertyBlock();
            book.GetComponent<Renderer>().GetPropertyBlock(block);
            return block.GetColor("_BaseColor");
        }
        var colors=books.Select(Cover).ToArray();
        Assert.AreEqual(4,colors.Distinct().Count());
        foreach (var book in books) AimAt(book.transform);
        gaze.transform.rotation=Quaternion.identity;
        Call(gaze,"RefreshFocus");
        CollectionAssert.AreEqual(colors,books.Select(Cover).ToArray(), "Leaving focus must restore every binding.");
        yield return Click(GameObject.Find("Livro_Java"));
        Assert.IsFalse(Solved("Keypad_Biblioteca"),"The library requires the laboratory card.");
        Assert.That((string)Get(activities,"Status"), Does.Contain("Falta"));
        Assert.AreEqual(0,Get(manager,"CollectedCards"));
        yield return Travel("biblioteca_entrada","biblioteca_hub","lab_hub","lab_entrada","lab_puzzle");

        var keyboard=GameObject.Find("Keyboard_LabPuzzle");
        yield return Click(keyboard);
        yield return new WaitForSeconds(.4f);
        Assert.IsNull(GameObject.Find("Lab_Debaixo_7"));
        Assert.NotNull(GameObject.Find("Pendrive_LAB"));
        Capture("09_lab_clues.png",new Vector3(-6.6f,1.54f,9.22f),new Vector3(-6.94f,1.17f,10.64f));
        Assert.IsFalse((bool)Get(Component("Cartao_LAB","VRKeycardTarget"),"IsAvailable"));
        Assert.IsFalse(GameObject.Find("Cartao_LAB").GetComponentsInChildren<Renderer>().Any(x=>x.enabled));
        int errors=(int)Get(activities,"Errors");
        yield return Click(GameObject.Find("Entrada_USB"));
        Assert.AreEqual(errors+1,Get(activities,"Errors"));
        Assert.IsFalse(Solved("Keypad_Lab"));
        yield return Click(GameObject.Find("Pendrive_LAB"));
        yield return MenuTestAccess.Click(gaze,"Abrir_Menu");
        yield return MenuTestAccess.Click(gaze,"Menu_PausaAjuda");
        yield return MenuTestAccess.Click(gaze,"Menu_AjudaVoltar");
        yield return MenuTestAccess.Click(gaze,"Menu_Continuar");
        Assert.IsTrue((bool)Get(activities,"HasDrive"));
        yield return Click(GameObject.Find("Entrada_USB"));
        Assert.IsTrue(Solved("Keypad_Lab"));
        yield return new WaitForSeconds(.53f);
        var card = GameObject.Find("Cartao_LAB");
        Assert.IsTrue(card.GetComponent<Collider>().enabled);
        var badge = card.GetComponentsInChildren<MonoBehaviour>().Single(x=>x.GetType().Name=="TextMeshPro");
        Assert.That((string)Get(badge,"text"), Does.Contain("LAB"));
        Assert.IsTrue(card.GetComponentsInChildren<Renderer>().All(x=>x.enabled));
        Assert.Greater(card.transform.position.y,GameObject.Find("Gaveta_Lab").transform.position.y+.10f);
        Assert.Greater(Vector3.Dot(card.transform.up,(gaze.transform.position-card.transform.position).normalized),.70f);
        Capture("09_cartao_lab.png",gaze.transform.position,card.transform.position+Vector3.up*.07f);
        yield return Click(GameObject.Find("Cartao_LAB"));
        Assert.IsFalse(card.GetComponentsInChildren<Renderer>(true).Any(x=>x.enabled));
        Assert.IsFalse(card.GetComponent<Collider>().enabled);
        Assert.AreEqual(1,Get(manager,"CollectedCards"));
        Assert.AreEqual("Suspense",Get(FindComponent("CampusLighting"),"CurrentMood").ToString());
        Assert.That(ProfessorCaption(),Does.Contain("Cartão 1/3").And.Contain("Biblioteca"));
        Assert.IsFalse((bool)Call(manager,"TryCollectCard","LAB"));
        Assert.That(LabelText("Micro","ProximoDestino"), Does.Contain("Biblioteca"));
        Assert.AreEqual("OK",LabelText("Leitor","Estado0"));
        Assert.IsFalse((bool)Call(Component("Cartao_LAB","KeycardCollectible"),"TryCollect"));
        Assert.AreEqual(1,Get(manager,"CollectedCards"));
        yield return Travel("lab_entrada","lab_hub");
        var labSpeaker = GameObject.Find("Interfone_Laboratorio").GetComponent<AudioSource>();
        Assert.IsTrue(labSpeaker.isPlaying);
        Assert.That(ProfessorCaption(), Does.Contain("faculdade"));
        gaze.transform.LookAt(labSpeaker.transform);
        yield return null;
        Capture("09_corredor.png", gaze.transform.position, labSpeaker.transform.position);
        yield return new WaitForSeconds(labSpeaker.clip.length + .6f);
        yield return Travel("lab_entrada","lab_hub");
        Assert.IsFalse(labSpeaker.isPlaying);
        Assert.That(ProfessorCaption(), Is.Empty);
        yield return Travel("biblioteca_hub","professor_hub","refeitorio_hub","hall");
        yield return Click(GameObject.Find("TerminalSaida"));
        Assert.IsFalse((bool)Get(Component("Door_Exit_Proxy","DoorController"),"IsOpen"));
        yield return Travel("refeitorio_hub","professor_hub","biblioteca_hub","biblioteca_entrada","biblioteca_puzzle");

        var desk = new Vector3(6.3f,1.27f,15.42f);
        gaze.transform.LookAt(desk);
        yield return new WaitForSeconds(.36f);
        Capture("09_livros.png",gaze.transform.position,desk);
        yield return Click(GameObject.Find("Livro_Java"));
        yield return Click(GameObject.Find("Livro_Java"));
        yield return Click(GameObject.Find("Livro_IA"));
        Assert.AreEqual(1,Get(activities,"BookCount"));
        Assert.That((string)Get(activities,"Status"),Does.Contain("Posição 2"));
        yield return MenuTestAccess.Click(gaze,"Abrir_Menu");
        yield return MenuTestAccess.Click(gaze,"Menu_Continuar");
        CollectionAssert.AreEqual(colors,books.Select(Cover).ToArray());
        Capture("09_ordem.png",gaze.transform.position,desk);
        yield return Click(GameObject.Find("Desfazer_Livro"));
        Assert.IsNull(GameObject.Find("Desfazer_Livro"));
        Assert.AreEqual(0,Get(activities,"BookCount"));
        Assert.IsFalse(Solved("Keypad_Biblioteca"));
        foreach (var name in new[]{"Java","Redes","Dados","IA"})
            yield return Click(GameObject.Find("Livro_"+name));
        yield return new WaitForSeconds(.4f);
        Capture("09_library_reward.png",new Vector3(6.3f,1.6f,14f),new Vector3(7.35f,1.40f,15.7f));
        yield return Click(GameObject.Find("Cartao_BIB"));
        Assert.That(LabelText("Micro","ProximoDestino"), Does.Contain("Sala do professor"));
        Assert.AreEqual("OK",LabelText("Leitor","Estado1"));
        Assert.AreEqual(2,Get(manager,"CollectedCards"));
        Assert.That(ProfessorCaption(),Does.Contain("Cartão 2/3").And.Contain("Sala do professor"));

        yield return Travel("biblioteca_entrada","biblioteca_hub");
        var librarySpeaker = GameObject.Find("Interfone_Biblioteca").GetComponent<AudioSource>();
        Assert.IsTrue(librarySpeaker.isPlaying);
        Assert.That(ProfessorCaption(), Does.Contain("Escolham"));
        gaze.transform.LookAt(librarySpeaker.transform);
        yield return null;
        Capture("09_corredor_biblioteca.png", gaze.transform.position, librarySpeaker.transform.position);
        yield return new WaitForSeconds(librarySpeaker.clip.length + .6f);
        yield return Travel("biblioteca_entrada","biblioteca_hub");
        Assert.IsFalse(librarySpeaker.isPlaying);
        Assert.That(ProfessorCaption(), Is.Empty);
        yield return Travel("professor_hub","refeitorio_hub","hall");
        yield return Click(GameObject.Find("TerminalSaida"));
        var exit=Component("Door_Exit_Proxy","DoorController");
        Assert.IsFalse((bool)Get(exit,"IsOpen"));
        Assert.That(LabelText("FeedbackTerminal","Text"),Is.EqualTo("Faltam cartões."));
        Assert.IsFalse((bool)Get(manager,"IsFinished"));
        yield return new WaitForSeconds(.35f);
        Assert.That(ReaderColor().r,Is.GreaterThan(ReaderColor().g));
        Assert.IsFalse(GameObject.Find("Confirmar_Fuga").transform.Find("Text").gameObject.activeInHierarchy);
        Capture("09_reader_denied.png",new Vector3(.1f,1.5f,28.1f),new Vector3(1.48f,1.14f,29.37f));
        yield return Click(GameObject.Find("Confirmar_Fuga"),false);
        yield return Travel("refeitorio_hub","professor_hub","professor_entrada","professor_puzzle");

        Assert.IsNull(GameObject.Find("Plano_Anti_IA_FINAL_v7"));
        yield return Click(GameObject.Find("Abrir_Gaveta_03"),false);
        Assert.That((string)Call(activities,"Hint",true),Does.Contain("403"));
        var keypadView=new Vector3(-5.25f,1.5f,22f);
        gaze.transform.LookAt(keypadView);
        yield return new WaitForSeconds(.36f);
        Capture("09_senha.png",gaze.transform.position,keypadView);
        yield return EnterCode("Keypad_Professor","430");
        Assert.IsFalse(Solved("Keypad_Professor"));
        yield return EnterCode("Keypad_Professor","403");
        Assert.IsTrue(Solved("Keypad_Professor"));
        Assert.NotNull(GameObject.Find("Plano_Anti_IA_FINAL_v7"));
        Assert.IsFalse(GameObject.Find("RadioProfessor").GetComponent<AudioSource>().isPlaying,
            "A solved code must stop the wrong-answer voice.");
        Assert.IsEmpty(ProfessorCaption());
        Assert.That(LabelText("Plano_Anti_IA_FINAL_v7","Text"),Does.Contain("esquerda"));
        Assert.That((string)Call(activities,"Hint",true),Does.Contain("03"));
        Capture("09_professor_file.png",new Vector3(-5.5f,1.6f,20.5f),new Vector3(-5.29f,1.58f,21.93f));
        var drawer=GameObject.Find("Abrir_Gaveta_03").transform.position;
        gaze.transform.LookAt(drawer+Vector3.up*.18f);
        yield return null;
        var labelBounds=GameObject.Find("Abrir_Gaveta_03").transform.Find("NumeroGaveta").GetComponent<Renderer>().bounds;
        Assert.That(labelBounds.size.y,Is.InRange(.03f,.085f),"The drawer ID must remain visible and fit on the handle.");
        Assert.That(labelBounds.size.x,Is.InRange(.055f,.29f));
        Capture("09_puxador.png",gaze.transform.position,drawer);
        yield return Click(GameObject.Find("Abrir_Gaveta_03"));
        yield return new WaitForSeconds(.4f);
        Assert.That((string)Call(activities,"Hint",false),Does.Contain("PROF"));
        Capture("09_gaveta.png",gaze.transform.position,GameObject.Find("Cartao_PROF").transform.position);
        yield return Click(GameObject.Find("Cartao_PROF"));
        Assert.That(LabelText("Micro","ProximoDestino"), Does.Contain("Saída do campus"));
        Assert.AreEqual("OK",LabelText("Leitor","Estado2"));
        Assert.AreEqual(3,Get(manager,"CollectedCards"));
        Assert.IsTrue((bool)Get(manager,"HasAllCards"));

        yield return Travel("professor_entrada","professor_hub","refeitorio_hub","hall");
        yield return Click(GameObject.Find("TerminalSaida"));
        yield return new WaitForSeconds(.85f);
        Assert.IsTrue((bool)Get(exit,"IsOpen"));
        Assert.IsTrue(GameObject.Find("Confirmar_Fuga").transform.Find("Text").gameObject.activeInHierarchy);
        Assert.IsFalse((bool)Get(manager,"IsFinished"),"Opening the terminal is not yet victory.");
        Assert.That(ReaderColor().g,Is.GreaterThan(ReaderColor().r));
        Capture("09_reader_granted.png",new Vector3(.1f,1.5f,28.1f),new Vector3(1.48f,1.14f,29.37f));
        Capture("09_exit_open.png",new Vector3(0,1.6f,28f),new Vector3(.18f,1.54f,31.2f));
        yield return Click(GameObject.Find("Confirmar_Fuga"));
        Assert.IsTrue((bool)Get(manager,"IsFinished"));
        Assert.IsTrue((bool)Get(manager,"HasWon"));
        var exitSpeaker = GameObject.Find("Interfone_Saida").GetComponent<AudioSource>();
        yield return new WaitForSeconds(1.25f);
        Assert.IsTrue(exitSpeaker.isPlaying);
        Assert.Greater(exitSpeaker.time, 1f);
        Assert.IsFalse((bool)Get(FindComponent("CampusSound"),"LoopsRunning"));
        AssertNoPatrol();
        Assert.IsFalse((bool)Get(Component("Node_refeitorio_hub","VRTeleportPoint"),"IsAvailable"));
        var end=FindComponent("CampusMenus");
        Assert.AreEqual(1,Get(end,"Records"));
        Assert.Greater((float)Get(end,"Elapsed"),0f);
        Assert.GreaterOrEqual((int)Get(end,"Mistakes"),5);
        string key=(string)Get(end,"RecordKey");
        float record=(float)Get(end,"Best");
        Assert.AreEqual(record, PlayerPrefs.GetFloat(key,-1));
        Call(manager,"Victory");
        Assert.AreEqual(1,Get(end,"Records"));
        Assert.IsNull(GameObject.Find("CampaignOutcome"));
        yield return new WaitForSeconds(2.45f);
        Assert.IsFalse(exitSpeaker.isPlaying);
        var panel=GameObject.Find("CampaignOutcome");
        Assert.NotNull(panel);
        Assert.IsNull(GameObject.Find("Confirmar_Fuga"),"The exit prompt must retire before showing the outcome.");
        Capture("09_victory.png",gaze.transform.position,panel.transform.position);
        yield return Click(GameObject.Find("Menu_Retornar"));
        yield return null;
        Assert.AreEqual(record, PlayerPrefs.GetFloat(key,-1));
        Assert.AreEqual("Home",Get(FindComponent("CampusMenus"),"CurrentPage").ToString());
        yield return null;
        AssertReset();
    }

    [UnityTest]
    public IEnumerator AmbienceFollowsTravelAndStopsForPause()
    {
        var sound = FindComponent("CampusSound");
        var effects = sound.transform;
        Assert.AreEqual("Lab",Get(sound,"CurrentArea").ToString());
        Assert.IsTrue((bool)Get(sound,"LoopsRunning"));
        Assert.AreEqual("VentilacaoLab",effects.Find("AmbienceA").GetComponent<AudioSource>().clip.name);
        yield return Travel("painel");
        yield return EnterCode("Keypad_01","4362");
        yield return new WaitForSeconds(.8f);
        yield return Travel("entrada","lab_hub","biblioteca_hub","biblioteca_entrada");
        Assert.AreEqual("Library",Get(sound,"CurrentArea").ToString());
        Assert.That(effects.GetComponentsInChildren<AudioSource>().Any(x=> x.clip?.name=="Biblioteca"),Is.True);
        var menu = FindComponent("CampusMenus");
        Call(menu,"OpenPause");
        yield return null;
        Assert.IsFalse((bool)Get(sound,"LoopsRunning"));
        Assert.That(effects.GetComponentsInChildren<AudioSource>().Where(x=>x.loop).All(x=>x.volume==0f),Is.True);
        Call(menu,"Resume");
        yield return null;
        Assert.IsTrue((bool)Get(sound,"LoopsRunning"));
        Assert.AreEqual("Library",Get(sound,"CurrentArea").ToString());
    }

    private static Color ReaderColor()
    {
        var terminal = GameObject.Find("TerminalSaida");
        var renderer = terminal.transform.Find("TerminalCardSlot").GetComponentInChildren<Renderer>();
        var properties = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(properties);
        return properties.GetColor("_BaseColor");
    }

    private static string ProfessorCaption()
    {
        return GameObject.Find("LegendaProfessor").GetComponentsInChildren<Component>()
            .Where(x=>x.GetType().FullName=="TMPro.TextMeshPro")
            .Select(x=>(string)Get(x,"text")).Single();
    }

    [UnityTest, Timeout(180000)]
    public IEnumerator ThreeEndingsKeepRecordAndStopClock()
    {
        for (int i=0;i<3;i++)
        {
            if (i!=0)
            {
                manager=FindComponent("GameManager");
                gaze=FindComponent("VRGazeInteractor");
                yield return MenuTestAccess.RestoreLight(gaze);
            }
            var menu=FindComponent("CampusMenus");
            var lights=FindComponent("CampusLighting");
            Call(lights,"SetReducedLightingChanges",i!=1);
            Call(menu,"OpenPause");
            float before=(float)Get(menu,"Elapsed");
            yield return new WaitForSecondsRealtime(.16f);
            Assert.AreEqual(before,Get(menu,"Elapsed"));
            Call(menu,"Resume");
            Assert.AreEqual(0,Get(menu,"Records"));
            foreach (string card in new[]{"LAB","BIB","PROF"})
                Assert.IsTrue((bool)Call(manager,"TryCollectCard",card));
            Call(Component("TerminalSaida","ExitTerminal"),"TryOpenExit");
            yield return new WaitForSeconds(.95f);
            Call(manager,"Victory");
            Call(manager,"Victory");
            Assert.AreEqual(1,Get(menu,"Records"));
            float end=(float)Get(menu,"Elapsed");
            Assert.IsTrue(GameObject.Find("Interfone_Saida").GetComponent<AudioSource>().isPlaying);
            yield return new WaitForSeconds(3.65f);
            Assert.AreEqual(end,Get(menu,"Elapsed"));
            Assert.IsFalse(GameObject.Find("Interfone_Saida").GetComponent<AudioSource>().isPlaying);
            yield return Click(GameObject.Find("Reiniciar"));
            yield return null;
            AssertReset();
            Assert.AreEqual(0,Get(FindComponent("CampusMenus"),"Records"));
        }
    }

    [UnityTest]
    public IEnumerator DefeatLocksGameplayAndGazeRestartClearsState()
    {
        Call(manager,"Victory");
        Assert.IsFalse((bool)Get(manager,"IsFinished"),"Early victory must fail.");
        Call(manager,"GameOver");
        yield return null;
        Assert.IsTrue((bool)Get(manager,"IsFinished"));
        Assert.IsFalse((bool)Get(manager,"HasWon"));
        Assert.IsNull(GameObject.Find("Confirmar_Fuga"));
        Assert.IsFalse((bool)Get(Component("Node_painel","VRTeleportPoint"),"IsAvailable"));
        Capture("09_derrota.png",gaze.transform.position,GameObject.Find("CampaignOutcome").transform.position);
        yield return Click(GameObject.Find("Reiniciar"));
        yield return null;
        AssertReset();
    }

    private void AssertReset()
    {
        var resetManager=FindComponent("GameManager");
        Assert.AreNotSame(manager,resetManager);
        Assert.AreEqual(0,Get(resetManager,"CollectedCards"));
        Assert.IsFalse((bool)Get(resetManager,"IsFinished"));
        Assert.AreEqual("start",Get(FindComponent("TeleportNetwork"),"CurrentNode"));
        Assert.IsFalse((bool)Get(Component("Door_01","DoorController"),"IsOpen"));
        Assert.IsFalse((bool)Get(Component("Door_Exit_Proxy","DoorController"),"IsOpen"));
        Assert.IsFalse(Solved("Keypad_Lab"));
        Assert.AreEqual(0,Get(FindComponent("CampusActivities"),"BookCount"));
        Assert.AreEqual(0,Get(FindComponent("CampusActivities"),"Errors"));
        Assert.IsFalse((bool)Get(FindComponent("CampusActivities"),"HasDrive"));
        AssertNoPatrol();
    }

    [UnityTest]
    public IEnumerator PauseClearsNotificationsAndReusesInterfaceForFiftyCycles()
    {
        var menu = FindComponent("CampusMenus");
        var sound = FindComponent("CampusSound");

        yield return Travel("painel");
        yield return EnterCode("Keypad_01", "4362");
        yield return new WaitForSeconds(.8f);
        yield return Travel("entrada", "lab_hub", "lab_entrada", "lab_puzzle");
        Assert.IsTrue((bool)Call(manager, "TryCollectCard", "LAB"));
        var caption = GameObject.Find("LegendaProfessor").GetComponents<MonoBehaviour>()
            .Single(x => x.GetType().Name == "TextMeshPro");
        Assert.That(Get(caption, "text"), Is.Not.Empty);
        var status = GameObject.Find("Status").GetComponents<MonoBehaviour>()
            .Single(x => x.GetType().Name == "TextMeshPro");

        var panel = GameObject.Find("CampusMenuSurface");
        var controls = panel.GetComponentsInChildren<Transform>(true).Length;
        int pauseCount = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include)
            .Count(x => x.GetType().Name == "VRActionTarget" && x.name == "Abrir_Menu");
        Assert.AreEqual(1, pauseCount);
        var pause = GameObject.Find("Abrir_Menu").transform;
        gaze.transform.LookAt(pause);
        // Wait for the Cardboard ring to settle after the instantaneous camera turn.
        yield return new WaitForSecondsRealtime(.45f);
        Assert.AreEqual("Abrir_Menu", ((MonoBehaviour)Get(gaze, "Focused")).name);
        Assert.That(Get(status, "text"), Is.Empty, "Pause should never be copied to the wall.");
        var ring = FindComponent("ReticleFeedback").GetComponent<Renderer>();
        var block = new MaterialPropertyBlock();
        ring.GetPropertyBlock(block);
        float radius = block.GetFloat("_OuterDiameter") / block.GetFloat("_DistanceInMeters");
        Assert.That(radius, Is.InRange(.005f, .0121f), "The focus ring should stay smaller than the pause label.");
        Capture("09_olhar_baixo.png", gaze.transform.position, pause.position);
        for (int cycle = 0; cycle < 50; cycle++)
        {
            yield return MenuTestAccess.Click(gaze, "Abrir_Menu");
            Assert.AreEqual("Pause", Get(menu, "CurrentPage").ToString());
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsFalse((bool)Get(sound, "LoopsRunning"));
            Assert.IsFalse(caption.GetComponent<Renderer>().enabled);
            if (cycle == 0)
                Capture("09_pause_during_caption.png", gaze.transform.position, panel.transform.position);
            yield return MenuTestAccess.Click(gaze, "Menu_Continuar");
            if (cycle == 0)
                Capture("09_resume_after_caption.png", gaze.transform.position, caption.transform.position);
            Assert.AreEqual("Playing", Get(menu, "CurrentPage").ToString());
            Assert.That(Get(caption, "text"), Is.Empty, "A caption already interrupted by pause must not reappear.");
            Assert.That(Get(status, "text"), Is.Empty, "The gaze HUD must clear the previous menu prompt on resume.");
            Assert.AreEqual(1f, Time.timeScale);
        }

        Assert.AreEqual(controls, panel.GetComponentsInChildren<Transform>(true).Length);
        Assert.AreEqual(pauseCount, Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include)
            .Count(x => x.GetType().Name == "VRActionTarget" && x.name == "Abrir_Menu"));
        Assert.AreEqual("lab_puzzle", Get(network, "CurrentNode"));
        Assert.AreEqual(1, Get(manager, "CollectedCards"));
        yield return MenuTestAccess.Click(gaze, "Abrir_Menu");
        yield return MenuTestAccess.Click(gaze, "Menu_Reiniciar");
        yield return null;
        Assert.AreEqual("Home", Get(FindComponent("CampusMenus"), "CurrentPage").ToString());
        Assert.AreEqual(0, Get(FindComponent("GameManager"), "CollectedCards"));
    }

    [UnityTest]
    public IEnumerator PausePreservesKeypadInputAndFreezesOpeningDoor()
    {
        yield return Travel("painel");
        var keypad = GameObject.Find("Keypad_01");
        yield return Click(keypad.transform.Find("Button_4").gameObject);
        yield return Click(keypad.transform.Find("Button_3").gameObject);
        yield return MenuTestAccess.Click(gaze, "Abrir_Menu");
        var two = keypad.transform.Find("Button_2").GetComponents<MonoBehaviour>()
            .Single(x => x.GetType().Name == "VRKeypadTarget");
        Assert.IsFalse((bool)Get(two, "IsAvailable"));
        yield return MenuTestAccess.Click(gaze, "Menu_Continuar");
        yield return EnterCode("Keypad_01", "62");

        var door = GameObject.Find("Door_01").GetComponents<MonoBehaviour>()
            .Single(x => x.GetType().Name == "DoorController");
        Assert.IsFalse((bool)Get(door, "IsOpen"));
        yield return MenuTestAccess.Click(gaze, "Abrir_Menu");
        Assert.IsFalse((bool)Get(door, "IsOpen"));
        yield return new WaitForSecondsRealtime(.8f);
        Assert.IsFalse((bool)Get(door, "IsOpen"), "The opening animation must wait while the game is paused.");
        yield return MenuTestAccess.Click(gaze, "Menu_Continuar");
        yield return new WaitForSeconds(.8f);
        Assert.IsTrue((bool)Get(door, "IsOpen"));
        yield return Travel("entrada");
    }

    private static void AssertNoPatrol()
    {
        var agents = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include)
            .Where(x => x != null && (x.GetType().Name == "CampusProfessor" ||
                x.GetType().Name == "ProfessorChaseSimple" || x.GetType().Name == "ProfessorGait"));
        Assert.IsEmpty(agents, "The campaign must not contain a physical pursuer.");
        Assert.IsNull(GameObject.Find("Professor_Proxy"));
        Assert.IsFalse(GameObject.Find("Pulso").GetComponent<AudioSource>().isPlaying);
        Assert.IsFalse(GameObject.Find("Pursuit").GetComponent<AudioSource>().isPlaying);
    }

    [UnityTest]
    public IEnumerator CampusSoundsRespectSeedAndPause()
    {
        var night = FindComponent("CampusAtmosphere");
        var cue = night.GetType().GetMethod("Cue");
        string[] route = { "entrada", "lab_entrada", "biblioteca_hub", "professor_hub", "hall" };
        int[] Sequence(int seed) => route.Select(id=>(int)cue.Invoke(null,new object[]{seed,id,1})).ToArray();
        CollectionAssert.AreEqual(Sequence(1204),Sequence((int)Get(night,"Seed")));
        CollectionAssert.AreNotEqual(Sequence(1204),Sequence(1205));
        var menus = FindComponent("CampusMenus");
        gaze.transform.rotation = Quaternion.identity;
        Call(menus,"OpenPause");
        Call(night,"Arrive","lab_entrada");
        yield return null;
        Assert.AreEqual(0,Get(night,"Played"));
        Call(menus,"Resume");
        yield return null;
        yield return null;
        Assert.AreEqual(1,Get(night,"Played"));
        Assert.AreEqual("Rele",Get(night,"LastCue"));
        Call(night,"Arrive","hall");
        yield return null;
        Assert.AreEqual(1,Get(night,"Played"));
        AssertNoPatrol();
    }

    [UnityTest,Timeout(320000)]
    public IEnumerator SixtySecondsSafeAfterEachPickup()
    {
        yield return Travel("painel");
        yield return EnterCode("Keypad_01","4362");
        yield return new WaitForSeconds(.82f);
        yield return Travel("entrada","lab_hub","lab_entrada","lab_puzzle");
        yield return Click(GameObject.Find("Keyboard_LabPuzzle"));
        yield return new WaitForSeconds(.4f);
        yield return Click(GameObject.Find("Pendrive_LAB"));
        yield return Click(GameObject.Find("Entrada_USB"));
        yield return new WaitForSeconds(.55f);
        yield return Click(GameObject.Find("Cartao_LAB"));
        yield return Travel("lab_entrada","lab_hub");
        yield return SafeWait(1);
        yield return Travel("biblioteca_hub","biblioteca_entrada","biblioteca_puzzle");
        foreach (string name in new[]{"Java","Redes","Dados","IA"})
            yield return Click(GameObject.Find("Livro_"+name));
        yield return new WaitForSeconds(.55f);
        yield return Click(GameObject.Find("Cartao_BIB"));
        yield return Travel("biblioteca_entrada","biblioteca_hub");
        yield return SafeWait(2);
        yield return Travel("professor_hub","professor_entrada","professor_puzzle");
        yield return EnterCode("Keypad_Professor","403");
        yield return Click(GameObject.Find("Abrir_Gaveta_03"));
        yield return new WaitForSeconds(.55f);
        yield return Click(GameObject.Find("Cartao_PROF"));
        yield return Travel("professor_entrada","professor_hub");
        yield return SafeWait(3);
    }

    private IEnumerator SafeWait(int cards)
    {
        gaze.transform.rotation=Quaternion.identity;
        var origin=gaze.transform.position;
        for (int second=0;second<60;second++)
        {
            yield return new WaitForSecondsRealtime(1);
            AssertNoPatrol();
            Assert.AreEqual(origin,gaze.transform.position);
            Assert.AreEqual(cards,Get(manager,"CollectedCards"));
            Assert.IsFalse((bool)Get(manager,"IsFinished"));
            Assert.AreNotEqual("Alert",Get(FindComponent("CampusLighting"),"CurrentMood").ToString());
        }
        Debug.Log("QA_SAFE 60s cards="+cards);
    }

    [UnityTest]
    public IEnumerator GraphicsChoicesLeaveFlashlightAndGazeAvailable()
    {
        string key="EscapeFaculdade.Economy";
        int old=PlayerPrefs.GetInt(key,-1);
        try
        {
            var menu=FindComponent("CampusMenus");
            for (int i=0;i<2;i++)
            {
                yield return MenuTestAccess.Click(gaze,"Abrir_Menu");
                yield return MenuTestAccess.Click(gaze,"Menu_PausaOpcoes");
                bool current=(bool)Get(menu,"Economy");
                yield return MenuTestAccess.Click(gaze,"Menu_Qualidade");
                Assert.AreEqual(!current,Get(menu,"Economy"));
                Assert.AreEqual(!current,Get(FindComponent("ClassroomOpening"),"Economy"));
                gaze.transform.rotation=Quaternion.identity;
                yield return null;
                Capture("09_opcoes_"+i+".png",gaze.transform.position,gaze.transform.position+Vector3.forward);
                yield return MenuTestAccess.Click(gaze,"Menu_OpcoesVoltar");
                yield return MenuTestAccess.Click(gaze,"Menu_Continuar");
                yield return Travel("painel","start");
            }
        }
        finally
        {
            if (old<0) PlayerPrefs.DeleteKey(key);
            else PlayerPrefs.SetInt(key,old);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator FirstCardLeavesCorridorClearEvenWhenStationary()
    {
        yield return Travel("painel");
        yield return EnterCode("Keypad_01","4362");
        yield return new WaitForSeconds(.8f);
        yield return Travel("entrada","lab_hub","lab_entrada","lab_puzzle");
        Assert.IsTrue((bool)Call(manager,"TryCollectCard","LAB"));
        yield return Travel("lab_entrada","lab_hub","biblioteca_hub","professor_hub","refeitorio_hub");
        gaze.transform.rotation = Quaternion.identity;
        // Exceed the old arrival grace and warning windows without aiming at a TP.
        for (int i = 0; i < 16; i++)
        {
            yield return new WaitForSeconds(1f);
            AssertNoPatrol();
            Assert.AreEqual("refeitorio_hub",Get(network,"CurrentNode"));
            Assert.IsFalse((bool)Get(manager,"IsFinished"));
            Assert.AreEqual("Suspense",Get(FindComponent("CampusLighting"),"CurrentMood").ToString());
        }
        Capture("09_corredor_livre.png", gaze.transform.position, gaze.transform.position + Vector3.forward);
        yield return LookRoute("hall","refeitorio_hub");
        AssertNoPatrol();
    }

    [UnityTest]
    public IEnumerator ComfortAndAlertKeepStableNavigationAndBakedLighting()
    {
        const string preference="EscapeFaculdade.ReduceLightingChanges";
        bool stored=PlayerPrefs.HasKey(preference);
        int previous=PlayerPrefs.GetInt(preference,1);
        try
        {
            var lighting=FindComponent("CampusLighting");
            Assert.AreEqual("Normal",Get(lighting,"CurrentMood").ToString());
            Assert.That(LightmapSettings.lightmaps.Length,Is.GreaterThan(0),"The campaign must load its baked lightmaps.");
            yield return Travel("painel");
            bool reduced=(bool)Get(lighting,"ReduceLightingChanges");
            yield return MenuTestAccess.Click(gaze,"Abrir_Menu");
            yield return MenuTestAccess.Click(gaze,"Menu_PausaOpcoes");
            yield return MenuTestAccess.Click(gaze,"Menu_AlternarLuz");
            yield return MenuTestAccess.Click(gaze,"Menu_OpcoesVoltar");
            yield return MenuTestAccess.Click(gaze,"Menu_Continuar");
            Assert.AreEqual(!reduced,Get(lighting,"ReduceLightingChanges"));
            var fill=GameObject.Find("Luz_Fill").GetComponent<Light>();
            var guide=GameObject.Find("Luz_Guia_Hall").GetComponent<Light>();
            float normal=fill.intensity;
            var orientation=gaze.transform.rotation;
            Call(lighting,"SetAlert");
            yield return new WaitForSecondsRealtime(1.6f);
            Assert.AreEqual("Alert",Get(lighting,"CurrentMood").ToString());
            Assert.That(fill.intensity,Is.GreaterThan(.18f).And.LessThan(normal-.06f));
            Assert.That(guide.intensity,Is.GreaterThan(.68f));
            Assert.That(Quaternion.Angle(orientation,gaze.transform.rotation),Is.LessThan(.001f));
            Assert.AreEqual(LightShadows.None,fill.shadows);
            Assert.AreEqual(LightShadows.None,guide.shadows);
            yield return Travel("start");
        }
        finally
        {
            if (stored) PlayerPrefs.SetInt(preference,previous);
            else PlayerPrefs.DeleteKey(preference);
        }
    }

    private IEnumerator Travel(params string[] route)
    {
        foreach (string id in route)
        {
            yield return Click(GameObject.Find("Node_"+id));
            Assert.AreEqual(id,Get(network,"CurrentNode"));
        }
    }

    private IEnumerator EnterCode(string name,string digits)
    {
        var panel=GameObject.Find(name).transform;
        foreach (char digit in digits)
            yield return Click(panel.Find("Button_"+digit).gameObject);
        yield return Click(panel.Find("Button_OK").gameObject);
    }

    private IEnumerator Click(GameObject target,bool expected=true)
    {
        Assert.NotNull(target);
        var collider=target.GetComponent<Collider>();
        if (collider==null) collider=target.GetComponentInChildren<Collider>();
        Assert.NotNull(collider,"Missing collider "+target.name);
        Physics.SyncTransforms();
        gaze.transform.LookAt(collider.bounds.center);
        Call(gaze,"RefreshFocus");
        if (expected)
            Assert.That((Get(gaze,"Focused") as MonoBehaviour)?.gameObject,Is.SameAs(target),
                "Ray did not focus "+target.name+" from " + gaze.transform.position);
        Assert.AreEqual(expected,Call(gaze,"TryConfirm"),"Unexpected result for "+target.name);
        yield return null;
    }

    private static void Capture(string file,Vector3 position,Vector3 lookAt)
    {
        string prefix=System.Environment.GetEnvironmentVariable("ESCAPE_TEST_EVIDENCE_PREFIX") ?? "09";
        VerticalSliceTests.Capture(file.Replace("09_",prefix+"_"),position,lookAt);
    }

    private static bool Solved(string name) => (bool)Get(Component(name,"KeypadController"),"IsSolved");
    private static string LabelText(string parent,string child) =>
        (string)Get(GameObject.Find(parent).transform.Find(child).GetComponents<MonoBehaviour>()
            .Single(x=>x.GetType().Name=="TextMeshPro"),"text");
    private static MonoBehaviour Component(string name,string type) =>
        GameObject.Find(name).GetComponents<MonoBehaviour>().Single(x=>x.GetType().Name==type);
    private static MonoBehaviour FindComponent(string type) =>
        Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude).Single(x=>x.GetType().Name==type);
    private static object Get(object target,string name) => target.GetType().GetProperty(name).GetValue(target);
    private static object Call(object target,string name,params object[] values) =>
        target.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.Public).Invoke(target,values);
}
