using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game.Editor
{
    public interface IBrush
    {
        Vector2I GetMouseFloorCell();
        void UpdatePreview(Vector2I a, Vector2I b);
        void UpdateErasePreview(Vector2I a, Vector2I b);
        void ClearPreview();
        void AddRoomRect(Vector2I a, Vector2I b);
        void RemoveRoomAt(Vector2I cell);
        void RemoveRoomsInRect(Vector2I a, Vector2I b);

        Vector2I GetMouseObjectCell();
        bool PlaceObject(string typeKey, int variantIndex, Vector2I objcell, int rotationStep);
        void RemoveObjectAt(Vector2I objcell);
        void UpdateObjectPreview(string typeKey, int variantIndex, Vector2I objcell, int rotationStep);
        void ClearObjectPreview();
    }
}