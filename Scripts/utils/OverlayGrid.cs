using Godot;
using System;

public partial class OverlayGrid : TileMapLayer
{
    [Export] public int Width = 100;
    [Export] public int Height = 100;
    [Export] public Color GridColor = new Color(1, 1, 1, 0.3f);
    public override void _Ready()
	{
		QueueRedraw();
	}

	public override void _Draw()
	{
		var CellSize = TileSet.TileSize;
		for (int x = 0; x <= Width; x++)
		{
			DrawLine(
				new Vector2(x * CellSize.X, 0),
				new Vector2(x * CellSize.X, Height * CellSize.X),
				GridColor
            );
		}

		for (int y = 0; y <= Height; y++)
		{
			DrawLine(
				new Vector2(0, y * CellSize.Y),
				new Vector2(Width * CellSize.Y, y * CellSize.Y),
				GridColor
            );
		}
	}
}
