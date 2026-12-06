using Godot;
using System;

public partial class CharacterBody3d : CharacterBody3D
{	
	
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;
	public const float WalkSpeed = 4.0f;
	public const float SprintSpeed = 8.0f;
	public const float Sensitivity = 0.0001f;
	public const double Acceleration = 2.0f;

	public const double LerpSpeed = 5.0f;

	private Vector3 _headTarget;
	private Vector3 _headActual;
	private Vector3 _cameraTarget;
	private Vector3 _cameraActual;

	public override void _Ready()
	{
		var head = GetNode<Node3D>("World/ActualHead");
		var camera = GetNode<Camera3D>("World/ActualHead/ActualCamera");
		_headActual = head.Position;
		_headTarget = _headActual;

		_cameraActual = camera.Position;
		_cameraTarget = _cameraActual;

		Input.MouseMode = Input.MouseModeEnum.Captured;
		

	}

	public void _unhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotionEvent)
		{
			// Rotate the camera based on the mouse motion.
			RotateY(-mouseMotionEvent.Relative.X * Sensitivity);
			var head = GetNode<Node3D>("World/ActualHead");
			head.RotateX(-mouseMotionEvent.Relative.Y * Sensitivity);

			// Clamp the camera's vertical rotation to prevent flipping.
			var headRotation = head.Rotation;
			headRotation.X = Mathf.Clamp(headRotation.X, -Mathf.Pi / 2, Mathf.Pi / 2);
			head.Rotation = headRotation;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;
		_headActual.X = (float)Mathf.Lerp(_headActual.X, _headTarget.X, LerpSpeed);
		_headActual.Y = (float)Mathf.Lerp(_headActual.Y, _headTarget.Y, LerpSpeed);
		_cameraActual.X = (float)Mathf.LerpAngle(_cameraActual.X, _cameraTarget.X, LerpSpeed*Acceleration*delta);
		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
