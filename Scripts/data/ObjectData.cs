using Game.Utils;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Тест.Scripts.data
{
    public class ObjectData
    {
        public HashSet<Vector2I> FloorCells = new();
        public Vector2I Cell;
        public int SourceId;
        public Vector2I Atlas;
        public Vector2I Size;
    }

    public class ObjectCollection
    {

        private readonly List<ObjectData> _items = new();
        public IReadOnlyList<ObjectData> Items => _items;

        private readonly Dictionary<Vector2I, ObjectData> _byBaseCell = new();

        private readonly Dictionary<Vector2I, List<ObjectData>> _byFloorCell = new();

        private readonly Dictionary<Vector2I, ObjectData> _byOccupiedCell = new();

        // ========== Додавання ==========

        public void Add(ObjectData d)
        {
            _items.Add(d);
            _byBaseCell[d.Cell] = d;

            foreach (var fc in d.FloorCells)
            {
                if (!_byFloorCell.TryGetValue(fc, out var list))
                {
                    list = new List<ObjectData>();
                    _byFloorCell[fc] = list;
                }
                list.Add(d);
            }

            foreach (var c in GetOccupiedCells(d))
                _byOccupiedCell[c] = d;
        }

        // Search

        public bool TryGetByBaseCell(Vector2I cell, out ObjectData data)
            => _byBaseCell.TryGetValue(cell, out data);

        public bool TryGetByOccupiedCell(Vector2I cell, out ObjectData data)
            => _byOccupiedCell.TryGetValue(cell, out data);

        public IReadOnlyList<ObjectData> GetByFloorCell(Vector2I floorCell)
        {
            if (_byFloorCell.TryGetValue(floorCell, out var list))
                return list;
            return System.Array.Empty<ObjectData>();
        }

        public bool IsAreaFree(Rect2I rect)
        {
            foreach (var c in GridUtils.CellsInRect(rect))
            {
                if (_byOccupiedCell.ContainsKey(c))
                    return false;
            }
            return true;
        }

        public bool RemoveByBaseCell(Vector2I cell)
        {
            if (!_byBaseCell.TryGetValue(cell, out var data))
                return false;

            RemoveInternal(data);
            return true;
        }

        public void RemoveByFloorCell(Vector2I floorCell)
        {
            if (!_byFloorCell.TryGetValue(floorCell, out var list))
                return;
            foreach (var data in new List<ObjectData>(list))
                RemoveInternal(data);
        }

        public List<ObjectData> RemoveByFloorCells(IEnumerable<Vector2I> floorCells)
        {
            var toRemove = new HashSet<ObjectData>();

            foreach (var fc in floorCells)
            {
                if (_byFloorCell.TryGetValue(fc, out var list))
                {
                    foreach (var d in list)
                        toRemove.Add(d);
                }
            }

            var removed = new List<ObjectData>();
            foreach (var data in toRemove)
            {
                removed.Add(data);
                RemoveInternal(data);
            }

            return removed;
        }


        public List<ObjectData> CollectByFloorCells(IEnumerable<Vector2I> floorCells)
        {
            var list = new List<ObjectData>();

            foreach (var fc in floorCells)
            {
                if (_byFloorCell.TryGetValue(fc, out var objs))
                    list.AddRange(objs);
            }

            return list;
        }
        public void Clear()
        {
            _items.Clear();
            _byBaseCell.Clear();
            _byFloorCell.Clear();
            _byOccupiedCell.Clear();
        }

        private void RemoveInternal(ObjectData data)
        {
            _items.Remove(data);
            _byBaseCell.Remove(data.Cell);

            foreach (var fc in data.FloorCells)
            {
                if (_byFloorCell.TryGetValue(fc, out var list))
                {
                    list.Remove(data);
                    if (list.Count == 0)
                        _byFloorCell.Remove(fc);
                }
            }

            foreach (var c in GetOccupiedCells(data))
            {
                if (_byOccupiedCell.TryGetValue(c, out var d) && ReferenceEquals(d, data))
                    _byOccupiedCell.Remove(c);
            }
        }

        private static IEnumerable<Vector2I> GetOccupiedCells(ObjectData d)
        {
            var rect = new Rect2I(d.Cell - d.Size / 2, d.Size);
            return GridUtils.CellsInRect(rect);
        }
    }
}
