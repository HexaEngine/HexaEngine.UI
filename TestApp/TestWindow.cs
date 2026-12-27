namespace UIApp
{
    using Hexa.NET.Mathematics;
    using Hexa.NET.Utilities.Threading;
    using HexaEngine;
    using HexaEngine.Core;
    using HexaEngine.Core.Audio;
    using HexaEngine.Core.Graphics;
    using HexaEngine.Core.Input.Events;
    using HexaEngine.Core.Windows;
    using HexaEngine.Core.Windows.Events;
    using HexaEngine.Graphics.Renderers;
    using HexaEngine.UI;
    using HexaEngine.UI.Animation;
    using HexaEngine.UI.Graphics;
    using HexaEngine.UI.Markup;
    using System.Numerics;
    using TestApp;

    public sealed class TestWindow : CoreWindow
    {
        private ThreadDispatcher renderDispatcher;
        private UIRenderer uirenderer;
        private UICommandList commandList;
        private Texture2D compositionTexture;

        private Window window;
        private ISwapChain swapChain;
        private bool resetTime;
        private bool resize;
        private float dpiScale = 1;

        public override Viewport RenderViewport { get; }

        public override Viewport WindowViewport { get; }

        public override void Initialize(IAudioDevice audioDevice, IGraphicsDevice graphicsDevice)
        {
            base.Initialize(audioDevice, graphicsDevice);
            swapChain = SwapChain;
            renderDispatcher = (ThreadDispatcher)Dispatcher;

            //swapChain.VSync = true;
            swapChain.LimitFPS = true;
            swapChain.TargetFPS = 165;

            uirenderer = new();
            commandList = new();

            compositionTexture = new(swapChain.Backbuffer.Description.Format, Width, Height, 1, 1, CpuAccessFlags.None, GpuAccessFlags.RW);

            Show();

            MakeUI();
        }

        private Matrix3x2 ComputeInputTransform(int x, int y)
        {
            return Matrix3x2.CreateTranslation(-new Vector2(x, y)) * Matrix3x2.CreateScale(1 / dpiScale);
        }

        private void ApplyDpiScale()
        {
            dpiScale = ContentScale;
            window.Width = Width / dpiScale;
            window.Height = Height / dpiScale;
            window.SetInputTransform(ComputeInputTransform(X, Y));
            window.InvalidateMeasure();
        }

        private void MakeUI()
        {
            window = new Test { DataContext = new DemoViewModel() };
            window.Show();
            window.OnInvalidateVisual += OnInvalidateVisual;
            ApplyDpiScale();
        }

        private bool invalidate = true;

        private void OnInvalidateVisual(object? sender, EventArgs e)
        {
            invalidate = true;
        }

        protected override void OnExposed(ExposedEventArgs args)
        {
            base.OnExposed(args);

            window?.SetInputTransform(ComputeInputTransform(X, Y));
        }

        protected override void OnSizeChanged(SizeChangedEventArgs args)
        {
            base.OnSizeChanged(args);
            window?.SetInputTransform(ComputeInputTransform(X, Y));
        }

        protected override void OnMoved(MovedEventArgs args)
        {
            base.OnMoved(args);
            window?.SetInputTransform(ComputeInputTransform(args.NewX, args.NewY));
        }

        /// <summary>
        /// Renders the content of the window using the specified graphics context.
        /// </summary>
        /// <param name="context">The graphics context.</param>
        public override void Render(IGraphicsContext context)
        {
            // Resize the swap chain if necessary.
            if (resize)
            {
                swapChain.Resize(Width, Height);
                resize = false;
            }

            if (dpiScale != ContentScale)
            {
                ApplyDpiScale();
            }

            // Initialize time if requested.
            if (resetTime)
            {
                Time.ResetTime();
                resetTime = false;
            }

            // Execute rendering commands from the render dispatcher.
            renderDispatcher.ExecuteQueue();

            AnimationScheduler.Tick();

            if (invalidate)
            {
                commandList.BeginDraw();

                window.Render(commandList);

                commandList.Transform = Matrix3x2.Identity;

                commandList.EndDraw();

                invalidate = false;

                // Clear render target view.
                context.ClearRenderTargetView(compositionTexture.RTV, default);

                // Set the render target to swap chain backbuffer.
                context.SetRenderTarget(compositionTexture.RTV, null);

                float L = 0;
                float R = Width / dpiScale;
                float T = 0;
                float B = Height / dpiScale;
                Matrix4x4 mvp = new
                    (
                     2.0f / (R - L), 0.0f, 0.0f, 0.0f,
                     0.0f, 2.0f / (T - B), 0.0f, 0.0f,
                     0.0f, 0.0f, 0.5f, 0.0f,
                     (R + L) / (L - R), (T + B) / (B - T), 0.5f, 1.0f
                     );

                uirenderer?.RenderDrawData(context, swapChain.Viewport, mvp, commandList);

                context.CopyResource(swapChain.Backbuffer, compositionTexture);

                // Present and swap buffers.
                swapChain.Present();
            }

            swapChain.Wait();
        }

        /// <summary>
        /// Raises the <see cref="HexaEngine.Core.Windows.SdlWindow.Resized" /> event.
        /// </summary>
        /// <param name="args">The event arguments.</param>
        protected override void OnResized(ResizedEventArgs args)
        {
            if (window != null)
            {
                window.Width = args.NewWidth / dpiScale;
                window.Height = args.NewHeight / dpiScale;
                compositionTexture.Resize(swapChain.Backbuffer.Description.Format, args.NewWidth, args.NewHeight, 1, 1, CpuAccessFlags.None, GpuAccessFlags.RW);
                window.InvalidateMeasure();
            }

            resize = true;
            base.OnResized(args);
        }

        protected override void DisposeCore()
        {
            uirenderer.Release();
            compositionTexture?.Dispose();
        }
    }
}