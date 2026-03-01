using Godot;

namespace Game.Editor.Modes
{
    public partial class DrawMode : EditorMode
    {
        private bool _dragging;
        private Vector2I _start;
        private Vector2I _end;
        private Vector2I _lastEnd;
        private Resource draw = ResourceLoader.Load("res://Assets/mouse/trowel.png");

        public override void HandleInput(InputEvent e)
        {
            if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
            {
                _dragging = true;
                _start = Brush.GetMouseFloorCell();
                _end = _start;
                Brush.UpdatePreview(_start, _end);
            }
            else if (e is InputEventMouseMotion && _dragging)
            {
                _end = Brush.GetMouseFloorCell();
                if (_lastEnd != _end)
                    Brush.UpdatePreview(_start, _end);
                _lastEnd = _end;
            }
            else if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } && _dragging)
            {
                _dragging = false;
                _end = Brush.GetMouseFloorCell();
                Brush.AddRoomRect(_start, _end);
                Brush.ClearPreview();
            }
            else if (Input.IsActionPressed("delete"))
            {
                var cell = Brush.GetMouseFloorCell();
                Brush.RemoveRoomAt(cell);
            }
        }

        public override void OnEnter()
        {
            base.OnEnter();
            Input.SetCustomMouseCursor(draw);
        }

        public override void OnExit()
        {
            base.OnExit();
            _start = Vector2I.Zero;
            _end = Vector2I.Zero;
            _lastEnd = Vector2I.Zero;
            _dragging = false;
            Brush.ClearPreview();
        }
    }
}
