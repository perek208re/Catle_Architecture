using Godot;

namespace Game.Editor.Modes
{
    public partial class EraseMode : EditorMode
    {
        private bool _dragging;
        private Vector2I _start;
        private Vector2I _end;
        private Vector2I _lastEndCell;
        private Resource place = ResourceLoader.Load("res://Assets/mouse/erase.png");

        public override void HandleInput(InputEvent e)
        {
            if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
            {
                _dragging = true;
                _start = Brush.GetMouseFloorCell();
                _end = _start;
                Brush.UpdateErasePreview(_start, _end);
            }
            else if (e is InputEventMouseMotion && _dragging)
            {
                _end = Brush.GetMouseFloorCell();
                if (_lastEndCell != _end)
                    Brush.UpdateErasePreview(_start, _end);
                _lastEndCell = _end;
            }
            else if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } && _dragging)
            {
                _dragging = false;
                _end = Brush.GetMouseFloorCell();
                Brush.RemoveRoomsInRect(_start, _end);
                Brush.ClearPreview();
            }
        }

        public override void OnEnter()
        {
            base.OnEnter();
            Input.SetCustomMouseCursor(place);
        }

        public override void OnExit()
        {
            base.OnExit();
            _start = Vector2I.Zero;
            _end = Vector2I.Zero;
            _lastEndCell = Vector2I.Zero;
            _dragging = false;
            Brush.ClearPreview();
        }
    }
}
