using Godot;

public partial class Parallax2d : Parallax2D
{
	public bool ShouldScroll = false;
	private Vector2 OriginalAutoscroll;
	private Vector2 OriginalPosition;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ShouldScroll = true;
		OriginalPosition = Position;
		OriginalAutoscroll = Autoscroll;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (ShouldScroll)
		{
			Autoscroll = Vector2.Left * 100f;
		}
	}

	public void StopScrolling()
	{
		GD.Print("parallax2d stop");
		ShouldScroll = false;
		Autoscroll = Vector2.Zero;
	}
	
	public void RestartScrolling()
    {
		ShouldScroll = true;
		Position = OriginalPosition;
		Autoscroll = OriginalAutoscroll;
    }
}
