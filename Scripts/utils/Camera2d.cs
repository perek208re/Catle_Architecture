using Godot;
using System;
using System.Drawing;

public partial class Camera2d : Camera2D
{
	private bool dragging = false;
	private Vector2 lastMousePos;

	[Export] public float ZSpeed = 0.1f;
	[Export] public float MinZ = 0.2f;
	[Export] public float MaxZ = 1f;

	public Camera2d ()
	{
		GlobalPosition = new Vector2I(LimitRight / 2, LimitBottom / 2);
	}

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton.ButtonIndex == MouseButton.Right)
            {
                dragging = mouseButton.Pressed;
                lastMousePos = GetViewport().GetMousePosition();
            }

            if (mouseButton.Pressed)
            {
                if (mouseButton.ButtonIndex == MouseButton.WheelUp)
                {
                    ZoomAtMouse(+ZSpeed);
                }
                else if (mouseButton.ButtonIndex == MouseButton.WheelDown)
                {
                    ZoomAtMouse(-ZSpeed);
                }
            }
        }

        if (@event is InputEventMouseMotion motion && dragging)
        {
            Position -= motion.Relative * (1f / Zoom.X);
        }
    }

    private void ZoomAtMouse(float delta)
    {
        Vector2 pouse = GetGlobalMousePosition();

        Vector2 newZoom = (Zoom + Vector2.One * delta).Clamp(
            new Vector2(MinZ, MinZ),
            new Vector2(MaxZ, MaxZ)
        );
        Zoom = newZoom;
        Vector2 mouseWorldAfter = GetGlobalMousePosition();
        Position += pouse - mouseWorldAfter;
    }
}

