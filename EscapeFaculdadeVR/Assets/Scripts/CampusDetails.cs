using System.IO;
using UnityEngine;

public sealed class CampusDetails : MonoBehaviour
{
    private Material shared;
    private Transform view;
    private Renderer[] areas;
    public bool Economy { get; set; }

    private void Start()
    {
        areas=GetComponentsInChildren<Renderer>();
        view=FindAnyObjectByType<VRGazeInteractor>().transform;
        InvokeRepeating(nameof(Visibility),0,.25f);
    }

    private void Visibility()
    {
        if (view == null) return;
        foreach (var area in areas)
            area.enabled = !Economy || area.bounds.SqrDistance(view.position) < 36;
    }
    public int Triangles { get; private set; }
    private void Awake()
    {
        shared = new Material(Resources.Load<Shader>("Noite/Detalhes"));
        using var stream = new MemoryStream(Resources.Load<TextAsset>("Noite/Campus").bytes);
        using var data = new BinaryReader(stream);
        int count = data.ReadInt32();
        for (int area=0; area<count; area++)
        {
            var obj = new GameObject(data.ReadString());
            obj.transform.SetParent(transform,false);
            int n = data.ReadInt32();
            var indices = new int[data.ReadInt32()];
            var positions = new Vector3[n];
            var normals = new Vector3[n];
            var uv = new Vector2[n];
            var colors = new Color32[n];
            for (int i=0; i<n; i++)
            {
                positions[i] = new Vector3(data.ReadSingle(),data.ReadSingle(),data.ReadSingle());
                normals[i] = new Vector3(data.ReadSingle(),data.ReadSingle(),data.ReadSingle());
                uv[i] = new Vector2(data.ReadSingle(),data.ReadSingle());
                Color c = new Color32(data.ReadByte(),data.ReadByte(),data.ReadByte(),255);
                colors[i] = QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;
            }
            for (int i=0; i<indices.Length; i++) indices[i] = data.ReadUInt16();
            Triangles += indices.Length / 3;
            var mesh = new Mesh { name = obj.name, vertices = positions, normals = normals,
                uv = uv, colors32 = colors, triangles = indices };
            mesh.UploadMeshData(true);
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = shared;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    private void OnDestroy()
    {
        foreach (var part in GetComponentsInChildren<MeshFilter>(true)) Destroy(part.sharedMesh);
        Destroy(shared);
    }
}
