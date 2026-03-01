using Game.Editor;
using Game.Editor.Modes;
using Godot;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;

public partial class PaletteUi : Control
{
    [Signal]
    public delegate void ObjectPickedEventHandler(string typeKey, int variantIndex);

    [Export] public ObjectPalette Palette;
    [Export] public int ExtraHSeparation = 4;
    [Export] public int ExtraVSeparation = 4;
    [Export] public OptionButton _typeSelect;
    [Export] public GridContainer _grid;

    private readonly List<ObjectType> _types = new();

    private ButtonGroup _group = new();
    public override void _Ready()
    {

        if (Engine.IsEditorHint())
        {
            RebuildTypes();
        }
        else
        {
            RebuildTypes();
        }

        if (_typeSelect != null)
            _typeSelect.ItemSelected += OnTypeSelected;

        if (_typeSelect != null && _typeSelect.ItemCount > 0)
            OnTypeSelected(0);
    }

    private void RebuildTypes()
    {
        _types.Clear();
        _typeSelect?.Clear();

        if (Palette == null || Palette.Types == null)
            return;

        foreach (var t in Palette.Types)
        {
            if (t == null) continue;
            _types.Add(t);
            _typeSelect?.AddItem(t.Key);
        }
    }

    private void ClearGrid()
    {
        foreach (Node c in _grid.GetChildren())
            c.QueueFree();

        _group = new ButtonGroup();
    }

    private void OnTypeSelected(long index)
    {
        if (index < 0 || index >= _types.Count) return;

        _currentTypeIndex = (int)index;
        _currentVariantIndex = 0;

        BuildGridForType(_types[_currentTypeIndex]);
    }


    private void BuildGridForType(ObjectType type)
    {
        ClearGrid();

        if (Palette?.TileSet == null || type == null)
            return;

        var ts = Palette.TileSet;
        var src = ts.GetSource(type.SourceId) as TileSetAtlasSource;
        if (src == null)
            return;

        Vector2I sep = src.Separation;
        _grid.AddThemeConstantOverride("h_separation", ExtraHSeparation + sep.X);
        _grid.AddThemeConstantOverride("v_separation", ExtraVSeparation + sep.Y);

        int variantCount = type.Variants?.Count ?? 0;
        if (variantCount <= 0)
            return;

        _grid.Columns = Math.Max(1, variantCount);

        for (int i = 0; i < variantCount; i++)
        {
            Vector2I atlasCoords = type.Variants[i];

            Rect2I tileRegion = src.GetTileTextureRegion(atlasCoords);

            var icon = new AtlasTexture
            {
                Atlas = src.Texture,
                Region = tileRegion
            };
            ;

            var btn = new Button
            {
                ToggleMode = true,
                ButtonGroup = _group,
                TooltipText = $"{type.Key} [{i}] {atlasCoords}"
            };
            btn.Icon = icon;
            btn.ExpandIcon = true;

            Vector2I sizeI = tileRegion.Size;
            if (sizeI.X == sizeI.Y && sizeI.X > 150)
            {
                btn.CustomMinimumSize = new Vector2(150, 150);
            }
            else if (sizeI.Y > 150)
            {
                int prop = sizeI.X/sizeI.Y;
                btn.CustomMinimumSize = new Vector2(150 * prop, 150);
            }
            else
            {

                btn.CustomMinimumSize = new Vector2(sizeI.X, sizeI.Y);
            }

            int localIndex = i;

            btn.Pressed += () =>
            {
                SelectVariantByIndex(localIndex);
            };

            _grid.AddChild(btn);
        }
    }
    public void RefreshFromObjectPalette()
    {
        RebuildTypes();
        if (_typeSelect != null && _typeSelect.ItemCount > 0)
            OnTypeSelected(0);
    }

    private int _currentTypeIndex = 0;
    private int _currentVariantIndex = 0;

    private void SelectVariantByIndex(int index)
    {
        if (_currentTypeIndex < 0 || _currentTypeIndex >= _types.Count)
            return;

        var type = _types[_currentTypeIndex];
        int count = type.Variants?.Count ?? 0;
        if (count <= 0)
            return;
        index = (index % count + count) % count;

        _currentVariantIndex = index;

        for (int i = 0; i < _grid.GetChildCount(); i++)
        {
            if (_grid.GetChild(i) is Button b)
                b.ButtonPressed = (i == index);
        }

        EmitSignal(SignalName.ObjectPicked, type.Key, _currentVariantIndex);
    }


    public void SelectNextVariant()
    {
        if (_currentTypeIndex < 0) return;
        SelectVariantByIndex(_currentVariantIndex + 1);
    }

    public void SelectPreviousVariant()
    {
        if (_currentTypeIndex < 0) return;
        SelectVariantByIndex(_currentVariantIndex - 1);
    }
}