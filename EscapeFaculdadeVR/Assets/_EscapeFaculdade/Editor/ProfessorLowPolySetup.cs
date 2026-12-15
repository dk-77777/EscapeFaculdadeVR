using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EscapeFaculdade.EditorTools
{
    public static class ProfessorLowPolySetup
    {
        private const string Art = "Assets/_EscapeFaculdade/Art/Professor/Referencia";
        private const string Fbx = Art + "/Professor_Referencia.fbx";
        private const string Prefab = "Assets/_EscapeFaculdade/Prefabs/ProfessorProvisorio.prefab";

        [MenuItem("Escape Faculdade/Arte/Instalar professor low poly")]
        public static void Run()
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(Fbx);
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.optimizeGameObjects = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.useFileScale = true;
            importer.SaveAndReimport();
            var shader = Shader.Find("EscapeFaculdade/Vigia");
            if (shader == null) throw new InvalidOperationException("Shader do professor ausente.");
            var textureFolder = Art + "/Texturas";
            Directory.CreateDirectory(textureFolder);
            AssetDatabase.Refresh();
            if (!File.Exists(textureFolder + "/Professor_Rosto_Bake.png"))
                importer.ExtractTextures(textureFolder);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { textureFolder }))
            {
                var tex = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                tex.maxTextureSize = 1024;
                tex.SaveAndReimport();
            }

            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Fbx);
            var root = PrefabUtility.LoadPrefabContents(Prefab);
            try
            {
                var holder = root.transform.Find("ModeloSubstituivel");
                var oldVisual = holder.Find("ProfessorLowPoly");
                if (oldVisual != null)
                    UnityEngine.Object.DestroyImmediate(oldVisual.gameObject);

                var model = (GameObject)PrefabUtility.InstantiatePrefab(asset, holder);
                model.name = "ProfessorLowPoly";
                var renderers = model.GetComponentsInChildren<SkinnedMeshRenderer>();
                if (renderers.Length == 0)
                    throw new InvalidOperationException("O FBX não contém malhas com esqueleto.");

                var bounds = renderers[0].bounds;
                foreach (var renderer in renderers)
                {
                    bounds.Encapsulate(renderer.bounds);
                    renderer.sharedMaterials = renderer.sharedMaterials.Select(source => ConvertMaterial(source, shader)).ToArray();
                    renderer.updateWhenOffscreen = false;
                }

                if (bounds.size.y is < 1.55f or > 2.0f || bounds.size.x > .92f)
                    throw new InvalidOperationException($"Proporções inesperadas do professor importado: {bounds.size}");

                var gait = model.AddComponent<ProfessorGait>();
                var skeleton = model.GetComponentsInChildren<Transform>();
                // The shoe centers project in front of the ankle bones.
                var ankles = (skeleton.Single(t => t.name == "Pel").position +
                    skeleton.Single(t => t.name == "Per").position) * .5f;
                var shoes = renderers.Single(r => r.name.StartsWith("Tênis", StringComparison.Ordinal));
                var shoeBounds = SkinBounds(shoes, holder);
                if (shoeBounds.center.z < holder.InverseTransformPoint(ankles).z)
                    model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                model.transform.localPosition = Vector3.up * -shoeBounds.min.y;
                var data = new SerializedObject(gait);
                BindPair(data, "thighs", "Coxa", skeleton);
                BindPair(data, "shins", "Perna", skeleton);
                BindPair(data, "upperArms", "Braco", skeleton);
                data.ApplyModifiedPropertiesWithoutUndo();
                holder.Find("Capsula").gameObject.SetActive(false);
                holder.Find("Marcador").gameObject.SetActive(false);

                if (PrefabUtility.SaveAsPrefabAsset(root, Prefab) == null)
                    throw new InvalidOperationException("Não foi possível salvar o visual do professor.");
                Debug.Log($"PROFESSOR_IMPORT_OK meshes={renderers.Length} triangles={renderers.Sum(r => r.sharedMesh.triangles.Length / 3)} bounds={bounds.size} footOffset={model.transform.localPosition.y:F3}");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            AssetDatabase.SaveAssets();
            var scene = EditorSceneManager.OpenScene(CampusIntegrationSetup.ScenePath);
            var agent = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<CampusProfessor>(true)).Single();
            if (agent.GetComponentInChildren<ProfessorGait>(true) == null)
                throw new InvalidOperationException("A cena Game não recebeu o novo modelo pelo prefab.");
            Debug.Log("PROFESSOR_GAME_SCENE_OK");
        }

        private static void BindPair(SerializedObject data, string property, string bone, Transform[] skeleton)
        {
            var pair = data.FindProperty(property);
            pair.arraySize = 2;
            pair.GetArrayElementAtIndex(0).objectReferenceValue = skeleton.Single(t => t.name == bone + "l");
            pair.GetArrayElementAtIndex(1).objectReferenceValue = skeleton.Single(t => t.name == bone + "r");
        }

        private static Bounds SkinBounds(SkinnedMeshRenderer renderer, Transform space)
        {
            var mesh = renderer.sharedMesh;
            var bindPoses = mesh.bindposes;
            var matrices = renderer.bones.Select((bone, i) =>
                space.worldToLocalMatrix * bone.localToWorldMatrix * bindPoses[i]).ToArray();
            var vertices = mesh.vertices;
            var weights = mesh.boneWeights;
            var bounds = new Bounds();
            for (int i = 0; i < vertices.Length; i++)
            {
                var v = vertices[i];
                var w = weights[i];
                var point = matrices[w.boneIndex0].MultiplyPoint3x4(v) * w.weight0 +
                    matrices[w.boneIndex1].MultiplyPoint3x4(v) * w.weight1 +
                    matrices[w.boneIndex2].MultiplyPoint3x4(v) * w.weight2 +
                    matrices[w.boneIndex3].MultiplyPoint3x4(v) * w.weight3;
                if (i == 0)
                    bounds = new Bounds(point, Vector3.zero);
                else
                    bounds.Encapsulate(point);
            }

            return bounds;
        }

        private static Material ConvertMaterial(Material source, Shader shader)
        {
            var name = source.name;
            var baseName = name.Split('.')[0];
            var path = Art + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                // Blender appends numeric suffixes when regenerating a material.
                // Retain the Unity asset and its GUID across those exports.
                var existing = Directory.EnumerateFiles(Art, "*.mat")
                    .Select(Path.GetFileNameWithoutExtension)
                    .SingleOrDefault(candidate => candidate.Split('.')[0] == baseName);
                if (existing != null)
                    material = AssetDatabase.LoadAssetAtPath<Material>(Art + "/" + existing + ".mat");
            }
            if (material == null)
            {
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }

            string filename = baseName switch
            {
                "Rosto da referência" => "Professor_Rosto_Bake.png",
                "Professor_Mint" => "Professor_Mint_Base.png",
                _ => null
            };
            var texture = filename == null ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "/Texturas/" + filename);
            if (filename != null && texture == null)
                throw new InvalidOperationException($"Textura do professor ausente: {filename}");
            material.shader = shader;
            material.SetTexture("_BaseMap", texture);
            int region = baseName switch
            {
                "Professor_Mint" => 1,
                "Oliva" => 2,
                "Pele braços" or "Pele do pescoço" => 3,
                "Grafite" => 4,
                _ => 0
            };
            material.SetFloat("_Region", region);
            if (region > 0)
            {
                var portrait = AssetDatabase.LoadAssetAtPath<Texture2D>(
                    "Assets/_EscapeFaculdade/Art/UI/ProfessorAbertura.png");
                if (portrait == null) throw new InvalidOperationException("Retrato de abertura ausente.");
                material.SetTexture("_Portrait", portrait);
            }
            material.SetColor("_BaseColor", texture == null ? source.color : Color.white);
            material.SetFloat("_Fabric", baseName == "Oliva" || baseName == "Grafite" ? 1f : 0f);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
