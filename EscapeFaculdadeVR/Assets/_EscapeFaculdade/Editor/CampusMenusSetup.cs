using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;

namespace EscapeFaculdade.EditorTools
{
    public static class CampusMenusSetup
    {
        private const string AssetFolder="Assets/_EscapeFaculdade/Art/UI";
        private static Material plate;
        private static Material primary;
        private static Material secondary;
        private static Material signal;
        private static readonly Color Ink=new Color(.992f,.971f,.912f);
        private static readonly Color Hint=new Color(.80f,.88f,.91f);
        private static TMP_FontAsset uiFont;

        public static void Run()
        {
            var scene=EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath,OpenSceneMode.Single);
            var root=scene.GetRootGameObjects().Single(x=>x.name=="_EscapeFaculdade").transform;
            var ui=root.Find("UI");
            if (ui.GetComponent<CampusMenus>()!=null)
                throw new InvalidOperationException("Menu already configured. Refusing to duplicate the interface.");

            var manager=root.GetComponentInChildren<GameManager>();
            var gaze=root.GetComponentInChildren<VRGazeInteractor>();
            var lights=root.GetComponentInChildren<CampusLighting>();
            var network=root.GetComponentInChildren<TeleportNetwork>();
            var door=root.GetComponentsInChildren<DoorController>().Single(x=>x.name=="Door_01");
            uiFont=root.GetComponentsInChildren<TextMeshPro>(true).First(x=>x.name=="Clue").font;
            Directory.CreateDirectory(AssetFolder);
            AssetDatabase.Refresh();
            plate=Flat("PainelAcademico",new Color(.048f,.078f,.093f));
            primary=Flat("AcaoPrincipal",new Color(.11f,.34f,.50f));
            secondary=Flat("AcaoSecundaria",new Color(.13f,.20f,.23f));
            signal=Flat("FaixaSinal",new Color(.69f,.14f,.18f));

            var menus=ui.gameObject.AddComponent<CampusMenus>();
            var surface=Group("CampusMenuSurface",ui);
            surface.position=new Vector3(0,1.62f,.42f);
            var home=Panel(surface,"MenuInicial","Escape Faculdade", "Depois da última aula, a porta continua trancada.");
            Button(home,"Menu_Iniciar","Iniciar",new Vector3(0,-.10f,-.036f),.72f,menus.Begin,true);
            Button(home,"Menu_Ajuda","Controles",new Vector3(-.48f,-.39f,-.036f),.42f,menus.OpenControls);
            Button(home,"Menu_Opcoes","Opções",new Vector3(0,-.39f,-.036f),.42f,menus.OpenOptions);
            Button(home,"Menu_Creditos","Créditos",new Vector3(.48f,-.39f,-.036f),.42f,menus.OpenCredits);

            var intro=Panel(surface,"MenuIntroducao","A porta trancou",
                "O professor quer saber se vocês aprenderam a matéria ou só entregaram o trabalho com IA.\nEncontre uma forma de sair.");
            Label(intro,"FalaProfessor","“Mostrem o que aprenderam.”",new Vector3(0,-.13f,-.038f),1.37f,.16f,1.18f,Hint);
            Button(intro,"Menu_Entendi","Entrar na sala",new Vector3(0,-.37f,-.036f),.77f,menus.FinishIntro,true);

            var controls=Panel(surface,"MenuControles","Controles",
                "Olhe para o alvo e pressione o botão do visor ou toque na tela para confirmar.\nAponte para o disco no chão para se mover.");
            Label(controls,"AjudaMovimento","O cenário muda de posição. Você controla para onde olha.",new Vector3(0,-.15f,-.038f),1.47f,.16f,.94f,Hint);
            Button(controls,"Menu_AjudaVoltar","Voltar",new Vector3(0,-.38f,-.036f),.69f,menus.Back,true);

            var pause=Panel(surface,"MenuPausa","Jogo pausado","Retome a investigação ou ajuste os controles.");
            Button(pause,"Menu_Continuar","Continuar",new Vector3(0,-.015f,-.036f),.72f,menus.Resume,true);
            Button(pause,"Menu_PausaAjuda","Controles",new Vector3(-.51f,-.29f,-.036f),.49f,menus.OpenControls);
            Button(pause,"Menu_PausaOpcoes","Opções",new Vector3(0,-.29f,-.036f),.43f,menus.OpenOptions);
            Button(pause,"Menu_Reiniciar","Reiniciar",new Vector3(.51f,-.29f,-.036f),.49f,menus.Restart);

            var options=Panel(surface,"MenuOpcoes","Áudio e conforto",string.Empty);
            var settingsText=Label(options,"MenuPreferencias","Volume: 80%\nVariação de luz: reduzida",
                new Vector3(0,.145f,-.038f),1.40f,.27f,1.35f,Ink);
            Button(options,"Menu_VolumeMenos","Menos volume",new Vector3(-.39f,-.12f,-.036f),.64f,menus.LowerVolume);
            Button(options,"Menu_VolumeMais","Mais volume",new Vector3(.39f,-.12f,-.036f),.64f,menus.RaiseVolume);
            Button(options,"Menu_AlternarLuz","Alternar conforto",new Vector3(-.39f,-.39f,-.036f),.70f,menus.ToggleLightComfort);
            Button(options,"Menu_OpcoesVoltar","Voltar",new Vector3(.39f,-.39f,-.036f),.61f,menus.Back,true);

