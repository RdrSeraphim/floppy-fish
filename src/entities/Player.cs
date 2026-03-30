using Godot;
using System;

public partial class Player : Area2D
{
	private static float _fallSpeed = 250.0f;
	private static float _angularSpeed = 175.0f;
	private static Vector2 momentum = Vector2.Down * _fallSpeed;

	private float OriginalRotation;

	private bool movementPermitted = true;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Name = "Player";
		GetNode<CollisionPolygon2D>("CollisionPolygon2D").Disabled = false;
		Position = GetViewportRect().GetCenter() + new Vector2(-125, -150);
		OriginalRotation = RotationDegrees;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Vector2 inputVelocity = Vector2.Zero;

		float potentialRotation = RotationDegrees + (_angularSpeed * (float)delta);

		if (potentialRotation > 45.0f)
		{
			RotationDegrees += 10f / 100;
		}
		else
		{
			RotationDegrees = potentialRotation;
		}

		if (Input.IsActionJustReleased("boing") && movementPermitted)
		{
			GD.Print("boing");
			GetNode<AudioStreamPlayer>("AudioStreamPlayer").Play(fromPosition: 0.04f);
			inputVelocity.Y -= 45f;
			RotationDegrees = -55.0f;
		}

		if (Input.IsActionJustReleased("restart"))
		{
			GD.Print("restart triggered");
			EmitSignal(SignalName.RestartGame);
			Position = GetViewportRect().GetCenter() + new Vector2(-125, -150);
			movementPermitted = true;
			Rotation = OriginalRotation;
		}

		if (inputVelocity.Length() > 0)
		{
			inputVelocity *= _fallSpeed;
		}

		Position += (momentum + inputVelocity) * (float)delta;
	}

	public void OnAreaEntered(Area2D area)
	{
		GD.Print("hit a pipe, owie");
		//GetNode<Parallax2d>("../../Background").Autoscroll = Vector2.Zero;
		EmitSignal(SignalName.Hit);
		DisallowMovement();
		//GetNode<CollisionPolygon2D>("CollisionPolygon2D").SetDeferred(CollisionPolygon2D.PropertyName.Disabled, true);
	}

	public void DisallowMovement()
	{
		movementPermitted = false;
	}

	[Signal]
	public delegate void HitEventHandler();
	
	[Signal]
	public delegate void RestartGameEventHandler();
}
