using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;

namespace EscapeFaculdade.EditorTools
{
    public static class CampaignSetup
    {
        private const string MaterialRoot = "Assets/_EscapeFaculdade/Art/Environment/Materials/Furniture/";
        private static readonly Color Light = new Color(.97f,.97f,.91f);
        private static readonly Color Dark = new Color(.08f,.10f,.13f);

        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath,OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().Single(x => x.name=="_EscapeFaculdade").transform;
            if (root.Find("Gameplay/Campaign") != null)
                throw new InvalidOperationException("Campaign already configured. Refusing to duplicate gameplay.");
            var environment = root.Find("Environment");
            var gameplay = root.Find("Gameplay");
            var campaign = Group("Campaign",gameplay);
            var gaze = root.GetComponentInChildren<VRGazeInteractor>();
            var manager = root.GetComponentInChildren<GameManager>();
            var keypadTemplate = gameplay.GetComponentsInChildren<KeypadController>().Single();
            var managerData = new SerializedObject(manager);
            var ids = managerData.FindProperty("requiredCardIds");
            ids.arraySize = 3;
            for (int i=0;i<3;i++) ids.GetArrayElementAtIndex(i).stringValue = new[] {"LAB","BIB","PROF"}[i];
            managerData.ApplyModifiedPropertiesWithoutUndo();
            manager.onCardCollected ??= new UnityEvent();
            manager.onVictory ??= new UnityEvent();
            manager.onGameOver ??= new UnityEvent();

            var audio = Group("CampaignFeedback",root.Find("Audio"));
            var unlock = Tone(audio,"Unlock");
            var denied = Tone(audio,"Denied");
            var collected = Tone(audio,"Card");
            UnityEventTools.AddPersistentListener(manager.onCardCollected,collected.Play);
            UnityEventTools.AddPersistentListener(keypadTemplate.onCorrectCode,unlock.Play);
            UnityEventTools.AddPersistentListener(keypadTemplate.onWrongCode,denied.Play);
            BuildLaboratory(campaign,environment,keypadTemplate,gaze,unlock,denied);
            BuildLibrary(campaign,keypadTemplate,gaze,unlock,denied);
            BuildOffice(campaign,keypadTemplate,gaze,unlock,denied);
            BuildExit(campaign,root,manager,gaze,unlock,denied);
            BuildOutcome(root.Find("UI"),manager,gaze);
            InstallFeedback(root);
            foreach (Transform old in environment.Find("Campus_PropsProxy"))
                if (old.name.StartsWith("Proxy_Cartao")) old.gameObject.SetActive(false);
            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(keypadTemplate);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            ProductionBaselineAudit.RunCampaign();
            Debug.Log("CAMPAIGN_CONFIGURED");
        }

