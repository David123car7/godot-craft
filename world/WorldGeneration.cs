using System.Collections.Generic;
using Godot;

[Tool]
public partial class WorldGeneration : MeshInstance3D
{
    private List<Vector3> verts = [];
    private List<Vector2> uvs = [];
    private List<Vector3> normals = [];
    private List<int> indices = [];

    private Vector3[] faceNormals =
    {
        Vector3.Up,
        Vector3.Down,
        Vector3.Back,
        Vector3.Forward,
        Vector3.Right,
        Vector3.Left,
    };

    private readonly Blocks blocks = new();

    public override void _Ready()
    {
        RenderingServer.SetDebugGenerateWireframes(true); //For the Debug

        blocks.AddCube(new Vector3I(0, 0, 0));
        blocks.AddCube(new Vector3I(1, 0, 0));

        BuildMesh();
    }

    public override void _Process(double delta) { }

    public void AddFace(Vector3I pos, Vector3I face)
    {
        int x = verts.Count;
        foreach (var k in MeshData.FaceVerts[face])
        {
            verts.Add(pos + k);
        }
        uvs.AddRange(MeshData.FaceUvs);
        for (int i = 0; i < 4; i++)
            normals.Add(face);
        indices.AddRange(new int[] { x, x + 1, x + 2, x, x + 2, x + 3 });
    }

    public void BuildMesh()
    {
        Godot.Collections.Array surfaceArray = [];
        surfaceArray.Resize((int)Mesh.ArrayType.Max);

        verts = [];
        uvs = [];
        normals = [];
        indices = [];

        foreach (var block in blocks.BlocksData)
        {
            var faces = blocks.GetCubeFaces(block);
            foreach (var face in faces)
            {
                AddFace(block, face);
            }
        }

        surfaceArray[(int)Mesh.ArrayType.Vertex] = verts.ToArray();
        surfaceArray[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
        surfaceArray[(int)Mesh.ArrayType.Normal] = normals.ToArray();
        surfaceArray[(int)Mesh.ArrayType.Index] = indices.ToArray();

        var arrMesh = Mesh as ArrayMesh;
        if (arrMesh != null)
        {
            arrMesh.ClearSurfaces();
            arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surfaceArray);
        }
    }
}
