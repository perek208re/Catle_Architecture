using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Тест.Scripts.utils;

namespace Game.RoomBrush
{
    public class TilePainter
    {
        private readonly TileMapLayer _floorLayer;
        private readonly TileMapLayer _wallLayer;
        private readonly TileMapLayer _objectLayer;
        private readonly TileMapTools _tools = new TileMapTools();

        public TilePainter(TileMapLayer floorLayer, TileMapLayer wallLayer, TileMapLayer objectLayer = null)
        {
            _floorLayer = floorLayer;
            _wallLayer = wallLayer;
            _objectLayer = objectLayer;
        }

        public void ClearAll()
        {
            _floorLayer?.Clear();
            _wallLayer?.Clear();
        }

        public void EraseRect(TileMapLayer layer, Vector2I a, Vector2I b)
        {
            _tools.EraseRect(layer, a, b);
        }

        public void SetFloorCell(Vector2I cell, int sourceId, Vector2I atlas)
        {
            _floorLayer.SetCell(cell, sourceId, atlas);
        }

        public void EraseFloorCell(Vector2I cell)
        {
            _floorLayer.EraseCell(cell);
        }

        public void EraseWallRect(Vector2I a, Vector2I b)
        {
            _tools.EraseRect(_wallLayer, a, b);
        }

        public void SetWallCells(IEnumerable<Vector2I> wallCells, int terrainSetId, int terrainId, int sourceId, Vector2I atlas)
        {
            if (_wallLayer == null) return;
            if (terrainSetId >= 0)
            {
                var arr = new Godot.Collections.Array<Vector2I>(new List<Vector2I>(wallCells).ToArray());
                _wallLayer.SetCellsTerrainConnect(arr, terrainSetId, terrainId, true);
            }
            else
            {
                foreach (var w in wallCells)
                    _wallLayer.SetCell(w, sourceId, atlas);
            }
        }

        public void SetObjectCell(Vector2I cell, int sourceId, Vector2I atlas, int rotation = 0)
        {
            _objectLayer?.SetCell(cell, sourceId, atlas, 0, rotation);
        }

        public void ClearObjectCell(Vector2I cell)
        {
            _objectLayer?.SetCell(cell, -1);
        }
    }
}