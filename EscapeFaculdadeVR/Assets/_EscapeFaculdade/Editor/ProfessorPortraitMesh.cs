using UnityEditor;
using UnityEngine;

namespace EscapeFaculdade.EditorTools
{
    public static class ProfessorPortraitMesh
    {
        private const string Path = "Assets/_EscapeFaculdade/Art/UI/ProfessorProporcoes.asset";

        // Horizontal sections measured on the approved 887 x 1774 portrait.
        // The chin anchors the head. Only the forehead has extra vertical compression.
        [MenuItem("EscapeFaculdade/Arte/Recriar proporções do professor")]
        public static void Rebuild()
        {
            const float height = 1774f;
            const float chin = 316f;
            const float brow = 171f;
            const float hairline = 109f;
            const float headScale = .89f;
            const float foreheadScale = .67f;
            float[] rows = { 0, 60, hairline, brow, 198, 224, 242, 260, 275, 290, 305, chin, 330, 345, 360,
                405, 475, 560, 655, 780, 920, 1040, 1190, 1340, 1510, 1650, 1700, height };
            // Short spans across the neck prevent shear along the triangle diagonals.
            float[] columns = { -.5f, -.39f, -.32f, -.27f, -.21f, -.17f, -.14f, -.10f, -.06f, -.03f,
                0, .03f, .06f, .10f, .14f, .17f, .21f, .27f, .32f, .39f, .5f };
            int width = columns.Length;
            var vertices = new Vector3[rows.Length * width];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[6 * (rows.Length - 1) * (width - 1)];
            int t = 0;
            for (int i = 0; i < rows.Length; i++)
            {
                float y = rows[i];
                float forehead = Mathf.Clamp(brow - y, 0, brow - hairline);
                float displayY = y + Mathf.Max(0, chin - y) * (1 - headScale)
                    + forehead * (headScale - foreheadScale);
                float transition = Mathf.InverseLerp(260, 360, y);
                float scale = Mathf.SmoothStep(headScale, 1, transition);
                for (int j = 0; j < width; j++)
                {
                    int index = i * width + j;
                    float x = columns[j] * scale;
                    float v = .5f - displayY / height;
                    float depth = Relief(Mathf.Abs(x), y);
                    // Preserve the original projection at the starting eye, with binocular parallax.
                    float perspective = 1f - depth / 1.67f;
                    vertices[index] = new Vector3(x * perspective, .3045f + (v - .3045f) * perspective, -depth);
                    uv[index] = new Vector2(.5f + columns[j], 1 - y / height);
                    if (i == rows.Length - 1 || j == width - 1) continue;
                    triangles[t++] = index;
                    triangles[t++] = index + 1;
                    triangles[t++] = index + width;
                    triangles[t++] = index + width;
                    triangles[t++] = index + 1;
                    triangles[t++] = index + width + 1;
                }
            }

            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(Path);
            bool create = mesh == null;
            if (create) mesh = new Mesh { name = "ProfessorProporcoes" };
            mesh.Clear();
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (create) AssetDatabase.CreateAsset(mesh, Path);
            else EditorUtility.SetDirty(mesh);
            AssetDatabase.SaveAssets();
        }

        private static float Relief(float x, float y)
        {
            float Dome(float a, float b) => Mathf.Pow(Mathf.Max(0, 1 - a * a - b * b), .72f);
            float face = .108f * Dome(x / .144f, (y - 186) / 175f)
                + .023f * Dome(x / .043f, (y - 222) / 47f);
            float chest = .091f * Dome(x / .276f, (y - 612) / 392f);
            float arm = .062f * Dome((x - .31f) / .099f, (y - 786) / 353f);
            float leg = .051f * Dome((x - .151f) / .147f, (y - 1320) / 498f);
            return face + Mathf.Max(chest, arm) + leg;
        }
    }
}
