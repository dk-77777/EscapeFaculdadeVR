using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public static class MenuTestAccess
{
    public static IEnumerator DismissIntro(MonoBehaviour gaze)
    {
        if (GameObject.Find("Menu_Iniciar")==null) yield break;
        yield return Click(gaze,"Menu_Iniciar");
        yield return RestoreLight(gaze);
    }

    public static IEnumerator RestoreLight(MonoBehaviour gaze)
    {
        var opening = Find("ClassroomOpening");
        float deadline = Time.realtimeSinceStartup + 24f;
        while (!(bool)Read(opening, "WaitingForLight") && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.IsTrue((bool)Read(opening, "WaitingForLight"));
        yield return Click(gaze, "Interruptor_Sala");
        yield return new WaitForSeconds(1.1f);
        Assert.IsTrue((bool)Read(opening, "Complete"));
    }

    public static IEnumerator Click(MonoBehaviour gaze,string name)
    {
        var obj=GameObject.Find(name);
        Assert.NotNull(obj,name);
        var collider=obj.GetComponent<Collider>();
        Assert.That(collider!=null && collider.enabled,Is.True,name);
        Physics.SyncTransforms();
        gaze.transform.LookAt(collider.bounds.center);
        Invoke(gaze,"RefreshFocus");
        var current=(MonoBehaviour)Read(gaze,"Focused");
        Assert.That(current!=null && current.gameObject==obj,Is.True,
            "Ray focused "+(current!=null ? current.name : "empty space")+" instead of "+name);
        Assert.IsTrue((bool)Invoke(gaze,"TryConfirm"),name);
        yield return null;
    }

    public static MonoBehaviour Find(string type) =>
        Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude).Single(x=>x.GetType().Name==type);

    public static object Invoke(object target,string method,params object[] values) =>
        target.GetType().GetMethod(method).Invoke(target,values);

    public static object Read(object target,string field) => target.GetType().GetProperty(field).GetValue(target);
}

