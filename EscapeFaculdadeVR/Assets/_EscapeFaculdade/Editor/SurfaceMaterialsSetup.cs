using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace EscapeFaculdade.EditorTools
{
    public static class SurfaceMaterialsSetup
    {
        private const string Art = "Assets/_EscapeFaculdade/Art/Environment";
        private const string TextureFolder = Art + "/Textures/Surface";
        private const string MaterialFolder = Art + "/Materials";
        private const string SurfaceFolder = MaterialFolder + "/Surfaces";
        private const string Evidence = "Docs/Production/Evidence";

        [Serializable] private class Status
        {
            public string path;
            public string shader;
            public string baseMap;
            public string normalMap;
            public string packedMask;
            public float metallic;
            public float smoothnessMultiplier;
            public Vector2 repeatsPerMetre;
            public bool transparent;
        }

        [Serializable] private class Report
        {
            public List<Status> materials = new List<Status>();
            public int compressedTextures;
            public bool physicalGlassBlocksClosedDoor;
        }

        public static void Run()
        {
            Directory.CreateDirectory(SurfaceFolder);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var report = new Report { compressedTextures = ImportTextures() };

            Apply(report,"OchreFloor","Ochre",Color.white,1f,0,.86f,.50f,true);
            Apply(report,"Plaster","Plaster",Color.white,1f,0,1f,.40f,true);
            Apply(report,"CeilingPanel","Ceiling",Color.white,1.65f,0,1f,.55f,true);
            Apply(report,"CeilingRail","FineGrain",Hex("#C4C8C7"),2f,0,.28f);
            Apply(report,"Skirting","FineGrain",Hex("#757A7C"),1.65f,0,.34f);
            Apply(report,"Aluminium","Brushed",Hex("#B8BDBF"),2.6f,.63f,.87f,.55f,true);
            Apply(report,"RedBand","FineGrain",Hex("#C92029"),3f,0,.34f);
            Apply(report,"Furniture/Laminate","Laminate",Color.white,1.4f,0,.62f);
            Apply(report,"Furniture/Graphite","FineGrain",Hex("#27292D"),4f,0,.28f);
            Apply(report,"Furniture/Steel","Brushed",Hex("#899499"),2.5f,.63f,.83f,.45f,true);
            Apply(report,"Furniture/Blue","FineGrain",Hex("#1754A4"),3f,0,.38f);
            Apply(report,"Furniture/Paper","Paper",Hex("#E1CA70"),5f,0,.20f);
            Apply(report,"Furniture/BookRed","Paper",Hex("#963E35"),4f,0,.24f);
            Apply(report,"Furniture/BookGreen","Paper",Hex("#406859"),4f,0,.26f);
            var screen = Apply(report,"Furniture/Screen","",Hex("#182932"),1f,0,.5f);
            screen.EnableKeyword("_EMISSION");
            screen.SetColor("_EmissionColor",new Color(.022f,.036f,.052f));
            EditorUtility.SetDirty(screen);
            var grey = Apply(report,"Surfaces/PolishedGrey","Grey",Color.white,1f,0,.85f,.49f,true);
            var tactile = Apply(report,"Surfaces/TactileMetal","Brushed",Hex("#687A83"),4f,.63f,.76f,.36f,true);
            Apply(report,"Surfaces/AcademicFabric","Fabric",Hex("#4B5663"),3.5f,0,.22f);
            Apply(report,"Surfaces/SoftRubber","FineGrain",Hex("#26292C"),5f,0,.16f);
            Apply(report,"Surfaces/NeutralPaper","Paper",Hex("#EEEDE4"),5f,0,.18f);
            var glass = Apply(report,"Glass","",new Color(.73f,.83f,.85f,.17f),1f,0,.65f);
            if (glass.GetFloat("_Surface") < .5f || glass.GetFloat("_ZWrite") > .5f || glass.renderQueue < (int)RenderQueue.Transparent)
                throw new InvalidOperationException("The glass must maintain alpha blend, no depth write, and transparent ordering.");
            // Closed wire/geometry details remain opaque. The glass itself casts no shadow.
            glass.SetShaderPassEnabled("ShadowCaster", false);
            EditorUtility.SetDirty(glass);
            Apply(report,"LightLens","",Hex("#F3F5EE"),1f,0,.36f);

            foreach (string module in new[] { "TactileBars_0_6m", "TactileDots_0_6m" })
                ReplaceMaterial(ArchitecturePilotSetup.Prefabs + "/" + module + ".prefab", tactile);
            var scene = EditorSceneManager.OpenScene(ArchitecturePilotSetup.ScenePath,OpenSceneMode.Single);
            var environment = GameObject.Find("Environment").transform;
            environment.Find("Campus_refeitorio/Floor").GetComponent<Renderer>().sharedMaterial = grey;
            var physical = UnityEngine.Object.FindObjectsByType<DoorController>().Single(x => x.name == "Door_01");
            Physics.SyncTransforms();
            report.physicalGlassBlocksClosedDoor = Physics.Raycast(new Vector3(0,1.6f,2.67f),Vector3.forward,out var hit,.85f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) &&
                hit.collider.transform.IsChildOf(physical.transform.Find("DoorPivot"));
            if (!report.physicalGlassBlocksClosedDoor)
                throw new InvalidOperationException("Closed glass leaf does not block the review ray.");
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence + "/07_material_audit.json",JsonUtility.ToJson(report,true));
            Review();
            Debug.Log("SURFACE_MATERIALS_VALIDATED");
        }

        private static int ImportTextures()
        {
            var paths = Directory.GetFiles(TextureFolder,"*.png");
            foreach (string path in paths)
            {
                string assetPath = path.Replace('\\','/');
                var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
                bool normal = path.EndsWith("_Normal.png",StringComparison.Ordinal);
                bool color = path.EndsWith("_Base.png",StringComparison.Ordinal);
                importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                importer.sRGBTexture = color;
                importer.alphaSource = color || normal ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput;
                importer.convertToNormalmap = false;
                importer.mipmapEnabled = true;
                importer.isReadable = false;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Trilinear;
                importer.anisoLevel = 2;
                importer.maxTextureSize = 1024;
                importer.GetSourceTextureWidthAndHeight(out int width,out int height);
                var android = importer.GetPlatformTextureSettings("Android");
                android.name = "Android";
                android.overridden = true;
                android.maxTextureSize = Mathf.Max(width,height);
                android.format = color ? TextureImporterFormat.ETC2_RGB4 : TextureImporterFormat.ETC2_RGBA8;
                android.compressionQuality = 75;
                importer.SetPlatformTextureSettings(android);
                importer.SaveAndReimport();
                var loaded = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                var actual = importer.GetPlatformTextureSettings("Android");
                if (loaded == null || loaded.mipmapCount <= 1 || loaded.isReadable || importer.sRGBTexture != color ||
                    importer.textureType != (normal ? TextureImporterType.NormalMap : TextureImporterType.Default) ||
                    !actual.overridden || actual.format != android.format)
                    throw new InvalidOperationException("Texture import validation failed: " + assetPath);
            }
            return paths.Length;
        }

        private static Material Apply(Report report,string name,string source,Color tint,float tiling,float metallic,
            float smoothness,float bump=0,bool useMaps=false)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material,path);
            }
            if (material.shader == null || !material.shader.isSupported ||
                material.shader.name != "Universal Render Pipeline/Lit")
                throw new InvalidOperationException("Expected a supported URP Lit material at " + path);
            var tile = Vector2.one * tiling;
            var albedo = string.IsNullOrEmpty(source) ? null : LoadTexture(source + "_Base");
            var normal = useMaps ? LoadTexture(source + "_Normal") : null;
            var mask = useMaps ? LoadTexture(source + "_Mask") : null;
            material.SetTexture("_BaseMap",albedo);
            material.SetTextureScale("_BaseMap",tile);
            material.SetColor("_BaseColor",tint);
            material.SetTexture("_BumpMap",normal);
            material.SetFloat("_BumpScale",bump);
            material.SetTexture("_MetallicGlossMap",mask);
            material.SetTexture("_OcclusionMap",mask);
            material.SetFloat("_OcclusionStrength",useMaps ? .45f : 0f);
            material.SetFloat("_Metallic",metallic);
            material.SetFloat("_Smoothness",smoothness);
            material.SetFloat("_SmoothnessTextureChannel",0f);
            if (useMaps)
            {
                material.EnableKeyword("_NORMALMAP");
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
                material.EnableKeyword("_OCCLUSIONMAP");
            }
            else
            {
                material.DisableKeyword("_NORMALMAP");
                material.DisableKeyword("_METALLICSPECGLOSSMAP");
                material.DisableKeyword("_OCCLUSIONMAP");
            }
            EditorUtility.SetDirty(material);
            report.materials.Add(new Status { path = path, shader = material.shader.name,
                baseMap = AssetDatabase.GetAssetPath(albedo), normalMap = AssetDatabase.GetAssetPath(normal),
                packedMask = AssetDatabase.GetAssetPath(mask), metallic = metallic, smoothnessMultiplier = smoothness,
                repeatsPerMetre = tile, transparent = material.GetFloat("_Surface") > .5f });
            return material;
        }

        private static Texture2D LoadTexture(string name)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(TextureFolder + "/" + name + ".png");
            if (texture == null) throw new InvalidOperationException("Missing surface map " + name);
            return texture;
        }

        private static void ReplaceMaterial(string prefabPath, Material material)
        {
            var prefab = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                foreach (var mesh in prefab.GetComponentsInChildren<MeshRenderer>())
                    mesh.sharedMaterial = material;
                PrefabUtility.SaveAsPrefabAsset(prefab,prefabPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
        }

        public static void Review()
        {
            ProductionBaselineAudit.RunSurfaces();
            ProductionBaselineAudit.CaptureView("07_laboratory.png",new Vector3(-3.5f,1.65f,9f),new Vector3(-8.7f,1.31f,9.4f));
            ProductionBaselineAudit.CaptureView("07_corridor.png",new Vector3(.2f,1.65f,5.5f),new Vector3(0,1.5f,20f));
            ProductionBaselineAudit.CaptureView("07_glass.png",new Vector3(-.6f,1.6f,1.7f),new Vector3(.1f,1.35f,3.2f));
            ProductionBaselineAudit.CaptureView("07_grey_floor.png",new Vector3(3.5f,1.65f,22.35f),new Vector3(10.4f,.2f,22.5f));
            ProductionBaselineAudit.CaptureView("07_surface_detail.png",new Vector3(-6.15f,1.45f,9.35f),new Vector3(-6.6f,.71f,10.8f));
        }

        private static Color Hex(string value)
        {
            if (!ColorUtility.TryParseHtmlString(value,out var color)) throw new ArgumentException(value);
            return color;
        }
    }
}
