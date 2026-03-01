using Godot;

[GlobalClass, Tool]
public partial class ObjectType : Resource
{
    [Export] public string Key { get; set; } = "object";
    [Export] public int SourceId { get; set; } = 0;
    [Export] public Vector2I Size { get; set; } = new Vector2I(1, 1);
    [Export] public Godot.Collections.Array<Vector2I> Variants { get; set; } = new();

    public int VariantCount => Variants?.Count ?? 0;

    public int WrapVariantIndex(int index)
    {
        int count = VariantCount;
        if (count <= 0) return 0;

        int r = index % count;
        if (r < 0) r += count;
        return r;
    }
}