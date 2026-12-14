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
            float[] rows = { 0, hairline, brow, 260, 275, 290, 305, chin, 330, 345, 360, height };
            // Short spans across the neck prevent shear along the triangle diagonals.
            float[] columns = { -.5f, -.14f, -.10f, -.06f, -.03f, 0, .03f, .06f, .10f, .14f, .5f };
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
                    vertices[index] = new Vector3(columns[j] * scale, .5f - displayY / height, 0);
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
    }
}
