using Game.Editor.Modes;
using Godot;
using System;
using System.Collections.Generic;

namespace Game.Editor
{
    public partial class EditorManager : Node
    {

        [Export] public PaletteUi _palettePanel;

        private static EditorManager instance;
        private EditorManager()
        {

            EditorManager.instance = this;
            if (_palettePanel != null)
            {
                _palettePanel.ObjectPicked += OnPaletteObjectPicked;
                _palettePanel.Visible = false;
            }

            var draw = new DrawMode();
            var erase = new EraseMode();
            var place = new PlaceMode();

            RegisterMode("draw", draw);
            RegisterMode("erase", erase);
            RegisterMode("place", place);

            AddChild(draw);
            AddChild(erase);
            AddChild(place);


            SetActiveMode("draw");
        }


        public override void _Ready()
        {
            if (_palettePanel != null)
            {
                _palettePanel.ObjectPicked += (string typeKey, int variantIndex) =>
                {
                    var placeMode = GetMode<PlaceMode>();
                    if (placeMode == null)
                    {
                        return;
                    }

                    placeMode.ApplySelectionFromPalette(typeKey, variantIndex);
                };
            }
        }
        public static EditorManager GetInstance()
        {
            if (instance == null)
                instance = new EditorManager();

            return instance;
        }

        private readonly Dictionary<string, EditorMode> _modes = new();
        public EditorMode CurrentMode { get; private set; }

        public void RegisterMode(string name, EditorMode mode)
        {
            if (!_modes.ContainsKey(name))
                _modes.Add(name, mode);
        }

        public void SetActiveMode(string name)
        {
            if (!_modes.ContainsKey(name))
            {
                GD.PrintErr($"Mode '{name}' not registered!");
                return;
            }

            CurrentMode?.OnExit();
            CurrentMode = _modes[name];
            CurrentMode.OnEnter();
            GD.Print($"Switched to mode: {name}");

            if (_palettePanel != null)
            {
                bool shouldBeVisible = CurrentMode is PlaceMode;
                _palettePanel.Visible = shouldBeVisible;
            }
        }

        public void HandleInput(InputEvent e)
        {
            CurrentMode?.HandleInput(e);

            if (CurrentMode is PlaceMode && _palettePanel != null && e is InputEventKey k && k.Pressed && !k.Echo)
            {
                if (Input.IsActionPressed("previous_variant"))
                {
                    _palettePanel.SelectPreviousVariant();
                }
                else if (Input.IsActionPressed("next_variant"))
                {
                    _palettePanel.SelectNextVariant();
                }
            }
        }

        private void OnPaletteObjectPicked(string typeKey, int variantIndex)
        {
            GD.Print($"[EditorManager] Palette picked: {typeKey} / {variantIndex}");

            if (CurrentMode is PlaceMode mode)
                 mode.ApplySelectionFromPalette(typeKey, variantIndex);
            
        }

        public void Update(double delta)
        {
            CurrentMode?.Update(delta);
        }
        public T GetMode<T>() where T : EditorMode
        {
            foreach (var mode in _modes.Values)
                if (mode is T typed)
                    return typed;
            return null;
        }
    }
}
