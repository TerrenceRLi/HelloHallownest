using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HallownestEditor
{
    public partial class MapView
    {
        private const double RotationHandleRadius = 10;
        private const string RotationHint = "Drag to rotate. Hold Shift to snap to 15°. Press Esc to cancel.";

        private sealed class RotationDrag
        {
            public Point WorldPivot, ScreenPivot, Handle;
            public HashSet<Node> Targets;
            public Vector LastDirection;
            public double RawAngle, Angle;
            public Matrix Transform = Matrix.Identity;
        }

        private RotationDrag rotation;
        private Point? rotationHandle;
        public bool IsRotating => rotation != null;

        internal (Point WorldPivot, Point ScreenPivot, Point Handle, List<Node> Targets)? GetRotationControl()
        {
            const double margin = RotationHandleRadius + 4;
            if (!ShowOverlays || Doc == null || Selected == null || Mode != Tool.Select ||
                ActualWidth <= 2 * margin || ActualHeight <= 2 * margin) return null;

            var targets = SelectionRoots();
            if (targets.Count == 0 || targets.Any(n => !Pickable(n))) return null;
            var worldPivot = new Point(targets.Average(n => n.EffPos.X), targets.Average(n => n.EffPos.Y));
            var screenPivot = targets.Count == 1 ? SelectionPivot(targets[0], worldPivot) : ToScreen(worldPivot);
            var bounds = Rect.Empty;
            foreach (var n in targets.SelectMany(Doc.Subtree).Where(Shown))
                bounds.Union(ScreenBounds(n, visibleOnly: true));
            if (bounds.IsEmpty) bounds = new Rect(screenPivot, screenPivot);
            if (!bounds.IntersectsWith(new Rect(0, 0, ActualWidth, ActualHeight))) return null;

            var handle = new Point(Math.Clamp(bounds.Right + margin, margin, ActualWidth - margin),
                                   Math.Clamp(bounds.Top - margin, margin, ActualHeight - margin));
            if ((handle - screenPivot).Length < 2 * RotationHandleRadius)
                handle.X = Math.Clamp(screenPivot.X + (screenPivot.X < ActualWidth / 2 ? 24 : -24),
                                      margin, ActualWidth - margin);
            return (worldPivot, screenPivot, handle, targets);
        }

        private bool OverRotationHandle(Point screen) =>
            rotationHandle is Point handle && (screen - handle).Length <= RotationHandleRadius + 2;

        internal bool BeginRotation(Point screen)
        {
            if (GetRotationControl() is not { } control ||
                (screen - control.Handle).Length > RotationHandleRadius + 2) return false;

            rotation = new RotationDrag
            {
                WorldPivot = control.WorldPivot,
                ScreenPivot = control.ScreenPivot,
                Handle = control.Handle,
                Targets = control.Targets.ToHashSet(),
                LastDirection = screen - control.ScreenPivot,
            };
            Hint?.Invoke(RotationHint);
            InvalidateVisual();
            return true;
        }

        internal void UpdateRotation(Point screen, bool snap)
        {
            var direction = screen - rotation.ScreenPivot;
            if (direction.LengthSquared >= 9)
            {
                // Screen Y increases downwards. World Y increases upwards.
                rotation.RawAngle -= Vector.AngleBetween(rotation.LastDirection, direction);
                rotation.LastDirection = direction;
            }
            rotation.Angle = snap ? 15 * Math.Round(rotation.RawAngle / 15) : rotation.RawAngle;
            var transform = Matrix.Identity;
            transform.RotateAt(rotation.Angle, rotation.WorldPivot.X, rotation.WorldPivot.Y);
            rotation.Transform = transform;
            InvalidateVisual();
        }

        internal void FinishRotation()
        {
            var drag = rotation;
            ClearRotation();
            if (Math.Abs(Math.IEEERemainder(drag.Angle, 360)) < 0.01) return;

            var matrix = drag.Transform;
            OpsRequested?.Invoke(drag.Targets.Select(n =>
            {
                double angle = ((n.EffRot + drag.Angle) % 360 + 360) % 360;
                var op = new EditOp { op = "transform", path = n.path, rot = R(angle) };
                if (drag.Targets.Count > 1)
                {
                    var pos = matrix.Transform(n.EffPos);
                    op.x = (float)pos.X;
                    op.y = (float)pos.Y;
                }
                return op;
            }).ToList(), "rotate");
        }

        public void CancelRotation()
        {
            if (rotation == null) return;
            ClearRotation();
            ReleaseMouseCapture();
        }

        private void ClearRotation()
        {
            rotation = null;
            Cursor = null;
            ToolTip = null;
            InvalidateVisual();
        }

        private bool Rotating(Node n)
        {
            if (rotation == null) return false;
            for (var node = n; node != null; node = node.Parent)
                if (rotation.Targets.Contains(node)) return true;
            return false;
        }

        private Matrix DragTransform(Node n)
        {
            if (Rotating(n)) return rotation.Transform;
            if (Scaling(n)) return scaling.Transform;
            var matrix = Matrix.Identity;
            if (draggingObject && IsUnderSelection(n)) matrix.Translate(dragOffset.X, dragOffset.Y);
            return matrix;
        }

        private Point SelectionPivot(Node n, Point pos)
        {
            double projection = ShowImages && HasVisibleArt(n) ? ArtProjection(n) : 1;
            return ToScreen(cam + (pos - cam) * projection);
        }

        private void DrawRotationHandle(DrawingContext dc)
        {
            rotationHandle = null;
            if (Mode != Tool.Select || draggingObject || dragPoints != null || marqueeFrom != null || panFrom != null) return;
            Point handle;
            if (rotation != null)
            {
                var matrix = Matrix.Identity;
                matrix.RotateAt(-rotation.Angle, rotation.ScreenPivot.X, rotation.ScreenPivot.Y);
                handle = matrix.Transform(rotation.Handle);
                dc.DrawEllipse(null, new Pen(Brushes.Gold, 1.5), rotation.ScreenPivot, 4, 4);
                var angle = Text($"{rotation.Angle:0.#}°", 13, Brushes.Gold);
                var label = handle + new Vector(13, -8);
                if (label.X + angle.Width > ActualWidth) label.X = handle.X - angle.Width - 13;
                dc.DrawText(angle, label);
            }
            else if (GetRotationControl() is { } control) { handle = control.Handle; rotationHandle = handle; }
            else return;

            dc.DrawEllipse(Brushes.Gold, new Pen(Brushes.Black, 1), handle, RotationHandleRadius, RotationHandleRadius);
            var arrow = Text("↻", 15, Brushes.Black);
            dc.DrawText(arrow, handle - new Vector(arrow.Width / 2, arrow.Height / 2));
        }

        private void SetRotationCursor(Point screen)
        {
            if (Mode != Tool.Select) return;
            bool over = OverRotationHandle(screen);
            var cursor = over ? Cursors.Hand : null;
            if (Cursor == cursor) return;
            Cursor = cursor;
            ToolTip = over ? RotationHint : null;
        }
    }
}
