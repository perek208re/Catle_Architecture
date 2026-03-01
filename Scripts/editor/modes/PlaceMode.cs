using Godot;
using Тест.Scripts.utils;

namespace Game.Editor.Modes
{
    public partial class PlaceMode : EditorMode
    {
        public string TypeKey = "Throne - C";
        public int VariantIndex = 0;
        private int _rotationStep = 0;
        private Vector2I _lastCell;

        public void ApplySelectionFromPalette(string typeKey, int variantIndex)
        {
            TypeKey = typeKey;
            VariantIndex = variantIndex;

            var cell = Brush.GetMouseObjectCell();
            Brush.UpdateObjectPreview(TypeKey, VariantIndex, cell, _rotationStep);
        }

        public override void HandleInput(InputEvent e)
        {
            var cell = Brush.GetMouseObjectCell();

            if (e is InputEventMouseMotion)
            {
                if (cell != _lastCell)
                    Brush.UpdateObjectPreview(TypeKey, VariantIndex, cell, _rotationStep);
                _lastCell = cell;
            }

            if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
            {
                if (Brush.PlaceObject(TypeKey, VariantIndex, cell, _rotationStep))
                    Brush.UpdateObjectPreview(TypeKey, VariantIndex, cell, _rotationStep);
            }

            if (Input.IsActionPressed("delete"))
            {
                Brush.RemoveObjectAt(cell);
                Brush.UpdateObjectPreview(TypeKey, VariantIndex, cell, _rotationStep);
            }

            if (e is InputEventKey k && k.Pressed && !k.Echo)
            {
                if (Input.IsActionPressed("rotate"))
                    _rotationStep = TileMapTools.NextRotationStep(_rotationStep);

                Brush.UpdateObjectPreview(TypeKey, VariantIndex, cell, _rotationStep);
            }
        }

        public override void OnExit() => Brush.ClearObjectPreview();
    }
}
