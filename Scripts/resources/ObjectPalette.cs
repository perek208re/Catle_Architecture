using Godot;
using System.Collections.Generic;

[GlobalClass, Tool]
public partial class ObjectPalette : Resource
{
    [Export] public Godot.Collections.Array<ObjectType> Types { get; set; } = new();
    private Dictionary<string, ObjectType> _map;

    [Export]
    public TileSet TileSet { get; set; }

    [ExportToolButton("Fill from TileSet")]
    public Callable FillFromTileSetButton => Callable.From(FillFromTileSet);

    private void FillFromTileSet()
    {
        Types.Clear();

        if (TileSet == null)
        {
            GD.PushWarning("ObjectPalette: TileSet is null — nothing to fill.");
            return;
        }

        int sourceCount = TileSet.GetSourceCount();
        for (int i = 0; i < sourceCount; i++)
        {
            int sourceId = TileSet.GetSourceId(i);
            var source = TileSet.GetSource(sourceId);

            if (source is TileSetAtlasSource atlas)
            {
                var variants = new Godot.Collections.Array<Vector2I>();

                int tilesCount = atlas.GetTilesCount();
                for (int t = 0; t < tilesCount; t++)
                {
                    // atlas coords тайла
                    Vector2I atlasCoords = atlas.GetTileId(t);
                    variants.Add(atlasCoords);
                }

                if (variants.Count == 0)
                    continue;

                var type = new ObjectType
                {

                    Key = !string.IsNullOrEmpty(atlas.ResourceName)
                        ? atlas.ResourceName
                        : $"Source{sourceId}",

                    SourceId = sourceId,
                    Variants = variants,
                    Size = GetSize(sourceId)
                };

                Types.Add(type);
            }
        }

        ResourceSaver.Save(this);
        GD.Print($"ObjectPalette: Types Filled = {Types.Count}");
        NotifyPropertyListChanged();
    }
    private Vector2I GetSize(int sourceId)
    {
        var source = TileSet.GetSource(sourceId) as TileSetAtlasSource;
        if (source == null)
            return Vector2I.One;

        Vector2I regionPx = source.TextureRegionSize;
        Vector2I cellPx = TileSet.TileSize;

        int w = Mathf.Max(1, Mathf.RoundToInt(regionPx.X / (float)cellPx.X));
        int h = Mathf.Max(1, Mathf.RoundToInt(regionPx.Y / (float)cellPx.Y));

        return new Vector2I(w, h);
    }

    private void EnsureMap()
    {
        if (_map != null) return;
        _map = new Dictionary<string, ObjectType>();
        foreach (var t in Types)
        {
            if (t == null) continue;
            if (string.IsNullOrEmpty(t.Key)) continue;
            _map[t.Key] = t;
        }
    }

    public bool TryGet(string key, out ObjectType type)
    {
        EnsureMap();
        return _map.TryGetValue(key, out type) && type != null;
    }

    public int GetVariantCount(string key)
    {
        return TryGet(key, out var t) ? t.VariantCount : 0;
    }

    public int NextVariantIndex(string key, int index)
    {
        return TryGet(key, out var t) ? t.WrapVariantIndex(index) : 0;
    }

}