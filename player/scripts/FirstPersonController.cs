using System;
using Godot;

public partial class FirstPersonController : CharacterBody3D
{
	[Export]
	public float speed = 2.0f;

	[Export]
	public float sprintSpeed = 4.0f;

	[Export]
	public float jumpForce = 4.0f;

	[Export]
	public float sensitivity = 0.003f;

	[Export]
	public Camera3D camera;

	private float currentSpeed;

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
		currentSpeed = speed;
	}

	public override void _Process(double delta) { }

	public override void _PhysicsProcess(double delta)
	{
		Gravity(delta);

		if (Input.IsActionPressed("jump"))
			Jump();

		if (Input.IsActionPressed("run"))
			currentSpeed = sprintSpeed;
		if (Input.IsActionJustReleased("run"))
			currentSpeed = speed;

		Movement();
		MoveAndSlide();
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion eventMouseMotion)
			RotateView(eventMouseMotion);
	}

	public void Gravity(double delta)
	{
		if (!IsOnFloor())
		{
			Velocity += GetGravity() * (float)delta;
		}
	}

	public void Movement()
	{
		Vector2 input = Input.GetVector("left", "right", "forward", "back");
		Vector3 velocity = Velocity;
		Vector3 direction = Transform.Basis * new Vector3(input.X, 0, input.Y);
		velocity.X = direction.X * currentSpeed;
		velocity.Z = direction.Z * currentSpeed;
		Velocity = velocity;
	}

	public void RotateView(InputEventMouseMotion eventMouseMotion)
	{
		RotateY(-eventMouseMotion.Relative.X * sensitivity);
		camera.RotateX(-eventMouseMotion.Relative.Y * sensitivity);
		Vector3 rot = camera.Rotation;
		rot.X = Mathf.Clamp(rot.X, Mathf.DegToRad(-89), Mathf.DegToRad(89));
		camera.Rotation = rot;
	}

	public void Jump()
	{
		if (!IsOnFloor())
			return;
		Vector3 velocity = Velocity;
		velocity.Y = jumpForce;
		Velocity = velocity;
	}

	public void MakeCameraCurrent()
	{
		camera.MakeCurrent();
	}
}
