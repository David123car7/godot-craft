using System;
using Godot;

public partial class DebugController : Node3D
{
	[Export]
	public float sensitivity = 0.003f;

	[Export]
	public float speed = 12f;

	[Export]
	public Camera3D camera;

	private bool isWireframe = false;

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion eventMouseMotion)
			RotateView(eventMouseMotion);
	}

	public void Movement(double delta)
	{
		Vector2 input = Input.GetVector("left", "right", "forward", "back");
		Vector3 direction = camera.GlobalBasis * new Vector3(input.X, 0, input.Y);
		GlobalPosition += direction * speed * (float)delta;
	}

	public override void _Process(double delta) { }

	public override void _PhysicsProcess(double delta)
	{
		Movement(delta);

		if (Input.IsActionJustReleased("tab"))
		{
			GetViewport().DebugDraw = isWireframe
				? Viewport.DebugDrawEnum.Disabled
				: Viewport.DebugDrawEnum.Wireframe;
			isWireframe = !isWireframe;
		}
	}

	public void RotateView(InputEventMouseMotion eventMouseMotion)
	{
		RotateY(-eventMouseMotion.Relative.X * sensitivity);
		camera.RotateX(-eventMouseMotion.Relative.Y * sensitivity);
		Vector3 rot = camera.Rotation;
		rot.X = Mathf.Clamp(rot.X, Mathf.DegToRad(-89), Mathf.DegToRad(89));
		camera.Rotation = rot;
	}

	public void MakeCameraCurrent()
	{
		camera.MakeCurrent();
	}
}