[PrebuildSetup(typeof(ProductionTestScenes))]
[PostBuildCleanup(typeof(ProductionTestScenes))]
public class CampusMenusTests
{
    [UnityTest]
    public IEnumerator MenuHelpSettingsCreditsPauseAndRestartWorkThroughGaze()
    {
        const string audioKey="EscapeFaculdade.VolumePercent";
        const string comfortKey="EscapeFaculdade.ReduceLightingChanges";
        bool audioSaved=PlayerPrefs.HasKey(audioKey);
        bool comfortSaved=PlayerPrefs.HasKey(comfortKey);
        int previousVolume=PlayerPrefs.GetInt(audioKey,80);
        int previousComfort=PlayerPrefs.GetInt(comfortKey,1);
        float volumeBefore=AudioListener.volume;
        try
        {
            yield return SceneManager.LoadSceneAsync("Game");
            yield return null;
            var gaze=MenuTestAccess.Find("VRGazeInteractor");
            var menu=MenuTestAccess.Find("CampusMenus");
            var manager=MenuTestAccess.Find("GameManager");
            AssertPage(menu,"Home");
            Assert.IsTrue((bool)MenuTestAccess.Read(manager,"IsGameplaySuspended"));
            Assert.AreEqual(0,Time.timeScale);
            Capture(gaze,"11_menu_home.png");
            yield return MenuTestAccess.Click(gaze,"Menu_Ajuda");
            AssertPage(menu,"Controls");
            Capture(gaze,"11_menu_controls.png");
            yield return MenuTestAccess.Click(gaze,"Menu_AjudaVoltar");
            yield return MenuTestAccess.Click(gaze,"Menu_Opcoes");
            AssertPage(menu,"Options");
            int before=(int)MenuTestAccess.Read(menu,"VolumePercent");
            yield return MenuTestAccess.Click(gaze,before>0 ? "Menu_VolumeMenos" : "Menu_VolumeMais");
            Assert.AreEqual(before>0 ? Mathf.Max(0,before-20) : 20,MenuTestAccess.Read(menu,"VolumePercent"));
            var lighting=MenuTestAccess.Find("CampusLighting");
            bool reduced=(bool)MenuTestAccess.Read(lighting,"ReduceLightingChanges");
            yield return MenuTestAccess.Click(gaze,"Menu_AlternarLuz");
            Assert.AreEqual(!reduced,MenuTestAccess.Read(lighting,"ReduceLightingChanges"));
            Capture(gaze,"11_menu_options.png");
            yield return MenuTestAccess.Click(gaze,"Menu_OpcoesVoltar");
            yield return MenuTestAccess.Click(gaze,"Menu_Creditos");
            AssertPage(menu,"Credits");
            yield return MenuTestAccess.Click(gaze,"Menu_CreditosVoltar");

            yield return MenuTestAccess.Click(gaze,"Menu_Iniciar");
            yield return MenuTestAccess.RestoreLight(gaze);
            AssertPage(menu,"Playing");
            Assert.AreEqual(1f,Time.timeScale);
            Assert.That((string)MenuTestAccess.Read(menu,"CurrentObjective"),Does.Contain("Cartões: 0/3"));

            yield return MenuTestAccess.Click(gaze,"Node_painel");
            yield return MenuTestAccess.Click(gaze,"Abrir_Menu");
            AssertPage(menu,"Pause");
            MenuTestAccess.Invoke(manager,"GameOver");
            Assert.IsFalse((bool)MenuTestAccess.Read(manager,"IsFinished"),"Pause must prevent capture.");
            Capture(gaze,"11_menu_pause.png");
            yield return MenuTestAccess.Click(gaze,"Menu_PausaOpcoes");
            yield return MenuTestAccess.Click(gaze,"Menu_OpcoesVoltar");
            AssertPage(menu,"Pause");
            yield return MenuTestAccess.Click(gaze,"Menu_Continuar");
            AssertPage(menu,"Playing");
            Assert.AreEqual("painel",MenuTestAccess.Read(MenuTestAccess.Find("TeleportNetwork"),"CurrentNode"));
            for (int cycle=0;cycle<3;cycle++)
            {
                yield return MenuTestAccess.Click(gaze,"Abrir_Menu");
                AssertPage(menu,"Pause");
                Assert.AreEqual(1,Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include)
                    .Count(x=>x.GetType().Name=="VRActionTarget" && x.name=="Abrir_Menu"),
                    "Reopening pause must reuse one control.");
                yield return MenuTestAccess.Click(gaze,"Menu_Continuar");
                AssertPage(menu,"Playing");
            }
            yield return MenuTestAccess.Click(gaze,"Abrir_Menu");
            yield return MenuTestAccess.Click(gaze,"Menu_Reiniciar");
            yield return null;
            AssertPage(MenuTestAccess.Find("CampusMenus"),"Home");
            Assert.AreEqual("start",MenuTestAccess.Read(MenuTestAccess.Find("TeleportNetwork"),"CurrentNode"));
        }
        finally
        {
            if (audioSaved) PlayerPrefs.SetInt(audioKey,previousVolume);
            else PlayerPrefs.DeleteKey(audioKey);
            if (comfortSaved) PlayerPrefs.SetInt(comfortKey,previousComfort);
            else PlayerPrefs.DeleteKey(comfortKey);
            AudioListener.volume=volumeBefore;
        }
    }

    private static void Capture(MonoBehaviour gaze,string file)
    {
        var board=GameObject.Find("CampusMenuSurface").transform;
        string prefix = System.Environment.GetEnvironmentVariable("ESCAPE_TEST_EVIDENCE_PREFIX") ?? "11";
        VerticalSliceTests.Capture(file.Replace("11_",prefix+"_"),gaze.transform.position,board.position);
    }

    private static void AssertPage(MonoBehaviour menu,string expected) =>
        Assert.AreEqual(expected,MenuTestAccess.Read(menu,"CurrentPage").ToString());
}
