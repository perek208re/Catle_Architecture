using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Тест.Scripts.utils;

namespace Тест.Scripts.utils
{
    public partial class TileMapTools
    {
        public void FillRect(TileMapLayer layer, Vector2I p0, Vector2I p1, int sourceId = -1, Vector2I? atlasCoords = null, int alt = 0)
        {
            int minX = Math.Min(p0.X, p1.X);
            int maxX = Math.Max(p0.X, p1.X);
            int minY = Math.Min(p0.Y, p1.Y);
            int maxY = Math.Max(p0.Y, p1.Y);

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    layer?.SetCell(new Vector2I(x, y), sourceId, atlasCoords, alt);
                }
            }
        }
        public void EraseRect(TileMapLayer layer, Vector2I p0, Vector2I p1)
        {
            int minX = Math.Min(p0.X, p1.X);
            int maxX = Math.Max(p0.X, p1.X);
            int minY = Math.Min(p0.Y, p1.Y);
            int maxY = Math.Max(p0.Y, p1.Y);

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    layer?.EraseCell(new Vector2I(x, y));
                }
            }
        }
        public void EraseRect(TileMapLayer layer, Rect2I rect)
        {
            for (int x = rect.Position.X; x < rect.End.X; x++)
            {
                for (int y = rect.Position.Y; y < rect.End.Y; y++)
                {
                    layer?.EraseCell(new Vector2I(x, y));
                }
            }
        }

        public static int NextRotationStep(int currentStep) => (currentStep + 1) & 3;

        public static void RotateTile(TileMapLayer layer, Vector2I cell, int rotationStep)
        {
            if (layer == null) return;

            int sourceId = layer.GetCellSourceId(cell);
            if (sourceId == -1) return;

            Vector2I atlas = layer.GetCellAtlasCoords(cell);
            int alt = layer.GetCellAlternativeTile(cell);

            alt = EnsureAlternativeForCell(layer, cell, sourceId, atlas, alt);
            if (alt == 0) return;

            TileData td = layer.GetCellTileData(cell);
            if (td == null) return;

            bool flipH = false, flipV = false, transpose = false;
            switch (rotationStep & 3)
            {
                case 0: flipH = false; flipV = false; transpose = false; break; // 0°
                case 1: flipH = true; flipV = false; transpose = true; break; // 90°
                case 2: flipH = true; flipV = true; transpose = false; break; // 180°
                case 3: flipH = false; flipV = true; transpose = true; break; // 270°
            }

            td.SetFlipH(flipH);
            td.SetFlipV(flipV);
            td.SetTranspose(transpose);

            var ts = layer.TileSet;
            if (ts != null)
            {
                var atlasSrc = ts.GetSource(sourceId) as TileSetAtlasSource;
                if (atlasSrc != null)
                {
                    var baseTd = atlasSrc.GetTileData(atlas, 0);
                    if (baseTd != null)
                    {
                        Vector2I baseOrigin = baseTd.GetTextureOrigin();
                        Vector2I rotatedOrigin = baseOrigin;

                        switch (rotationStep & 3)
                        {
                            case 0: // 0°
                                rotatedOrigin = baseOrigin;
                                break;

                            case 1: // 90°
                                rotatedOrigin = new Vector2I(baseOrigin.Y, baseOrigin.X);
                                break;

                            case 2: // 180°
                                rotatedOrigin = new Vector2I(baseOrigin.X, baseOrigin.Y);
                                break;

                            case 3: // 270°
                                rotatedOrigin = new Vector2I(baseOrigin.Y, baseOrigin.X);
                                break;
                        }


                        td.SetTextureOrigin(rotatedOrigin);
                    }
                }
            }

            layer.NotifyRuntimeTileDataUpdate();
            layer.UpdateInternals();
        }

        private static int EnsureAlternativeForCell(TileMapLayer layer, Vector2I cell, int sourceId, Vector2I atlas, int currentAlt)
        {
            if (currentAlt != 0)
                return currentAlt;

            var ts = layer.TileSet;
            if (ts == null) return 0;

            var atlasSrc = ts.GetSource(sourceId) as TileSetAtlasSource;
            if (atlasSrc == null) return 0;


            int newAltId = atlasSrc.CreateAlternativeTile(atlas);

            var baseTile = atlasSrc.GetTileData(atlas, 0);  
            var altTile = atlasSrc.GetTileData(atlas, newAltId); 

            if (baseTile != null && altTile != null)
            {
                altTile.SetTextureOrigin(baseTile.GetTextureOrigin());
                altTile.SetModulate(baseTile.GetModulate());
            }

            layer.SetCell(cell, sourceId, atlas, newAltId);
            return newAltId;
        }
    }
}

public static class TileMapLayerExtensions
{
    public static void SetCell(
        this TileMapLayer layer,
        Vector2I pos,
        int sourceId,
        Vector2I? atlasCoords = null,
        int alt = 0,
        int rotationStep = 0
    )
    {
        layer.SetCell(pos, sourceId, atlasCoords, alt);
        TileMapTools.RotateTile(layer, pos, rotationStep);
    }
}
