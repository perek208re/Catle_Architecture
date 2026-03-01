using Godot;
using System.Collections.Generic;
using System;
using Game.Data;
using Game.Utils;
using Game.Editor;
using Тест.Scripts.utils;
using Тест.Scripts.data;
using Game.Editor.Modes;
using Game.RoomBrush;

public partial class RoomBrush : Node2D, Game.Editor.IBrush
{
    [ExportGroup("Map")]
    [Export] public TileMapLayer FloorLayer;
    [Export] public TileMapLayer WallLayer;

    [ExportGroup("Preview")]
    [Export] public TileMapLayer ErasePreviewLayer;
    [Export] public TileMapLayer FloorPreviewLayer;
    [Export] public TileMapLayer WallPreviewLayer;

    [ExportGroup("Floor Tile")]
    [Export] public int FloorSourceId = 0;
    [Export] public Vector2I FloorAtlas = new(0, 0);

    [ExportGroup("Walls Terrain")]
    [Export] public int WallTerrainSetId = 0;
    [Export] public int WallTerrainId = 0;
    [Export] public int WallSourceId = 0;
    [Export] public Vector2I WallAtlas = new(0, 0);

    [ExportGroup("Objects")]
    [Export] public TileMapLayer ObjectLayer;
    [Export] public TileMapLayer ObjectPreviewLayer;
    [Export] public ObjectPalette Palette;

    private RoomManager _roomManager;
    private TilePainter _tilePainter;
    private PreviewController _previewController;
    private ObjectManager _objectManager;

    private RoomCollection _rooms = new();
    private ObjectCollection _objects = new();

    private EditorManager _modeManager;
    private ColorRect _erasePreviewRect;
    private int FloorCellSize => FloorLayer?.TileSet != null ? (int)FloorLayer.TileSet.TileSize.X : 1;
    private int WallCellSize => WallLayer?.TileSet != null ? (int)WallLayer.TileSet.TileSize.X : 1;
    private int Ratio => Math.Max(1, FloorCellSize / WallCellSize);

