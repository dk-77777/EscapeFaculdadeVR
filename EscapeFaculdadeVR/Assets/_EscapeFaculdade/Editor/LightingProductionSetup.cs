using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace EscapeFaculdade.EditorTools
{
    public static class LightingProductionSetup
    {
        private const string Evidence = "Docs/Production/Evidence/";
        private const string AssetFolder = "Assets/_EscapeFaculdade/Lighting";

        [Serializable] private class Cost
        {
            public float corridorMedianRenderReadbackMs;
            public int lights;
            public int forcedPixelLights;
            public int realtimeLights;
            public int shadowedRealtimeLights;
            public int bakedLights;
            public int reflectionProbes;
            public int lightProbes;
            public int lightmapCount;
            public int renderersWithLightmaps;
            public string[] lightmapResolutions;
            public string graphicsDevice;
        }

        private class View
        {
            public readonly string name;
            public readonly Vector3 origin;
            public readonly Vector3 target;
            public View(string name,Vector3 origin,Vector3 target)
            {
                this.name=name;
                this.origin=origin;
                this.target=target;
            }
        }

        private static readonly View[] Views =
        {
            new View("sala",new Vector3(-2.8f,1.65f,-1.8f),new Vector3(1.2f,1.5f,2.3f)),
            new View("corredor",new Vector3(.18f,1.63f,5.5f),new Vector3(0,1.5f,19f)),
            new View("laboratorio",new Vector3(-3.5f,1.65f,9f),new Vector3(-8.0f,1.43f,9.7f)),
            new View("biblioteca",new Vector3(3.65f,1.65f,13.35f),new Vector3(8.1f,1.45f,15.9f)),
            new View("professor",new Vector3(-3f,1.65f,20.19f),new Vector3(-6.15f,1.4f,22.29f)),
            new View("refeitorio",new Vector3(3.7f,1.65f,22.43f),new Vector3(10.2f,1.35f,22.6f)),
            new View("saida",new Vector3(.14f,1.65f,27.13f),new Vector3(.62f,1.53f,29.84f)),
        };

        public static void Run()
        {
            var scene=EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath,OpenSceneMode.Single);
            var root=scene.GetRootGameObjects().Single(x=>x.name=="_EscapeFaculdade").transform;
            var lighting=root.Find("Lighting");
            if (lighting.GetComponent<CampusLighting>()!=null)
                throw new InvalidOperationException("The lighting rig already exists. Use BakeAndReview to iterate.");
            CostReport("10_cost_before.json");
            ProductionBaselineAudit.CaptureView("10_before_corridor.png",Views[1].origin,Views[1].target);

            Directory.CreateDirectory(AssetFolder);
            AssetDatabase.Refresh();
            string assetPath=AssetFolder+"/CampusLightingSettings.lighting";
            var config=AssetDatabase.LoadAssetAtPath<LightingSettings>(assetPath);
            if (config==null)
            {
                config=new LightingSettings();
                AssetDatabase.CreateAsset(config,assetPath);
            }
            config.bakedGI=true;
            config.realtimeGI=false;
            config.lightmapper=LightingSettings.Lightmapper.ProgressiveCPU;
            config.lightmapResolution=9;
            config.lightmapMaxSize=1024;
            config.lightmapPadding=3;
            config.directSampleCount=24;
            config.indirectSampleCount=48;
            config.environmentSampleCount=24;
            config.maxBounces=2;
            config.directionalityMode=LightmapsMode.NonDirectional;
            Lightmapping.lightingSettings=config;
            EditorUtility.SetDirty(config);

            foreach (var legacy in lighting.GetComponentsInChildren<Light>())
                legacy.enabled=false;
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.48f,.48f,.48f);
            RenderSettings.reflectionIntensity=.77f;
            RenderSettings.sun=null;
            var staticLights=Group("Luminarias_Baked",lighting);
            RoomLights(staticLights,"Sala",0,0,8,6,new Color(1f,.974f,.914f));
            RoomLights(staticLights,"Corredor",0,14.6f,3,22.8f,new Color(.94f,.971f,1f));
            RoomLights(staticLights,"Lab",-6.3f,9,9.6f,7.2f,new Color(.96f,.977f,1f));
            RoomLights(staticLights,"Biblioteca",6.3f,14,9.6f,6.4f,new Color(1f,.962f,.884f));
            RoomLights(staticLights,"Professor",-5.1f,20.5f,7.2f,6,new Color(1f,.953f,.869f));
            RoomLights(staticLights,"Refeitorio",7.5f,22,12,6,new Color(.955f,.982f,1f));
            RoomLights(staticLights,"Saida",0,28,6,4,new Color(1f,.968f,.911f));

            var fill=Group("Luz_Fill",lighting).gameObject.AddComponent<Light>();
            fill.type=LightType.Directional;
            fill.shadows=LightShadows.None;
            fill.lightmapBakeType=LightmapBakeType.Realtime;
            fill.transform.rotation=Quaternion.Euler(52,-22,0);
            var guide=Group("Luz_Guia_Hall",lighting).gameObject.AddComponent<Light>();
            guide.type=LightType.Spot;
            guide.transform.SetPositionAndRotation(new Vector3(.25f,2.76f,26.74f),Quaternion.Euler(26,0,0));
            guide.range=7.1f;
            guide.spotAngle=57f;
            guide.shadows=LightShadows.None;
            guide.lightmapBakeType=LightmapBakeType.Realtime;
            guide.renderMode=LightRenderMode.ForceVertex;

            var probes=Group("Probes_Campus",lighting);
            BuildProbes(probes,root.GetComponentInChildren<TeleportNetwork>());
            BuildReflection(probes,"Corredor",new Vector3(0,1.52f,12.5f),new Vector3(3.2f,3.2f,19.5f));
            BuildReflection(probes,"Refeitorio",new Vector3(7.4f,1.58f,22.42f),new Vector3(12.2f,3.2f,6.15f));
            MarkReceivers(root.Find("Environment"));

            var states=lighting.gameObject.AddComponent<CampusLighting>();
            var data=new SerializedObject(states);
            data.FindProperty("roomFill").objectReferenceValue=fill;
            data.FindProperty("routeGuide").objectReferenceValue=guide;
            var comfort=ComfortSign(root.Find("UI"),states);
            data.FindProperty("comfortLabel").objectReferenceValue=comfort;
            data.ApplyModifiedPropertiesWithoutUndo();
            var manager=root.GetComponentInChildren<GameManager>();
            UnityEventTools.AddPersistentListener(manager.onCardCollected,states.EnterSuspenseOnFirstCard);
            EditorUtility.SetDirty(manager);
            ApplyPhotometricRevision(root);
            states.Preview(CampusLighting.Mood.Normal,true);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            BakeAndReview();
        }

        public static void RefineAndBake()
        {
            var scene=EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath,OpenSceneMode.Single);
            var root=scene.GetRootGameObjects().Single(x=>x.name=="_EscapeFaculdade").transform;
            ApplyPhotometricRevision(root);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            BakeAndReview();
        }

        private static void ApplyPhotometricRevision(Transform root)
        {
            RenderSettings.ambientLight=new Color(.59f,.59f,.60f);
            var lighting=root.Find("Lighting");
            var fixtureGroup=lighting.Find("Luminarias_Baked");
            var ceilingFill=Group("Indireta_Forro",lighting);
            if (ceilingFill.childCount==0)
            {
                var fixtures=fixtureGroup.GetComponentsInChildren<Light>();
                for (int i=0;i<fixtures.Length;i++)
                {
                    if (i%2!=0) continue;
                    var obj=Group("Preenchimento_"+i,ceilingFill);
                    obj.position=fixtures[i].transform.position-new Vector3(0,.29f,0);
                    var light=obj.gameObject.AddComponent<Light>();
                    light.type=LightType.Point;
                    light.lightmapBakeType=LightmapBakeType.Baked;
                    light.color=fixtures[i].color;
                    light.range=5.7f;
                    light.intensity=1.27f;
                    light.bounceIntensity=1f;
                    light.shadows=LightShadows.Soft;
                }
            }
            foreach (var light in fixtureGroup.GetComponentsInChildren<Light>())
            {
                light.intensity=4.3f;
                light.bounceIntensity=1.05f;
            }
            string path=AssetFolder+"/Difusor_Campus.mat";
            var diffuse=AssetDatabase.LoadAssetAtPath<Material>(path);
            if (diffuse==null)
            {
                diffuse=new Material(ArchitecturePilotSetup.GetMaterial("LightLens"));
                AssetDatabase.CreateAsset(diffuse,path);
            }
            diffuse.SetColor("_EmissionColor",new Color(.78f,.78f,.75f,1f));
            diffuse.globalIlluminationFlags=MaterialGlobalIlluminationFlags.BakedEmissive;
            diffuse.EnableKeyword("_EMISSION");
            EditorUtility.SetDirty(diffuse);
            foreach (var renderer in root.Find("Environment").GetComponentsInChildren<MeshRenderer>()
                .Where(x=>x.name.EndsWith("_LightLens",StringComparison.Ordinal)))
            {
                renderer.sharedMaterial=diffuse;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            var androidPipeline=AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(
                "Assets/Settings/Project Configuration/Performance URP Config.asset");
            var pipeline=new SerializedObject(androidPipeline);
            pipeline.FindProperty("m_AdditionalLightsRenderingMode").intValue=2;
            pipeline.FindProperty("m_AdditionalLightsPerObjectLimit").intValue=1;
            pipeline.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(androidPipeline);
            lighting.GetComponent<CampusLighting>().Preview(CampusLighting.Mood.Normal,true);
        }

        public static void BakeAndReview()
        {
            var scene=EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath,OpenSceneMode.Single);
            if (!Lightmapping.Bake()) throw new InvalidOperationException("The synchronous light bake did not succeed.");
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene);
            Review();
        }

        public static void Review()
        {
            var scene=EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath,OpenSceneMode.Single);
            var states=UnityEngine.Object.FindFirstObjectByType<CampusLighting>();
            if (states==null) throw new InvalidOperationException("Lighting states have not been configured.");
            states.Preview(CampusLighting.Mood.Normal,true);
            CostReport("10_cost_normal.json");
            foreach (var view in Views) ProductionBaselineAudit.CaptureView("10_normal_"+view.name+".png",view.origin,view.target);
            states.Preview(CampusLighting.Mood.Suspense,false);
            CostReport("10_cost_suspense.json");
            foreach (var view in Views) ProductionBaselineAudit.CaptureView("10_suspense_"+view.name+".png",view.origin,view.target);
            states.Preview(CampusLighting.Mood.Alert,false);
            ProductionBaselineAudit.CaptureView("10_alert_saida.png",Views[6].origin,Views[6].target);
            states.Preview(CampusLighting.Mood.Normal,true);
            EditorSceneManager.SaveScene(scene);
            ProductionBaselineAudit.RunLighting();
            UnityEngine.Debug.Log("CAMPUS_LIGHTING_REVIEW_COMPLETE");
        }

        private static void RoomLights(Transform parent,string label,float centerX,float centerZ,float width,float depth,Color color)
        {
            int number=0;
            for (float x=1.5f;x<width;x+=3f)
            {
                for (float z=1.5f;z<depth;z+=3f)
                {
                    var fixture=Group(label+"_"+(++number),parent);
                    fixture.SetPositionAndRotation(new Vector3(centerX-width*.5f+x,2.996f,centerZ-depth*.5f+z),
                        Quaternion.Euler(90f,0,0));
                    var light=fixture.gameObject.AddComponent<Light>();
                    light.type=LightType.Rectangle;
                    light.lightmapBakeType=LightmapBakeType.Baked;
                    light.areaSize=new Vector2(1.03f,.245f);
                    light.range=6.25f;
                    light.intensity=2.2f;
                    light.color=color;
                    light.shadows=LightShadows.Soft;
                    light.bounceIntensity=.55f;
                }
            }
        }

        private static void BuildProbes(Transform parent,TeleportNetwork network)
        {
            var has=new List<Vector3>();
            foreach (var point in network.Points)
            {
                var eye=point.Destination.position;
                has.Add(eye+new Vector3(0,-.58f,0));
                has.Add(eye+new Vector3(.13f,.65f,.18f));
                has.Add(eye+new Vector3(-.18f,.24f,-.22f));
            }
            var group=parent.gameObject.AddComponent<LightProbeGroup>();
            group.probePositions=has.Distinct().ToArray();
        }

        private static void BuildReflection(Transform parent,string label,Vector3 position,Vector3 bounds)
        {
            var probeObject=Group("Reflexo_"+label,parent);
            probeObject.position=position;
            var probe=probeObject.gameObject.AddComponent<ReflectionProbe>();
            probe.mode=ReflectionProbeMode.Baked;
            probe.resolution=64;
            probe.size=bounds;
            probe.boxProjection=true;
            probe.blendDistance=.5f;
            probe.intensity=.80f;
            probe.clearFlags=ReflectionProbeClearFlags.Skybox;
        }

        private static void MarkReceivers(Transform parent)
        {
            foreach (var renderer in parent.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mesh=renderer.GetComponent<MeshFilter>()?.sharedMesh;
                if (mesh==null) continue;
                var flags=GameObjectUtility.GetStaticEditorFlags(renderer.gameObject);
                var size=renderer.bounds.size;
                bool transparent=renderer.sharedMaterial!=null && renderer.sharedMaterial.renderQueue>2500;
                bool large=Mathf.Max(size.x*size.y,Mathf.Max(size.x*size.z,size.y*size.z))>.25f;
                bool eligible=large && !transparent && mesh.HasVertexAttribute(VertexAttribute.TexCoord1) &&
                    (flags & StaticEditorFlags.BatchingStatic)!=0;
                var updated=eligible ? flags|StaticEditorFlags.ContributeGI : flags&~StaticEditorFlags.ContributeGI;
                GameObjectUtility.SetStaticEditorFlags(renderer.gameObject,updated);
                renderer.receiveGI=eligible ? ReceiveGI.Lightmaps : ReceiveGI.LightProbes;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
        }

        private static TMP_Text ComfortSign(Transform parent,CampusLighting states)
        {
            var sign=Group("ConfortoDeLuz",parent);
            sign.position=new Vector3(2.08f,1.86f,2.82f);
            sign.gameObject.layer=LayerMask.NameToLayer("Interactive");
            var backing=GameObject.CreatePrimitive(PrimitiveType.Cube);
            backing.name="Backing";
            backing.transform.SetParent(sign,false);
            backing.transform.localScale=new Vector3(1.04f,.19f,.047f);
            backing.layer=sign.gameObject.layer;
            backing.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/_EscapeFaculdade/Art/Environment/Materials/Furniture/Graphite.mat");
            var action=sign.gameObject.AddComponent<VRActionTarget>();
            var settings=new SerializedObject(action);
            settings.FindProperty("prompt").stringValue="Alternar conforto de iluminação";
            settings.FindProperty("maxDistance").floatValue=3.4f;
            settings.FindProperty("focusRenderer").objectReferenceValue=backing.GetComponent<Renderer>();
            settings.ApplyModifiedPropertiesWithoutUndo();
            UnityEventTools.AddPersistentListener(action.onConfirmed,states.ToggleComfort);
            var label=new GameObject("Estado",typeof(RectTransform),typeof(TextMeshPro));
            label.transform.SetParent(sign,false);
            label.transform.localPosition=new Vector3(0,0,-.026f);
            var text=label.GetComponent<TextMeshPro>();
            text.alignment=TextAlignmentOptions.Center;
            text.fontSize=1.0f;
            text.rectTransform.sizeDelta=new Vector2(.97f,.155f);
            return text;
        }

        private static void CostReport(string file)
        {
            var lights=UnityEngine.Object.FindObjectsByType<Light>().Where(x=>x.enabled).ToArray();
            var maps=LightmapSettings.lightmaps ?? Array.Empty<LightmapData>();
            var result=new Cost
            {
                corridorMedianRenderReadbackMs=Measure(Views[1]),
                lights=lights.Length,
                realtimeLights=lights.Count(x=>x.lightmapBakeType==LightmapBakeType.Realtime),
                shadowedRealtimeLights=lights.Count(x=>x.lightmapBakeType==LightmapBakeType.Realtime && x.shadows!=LightShadows.None),
                forcedPixelLights=lights.Count(x=>x.renderMode==LightRenderMode.ForcePixel),
                bakedLights=lights.Count(x=>x.lightmapBakeType==LightmapBakeType.Baked),
                reflectionProbes=UnityEngine.Object.FindObjectsByType<ReflectionProbe>().Length,
                lightProbes=LightmapSettings.lightProbes!=null ? LightmapSettings.lightProbes.count : 0,
                lightmapCount=maps.Length,
                renderersWithLightmaps=UnityEngine.Object.FindObjectsByType<MeshRenderer>().Count(x=>x.lightmapIndex>=0 && x.lightmapIndex<maps.Length),
                lightmapResolutions=maps.Where(x=>x.lightmapColor!=null).Select(x=>x.lightmapColor.width+" × "+x.lightmapColor.height).ToArray(),
                graphicsDevice=SystemInfo.graphicsDeviceType.ToString()
            };
            File.WriteAllText(Evidence+file,JsonUtility.ToJson(result,true));
        }

        private static float Measure(View view)
        {
            if (SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null) return -1f;
            var root=new GameObject("Temporary lighting measurement");
            var camera=root.AddComponent<Camera>();
            camera.transform.position=view.origin;
            camera.transform.LookAt(view.target);
            var rt=new RenderTexture(1024,576,24);
            var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
            var before=RenderTexture.active;
            var samples=new double[7];
            try
            {
                camera.targetTexture=rt;
                for (int run=-2;run<samples.Length;run++)
                {
                    var timer=Stopwatch.StartNew();
                    camera.Render();
                    RenderTexture.active=rt;
                    pixel.ReadPixels(new Rect(511,287,1,1),0,0);
                    timer.Stop();
                    if (run>=0) samples[run]=timer.Elapsed.TotalMilliseconds;
                }
                Array.Sort(samples);
                return (float)samples[samples.Length/2];
            }
            finally
            {
                RenderTexture.active=before;
                camera.targetTexture=null;
                UnityEngine.Object.DestroyImmediate(root);
                UnityEngine.Object.DestroyImmediate(rt);
                UnityEngine.Object.DestroyImmediate(pixel);
            }
        }

        private static Transform Group(string label,Transform parent)
        {
            var result=new GameObject(label).transform;
            result.SetParent(parent,false);
            return result;
        }
    }
}
