using Godot;
using System.Collections.Generic;
using Game.Utils;
using System.Linq;

namespace Game.Data
{
    public class RoomData
    {
        public HashSet<Vector2I> FloorCells { get; } = new();

        public RoomData() { }
        public RoomData(IEnumerable<Vector2I> cells) { FloorCells.UnionWith(cells); }

        public void AddRect(Rect2I rect) => FloorCells.UnionWith(GridUtils.CellsInRect(rect));
        public void Merge(RoomData other) => FloorCells.UnionWith(other.FloorCells);

        public bool ContainsFloorCell(Vector2I c) => FloorCells.Contains(c);

        public bool Intersects(HashSet<Vector2I> cells) => FloorCells.Overlaps(cells);
    }
    public class RoomCollection
    {
        private readonly List<RoomData> _rooms = new();
        public IReadOnlyList<RoomData> Rooms => _rooms;

        public void Clear() => _rooms.Clear();

        public void AddRectAndMerge(Rect2I rect)
        {
            var newCells = new HashSet<Vector2I>(GridUtils.CellsInRect(rect));
            var overlaps = _rooms.Where(r => r.Intersects(newCells)).ToList();

            if (overlaps.Count == 0)
            {
                _rooms.Add(new RoomData(newCells));
                return;
            }
            
            var baseRoom = overlaps[0];
            for (int i = 1; i < overlaps.Count; i++)
            {
                baseRoom.Merge(overlaps[i]);
                _rooms.Remove(overlaps[i]);
            }
            baseRoom.FloorCells.UnionWith(newCells);
        }

        public RoomData FindByFloorCell(Vector2I c) =>
            _rooms.FirstOrDefault(r => r.ContainsFloorCell(c));

        public void Remove(RoomData r) => _rooms.Remove(r);

        public void CarveRect(Rect2I rect)
        {
            var toProcess = _rooms.ToList();

            foreach (var room in toProcess)
            {
                var remaining = new HashSet<Vector2I>(room.FloorCells);
                foreach (var c in Game.Utils.GridUtils.CellsInRect(rect))
                    remaining.Remove(c);

                if (remaining.Count == room.FloorCells.Count)
                    continue;

                _rooms.Remove(room);

                if (remaining.Count == 0)
                    continue;

                var components = Game.Utils.GridUtils.ConnectedComponents(remaining);

                foreach (var comp in components)
                    _rooms.Add(new RoomData(comp));
            }
        }
    }
}
