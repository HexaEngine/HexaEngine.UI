namespace HexaEngine.UI.Graphics
{
    using Hexa.NET.Mathematics;
    using HexaEngine.Core.Graphics;
    using HexaEngine.Graphics.Renderers;
    using System.Numerics;

    /// <summary>
    /// Draws a <see cref="Window"/> into a render target that keeps its content between frames,
    /// so only the rectangles with changes are drawn again.
    /// </summary>
    public sealed class UIRetainedRenderer : IDisposable
    {
        private readonly UIRenderer renderer;
        private readonly UICommandList commandList = new();
        private readonly DirtyRegion changes = new();
        private readonly DirtyRegion pixels = new();
        private readonly DirtyRegion cull = new();
        private Window? currentWindow;
        private Matrix4x4 currentTransform;
        private int width;
        private int height;
        private bool invalid = true;

        public UIRetainedRenderer(UIRenderer renderer)
        {
            this.renderer = renderer;
        }

        /// <summary>
        /// Draws everything again on the next call, needed when the target lost its content.
        /// </summary>
        public void Invalidate()
        {
            invalid = true;
        }

        /// <summary>
        /// Updates <paramref name="target"/>, which has the given size in pixels.
        /// </summary>
        /// <returns><see langword="false"/> when nothing changed and the target was not touched.</returns>
        public bool Render(IGraphicsContext context, Window window, IRenderTargetView target, int width, int height, Matrix4x4 transform)
        {
            if (width <= 0 || height <= 0)
            {
                return false;
            }

            bool all = window.TakeDirtyRegion(changes);
            if (invalid || window != currentWindow || transform != currentTransform || width != this.width || height != this.height)
            {
                all = true;
                invalid = false;
                currentWindow = window;
                currentTransform = transform;
                this.width = width;
                this.height = height;
            }

            var scaleX = transform.M11 * width * 0.5f;
            var scaleY = -transform.M22 * height * 0.5f;
            ClipRectangle screen = new(0, 0, width, height);

            pixels.Clear();
            if (all)
            {
                pixels.Add(screen);
            }
            else
            {
                for (int i = 0; i < changes.Count; i++)
                {
                    ClipRectangle area = changes[i];
                    var left = (int)MathF.Floor(area.Left * scaleX);
                    var top = (int)MathF.Floor(area.Top * scaleY);
                    var right = (int)MathF.Ceiling(area.Right * scaleX);
                    var bottom = (int)MathF.Ceiling(area.Bottom * scaleY);
                    pixels.Add(DirtyRegion.Intersect(new ClipRectangle(left, top, right, bottom), screen));
                }
            }

            if (pixels.Count == 0)
            {
                return false;
            }

            // Back to window units, everything touching one of these has to be recorded.
            cull.Clear();
            for (int i = 0; i < pixels.Count; i++)
            {
                ClipRectangle area = pixels[i];
                var left = (int)MathF.Floor(area.Left / scaleX);
                var top = (int)MathF.Floor(area.Top / scaleY);
                var right = (int)MathF.Ceiling(area.Right / scaleX);
                var bottom = (int)MathF.Ceiling(area.Bottom / scaleY);
                cull.Add(new ClipRectangle(left, top, right, bottom));
            }

            commandList.BeginDraw();
            commandList.CullRegion = cull;
            window.Render(commandList);
            commandList.Transform = Matrix3x2.Identity;
            commandList.EndDraw();

            if (all)
            {
                context.ClearRenderTargetView(target, default);
            }

            context.SetRenderTarget(target, null);
            Viewport viewport = new(width, height);
            if (!all)
            {
                renderer.ClearAreas(context, viewport, pixels);
            }

            renderer.DrawAreas(context, viewport, transform, commandList, pixels);
            context.SetRenderTarget(null, null);
            return true;
        }

        public void Dispose()
        {
            commandList.Dispose();
        }
    }
}
