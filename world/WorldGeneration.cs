using System;
using System.Collections.Generic;
using Godot;

[Tool]
public partial class WorldGeneration : MeshInstance3D
{
    [Export]
    public int worldSize = 50;

    private List<Vector3> verts = [];
    private List<Vector2> uvs = [];
    private List<Vector3> normals = [];
    private List<int> indices = [];

    public override void _Ready()
    {
        Godot.Collections.Array surfaceArray = [];
        surfaceArray.Resize((int)Mesh.ArrayType.Max);

        for (int i = 0; i < worldSize; i++)
        {
            for (int j = 0; j < worldSize; j++)
            {
                AddCube(new Vector3I(j, 0, i));
            }
        }

        surfaceArray[(int)Mesh.ArrayType.Vertex] = verts.ToArray();
        surfaceArray[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
        surfaceArray[(int)Mesh.ArrayType.Normal] = normals.ToArray();
        surfaceArray[(int)Mesh.ArrayType.Index] = indices.ToArray();

        //The Mesh must be ArrayMesh in the inspector
        var arrMesh = Mesh as ArrayMesh;
        if (arrMesh != null)
        {
            //Because i am testing with [Tool]
            arrMesh.ClearSurfaces();
            foreach (Node child in GetChildren())
                child.QueueFree();

            arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surfaceArray);
            CreateTrimeshCollision();
        }
    }

    public override void _Process(double delta) { }

    public void AddCube(Vector3I pos)
    {
        int vertsCount = verts.Count;
        Vector3 p = pos;

        verts.AddRange(
            new Vector3[]
            {
                // Top (+Y)
                p + new Vector3(0, 1, 0),
                p + new Vector3(1, 1, 0),
                p + new Vector3(1, 1, 1),
                p + new Vector3(0, 1, 1),
                // Bottom (-Y)
                p + new Vector3(0, 0, 1),
                p + new Vector3(1, 0, 1),
                p + new Vector3(1, 0, 0),
                p + new Vector3(0, 0, 0),
                // Front (+Z)
                p + new Vector3(0, 1, 1),
                p + new Vector3(1, 1, 1),
                p + new Vector3(1, 0, 1),
                p + new Vector3(0, 0, 1),
                // Back (-Z)
                p + new Vector3(1, 1, 0),
                p + new Vector3(0, 1, 0),
                p + new Vector3(0, 0, 0),
                p + new Vector3(1, 0, 0),
                // Right (+X)
                p + new Vector3(1, 1, 1),
                p + new Vector3(1, 1, 0),
                p + new Vector3(1, 0, 0),
                p + new Vector3(1, 0, 1),
                // Left (-X)
                p + new Vector3(0, 1, 0),
                p + new Vector3(0, 1, 1),
                p + new Vector3(0, 0, 1),
                p + new Vector3(0, 0, 0),
            }
        );

        Vector3[] faceNormals =
        {
            Vector3.Up,
            Vector3.Down,
            Vector3.Back,
            Vector3.Forward,
            Vector3.Right,
            Vector3.Left,
        };

        for (int face = 0; face < faceNormals.Length; face++)
        {
            int b = vertsCount + face * 4;

            uvs.AddRange(
                new Vector2[]
                {
                    new Vector2(0, 0),
                    new Vector2(1, 0),
                    new Vector2(1, 1),
                    new Vector2(0, 1),
                }
            );

            for (int i = 0; i < 4; i++)
                normals.Add(faceNormals[face]);

            indices.AddRange(new int[] { b, b + 1, b + 2, b, b + 2, b + 3 });
        }
    }
}
