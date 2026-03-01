using Godot;

namespace Game.Editor
{
    public abstract partial class EditorMode : Node
    {
        protected IBrush Brush;
        protected Resource BaseCursor = ResourceLoader.Load("res://Assets/mouse/cursor.png");
        private bool _entered = false;

        public virtual void Init(IBrush brush)
        {
            Brush = brush;
        }

        public virtual void OnEnter()
        {
            _entered = true;
        }

        public virtual void OnExit()
        {
            Input.SetCustomMouseCursor(BaseCursor);
        }

        public virtual void HandleInput(InputEvent e) { }
        public virtual void Update(double delta) { }

        public override void _ExitTree()
        {
            if (_entered)
                OnExit();
        }
    }
}
