using Game.Utils;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Тест.Scripts.data;

namespace Game.RoomBrush
{
    public class ObjectManager
    {
        private readonly ObjectCollection _objects;
        private readonly TileMapLayer _objectLayer;
        private readonly TileMapLayer _wallLayer;
        private readonly ObjectPalette _palette;
        private readonly RoomManager _roomManager;
        private readonly int _ratio;

        public ObjectManager(ObjectCollection objects, TileMapLayer objectLayer, 
            TileMapLayer wallLayer, ObjectPalette palette, int ratio, RoomManager roomManager)
        {
            _objects = objects;
            _objectLayer = objectLayer;
            _wallLayer = wallLayer;
            _palette = palette;
            _ratio = ratio;
            _roomManager = roomManager;
        }

        public bool TryGetPaletteEntry(string typeKey, out ObjectType entry)
        {
            entry = null;
            if (_palette == null) return false;
            return _palette.TryGet(typeKey, out entry);
        }

        public bool CanPlaceObject(ObjectType entry, Vector2I baseCell, int rotationStep)
        {
            var size = GetRotatedSize(entry.Size, rotationStep);
            var rect = new Rect2I(baseCell - size / 2, size);

            foreach (var c in GridUtils.CellsInRect(rect))
            {
                int sourceId = _wallLayer.GetCellSourceId(c);
                if (sourceId != -1)
                    return false;
            }

            if (!_objects.IsAreaFree(rect))
                return false;

            var floorCells = GetFloorCellsForObject(rect);
            if (floorCells.Count == 0)
                return false;

            var firstFloor = floorCells.First();
            var room = _roomManager.FindByFloorCell(firstFloor);
            if (room == null)
                return false;

            foreach (var fc in floorCells)
                if (!room.FloorCells.Contains(fc))
                    return false;

            return true;
        }

        public bool PlaceObject(string typeKey, int variantIndex, Vector2I baseCell, int rotationStep, out ObjectData placed)
        {
            placed = null;
            if (_objectLayer == null || _palette == null) return false;
            if (!_palette.TryGet(typeKey, out var entry)) return false;
            if (variantIndex < 0 || variantIndex >= entry.Variants.Count) return false;

            if (!CanPlaceObject(entry, baseCell, rotationStep))
                return false;

            var atlas = entry.Variants[variantIndex];
            _objectLayer.SetCell(baseCell, entry.SourceId, atlas, 0, rotationStep);

            var size = GetRotatedSize(entry.Size, rotationStep);
            var rect = new Rect2I(baseCell - size / 2, size);
            var floorCells = GetFloorCellsForObject(rect);

            placed = new ObjectData
            {
                Cell = baseCell,
                SourceId = entry.SourceId,
                Atlas = atlas,
                Size = size,
                FloorCells = floorCells
            };

            _objects.Add(placed);
            return true;
        }

        public void RemoveObjectAt(Vector2I objcell)
        {
            if (!_objects.TryGetByOccupiedCell(objcell, out var data))
                return;

            _objects.RemoveByBaseCell(data.Cell);
            _objectLayer.SetCell(data.Cell, -1);
        }

        public void RemoveObjectsCascading(IEnumerable<Vector2I> floorCells)
        {
            var objects = _objects.CollectByFloorCells(floorCells);
            foreach (var data in objects)
            {
                _objectLayer.SetCell(data.Cell, -1);
                _objects.RemoveByBaseCell(data.Cell);
            }
        }

        public void UpdateObjectPreview(string typeKey, int variantIndex, Vector2I objcell, int rotationStep, TileMapLayer previewLayer)
        {
            if (previewLayer == null || _palette == null) return;
            previewLayer.Clear();
            if (!_palette.TryGet(typeKey, out var entry)) return;
            if (variantIndex < 0 || variantIndex >= entry.Variants.Count) return;

            previewLayer.Modulate = CanPlaceObject(entry, objcell, rotationStep)
                ? new Color(1, 1, 1, 0.6f)
                : new Color(1, 0.4f, 0.4f, 0.8f);

            previewLayer.SetCell(objcell, entry.SourceId, entry.Variants[variantIndex], 0, rotationStep);
        }

        private HashSet<Vector2I> GetFloorCellsForObject(Rect2I objRect)
        {
            var result = new HashSet<Vector2I>();
            int r = _ratio;
            foreach (var c in GridUtils.CellsInRect(objRect))
            {
                var floor = new Vector2I(c.X / r, c.Y / r);
                result.Add(floor);
            }
            return result;
        }

        private Vector2I GetRotatedSize(Vector2I baseSize, int rotationStep)
        {
            return (rotationStep & 1) == 1 ? new Vector2I(baseSize.Y, baseSize.X) : baseSize;
        }
    }
}
