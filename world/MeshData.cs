using System.Collections.Generic;
using Godot;

public static class MeshData
{
    public static readonly Dictionary<Vector3I, Vector3[]> FaceVerts = new()
    {
        {
            Vector3I.Up,
            new Vector3[]
            {
                new Vector3(0, 1, 0),
                new Vector3(1, 1, 0),
                new Vector3(1, 1, 1),
                new Vector3(0, 1, 1),
            }
        },
        {
            Vector3I.Down,
            new Vector3[]
            {
                new Vector3(0, 0, 1),
                new Vector3(1, 0, 1),
                new Vector3(1, 0, 0),
                new Vector3(0, 0, 0),
            }
        },
        {
            Vector3I.Back,
            new Vector3[]
            {
                new Vector3(0, 1, 1),
                new Vector3(1, 1, 1),
                new Vector3(1, 0, 1),
                new Vector3(0, 0, 1),
            }
        },
        {
            Vector3I.Forward,
            new Vector3[]
            {
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0),
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
            }
        },
        {
            Vector3I.Right,
            new Vector3[]
            {
                new Vector3(1, 1, 1),
                new Vector3(1, 1, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 0, 1),
            }
        },
        {
            Vector3I.Left,
            new Vector3[]
            {
                new Vector3(0, 1, 0),
                new Vector3(0, 1, 1),
                new Vector3(0, 0, 1),
                new Vector3(0, 0, 0),
            }
        },
    };

    public static readonly Vector2[] FaceUvs =
    [
        new Vector2(0, 0),
        new Vector2(1, 0),
        new Vector2(1, 1),
        new Vector2(0, 1),
    ];
};