    public override void _Ready()
    {
        if (FloorLayer == null || WallLayer == null)
        {
            GD.PushError("RoomBrush: призначте FloorLayer та WallLayer у інспекторі.");
            SetProcess(false);
            return;
        }
        if (FloorLayer.TileSet == null || WallLayer.TileSet == null)
        {
            GD.PushError("RoomBrush: для FloorLayer/WallLayer має бути призначений TileSet.");
            SetProcess(false);
            return;
        }

        FloorPreviewLayer.TileSet = FloorLayer.TileSet;
        WallPreviewLayer.TileSet = WallLayer.TileSet;
        ObjectPreviewLayer.TileSet = ObjectLayer.TileSet;

        _erasePreviewRect = new ColorRect
        {
            Color = new Color(1, 0, 0, 0.25f),
            Visible = false
        };
        AddChild(_erasePreviewRect);

        //Init
        _roomManager = new RoomManager(_rooms);
        _tilePainter = new TilePainter(FloorLayer, WallLayer, ObjectLayer);
        _previewController = new PreviewController(FloorPreviewLayer, WallPreviewLayer, ErasePreviewLayer);
        _objectManager = new ObjectManager(_objects, ObjectLayer, WallLayer, Palette, Ratio, _roomManager);

        _modeManager = EditorManager.GetInstance();
        _modeManager.GetMode<DrawMode>()?.Init(this);
        _modeManager.GetMode<EraseMode>()?.Init(this);
        _modeManager.GetMode<PlaceMode>()?.Init(this);
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey k && k.Pressed && !k.Echo)
        {
            if (Input.IsActionPressed("draw")) _modeManager.SetActiveMode("draw");
            if (Input.IsActionPressed("erase")) _modeManager.SetActiveMode("erase");
            if (Input.IsActionPressed("place")) _modeManager.SetActiveMode("place");
        }
        _modeManager.HandleInput(e);
    }

    //RoomManager & TilePainter
    public Vector2I GetMouseFloorCell()
    {
        var mouse = GetGlobalMousePosition();
        var local = FloorLayer.ToLocal(mouse);
        return FloorLayer.LocalToMap((Vector2I)local);
    }

    public void AddRoomRect(Vector2I a, Vector2I b)
    {
        var rect = MakeRect(a, b);
        _roomManager.AddRectAndMerge(rect);
        RepaintAll();
    }

    public void RemoveRoomAt(Vector2I cell)
    {
        var r = _roomManager.FindByFloorCell(cell);
        if (r == null) return;

        _objectManager.RemoveObjectsCascading(r.FloorCells);
        _roomManager.RemoveRoom(r);
        RepaintAll();
    }

    private Rect2I _prevPreviewRect;
    private bool _hasPrevPreview;
    public void UpdatePreview(Vector2I a, Vector2I b)
    {
        var rect = MakeRect(a, b);
        if (_hasPrevPreview && rect.Position == _prevPreviewRect.Position && rect.Size == _prevPreviewRect.Size)
            return;

        _prevPreviewRect = rect;
        _hasPrevPreview = true;

        var previewCells = new HashSet<Vector2I>(GridUtils.CellsInRect(rect));
        var wallCells = _roomManager.BuildWallCells(previewCells, Ratio);

        _previewController.UpdatePreview(rect, previewCells, wallCells,
            FloorSourceId, FloorAtlas,
            WallTerrainSetId, WallTerrainId,
            WallSourceId, WallAtlas);
    }

    public void RemoveRoomsInRect(Vector2I a, Vector2I b)
    {
        var rect = MakeRect(a, b);
        _tilePainter.EraseRect(FloorLayer, a, b);

        int minX = Math.Min(a.X, b.X);
        int maxX = Math.Max(a.X, b.X);
        int minY = Math.Min(a.Y, b.Y);
        int maxY = Math.Max(a.Y, b.Y);

        Vector2I start = new Vector2I(minX, minY) * Ratio, end = new Vector2I(maxX, maxY) * Ratio;
        end.X += Ratio - 1;
        end.Y += Ratio - 1;

        _tilePainter.EraseWallRect(start, end);

        var floorCells = new List<Vector2I>(GridUtils.CellsInRect(rect));
        _objectManager.RemoveObjectsCascading(floorCells);

        _roomManager.CarveRect(rect);
        RepaintAffected(rect.GrowIndividual(1, 1, 1, 1));
        ClearPreview();
    }

    public void UpdateErasePreview(Vector2I a, Vector2I b)
    {
        if (ErasePreviewLayer == null) return;
        var rect = MakeRect(a, b);
        _previewController.UpdateErasePreview(rect, ErasePreviewLayer, FloorSourceId, FloorAtlas);
    }

    public void ClearPreview()
    {
        _hasPrevPreview = false;
        RepaintAffected(_prevPreviewRect);
        _previewController.ClearPreview();
    }

    private static Rect2I MakeRect(Vector2I a, Vector2I b)
    {
        int x1 = Mathf.Min(a.X, b.X), y1 = Mathf.Min(a.Y, b.Y);
        int x2 = Mathf.Max(a.X, b.X), y2 = Mathf.Max(a.Y, b.Y);
        return new Rect2I(x1, y1, x2 - x1 + 1, y2 - y1 + 1);
    }

    // Paint/Repaint logic
    private void PaintRoom(RoomData room)
    {
        if (room == null) return;

        foreach (var cell in room.FloorCells)
        {
            _tilePainter.EraseFloorCell(cell);
            var end = cell * Ratio;
            end.X += Ratio - 1;
            end.Y += Ratio - 1;
            _tilePainter.EraseWallRect(cell * Ratio, end);
            _tilePainter.SetFloorCell(cell, FloorSourceId, FloorAtlas);
        }

        var wallCells = _roomManager.BuildWallCells(new HashSet<Vector2I>(room.FloorCells), Ratio);
        foreach (var cell in wallCells)
        {
            if (_objects.TryGetByOccupiedCell(cell, out var obj))
            {
                _objectManager.RemoveObjectAt(cell);
            }
        }

        _tilePainter.SetWallCells(wallCells, WallTerrainSetId, WallTerrainId, WallSourceId, WallAtlas);
    }

    private void RepaintAll()
    {
        _tilePainter.ClearAll();
        foreach (var room in _roomManager.Rooms)
            PaintRoom(room);
    }

    private void RepaintAffected(Rect2I area)
    {
        foreach (var room in _roomManager.Rooms)
        {
            bool intersects = false;
            foreach (var c in room.FloorCells)
            {
                if (area.HasPoint(c))
                {
                    intersects = true;
                    break;
                }
            }
            if (intersects) PaintRoom(room);
        }
    }

    //ObjectManager
    public Vector2I GetMouseObjectCell()
    {
        var mouse = GetGlobalMousePosition();
        var local = ObjectLayer.ToLocal(mouse);
        return ObjectLayer.LocalToMap((Vector2I)local);
    }

    public bool PlaceObject(string typeKey, int variantIndex, Vector2I objcell, int rotationStep)
    {
        if (_objectManager.PlaceObject(typeKey, variantIndex, objcell, rotationStep, out var placed))
            return true;
        return false;
    }

    public void RemoveObjectAt(Vector2I objcell) => _objectManager.RemoveObjectAt(objcell);

    public void UpdateObjectPreview(string typeKey, int variantIndex, Vector2I objcell, int rotationStep)
    {
        _objectManager.UpdateObjectPreview(typeKey, variantIndex, objcell, rotationStep, ObjectPreviewLayer);
    }

    public void ClearObjectPreview() => ObjectPreviewLayer?.Clear();
}
