using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EscapeFaculdade.EditorTools
{
    public static class CampusIntegrationSetup
    {
        public const string ScenePath = "Assets/_EscapeFaculdade/Scenes/Game.unity";
        private const string FurnitureMaterials = "Assets/_EscapeFaculdade/Art/Environment/Materials/Furniture/";

        [Serializable] private class RouteAudit
        {
            public int nodes;
            public int links;
            public int floorChecks;
            public int clearanceChecks;
            public bool initialDoorPhysicallyClosed;
            public bool finalDoorPhysicallyClosed;
            public bool lateralWindowSolid;
            public bool sealedRoof;
            public string scene;
        }

        public static void Run()
        {
            if (File.Exists(ScenePath))
                throw new InvalidOperationException("Game.unity already exists. Existing work was not overwritten.");
            if (!AssetDatabase.CopyAsset(ArchitecturePilotSetup.ScenePath,ScenePath))
                throw new IOException("Could not copy the validated art pilot.");
            var scene = EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade").transform;
            var environment = root.Find("Environment");
            var props = environment.Find("Campus_PropsProxy");
            var gameplay = Group("Gameplay",root);
            var xr = Group("XR",root);
            var ui = Group("UI",root);
            Group("Audio",root);
            Move(root.Find("Player_Cardboard"),xr);
            Move(root.Find("TeleportNetwork"),gameplay);
            Move(root.Find("Status"),ui);
            Move(root.Find("Door_Exit_Proxy"),gameplay);
            var reminder = root.GetComponentsInChildren<TextMeshPro>(true)
                .FirstOrDefault(x => x.name.StartsWith("Sign_SAIDA -"));
            if (reminder != null) UnityEngine.Object.DestroyImmediate(reminder.gameObject);

            var gray = LoadMaterial("Assets/_EscapeFaculdade/Art/Environment/Materials/Surfaces/PolishedGrey.mat");
            var library = ReplaceRoom(environment,"biblioteca");
            Envelope(library,6.3f,14f,9.6f,6.4f,1,gray);
            FurnishLibrary(library);
            var office = ReplaceRoom(environment,"professor");
            Envelope(office,-5.1f,20.5f,7.2f,6,-1,gray);
            FurnishOffice(office);
            var canteen = ReplaceRoom(environment,"refeitorio");
            Envelope(canteen,7.5f,22f,12,6,1,gray);
            FurnishCanteen(canteen);
            var hall = ReplaceRoom(environment,"hall");
            BuildHall(hall,gameplay,props,gray);

            foreach (Transform old in props.Cast<Transform>().ToArray())
                if (old.name.StartsWith("Mesa") || old.name == "Estante_Proxy")
                    UnityEngine.Object.DestroyImmediate(old.gameObject);
            ApplyVisualCorrections(root);
            SceneReview(root);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath,true) };
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Review();
            Debug.Log("CAMPUS_INTEGRATION_COMPLETE");
        }

        public static void FinalizeLayout()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().Single(x => x.name == "_EscapeFaculdade").transform;
            ApplyVisualCorrections(root);
            SceneReview(root);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Review();
        }

        private static void ApplyVisualCorrections(Transform root)
        {
            var environment = root.Find("Environment");
            var professor = environment.Find("Campus_professor");
            var desk = professor.Find("OfficeDesk");
            Adjust(desk.Find("Computador_Professor"),new Vector3(.46f,.768f,.13f),-12);
            Adjust(desk.Find("Keyboard"),new Vector3(.46f,.768f,-.135f),-12);
            Adjust(desk.Find("Mouse"),new Vector3(.71f,.768f,-.135f),-12);
            Adjust(professor.Find("SwivelChair"),new Vector3(-4.64f,0,21.13f),166);
            foreach (Transform fan in environment.Find("Campus_refeitorio").Cast<Transform>()
                .Where(x => x.name == "WallFan"))
                Adjust(fan,new Vector3(13.318f,2.53f,fan.localPosition.z),90);
            var props = environment.Find("Campus_PropsProxy");
            RestCard(props.Find("Proxy_Cartao02"),new Vector3(7.3f,1.631f,16.87f));
            RestCard(props.Find("Proxy_Cartao03"),new Vector3(-7.21f,.926f,22.15f));
        }

        private static void Adjust(Transform item,Vector3 position,float yaw)
        {
            item.localPosition = position;
            item.localRotation = Quaternion.Euler(0,yaw,0);
            PrefabUtility.RecordPrefabInstancePropertyModifications(item);
        }

        private static void RestCard(Transform item,Vector3 position)
        {
            item.position = position;
            item.rotation = Quaternion.Euler(90,0,0);
        }

        private static void Envelope(Transform room,float x,float z,float width,float depth,int outerSide,Material floor)
        {
            var center = new Vector2(x,z);
            ArchitecturePilotSetup.Surface(room,center,width,depth,floor);
            CeilingCollider(room,center,width,depth);
            Wall(room,new Vector3(x,0,z-depth*.5f),width,0);
            Wall(room,new Vector3(x,0,z+depth*.5f),width,0);
            string module = room.name == "Campus_refeitorio" || room.name == "Campus_professor" ? "WallWindow_3m" : "WallPlain_3m";
            ArchitecturePilotSetup.Segments(room,module,new Vector3(x+outerSide*width*.5f,0,z),depth,90);
        }

        private static void FurnishLibrary(Transform room)
        {
            for (int shelfIndex=0; shelfIndex<4; shelfIndex++)
            {
                float x = 4.55f + shelfIndex*1.39f;
                var stand = FurnitureSetup.Place("BookShelf",room,new Vector3(x,0,16.91f));
                for (int row=0; row<4; row++)
                {
                    for (int book=0; book<8; book++)
                    {
                        string model = new[] { "BookBlue","BookGreen","BookRed" }[(shelfIndex+row+book)%3];
                        var item = FurnitureSetup.Place(model,stand.transform,new Vector3(-.45f+book*.118f,
                            new[] {.127f,.483f,.860f,1.233f}[row],-.025f),0,
                            new Vector3(.88f+(book%3)*.16f,.77f+(book%4)*.075f,1));
                        if (row==2 && book==3) item.name = "LivroPista_" + new[] { "Java", "Redes", "Dados", "IA" }[shelfIndex];
                    }
                }
            }
            FurnitureSetup.Place("CanteenTableSet",room,new Vector3(5.05f,0,11.78f),180);
            FurnitureSetup.Place("CanteenTableSet",room,new Vector3(8.12f,0,11.78f),180);
            FurnitureSetup.Place("OfficeCabinet",room,new Vector3(10.6f,0,16.01f),90);
            FurnitureSetup.Place("PlantPot",room,new Vector3(10.36f,0,11.43f));
            Sign(room,"Biblioteca",new Vector3(6.3f,2.39f,16.96f),0f,2.3f);
        }

        private static void FurnishOffice(Transform room)
        {
            var desk = FurnitureSetup.Place("OfficeDesk",room,new Vector3(-5.28f,0,22.0f));
            var monitor = FurnitureSetup.Place("LabMonitor",desk.transform,new Vector3(.46f,.768f,-.08f),180);
            monitor.name = "Computador_Professor";
            FurnitureSetup.Place("Keyboard",desk.transform,new Vector3(.46f,.768f,.16f),180);
            FurnitureSetup.Place("Mouse",desk.transform,new Vector3(.71f,.768f,.15f),180);
            FurnitureSetup.Place("StickyNote",desk.transform,new Vector3(-.36f,.768f,-.12f),12);
            FurnitureSetup.Place("SwivelChair",room,new Vector3(-5.03f,0,22.7f),-10f);
            var cabinet = FurnitureSetup.Place("OfficeCabinet",room,new Vector3(-7.18f,0,22.15f),8);
            cabinet.name = "Gaveteiro_Professor";
            FurnitureSetup.Place("BookShelf",room,new Vector3(-8.40f,0,18.51f),-90);
            FurnitureSetup.Place("Whiteboard",room,new Vector3(-5.1f,1.54f,23.36f));
            FurnitureSetup.Place("PlantPot",room,new Vector3(-7.98f,0,22.84f));
            Sign(room,"Sala do professor",new Vector3(-5.1f,2.73f,23.39f),0,2.8f);
        }

        private static void FurnishCanteen(Transform room)
        {
            foreach (float x in new[] {4.5f,7.5f,10.5f})
            {
                FurnitureSetup.Place("CanteenTableSet",room,new Vector3(x,0,20.42f),180);
                FurnitureSetup.Place("CanteenTableSet",room,new Vector3(x,0,24.0f),0);
            }
            foreach (float z in new[] { 20.5f, 23.5f })
            {
                ArchitecturePilotSetup.Place("Louver_3m",room,new Vector3(13.64f,1.02f,z),90);
                FurnitureSetup.Place("WallFan",room,new Vector3(12.32f,2.37f,z),90);
            }
            foreach (float x in new[] {6f,9f,12f})
                ArchitecturePilotSetup.Place("Column_0_4m",room,new Vector3(x,0,24.46f));
            FurnitureSetup.Place("PlantPot",room,new Vector3(12.64f,0,21.28f),35);
            FurnitureSetup.Place("PlantPot",room,new Vector3(12.65f,0,23.72f),25);
            for (float x=2.1f;x<13.1f;x+=.6f)
                ArchitecturePilotSetup.Place("TactileBars_0_6m",room,new Vector3(x,0,22.01f),90);
            ArchitecturePilotSetup.Place("TactileDots_0_6m",room,new Vector3(2.2f,0,22.5f),90);
            Sign(room,"Refeitório",new Vector3(7.5f,2.45f,24.88f),0f,2.3f);
        }

        private static void BuildHall(Transform room,Transform gameplay,Transform props,Material floor)
        {
            ArchitecturePilotSetup.Surface(room,new Vector2(0,28),6,4,floor);
            CeilingCollider(room,new Vector2(0,28),6,4);
            Wall(room,new Vector3(-3f,0,28f),4,90);
            Wall(room,new Vector3(3f,0,28f),4,90);
            Wall(room,new Vector3(-2.25f,0,26f),1.5f,0);
            Wall(room,new Vector3(2.25f,0,26f),1.5f,0);
            Wall(room,new Vector3(-1.90f,0,30f),2.2f,0);
            Wall(room,new Vector3(1.90f,0,30f),2.2f,0);
            ArchitecturePilotSetup.Place("WallDoor_1_4m",room,new Vector3(0,0,30));
            var door = gameplay.Find("Door_Exit_Proxy");
            var hinge = door.Find("DoorPivot");
            UnityEngine.Object.DestroyImmediate(hinge.Find("DoorMesh").gameObject);
            ArchitecturePilotSetup.Place("GlassDoorLeaf_0_9m",hinge,Vector3.zero,0,
                new Vector3(1.4f/.88f,2.2f/2.17f,1),false);
            Sign(room,"Saída",new Vector3(0,2.62f,29.89f),0,2.2f);
            Sign(room,"Terminal de cartões",new Vector3(1.52f,1.96f,29.89f),0,2.4f);
            var terminal = props.Find("Terminal_Proxy");
            terminal.GetComponent<Renderer>().sharedMaterial = LoadMaterial(FurnitureMaterials+"Graphite.mat");
            terminal.position = new Vector3(1.48f,1.21f,29.48f);
            Box("TerminalPedestal",room,new Vector3(1.48f,.43f,29.56f),new Vector3(.45f,.86f,.36f),"Graphite");
            Box("TerminalDisplay",room,new Vector3(1.48f,1.30f,29.37f),new Vector3(.54f,.27f,.024f),"Screen");
            Box("TerminalCardSlot",room,new Vector3(1.48f,1.04f,29.36f),new Vector3(.24f,.024f,.027f),"Steel");
            FurnitureSetup.Place("PlantPot",room,new Vector3(-2.49f,0,29.02f));
            var landing = Group("Patio_Coberto",room);
            ArchitecturePilotSetup.Surface(landing,new Vector2(0,31.65f),4.6f,3.3f,floor);
            CeilingCollider(landing,new Vector2(0,31.65f),4.6f,3.3f);
            Wall(landing,new Vector3(-2.3f,0,31.65f),3.3f,90);
            Wall(landing,new Vector3(2.3f,0,31.65f),3.3f,90);
            Wall(landing,new Vector3(0,0,33.30f),4.6f,0);
            ArchitecturePilotSetup.Place("CoveredBeam_3m",landing,new Vector3(0,3.08f,31.35f));
            for (float z=26.75f;z<32.5f;z+=.6f)
                ArchitecturePilotSetup.Place("TactileBars_0_6m",room,new Vector3(.32f,0,z));
        }

        private static void SceneReview(Transform root)
        {
            Physics.SyncTransforms();
            var network = root.GetComponentInChildren<TeleportNetwork>();
            var routes = new RouteAudit { scene=ScenePath,nodes=network.Points.Length,links=CampusGrayboxBuilder.Links.Length };
            foreach (var point in network.Points)
            {
                Vector3 eye=point.Destination.position;
                if (Physics.Raycast(eye,Vector3.down,1.82f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) routes.floorChecks++;
                if (!Physics.CheckCapsule(eye-Vector3.up*1.35f,eye+Vector3.up*.05f,.18f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) routes.clearanceChecks++;
            }
            var doors = root.GetComponentsInChildren<DoorController>();
            routes.initialDoorPhysicallyClosed = HitDoor(new Vector3(0,1.58f,2.67f),doors.Single(x=>x.name=="Door_01"));
            routes.finalDoorPhysicallyClosed = HitDoor(new Vector3(0,1.58f,29.3f),doors.Single(x=>x.name=="Door_Exit_Proxy"));
            routes.lateralWindowSolid = Physics.Raycast(new Vector3(-.45f,1.65f,6.75f),Vector3.left,1.5f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            routes.sealedRoof = Physics.Raycast(new Vector3(7.5f,1.6f,22.5f),Vector3.up,2f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            File.WriteAllText("Docs/Production/Evidence/08_routes_audit.json",JsonUtility.ToJson(routes,true));
            if (routes.nodes!=16 || routes.links!=15 || routes.floorChecks!=routes.nodes || routes.clearanceChecks!=routes.nodes ||
                !routes.initialDoorPhysicallyClosed || !routes.finalDoorPhysicallyClosed || !routes.lateralWindowSolid || !routes.sealedRoof)
                throw new InvalidOperationException("Campus route/collision inspection failed. Review 08_routes_audit.json.");
        }

        private static bool HitDoor(Vector3 origin,DoorController door)
        {
            return Physics.Raycast(origin,Vector3.forward,out var hit,1.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) &&
                hit.collider.transform.IsChildOf(door.transform.Find("DoorPivot"));
        }

        public static void Review()
        {
            ProductionBaselineAudit.RunGame();
            ProductionBaselineAudit.CaptureView("08_initial_room.png",new Vector3(-.75f,1.65f,-2.6f),new Vector3(2.3f,1.3f,.3f));
            ProductionBaselineAudit.CaptureView("08_corridor.png",new Vector3(.2f,1.65f,5.5f),new Vector3(0,1.5f,20f));
            ProductionBaselineAudit.CaptureView("08_lab.png",new Vector3(-3.5f,1.65f,9f),new Vector3(-8.7f,1.31f,9.4f));
            ProductionBaselineAudit.CaptureView("08_library.png",new Vector3(3.6f,1.65f,13.25f),new Vector3(8.6f,1.43f,15.73f));
            ProductionBaselineAudit.CaptureView("08_office.png",new Vector3(-3,1.65f,20.19f),new Vector3(-6.26f,1.32f,22.36f));
            ProductionBaselineAudit.CaptureView("08_canteen.png",new Vector3(3.7f,1.65f,22.43f),new Vector3(10.2f,1.35f,22.6f));
            ProductionBaselineAudit.CaptureView("08_exit.png",new Vector3(.14f,1.65f,27.13f),new Vector3(.62f,1.53f,29.84f));
        }

        private static Transform ReplaceRoom(Transform parent,string id)
        {
            var old = parent.Find("Campus_"+id);
            if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            return Group("Campus_"+id,parent);
        }

        private static Transform Group(string name,Transform parent)
        {
            var existing = parent.Find(name);
            if (existing != null) return existing;
            var root = new GameObject(name).transform;
            root.SetParent(parent,false);
            return root;
        }

        private static void Move(Transform child,Transform parent)
        {
            if (child != null && child.parent != parent) child.SetParent(parent,true);
        }

        private static void Wall(Transform parent,Vector3 center,float length,float rotation)
        {
            ArchitecturePilotSetup.Segments(parent,"WallPlain_3m",center,length,rotation);
        }

        private static void CeilingCollider(Transform parent,Vector2 center,float width,float depth)
        {
            var ceiling = new GameObject("CeilingCollision");
            ceiling.transform.SetParent(parent,false);
            var collision = ceiling.AddComponent<BoxCollider>();
            collision.center = new Vector3(center.x,3.135f,center.y);
            collision.size = new Vector3(width,.07f,depth);
            ceiling.isStatic = true;
        }

        private static void Box(string name,Transform parent,Vector3 point,Vector3 size,string mat)
        {
            var item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.SetParent(parent,false);
            item.transform.localPosition = point;
            item.transform.localScale = size;
            item.GetComponent<Renderer>().sharedMaterial = LoadMaterial(FurnitureMaterials+mat+".mat");
            item.isStatic = true;
        }

        private static Material LoadMaterial(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(path) ?? throw new InvalidOperationException("Missing material " + path);
        }

        private static void Sign(Transform parent,string title,Vector3 position,float rotation,float scale)
        {
            var panel = FurnitureSetup.Place("SignBlank",parent,position,rotation,new Vector3(scale,1.55f,1));
            var item = new GameObject(title,typeof(RectTransform),typeof(TextMeshPro));
            item.transform.SetParent(panel.transform,false);
            item.transform.localPosition = new Vector3(0,.067f,-.012f);
            item.transform.localScale = new Vector3(1f/scale,1f/1.55f,1);
            var text = item.GetComponent<TextMeshPro>();
            text.text = title;
            text.fontSize = .80f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(.98f,.97f,.93f);
            text.rectTransform.sizeDelta = new Vector2(.39f*scale,.16f);
        }
    }
}