        public static void RefineRewards()
        {
            var scene=EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath,OpenSceneMode.Single);
            var root=scene.GetRootGameObjects().Single(x=>x.name=="_EscapeFaculdade").transform;
            var campaign=root.Find("Gameplay/Campaign");
            campaign.Find("Laboratorio/Gaveta_Lab").position=new Vector3(-5.65f,.89f,10.48f);
            campaign.Find("Biblioteca/Arquivo_Biblioteca").position=new Vector3(8.22f,1.03f,15.52f);
            var note=campaign.Find("Laboratorio/Lab_PostIt_2");
            note.SetPositionAndRotation(new Vector3(-7.44f,.827f,10.53f),Quaternion.Euler(58,0,0));
            var clueLabels=campaign.GetComponentsInChildren<TextMeshPro>(true)
                .Where(x=>x.GetComponentInParent<KeypadController>(true)==null)
                .Concat(root.Find("UI/CampaignOutcome").GetComponentsInChildren<TextMeshPro>(true))
                .Concat(root.Find("Environment/Furniture_Pilot").GetComponentsInChildren<TextMeshPro>(true)
                    .Where(x=>x.name=="Lab_Monitor_8" || x.name=="Lab_Quadro_1"));
            foreach (var label in clueLabels)
                if (!label.enableAutoSizing) SetFont(label,label.fontSize);
            InstallFeedback(root);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            ProductionBaselineAudit.RunCampaign();
        }

        private static void InstallFeedback(Transform root)
        {
            foreach (var keypad in root.GetComponentsInChildren<KeypadController>())
            {
                if (keypad.transform.Find("FeedbackLocal") != null) continue;
                var inherited=keypad.transform.Find("Instructions");
                if (keypad.name!="Keypad_01" && inherited!=null) inherited.gameObject.SetActive(false);
                float vertical=keypad.name=="Keypad_01" ? -.81f : -.56f;
                var local=Plaque(keypad.transform,"FeedbackLocal","OK confirma · LIM apaga 1",new Vector3(0,vertical,-.11f),.78f,.16f,.084f)
                    .GetComponentInChildren<TextMeshPro>();
                keypad.onPrerequisiteMissing ??= new UnityEvent();
                UnityEventTools.AddStringPersistentListener(keypad.onPrerequisiteMissing,local.SetText,"Falta o cartão anterior.");
                UnityEventTools.AddStringPersistentListener(keypad.onWrongCode,local.SetText,"Senha incorreta.");
                UnityEventTools.AddStringPersistentListener(keypad.onCorrectCode,local.SetText,"Acesso liberado.");
                EditorUtility.SetDirty(keypad);
            }
            var exit=root.Find("Gameplay/Campaign/Saida");
            if (exit.Find("FeedbackTerminal") != null) return;
            var terminal=root.GetComponentInChildren<ExitTerminal>();
            var sign=Plaque(exit,"FeedbackTerminal","Apresente os cartões",new Vector3(1.48f,1.69f,29.349f),.77f,.17f,.086f)
                .GetComponentInChildren<TextMeshPro>();
            UnityEventTools.AddStringPersistentListener(terminal.onAccessDenied,sign.SetText,"Faltam cartões.");
            UnityEventTools.AddStringPersistentListener(terminal.onAccessGranted,sign.SetText,"Saída liberada.");
            EditorUtility.SetDirty(terminal);
        }

        private static void BuildLaboratory(Transform campaign,Transform environment,KeypadController template,
            VRGazeInteractor gaze,AudioOneShot unlock,AudioOneShot denied)
        {
            var lab = Group("Laboratorio",campaign);
            var keypad = Keypad(lab,template,"Keypad_Lab","8217","",new Vector3(-7.7f,1.44f,9.94f),gaze,denied);
            Plaque(lab,"Ordem_Lab","MONITOR · POST-IT\nQUADRO · TECLADO",new Vector3(-7.7f,2.1f,9.94f),.92f,.32f,.095f);
            var furniture = environment.Find("Furniture_Pilot");
            var monitor = furniture.GetComponentsInChildren<Transform>().Single(x=>x.name=="Monitor_LabPuzzle");
            Text("Lab_Monitor_8",monitor,"8",new Vector3(0,.31f,-.036f),.35f,.20f,.24f,Light);
            var whiteboard = furniture.GetComponentsInChildren<Transform>().Single(x=>x.name=="Whiteboard_LabPuzzle");
            Text("Lab_Quadro_1",whiteboard,"TERCEIRA PISTA\n1",new Vector3(0,.59f,-.043f),1.45f,.57f,.23f,Dark);
            var post = Plaque(lab,"Lab_PostIt_2","POST-IT   2",new Vector3(-7.44f,.827f,10.53f),.39f,.18f,.091f,"Paper",Dark);
            post.transform.localRotation = Quaternion.Euler(58,0,0);
            var keyboard = furniture.GetComponentsInChildren<Transform>().Single(x=>x.name=="Keyboard_LabPuzzle");
            keyboard.gameObject.isStatic = false;
            foreach (var part in keyboard.GetComponentsInChildren<Transform>()) part.gameObject.isStatic=false;
            var keyCollider = keyboard.gameObject.AddComponent<BoxCollider>();
            keyCollider.center = new Vector3(0,.036f,0);
            keyCollider.size = new Vector3(.42f,.076f,.15f);
            keyboard.gameObject.layer = LayerMask.NameToLayer("Interactive");
            var under = Plaque(lab,"Lab_Debaixo_7","7",keyboard.position+new Vector3(0,.035f,-.02f),.23f,.12f,.10f,"Paper",Dark);
            under.transform.localRotation = Quaternion.Euler(52,0,0);
            under.gameObject.SetActive(false);
            var lift = Slide(keyboard,Vector3.up*.19f);
            var inspect = Target(keyboard.gameObject,"Erguer o teclado");
            UnityEventTools.AddPersistentListener(inspect.onConfirmed,lift.Open);
            UnityEventTools.AddBoolPersistentListener(inspect.onConfirmed,under.gameObject.SetActive,true);

            var drawer = Drawer(lab,"Gaveta_Lab",new Vector3(-5.65f,.89f,10.48f),"LAB",out var card);
            UnityEventTools.AddPersistentListener(keypad.onCorrectCode,drawer.Open);
            UnityEventTools.AddPersistentListener(keypad.onCorrectCode,card.Reveal);
            ConnectSuccess(keypad,gaze,unlock,"Gaveta aberta. Pegue o cartão do laboratório.");
        }

        private static void BuildLibrary(Transform campaign,KeypadController template,VRGazeInteractor gaze,
            AudioOneShot unlock,AudioOneShot denied)
        {
            var library = Group("Biblioteca",campaign);
            var keypad=Keypad(library,template,"Keypad_Biblioteca","7529","LAB",new Vector3(7.22f,1.48f,15.05f),gaze,denied);
            Plaque(library,"Ordem_Biblioteca","Java, depois Redes,\nBanco de Dados e IA",new Vector3(7.22f,2.12f,15.05f),1.26f,.36f,.10f);
            var titles=new[] {"JAVA   7","REDES   5","BANCO DE DADOS   2","IA   9"};
            for (int i=0;i<4;i++)
                Plaque(library,"LivroPistaEtiqueta_"+i,titles[i],new Vector3(4.55f+i*1.39f,1.52f,16.71f),
                    1.19f,.16f,i==2 ? .083f : .111f);
            var drawer = Drawer(library,"Arquivo_Biblioteca",new Vector3(8.22f,1.03f,15.52f),"BIB",out var card);
            UnityEventTools.AddPersistentListener(keypad.onCorrectCode,drawer.Open);
            UnityEventTools.AddPersistentListener(keypad.onCorrectCode,card.Reveal);
            ConnectSuccess(keypad,gaze,unlock,"Arquivo aberto. Pegue o cartão da biblioteca.");
        }

        private static void BuildOffice(Transform campaign,KeypadController template,VRGazeInteractor gaze,
            AudioOneShot unlock,AudioOneShot denied)
        {
            var office = Group("SalaDoProfessor",campaign);
            var keypad=Keypad(office,template,"Keypad_Professor","403","BIB",new Vector3(-4.28f,1.49f,21.78f),gaze,denied);
            Plaque(office,"Nota_Senha","ENTREGA: DIA 4\nCADERNO DE REVISÃO: 03\nSenha: dia seguido do caderno.",new Vector3(-5.68f,1.94f,22.14f),1.31f,.43f,.105f,"Paper",Dark);
            var dossier=Plaque(office,"Plano_Anti_IA_FINAL_v7","Plano_Anti_IA_FINAL_v7\nCartão mestre: gaveta 03.",
                new Vector3(-5.24f,1.42f,21.91f),1.21f,.34f,.097f);
            dossier.gameObject.SetActive(false);
            var drawer = Drawer(office,"Gaveta_03",new Vector3(-7.12f,1.04f,21.83f),"PROF",out var card);
            var handle = Box("Abrir_Gaveta_03",office,new Vector3(-7.12f,1.08f,21.63f),new Vector3(.29f,.13f,.055f),"Steel");
            var control=Target(handle,"Abrir gaveta 03",true);
            Text("NumeroGaveta",handle.transform,"03",new Vector3(0,0,-.51f),.76f,.71f,.52f,Dark);
            UnityEventTools.AddBoolPersistentListener(keypad.onCorrectCode,dossier.gameObject.SetActive,true);
            UnityEventTools.AddPersistentListener(keypad.onCorrectCode,control.Unlock);
            ConnectSuccess(keypad,gaze,unlock,"Arquivo aberto. Leia onde está o cartão mestre.");
            UnityEventTools.AddPersistentListener(control.onConfirmed,drawer.Open);
            UnityEventTools.AddPersistentListener(control.onConfirmed,card.Reveal);
            UnityEventTools.AddStringPersistentListener(control.onConfirmed,gaze.SetFeedback,"Gaveta 03 aberta. Pegue o cartão mestre.");
        }

        private static void BuildExit(Transform campaign,Transform root,GameManager manager,VRGazeInteractor gaze,
            AudioOneShot unlock,AudioOneShot denied)
        {
            var exit = Group("Saida",campaign);
            var door = root.GetComponentsInChildren<DoorController>().Single(x=>x.name=="Door_Exit_Proxy");
            var environment = root.Find("Environment");
            var device = environment.Find("Campus_PropsProxy/Terminal_Proxy");
            device.name = "TerminalSaida";
            foreach (string item in new[] {"TerminalDisplay","TerminalCardSlot"})
                environment.Find("Campus_hall/"+item).SetParent(device,true);
            var terminal = device.gameObject.AddComponent<ExitTerminal>();
            terminal.onAccessGranted = new UnityEvent();
            terminal.onAccessDenied = new UnityEvent();
            var target = Target(device.gameObject,"Apresentar cartões");
            foreach (var collider in device.GetComponentsInChildren<Collider>())
                collider.gameObject.layer=LayerMask.NameToLayer("Interactive");
            UnityEventTools.AddPersistentListener(target.onConfirmed,terminal.TryOpenExit);
            UnityEventTools.AddPersistentListener(terminal.onAccessGranted,door.Open);
            UnityEventTools.AddPersistentListener(terminal.onAccessGranted,unlock.Play);
            UnityEventTools.AddPersistentListener(terminal.onAccessDenied,denied.Play);
            UnityEventTools.AddStringPersistentListener(terminal.onAccessDenied,gaze.SetFeedback,"Acesso negado. São necessários três cartões distintos.");
            UnityEventTools.AddStringPersistentListener(terminal.onAccessGranted,gaze.SetFeedback,"Saída liberada. Confirme a passagem no pátio.");
            var counter=Text("CardCounter",exit,"Cartões: 0/3",new Vector3(1.48f,1.315f,29.349f),.49f,.16f,.081f,Light);
            counter.gameObject.AddComponent<CardCounterText>();
            var safe=Plaque(exit,"Confirmar_Fuga","CONFIRMAR SAÍDA",new Vector3(0,1.55f,31.60f),1.1f,.29f,.12f);
            var finish=Target(safe.gameObject,"Confirmar saída",true,4.8f);
            UnityEventTools.AddPersistentListener(finish.onConfirmed,manager.Victory);
            door.onOpened ??= new UnityEvent();
            UnityEventTools.AddPersistentListener(door.onOpened,finish.Unlock);
            EditorUtility.SetDirty(door);
        }

        private static void BuildOutcome(Transform ui,GameManager manager,VRGazeInteractor gaze)
        {
            var presenter=ui.gameObject.AddComponent<CampaignOutcomePanel>();
            var panel=Group("CampaignOutcome",ui);
            var message=Plaque(panel,"Resultado","",Vector3.zero,1.11f,.53f,.126f);
            var retry=Plaque(panel,"Reiniciar","REINICIAR",new Vector3(0,-.37f,0),.57f,.17f,.10f,"Blue",Light);
            var action=Target(retry.gameObject,"Reiniciar partida");
            Set(action,"allowAfterCampaignEnd",true);
            UnityEventTools.AddPersistentListener(action.onConfirmed,manager.RestartScene);
            panel.gameObject.SetActive(false);
            var config=new SerializedObject(presenter);
            config.FindProperty("view").objectReferenceValue=gaze.transform;
            config.FindProperty("panel").objectReferenceValue=panel.gameObject;
            config.FindProperty("message").objectReferenceValue=message.GetComponentInChildren<TextMeshPro>();
            config.FindProperty("exitConfirmation").objectReferenceValue=
                ui.parent.Find("Gameplay/Campaign/Saida/Confirmar_Fuga").gameObject;
            config.ApplyModifiedPropertiesWithoutUndo();
            UnityEventTools.AddPersistentListener(manager.onVictory,presenter.ShowVictory);
            UnityEventTools.AddPersistentListener(manager.onGameOver,presenter.ShowDefeat);
        }

        private static KeypadController Keypad(Transform parent,KeypadController template,string name,string code,
            string prerequisite,Vector3 position,VRGazeInteractor gaze,AudioOneShot denied)
        {
            var copy=UnityEngine.Object.Instantiate(template.gameObject,parent);
            copy.name=name;
            copy.transform.SetPositionAndRotation(position,Quaternion.identity);
            var keypad=copy.GetComponent<KeypadController>();
            keypad.onCorrectCode=new UnityEvent();
            keypad.onWrongCode=new UnityEvent();
            keypad.onPrerequisiteMissing=new UnityEvent();
            var settings=new SerializedObject(keypad);
            settings.FindProperty("correctCode").stringValue=code;
            settings.FindProperty("maxDigits").intValue=code.Length;
            settings.FindProperty("emptyText").stringValue=new string('-',code.Length);
            settings.FindProperty("requiredCardId").stringValue=prerequisite;
            settings.ApplyModifiedPropertiesWithoutUndo();
            var stand=Box(name+"_Pedestal",parent,position-new Vector3(0,.71f,-.015f),new Vector3(.19f,1.46f,.19f),"Steel");
            stand.GetComponent<Collider>().enabled=false;
            UnityEventTools.AddStringPersistentListener(keypad.onWrongCode,gaze.SetFeedback,"Senha incorreta. Confira as pistas.");
            UnityEventTools.AddPersistentListener(keypad.onWrongCode,denied.Play);
            if (prerequisite.Length>0)
            {
                string room=prerequisite=="LAB" ? "laboratório" : "biblioteca";
                UnityEventTools.AddStringPersistentListener(keypad.onPrerequisiteMissing,gaze.SetFeedback,"Pegue primeiro o cartão da sala anterior: "+room+".");
            }
            return keypad;
        }

        private static void ConnectSuccess(KeypadController keypad,VRGazeInteractor gaze,AudioOneShot tone,string text)
        {
            UnityEventTools.AddStringPersistentListener(keypad.onCorrectCode,gaze.SetFeedback,text);
            UnityEventTools.AddPersistentListener(keypad.onCorrectCode,tone.Play);
            EditorUtility.SetDirty(keypad);
        }

        private static SlidingObjectController Drawer(Transform parent,string name,Vector3 position,string id,out VRKeycardTarget card)
        {
            var drawer=Group(name,parent);
            drawer.position=position;
            Box("Alojamento",drawer,new Vector3(0,-.06f,.055f),new Vector3(.47f,.12f,.30f),"Steel");
            var insert=Group("Bandeja",drawer);
            Box("Frente",insert,new Vector3(0,-.015f,-.12f),new Vector3(.40f,.125f,.036f),"Graphite");
            Box("Base",insert,new Vector3(0,-.035f,0),new Vector3(.385f,.03f,.26f),"Graphite");
            var physical=FurnitureSetup.Place("AccessCard",insert,new Vector3(0,.018f,-.064f),16,new Vector3(1.55f,1,1.55f));
            physical.name="Cartao_"+id;
            foreach (var part in physical.GetComponentsInChildren<Transform>()) part.gameObject.isStatic=false;
            physical.layer=LayerMask.NameToLayer("Interactive");
            var pickup=physical.AddComponent<BoxCollider>();
            pickup.center=new Vector3(0,.025f,0);
            pickup.size=new Vector3(.10f,.064f,.083f);
            pickup.isTrigger=true;
            var collectible=physical.AddComponent<KeycardCollectible>();
            var config=new SerializedObject(collectible);
            config.FindProperty("cardId").stringValue=id;
            config.FindProperty("preserveGazeReceiver").boolValue=true;
            config.FindProperty("destroyAfterCollect").boolValue=false;
            config.ApplyModifiedPropertiesWithoutUndo();
            card=physical.AddComponent<VRKeycardTarget>();
            Set(card,"locked",true);
            SetTarget(card,"Coletar cartão",3.2f);
            return Slide(insert,new Vector3(0,0,-.196f));
        }

        private static SlidingObjectController Slide(Transform part,Vector3 offset)
        {
            var component=part.gameObject.AddComponent<SlidingObjectController>();
            var config=new SerializedObject(component);
            config.FindProperty("movingPart").objectReferenceValue=part;
            config.FindProperty("localOpenOffset").vector3Value=offset;
            config.FindProperty("duration").floatValue=.32f;
            config.ApplyModifiedPropertiesWithoutUndo();
            return component;
        }

        private static VRActionTarget Target(GameObject obj,string prompt,bool locked=false,float range=3.5f)
        {
            obj.layer=LayerMask.NameToLayer("Interactive");
            if (obj.GetComponentsInChildren<Collider>().Length==0)
            {
                var backing=obj.transform.Find("Backing");
                var collider=obj.AddComponent<BoxCollider>();
                collider.size=backing.localScale+Vector3.forward*.02f;
                collider.isTrigger=true;
            }
            var action=obj.AddComponent<VRActionTarget>();
            Set(action,"locked",locked);
            SetTarget(action,prompt,range);
            return action;
        }

        private static void SetTarget(VRInteractable target,string prompt,float range)
        {
            var config=new SerializedObject(target);
            config.FindProperty("maxDistance").floatValue=range;
            config.FindProperty("prompt").stringValue=prompt;
            config.FindProperty("focusRenderer").objectReferenceValue=target.GetComponentInChildren<Renderer>();
            config.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Set(UnityEngine.Object component,string property,bool value)
        {
            var config=new SerializedObject(component);
            config.FindProperty(property).boolValue=value;
            config.ApplyModifiedPropertiesWithoutUndo();
        }

        private static AudioOneShot Tone(Transform parent,string name)
        {
            var node=Group(name,parent);
            var source=node.gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.volume=.30f;
            var player=node.gameObject.AddComponent<AudioOneShot>();
            var config=new SerializedObject(player);
            config.FindProperty("audioSource").objectReferenceValue=source;
            config.FindProperty("clip").objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>(
                "Assets/_EscapeFaculdade/Audio/Prototype/"+name+".wav");
            if (config.FindProperty("clip").objectReferenceValue==null) throw new InvalidOperationException("Missing tone "+name);
            config.ApplyModifiedPropertiesWithoutUndo();
            return player;
        }

        private static Transform Plaque(Transform parent,string name,string content,Vector3 position,float width,float height,
            float font,string material="Graphite",Color? ink=null)
        {
            var plaque=Group(name,parent);
            plaque.localPosition=position;
            var body=Box("Backing",plaque,Vector3.zero,new Vector3(width,height,.028f),material);
            UnityEngine.Object.DestroyImmediate(body.GetComponent<Collider>());
            Text("Text",plaque,content,new Vector3(0,0,-.017f),width-.045f,height-.027f,font,ink??Light);
            return plaque;
        }

        private static GameObject Box(string name,Transform parent,Vector3 position,Vector3 size,string material)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name=name;
            obj.transform.SetParent(parent,false);
            obj.transform.localPosition=position;
            obj.transform.localScale=size;
            obj.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(MaterialRoot+material+".mat");
            return obj;
        }

        private static TextMeshPro Text(string name,Transform parent,string content,Vector3 position,float width,float height,
            float font,Color color)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(TextMeshPro));
            obj.transform.SetParent(parent,false);
            obj.transform.localPosition=position;
            var text=obj.GetComponent<TextMeshPro>();
            text.text=content;
            SetFont(text,font);
            text.color=color;
            text.alignment=TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta=new Vector2(width,height);
            return text;
        }

        private static void SetFont(TextMeshPro text,float worldFont)
        {
            text.fontSize=worldFont*10f;
            text.fontSizeMin=worldFont*6.7f;
            text.fontSizeMax=worldFont*10f;
            text.enableAutoSizing=true;
            EditorUtility.SetDirty(text);
        }

        private static Transform Group(string name,Transform parent)
        {
            var group=new GameObject(name).transform;
            group.SetParent(parent,false);
            return group;
        }
    }
}
