using Godot;
using System.Collections.Generic;

namespace Game.Utils
{
    public static class GridUtils
    {
        public static IEnumerable<Vector2I> CellsInRect(Rect2I r)
        {
            for (int y = r.Position.Y; y < r.Position.Y + r.Size.Y; y++)
                for (int x = r.Position.X; x < r.Position.X + r.Size.X; x++)
                    yield return new Vector2I(x, y);
        }
        // GridUtils.cs
        public static List<HashSet<Vector2I>> ConnectedComponents(HashSet<Vector2I> cells)
        {
            var result = new List<HashSet<Vector2I>>();
            var visited = new HashSet<Vector2I>();

            foreach (var start in cells)
            {
                if (visited.Contains(start)) continue;

                var comp = new HashSet<Vector2I>();
                var q = new Queue<Vector2I>();
                q.Enqueue(start);
                visited.Add(start);

                while (q.Count > 0)
                {
                    var p = q.Dequeue();
                    comp.Add(p);

                    // 4-сусідність
                    var nbs = new[]
                    {
                new Vector2I(p.X+1, p.Y),
                new Vector2I(p.X-1, p.Y),
                new Vector2I(p.X, p.Y+1),
                new Vector2I(p.X, p.Y-1),
            };

                    foreach (var n in nbs)
                    {
                        if (!visited.Contains(n) && cells.Contains(n))
                        {
                            visited.Add(n);
                            q.Enqueue(n);
                        }
                    }
                }

                result.Add(comp);
            }

            return result;
        }
    }
}
