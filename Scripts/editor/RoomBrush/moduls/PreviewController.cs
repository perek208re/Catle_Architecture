using Game.Utils;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game.RoomBrush
{
    public class PreviewController
    {
        private readonly TileMapLayer _floorPreview;
        private readonly TileMapLayer _wallPreview;
        private readonly TileMapLayer _erasePreview;
        private Rect2I _prevRect;
        private bool _hasPrev;

        public PreviewController(TileMapLayer floorPreview, TileMapLayer wallPreview, TileMapLayer erasePreview)
        {
            _floorPreview = floorPreview;
            _wallPreview = wallPreview;
            _erasePreview = erasePreview;
        }

        public void ClearPreview()
        {
            _hasPrev = false;
            _floorPreview?.Clear();
            _wallPreview?.Clear();
            _erasePreview?.Clear();
        }

        public void UpdatePreview(Rect2I rect, HashSet<Vector2I> previewCells, HashSet<Vector2I> wallCells,
            int floorSourceId, Vector2I floorAtlas, int wallTerrainSetId, int wallTerrainId, int wallSourceId, Vector2I wallAtlas)
        {
            if (_hasPrev && rect.Position == _prevRect.Position && rect.Size == _prevRect.Size)
                return;

            _prevRect = rect;
            _hasPrev = true;

            _floorPreview?.Clear();
            _wallPreview?.Clear();

            if (_floorPreview != null)
            {
                foreach (var c in previewCells)
                    _floorPreview.SetCell(c, floorSourceId, floorAtlas);
            }

            if (_wallPreview != null)
            {
                if (wallTerrainSetId >= 0)
                {
                    var arr = new Godot.Collections.Array<Vector2I>(wallCells.ToArray());
                    _wallPreview.SetCellsTerrainConnect(arr, wallTerrainSetId, wallTerrainId, true);
                }
                else
                {
                    foreach (var w in wallCells)
                        _wallPreview.SetCell(w, wallSourceId, wallAtlas);
                }
            }
        }

        public void UpdateErasePreview(Rect2I rect, TileMapLayer eraseLayer, int floorSourceId, Vector2I floorAtlas)
        {
            if (eraseLayer == null) return;
            eraseLayer.Clear();
            eraseLayer.Modulate = new Color(1, 0.4f, 0.4f, 0.9f);

            foreach (var c in GridUtils.CellsInRect(rect))
                eraseLayer.SetCell(c, floorSourceId, floorAtlas);
        }
    }
}