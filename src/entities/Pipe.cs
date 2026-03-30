using System.Linq;
using Godot;
using Godot.Collections;

public partial class Pipe : Area2D
{
	private bool stopScrolling = false;
	private bool shouldTrack = false;

	public float Width { get; set; }
	public float Height { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Width = GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect().Size.X;
		Height = GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect().Size.Y;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

		if (!stopScrolling)
		{
			Position += Vector2.Left * 75f * (float)delta;
		}

		if (shouldTrack)
		{
			GD.Print("pipe width: " + Width);
			GD.Print("pipe pos: " + Position);
		}
	}
	
	public void ShouldTrack()
	{
		shouldTrack = true;
	}

	public void StopScroll()
	{
		stopScrolling = true;
	}
}