            var credits=Panel(surface,"MenuCreditos","Créditos",
                "Escape Faculdade VR\nProjeto acadêmico de escape room.\nAmbientes inspirados nos vídeos do campus.\nMotor Unity · Google Cardboard XR.");
            Button(credits,"Menu_CreditosVoltar","Voltar",new Vector3(0,-.42f,-.036f),.69f,menus.Back,true);
            ImproveTypography(surface);

            var pauseControl=Button(ui,"Abrir_Menu","II",new Vector3(1.08f,1.98f,.35f),.24f,menus.OpenPause,false,.15f);
            var guide=Group("OrientacaoLocal",ui);
            guide.position=new Vector3(-.65f,2.10f,.40f);
            PanelBody("PlacaObjetivo",guide,new Vector3(0,.005f,0),new Vector3(.93f,.235f,.025f),plate);
            var objective=Label(guide,"Objetivo","Abra a porta da sala\nCartões: 0/3",new Vector3(0,.006f,-.017f),.88f,.182f,.84f,Ink);
            var caption=Label(guide,"LegendaProfessor",string.Empty,new Vector3(.55f,-.33f,-.013f),1.72f,.28f,1.34f,Ink);
            caption.outlineWidth=.18f;
            caption.outlineColor=new Color32(8,17,22,255);

            var config=new SerializedObject(menus);
            SetRef(config,"view",gaze.transform);
            SetRef(config,"surface",surface);
            SetRef(config,"pauseControl",pauseControl.transform);
            SetRef(config,"guidance",guide);
            SetRef(config,"objective",objective);
            SetRef(config,"caption",caption);
            SetRef(config,"preferencesText",settingsText);
            SetRef(config,"manager",manager);
            SetRef(config,"lighting",lights);
            SetRef(config,"network",network);
            SetRef(config,"initialDoor",door);
            var pages=config.FindProperty("pages");
            var ordered=new[] {home,intro,controls,pause,options,credits};
            pages.arraySize=ordered.Length;
            for(int i=0;i<ordered.Length;i++) pages.GetArrayElementAtIndex(i).objectReferenceValue=ordered[i].gameObject;
            config.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddPersistentListener(network.onNodeChanged,menus.OnNodeChanged);
            UnityEventTools.AddPersistentListener(manager.onCardCollected,menus.OnCardCollected);
            UnityEventTools.AddPersistentListener(manager.onGameOver,menus.EnterOutcome);
            UnityEventTools.AddPersistentListener(manager.onVictory,menus.EnterOutcome);
            UnityEventTools.AddPersistentListener(door.onOpened,menus.OnInitialDoorOpened);
            var ring=gaze.GetComponentInChildren<CardboardReticlePointer>();
            var appearance=ring.gameObject.AddComponent<ReticleFeedback>();
            var targetConfig=new SerializedObject(appearance);
            SetRef(targetConfig,"gaze",gaze);
            targetConfig.ApplyModifiedPropertiesWithoutUndo();

            // Hide alternate pages in the serialized Editor view and keep only Home.
            foreach(var page in ordered.Skip(1).Concat(new[] {pauseControl.transform,guide}))
            {
                foreach(var visual in page.GetComponentsInChildren<Renderer>(true)) visual.enabled=false;
                foreach(var collider in page.GetComponentsInChildren<Collider>(true)) collider.enabled=false;
            }
            EditorUtility.SetDirty(network);
            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(door);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            ProductionBaselineAudit.RunMenus();
            Debug.Log("CAMPUS_MENUS_CONFIGURED");
        }

