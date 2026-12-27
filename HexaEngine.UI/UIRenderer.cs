namespace HexaEngine.Graphics.Renderers
{
    using Hexa.NET.Mathematics;
    using HexaEngine.Core;
    using HexaEngine.Core.Graphics;
    using HexaEngine.Core.Graphics.Buffers;
    using HexaEngine.UI;
    using HexaEngine.UI.Graphics;
    using HexaEngine.UI.Graphics.Text;
    using System;
    using System.Numerics;

    public unsafe class UIRenderer
    {
        private static int vertexBufferSize = 5000, indexBufferSize = 10000;
        private readonly IGraphicsDevice device = null!;

        private IGraphicsPipelineState primPso = null!;
        private IGraphicsPipelineState texPso = null!;
        private IGraphicsPipelineState bezierPso = null!;
        private IBuffer vertexBuffer = null!;
        private IBuffer indexBuffer = null!;
        private ConstantBuffer<Matrix4x4> constantBuffer = null!;
        private ConstantBuffer<CBBrush> colorBuffer = null!;
        private ISamplerState fontSampler = null!;
        private IGraphicsPipelineState clearPso = null!;
        private IBuffer clearVertexBuffer = null!;
        private IBuffer clearIndexBuffer = null!;
        private ConstantBuffer<Matrix4x4> clearMatrixBuffer = null!;
        private bool clearDataWritten;
        private readonly Dictionary<nint, IShaderResourceView> textureViews = [];

        public static TextFactory TextFactory { get; } = new();

        private struct CBBrush
        {
            public Vector4 Color;
            public Vector4 PrimDimensions;
            public uint BrushType;
            public UPoint3 Padding;

            public CBBrush(Vector4 color, Vector4 primDimensions, uint brushType)
            {
                Color = color;
                PrimDimensions = primDimensions;
                BrushType = brushType;
            }
        }

        private struct GradientStop
        {
            public Vector4 Color;
            public float Offset;
        }

        public UIRenderer()
        {
            device = Application.GraphicsDevice;
            CreateDeviceObjects();
        }

        private void CreateFontsTexture(IGraphicsDevice device)
        {
            var samplerDesc = new SamplerStateDescription
            {
                Filter = Filter.MinMagMipLinear,
                AddressU = TextureAddressMode.Wrap,
                AddressV = TextureAddressMode.Wrap,
                AddressW = TextureAddressMode.Wrap,
                MipLODBias = 0f,
                ComparisonFunction = ComparisonFunction.Always,
                MinLOD = 0f,
                MaxLOD = 0f
            };
            fontSampler = device.CreateSamplerState(samplerDesc);
        }

        private void CreateDeviceObjects()
        {
            var blendDesc = new BlendDescription
            {
                AlphaToCoverageEnable = false
            };

            blendDesc.RenderTarget[0] = new RenderTargetBlendDescription
            {
                BlendOperationAlpha = BlendOperation.Add,
                IsBlendEnabled = true,
                BlendOperation = BlendOperation.Add,
                DestinationBlendAlpha = Blend.InverseSourceAlpha,
                DestinationBlend = Blend.InverseSourceAlpha,
                SourceBlend = Blend.SourceAlpha,
                SourceBlendAlpha = Blend.SourceAlpha,
                RenderTargetWriteMask = ColorWriteEnable.All
            };

            var rasterDesc = new RasterizerDescription
            {
                FillMode = FillMode.Solid,
                CullMode = CullMode.None,
                ScissorEnable = true,
                DepthClipEnable = false,
            };

            var stencilOpDesc = new DepthStencilOperationDescription(StencilOperation.Keep, StencilOperation.Keep, StencilOperation.Keep, ComparisonFunction.Never);
            var depthDesc = new DepthStencilDescription
            {
                DepthEnable = false,
                DepthWriteMask = DepthWriteMask.Zero,
                DepthFunc = ComparisonFunction.Always,
                StencilEnable = false,
                FrontFace = stencilOpDesc,
                BackFace = stencilOpDesc
            };

            var inputElements = new[]
            {
                new InputElementDescription( "POSITION", 0, Format.R32G32Float,   0, 0, InputClassification.PerVertexData, 0 ),
                new InputElementDescription( "TEXCOORD", 0, Format.R32G32Float,   8,  0, InputClassification.PerVertexData, 0 ),
                new InputElementDescription( "COLOR",    0, Format.R8G8B8A8UNorm, 16, 0, InputClassification.PerVertexData, 0 ),
            };

            GraphicsPipelineStateDesc stateDesc = new()
            {
                Blend = blendDesc,
                Rasterizer = rasterDesc,
                DepthStencil = depthDesc,
                StencilRef = 0,
                BlendFactor = Vector4.One,
                InputElements = inputElements,
                Topology = PrimitiveTopology.TriangleList,
            };

            var device = Application.GraphicsDevice;

            constantBuffer = new(CpuAccessFlags.Write);
            colorBuffer = new(CpuAccessFlags.Write);
            CreateFontsTexture(device);

            primPso = device.CreateGraphicsPipelineState(new GraphicsPipelineDesc()
            {
                VertexShader = "HexaEngine.UI:shaders/prim/vs.hlsl",
                PixelShader = "HexaEngine.UI:shaders/prim/ps.hlsl"
            }, stateDesc);

            primPso.Bindings.SetCBV("matrixBuffer", constantBuffer);
            primPso.Bindings.SetSampler("fontSampler", fontSampler);
            primPso.Bindings.SetCBV("CBSolidColorBrush", colorBuffer);

            texPso = device.CreateGraphicsPipelineState(new GraphicsPipelineDesc()
            {
                VertexShader = "HexaEngine.UI:shaders/tex/vs.hlsl",
                PixelShader = "HexaEngine.UI:shaders/tex/ps.hlsl"
            }, stateDesc);

            texPso.Bindings.SetCBV("matrixBuffer", constantBuffer);
            texPso.Bindings.SetSampler("fontSampler", fontSampler);
            texPso.Bindings.SetCBV("CBSolidColorBrush", colorBuffer);

            stateDesc.InputElements = null;

            bezierPso = device.CreateGraphicsPipelineState(new GraphicsPipelineDesc()
            {
                VertexShader = "HexaEngine.UI:shaders/vec/vs.hlsl",
                PixelShader = "HexaEngine.UI:shaders/vec/ps.hlsl"
            }, stateDesc);

            bezierPso.Bindings.SetCBV("matrixBuffer", constantBuffer);
            bezierPso.Bindings.SetCBV("CBSolidColorBrush", colorBuffer);

            // Replaces pixels instead of blending, to erase areas before they are drawn again.
            var clearTarget = blendDesc.RenderTarget[0];
            clearTarget.IsBlendEnabled = false;
            var clearBlendDesc = new BlendDescription
            {
                AlphaToCoverageEnable = false
            };
            clearBlendDesc.RenderTarget[0] = clearTarget;
            stateDesc.Blend = clearBlendDesc;
            stateDesc.InputElements = inputElements;

            clearPso = device.CreateGraphicsPipelineState(new GraphicsPipelineDesc()
            {
                VertexShader = "HexaEngine.UI:shaders/prim/vs.hlsl",
                PixelShader = "HexaEngine.UI:shaders/prim/ps.hlsl"
            }, stateDesc);

            clearMatrixBuffer = new(CpuAccessFlags.Write);
            clearPso.Bindings.SetCBV("matrixBuffer", clearMatrixBuffer);
            clearPso.Bindings.SetSampler("fontSampler", fontSampler);
            clearPso.Bindings.SetCBV("CBSolidColorBrush", colorBuffer);

            BufferDescription vertexDesc = new()
            {
                Usage = Usage.Dynamic,
                ByteWidth = 3 * sizeof(UIVertex),
                BindFlags = BindFlags.VertexBuffer,
                CPUAccessFlags = CpuAccessFlags.Write
            };
            clearVertexBuffer = device.CreateBuffer(vertexDesc);

            BufferDescription indexDesc = new()
            {
                Usage = Usage.Dynamic,
                ByteWidth = 3 * sizeof(uint),
                BindFlags = BindFlags.IndexBuffer,
                CPUAccessFlags = CpuAccessFlags.Write
            };
            clearIndexBuffer = device.CreateBuffer(indexDesc);
        }

        private void WriteClearData(IGraphicsContext ctx)
        {
            // One triangle covering the whole viewport, with a transparent vertex color.
            var vertices = ctx.Map(clearVertexBuffer, 0, MapMode.WriteDiscard, MapFlags.None);
            var vertex = (UIVertex*)vertices.PData;
            vertex[0] = new(new(-1, -1), default, 0);
            vertex[1] = new(new(-1, 3), default, 0);
            vertex[2] = new(new(3, -1), default, 0);
            ctx.Unmap(clearVertexBuffer, 0);

            var indices = ctx.Map(clearIndexBuffer, 0, MapMode.WriteDiscard, MapFlags.None);
            var index = (uint*)indices.PData;
            index[0] = 0;
            index[1] = 1;
            index[2] = 2;
            ctx.Unmap(clearIndexBuffer, 0);

            var matrix = ctx.Map(clearMatrixBuffer, 0, MapMode.WriteDiscard, MapFlags.None);
            *(Matrix4x4*)matrix.PData = Matrix4x4.Identity;
            ctx.Unmap(clearMatrixBuffer, 0);

            clearDataWritten = true;
        }

        // Makes the areas of the bound render target transparent.
        internal void ClearAreas(IGraphicsContext ctx, Viewport viewport, DirtyRegion areas)
        {
            if (!clearDataWritten)
            {
                WriteClearData(ctx);
            }

            ctx.SetViewport(viewport);
            ctx.SetVertexBuffer(0, clearVertexBuffer, (uint)sizeof(UIVertex), 0);
            ctx.SetIndexBuffer(clearIndexBuffer, Format.R32UInt, 0);
            colorBuffer.Update(ctx, new(Vector4.One, default, 0));
            ctx.SetGraphicsPipelineState(clearPso);

            for (int i = 0; i < areas.Count; i++)
            {
                ClipRectangle area = areas[i];
                ctx.SetScissorRect(area.Left, area.Top, area.Right, area.Bottom);
                ctx.DrawIndexedInstanced(3, 1, 0, 0, 0);
            }

            ctx.SetGraphicsPipelineState(null);
        }

        private void SetupRenderState(Viewport viewport, IGraphicsContext ctx)
        {
            ctx.SetViewport(viewport);

            uint stride = (uint)sizeof(UIVertex);
            uint offset = 0;

            ctx.SetVertexBuffer(0, vertexBuffer, stride, offset);
            ctx.SetIndexBuffer(indexBuffer, Format.R32UInt, 0);
        }

        public void RenderDrawData(IGraphicsContext ctx, Viewport viewport, Matrix4x4 transform, UICommandList cmdList)
        {
            Draw(ctx, viewport, transform, cmdList, null);
        }

        // Like RenderDrawData, but limited to the areas, which are in pixels.
        internal void DrawAreas(IGraphicsContext ctx, Viewport viewport, Matrix4x4 transform, UICommandList cmdList, DirtyRegion areas)
        {
            Draw(ctx, viewport, transform, cmdList, areas);
        }

        private void Draw(IGraphicsContext ctx, Viewport viewport, Matrix4x4 transform, UICommandList cmdList, DirtyRegion? areas)
        {
            // Avoid rendering when minimized
            if (viewport.Width <= 0 || viewport.Height <= 0)
            {
                return;
            }

            if (cmdList.CmdBuffer.Count == 0)
            {
                return;
            }

            // Create and grow vertex/index buffers if needed
            if (vertexBuffer == null || vertexBufferSize < cmdList.TotalVtxCount)
            {
                vertexBuffer?.Dispose();
                vertexBufferSize = cmdList.TotalVtxCount + 5000;
                BufferDescription desc = new()
                {
                    Usage = Usage.Dynamic,
                    ByteWidth = vertexBufferSize * sizeof(UIVertex),
                    BindFlags = BindFlags.VertexBuffer,
                    CPUAccessFlags = CpuAccessFlags.Write
                };
                vertexBuffer = device.CreateBuffer(desc);
            }

            if (indexBuffer == null || indexBufferSize < cmdList.TotalIdxCount)
            {
                indexBuffer?.Dispose();
                indexBufferSize = cmdList.TotalIdxCount + 10000;
                BufferDescription desc = new()
                {
                    Usage = Usage.Dynamic,
                    ByteWidth = indexBufferSize * sizeof(uint),
                    BindFlags = BindFlags.IndexBuffer,
                    CPUAccessFlags = CpuAccessFlags.Write
                };
                indexBuffer = device.CreateBuffer(desc);
            }

            var vertexResource = ctx.Map(vertexBuffer, 0, MapMode.WriteDiscard, MapFlags.None);
            var indexResource = ctx.Map(indexBuffer, 0, MapMode.WriteDiscard, MapFlags.None);
            var vertexResourcePointer = (UIVertex*)vertexResource.PData;
            var indexResourcePointer = (uint*)indexResource.PData;

            var vertBytes = cmdList.VtxBuffer.Size * sizeof(UIVertex);
            Buffer.MemoryCopy(cmdList.VtxBuffer.Data, vertexResourcePointer, vertBytes, vertBytes);

            var idxBytes = cmdList.IdxBuffer.Size * sizeof(uint);
            Buffer.MemoryCopy(cmdList.IdxBuffer.Data, indexResourcePointer, idxBytes, idxBytes);

            ctx.Unmap(vertexBuffer, 0);
            ctx.Unmap(indexBuffer, 0);

            {
                var mappedResource = ctx.Map(constantBuffer, 0, MapMode.WriteDiscard, MapFlags.None);
                Matrix4x4* constant_buffer = (Matrix4x4*)mappedResource.PData;

                *constant_buffer = Matrix4x4.Transpose(transform);

                ctx.Unmap(constantBuffer, 0);
            }

            SetupRenderState(viewport, ctx);

            var scaleX = transform.M11 * viewport.Width * 0.5f;
            var scaleY = -transform.M22 * viewport.Height * 0.5f;
            var boundsScale = new Vector4(scaleX, scaleY, scaleX, scaleY);

            for (int i = 0; i < cmdList.CmdBuffer.Count; i++)
            {
                var cmd = cmdList.CmdBuffer[i];
                var clip = cmd.ClipRect;
                var bounds = cmd.Bounds.ToVec4() * boundsScale;

                if (cmd.Brush == null)
                {
                    colorBuffer.Update(ctx, new(Vector4.One, bounds, 0));
                }
                else if (cmd.Brush is SolidColorBrush solidColorBrush)
                {
                    colorBuffer.Update(ctx, new(solidColorBrush.Color, bounds, 0));
                }
                else if (cmd.Brush is ImageBrush imageBrush)
                {
                    colorBuffer.Update(ctx, new(Vector4.One, bounds, 1));
                    primPso.Bindings.SetSRV("brushTex", imageBrush.ImageSource.Texture);
                }

                switch (cmd.Type)
                {
                    case UICommandType.None:
                        break;

                    case UICommandType.DrawPrimitive:
                        ctx.SetGraphicsPipelineState(primPso);
                        break;

                    case UICommandType.DrawTexture:
                        texPso.Bindings.SetSRV("fontTex", GetTextureView(cmd.TextureId0));
                        ctx.SetGraphicsPipelineState(texPso);
                        break;

                    case UICommandType.DrawTextVector:
                        bezierPso.Bindings.SetSRV("glyphs", GetTextureView(cmd.TextureId0));
                        bezierPso.Bindings.SetSRV("curves", GetTextureView(cmd.TextureId1));
                        ctx.SetGraphicsPipelineState(bezierPso);
                        break;
                }

                var left = (int)(clip.Left * scaleX);
                var top = (int)(clip.Top * scaleY);
                var right = (int)MathF.Ceiling(clip.Right * scaleX);
                var bottom = (int)MathF.Ceiling(clip.Bottom * scaleY);
                if (areas == null)
                {
                    ctx.SetScissorRect(left, top, right, bottom);
                    ctx.DrawIndexedInstanced(cmd.IndexCount, 1, cmd.IndexOffset, (int)cmd.VertexOffset, 0);
                    continue;
                }

                ClipRectangle scissor = new(left, top, right, bottom);
                for (int j = 0; j < areas.Count; j++)
                {
                    ClipRectangle part = DirtyRegion.Intersect(scissor, areas[j]);
                    if (DirtyRegion.IsEmpty(part))
                    {
                        continue;
                    }

                    ctx.SetScissorRect(part.Left, part.Top, part.Right, part.Bottom);
                    ctx.DrawIndexedInstanced(cmd.IndexCount, 1, cmd.IndexOffset, (int)cmd.VertexOffset, 0);
                }
            }

            ctx.SetGraphicsPipelineState(null);
            ctx.SetViewport(default);
            ctx.SetVertexBuffer(0, null, 0, 0);
            ctx.SetIndexBuffer(null, default, 0);
            ctx.SetScissorRect(default, default, default, default);
        }

        // The wrapper is boxed once per texture instead of once per draw.
        private IShaderResourceView GetTextureView(nint pointer)
        {
            if (!textureViews.TryGetValue(pointer, out IShaderResourceView? view))
            {
                view = new SRVWrapper(pointer);
                textureViews.Add(pointer, view);
            }

            return view;
        }

        private struct SRVWrapper : IShaderResourceView
        {
            public SRVWrapper(nint p)
            {
                NativePointer = p;
            }

            public ShaderResourceViewDescription Description { get; }

            public nint NativePointer { get; }

            public string? DebugName { get; set; }

            public bool IsDisposed { get; }

            public event EventHandler? OnDisposed;

            public readonly void Dispose()
            {
            }
        }

        public void Release()
        {
            primPso.Dispose();
            texPso.Dispose();
            bezierPso.Dispose();
            fontSampler.Dispose();
            indexBuffer?.Dispose();
            vertexBuffer?.Dispose();
            constantBuffer.Dispose();
            colorBuffer?.Dispose();
            clearPso.Dispose();
            clearVertexBuffer.Dispose();
            clearIndexBuffer.Dispose();
            clearMatrixBuffer.Dispose();
        }
    }
}