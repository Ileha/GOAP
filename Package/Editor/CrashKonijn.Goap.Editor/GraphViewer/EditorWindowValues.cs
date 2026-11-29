using System;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace CrashKonijn.Goap.Editor
{
    public class EditorWindowValues
    {
        private const float MinZoom = 20f;
        private const float MaxZoom = 100f;

        // float, so small trackpad wheel deltas zoom smoothly instead of rounding to 0.
        public float Zoom { get; set; } = 100;
        public VisualElement RootElement { get; set; }
        public DragDrawer DragDrawer { get; set; }
        public Object SelectedObject { get; set; }
        public bool ShowConfig { get; set; }

        public void UpdateZoom(float zoom)
        {
            this.Zoom = Math.Clamp(this.Zoom + zoom, MinZoom, MaxZoom);
        }

        public delegate void UpdateEvent();

        public event UpdateEvent OnUpdate;

        public void Update()
        {
            this.OnUpdate?.Invoke();
        }
    }
}