        public static void Refine()
        {
            var scene=EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath,OpenSceneMode.Single);
            var menus=UnityEngine.Object.FindFirstObjectByType<CampusMenus>();
            var config=new SerializedObject(menus);
            SetRef(config,"network",UnityEngine.Object.FindFirstObjectByType<TeleportNetwork>());
            config.ApplyModifiedPropertiesWithoutUndo();
            ImproveTypography(menus.transform.Find("CampusMenuSurface"));
            EditorSceneManager.SaveScene(scene);
            ProductionBaselineAudit.RunMenus();
        }

        private static void ImproveTypography(Transform surface)
        {
            foreach (Transform page in surface)
            {
                var title=page.Find("Titulo").GetComponent<TextMeshPro>();
                title.textWrappingMode=TextWrappingModes.NoWrap;
                title.fontSizeMin=1.36f;
                title.fontSizeMax=1.87f;
                title.rectTransform.localPosition=new Vector3(0,.355f,-.036f);
                var body=page.Find("Texto")?.GetComponent<TextMeshPro>();
                if (body==null) continue;
                body.fontSizeMin=.70f;
                body.fontSizeMax=.95f;
                body.rectTransform.localPosition=new Vector3(0,.125f,-.036f);
                if (page.name=="MenuInicial") body.text="Depois da última aula,\na porta continua trancada.";
                if (page.name=="MenuInicial")
                {
                    body.rectTransform.sizeDelta=new Vector2(1.47f,.23f);
                    body.rectTransform.localPosition=new Vector3(0,.16f,-.036f);
                }
                if (page.name=="MenuIntroducao") body.text="O professor trancou a sala por causa do trabalho com IA.\nEncontre uma forma de sair.";
                if (page.name=="MenuControles") body.text="Olhe para um alvo e confirme com o botão do visor ou um toque.\nOs discos no chão levam você a outro ponto.";
                if (page.name=="MenuPausa") body.text="";
            }
            var introduction=surface.Find("MenuIntroducao/FalaProfessor").GetComponent<TextMeshPro>();
            introduction.fontSizeMax=.88f;
            introduction.fontSizeMin=.72f;
            var assistance=surface.Find("MenuControles/AjudaMovimento").GetComponent<TextMeshPro>();
            assistance.text="Você mantém o controle de para onde olha.";
            assistance.fontSizeMin=.65f;
            assistance.fontSizeMax=.76f;
            var credits=surface.Find("MenuCreditos/Texto").GetComponent<TextMeshPro>();
            credits.rectTransform.sizeDelta=new Vector2(1.47f,.44f);
            credits.rectTransform.localPosition=new Vector3(0,.02f,-.036f);
        }

        private static Transform Panel(Transform parent,string name,string title,string body)
        {
            var page=Group(name,parent);
            PanelBody("Fundo",page,Vector3.zero,new Vector3(1.67f,1.19f,.045f),plate);
            PanelBody("Faixa",page,new Vector3(0,.56f,-.025f),new Vector3(1.67f,.036f,.008f),signal);
            Label(page,"Titulo",title,new Vector3(0,.37f,-.036f),1.51f,.26f,2.64f,Ink);
            if (body.Length>0)
                Label(page,"Texto",body,new Vector3(0,.13f,-.036f),1.47f,.29f,1.14f,Hint);
            return page;
        }

        private static GameObject Button(Transform parent,string name,string label,Vector3 position,float width,
            UnityAction callback,bool isPrimary=false,float height=.173f)
        {
            var target=Group(name,parent);
            target.localPosition=position;
            target.gameObject.layer=LayerMask.NameToLayer("Interactive");
            var body=PanelBody("Botao",target,Vector3.zero,new Vector3(width,height,.034f),isPrimary?primary:secondary);
            var collider=target.gameObject.AddComponent<BoxCollider>();
            collider.size=new Vector3(width,height,.056f);
            collider.isTrigger=true;
            Label(target,"Rotulo",label,new Vector3(0,0,-.021f),width-.044f,height-.022f,
                height<.16f ? 1.02f : 1.13f,Ink);
            var action=target.gameObject.AddComponent<VRActionTarget>();
            var data=new SerializedObject(action);
            data.FindProperty("allowWhileSuspended").boolValue=true;
            data.FindProperty("maxDistance").floatValue=3.5f;
            data.FindProperty("prompt").stringValue=label;
            // The stock reticle provides state. Preserve the authored text contrast on focus.
            data.ApplyModifiedPropertiesWithoutUndo();
            UnityEventTools.AddPersistentListener(action.onConfirmed,callback);
            return target.gameObject;
        }

        private static GameObject PanelBody(string label,Transform parent,Vector3 at,Vector3 size,Material mat)
        {
            var mesh=GameObject.CreatePrimitive(PrimitiveType.Cube);
            mesh.name=label;
            mesh.transform.SetParent(parent,false);
            mesh.transform.localPosition=at;
            mesh.transform.localScale=size;
            mesh.GetComponent<Renderer>().sharedMaterial=mat;
            UnityEngine.Object.DestroyImmediate(mesh.GetComponent<Collider>());
            return mesh;
        }

        private static TextMeshPro Label(Transform parent,string name,string value,Vector3 at,
            float width,float height,float size,Color color)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(TextMeshPro));
            obj.transform.SetParent(parent,false);
            obj.transform.localPosition=at;
            var text=obj.GetComponent<TextMeshPro>();
            text.font=uiFont;
            text.text=value;
            text.rectTransform.sizeDelta=new Vector2(width,height);
            text.alignment=TextAlignmentOptions.Center;
            text.color=color;
            text.fontSize=size;
            text.fontSizeMin=size*.76f;
            text.fontSizeMax=size;
            text.enableAutoSizing=true;
            return text;
        }

        private static Material Flat(string name,Color color)
        {
            string path=AssetFolder+"/"+name+".mat";
            var previous=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(previous!=null) return previous;
            var material=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.SetColor("_BaseColor",color);
            AssetDatabase.CreateAsset(material,path);
            return material;
        }

        private static Transform Group(string name,Transform parent)
        {
            var obj=new GameObject(name).transform;
            obj.SetParent(parent,false);
            return obj;
        }

        private static void SetRef(SerializedObject asset,string property,UnityEngine.Object value)
        {
            asset.FindProperty(property).objectReferenceValue=value;
        }
    }
}
