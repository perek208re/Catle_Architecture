using System.Collections.Generic;
using Godot;
using Тест.Scripts.data; // RoomCollection, RoomData
using Game.Utils;
using Game.Data; // Vector2I etc.

namespace Game.RoomBrush
{
    public class RoomManager
    {
        private readonly RoomCollection _rooms;

        public RoomManager(RoomCollection rooms = null)
        {
            _rooms = rooms ?? new RoomCollection();
        }

        public IEnumerable<RoomData> Rooms => _rooms.Rooms;
        public RoomCollection InternalCollection => _rooms;

        public void AddRectAndMerge(Rect2I rect) => _rooms.AddRectAndMerge(rect);

        public void CarveRect(Rect2I rect) => _rooms.CarveRect(rect);

        public RoomData FindByFloorCell(Vector2I cell) => _rooms.FindByFloorCell(cell);

        public void RemoveRoom(RoomData room)
        {
            if (room == null) return;
            _rooms.Remove(room);
        }

        public HashSet<Vector2I> BuildWallCells(HashSet<Vector2I> floorCells, int ratio)
        {
            var inside = ExpandFloorToWallGrid(floorCells, ratio);
            var walls = new HashSet<Vector2I>();

            foreach (var p in inside)
            {
                bool up = inside.Contains(new Vector2I(p.X, p.Y - 1));
                bool down = inside.Contains(new Vector2I(p.X, p.Y + 1));
                bool left = inside.Contains(new Vector2I(p.X - 1, p.Y));
                bool right = inside.Contains(new Vector2I(p.X + 1, p.Y));

                if (!(up && down && left && right))
                {
                    walls.Add(p);
                    continue;
                }

                bool upLeftEmpty = !inside.Contains(new Vector2I(p.X - 1, p.Y - 1));
                bool upRightEmpty = !inside.Contains(new Vector2I(p.X + 1, p.Y - 1));
                bool downLeftEmpty = !inside.Contains(new Vector2I(p.X - 1, p.Y + 1));
                bool downRightEmpty = !inside.Contains(new Vector2I(p.X + 1, p.Y + 1));

                if ((up && left && upLeftEmpty) ||
                    (up && right && upRightEmpty) ||
                    (down && left && downLeftEmpty) ||
                    (down && right && downRightEmpty))
                {
                    walls.Add(p);
                }
            }
            return walls;
        }

        public HashSet<Vector2I> ExpandFloorToWallGrid(HashSet<Vector2I> floorCells, int r)
        {
            var inside = new HashSet<Vector2I>();
            foreach (var f in floorCells)
            {
                int wx0 = f.X * r;
                int wy0 = f.Y * r;
                for (int dy = 0; dy < r; dy++)
                    for (int dx = 0; dx < r; dx++)
                        inside.Add(new Vector2I(wx0 + dx, wy0 + dy));
            }
            return inside;
        }
    }
}