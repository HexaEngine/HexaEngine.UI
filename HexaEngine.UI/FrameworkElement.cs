namespace HexaEngine.UI
{
    using Hexa.NET.Mathematics;
    using HexaEngine.UI.Animation;
    using HexaEngine.UI.Graphics;
    using System.Diagnostics.CodeAnalysis;
    using System.Numerics;

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public class FrameworkElement : UIElement
    {
        private ResourceDictionary? resources;

        private static readonly DependencyPropertyKey<float> ActualWidthKey = DependencyProperty.RegisterReadOnly<FrameworkElement, float>(nameof(ActualWidth), new FrameworkMetadata(0f));

        public static readonly DependencyProperty<float> ActualWidthProperty = ActualWidthKey.Property;

        private static readonly DependencyPropertyKey<float> ActualHeightKey = DependencyProperty.RegisterReadOnly<FrameworkElement, float>(nameof(ActualHeight), new FrameworkMetadata(0f));

        public static readonly DependencyProperty<float> ActualHeightProperty = ActualHeightKey.Property;

        public float ActualWidth
        {
            get => GetValue(ActualWidthProperty);
            private set => SetValue(ActualWidthKey, value);
        }

        public float ActualHeight
        {
            get => GetValue(ActualHeightProperty);
            private set => SetValue(ActualHeightKey, value);
        }

        public static readonly DependencyProperty<object> DataContextProperty = DependencyProperty.Register<FrameworkElement, object>(nameof(DataContext), false, new FrameworkMetadata(null, OnDataContextChanged));

        public object? DataContext { get => GetValue(DataContextProperty); set => SetValue(DataContextProperty, value); }

        private static void OnDataContextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            BindingExpression.RefreshSubtree((FrameworkElement)d);
        }

        internal override void Uninitialize()
        {
            BindingExpression.DetachSubtree(this);
            base.Uninitialize();
        }

        public static readonly DependencyProperty<Style> StyleProperty = DependencyProperty.Register<FrameworkElement, Style>(nameof(Style), false, new FrameworkMetadata(null, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

        public Style? Style
        {
            get => GetValue(StyleProperty);
            set
            {
                SetValue(StyleProperty, value);
                if (IsInitialized)
                {
                    ApplyStyle(value);
                }
            }
        }

        /// <summary>
        /// Gets or sets a storyboard that begins on this element once it is initialized.
        /// </summary>
        public Storyboard? LoadedStoryboard { get; set; }

        protected override void OnLoaded()
        {
            base.OnLoaded();
            LoadedStoryboard?.Begin(this);
        }

        /// <summary>
        /// Gets or sets the resources owned by this element.
        /// </summary>
        public ResourceDictionary Resources
        {
            get => resources ??= new();
            set => resources = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Gets whether this element owns any local or merged resources without creating a dictionary.
        /// </summary>
        public bool HasResources => resources != null && !resources.IsEmpty;

        /// <summary>
        /// Searches this element and its ancestors for <paramref name="key"/>.
        /// </summary>
        public bool TryFindResource(object key, out object? value)
        {
            ArgumentNullException.ThrowIfNull(key);

            DependencyObject? current = this;
            while (current != null)
            {
                if (current is FrameworkElement element &&
                    element.resources != null &&
                    element.resources.TryGetValue(key, out value))
                {
                    return true;
                }

                current = current.Parent;
            }

            value = null;
            return false;
        }

        /// <summary>
        /// Searches this element and its ancestors for <paramref name="key"/>.
        /// </summary>
        /// <exception cref="KeyNotFoundException">The resource key was not found.</exception>
        public object? FindResource(object key)
        {
            if (TryFindResource(key, out object? value))
            {
                return value;
            }

            throw new KeyNotFoundException($"Resource '{key}' was not found.");
        }

        protected override void OnInitialized()
        {
            Style? style = Style;
            if (style == null && TryFindResource(DependencyObjectType, out object? resource))
            {
                style = resource as Style;
                if (style != null)
                {
                    SetValue(StyleProperty, style);
                }
            }

            ApplyStyle(style);
            base.OnInitialized();

            var bindings = GetValue(BindingExpression.BindingsProperty);
            if (bindings != null)
            {
                for (int i = 0; i < bindings.Count; i++)
                {
                    bindings[i].Refresh();
                }
            }
        }

        private void ApplyStyle(Style? style)
        {
            ClearStyleValues();
            if (style == null)
            {
                return;
            }

            Style? slow = style;
            Style? fast = style;
            while (fast?.BasedOn != null)
            {
                slow = slow?.BasedOn;
                fast = fast.BasedOn.BasedOn;
                if (ReferenceEquals(slow, fast))
                {
                    throw new InvalidOperationException("A Style cannot contain a BasedOn cycle.");
                }
            }

            ApplyStyleCore(style);
        }

        private void ApplyStyleCore(Style style)
        {
            if (!style.TargetType.IsAssignableFrom(DependencyObjectType))
            {
                throw new InvalidOperationException($"Style targeting '{style.TargetType}' cannot be applied to '{DependencyObjectType}'.");
            }

            if (style.BasedOn != null)
            {
                ApplyStyleCore(style.BasedOn);
            }

            for (int i = 0; i < style.Setters.Count; i++)
            {
                Setter setter = style.Setters[i];
                if (setter.TargetProperty == null)
                {
                    throw new InvalidOperationException($"Style setter '{setter.Property}' has no target dependency property.");
                }

                SetStyleValue(setter.TargetProperty, setter.Value);
            }
        }

        public override void Render(UICommandList commandList)
        {
            if (Visibility != Visibility.Visible)
            {
                return;
            }

            // Without this the element draws at whatever position its parent left behind.
            var before = commandList.Transform;
            commandList.Transform = ContentOffset;
            OnRender(commandList);
            commandList.Transform = before;
        }

        protected override sealed Vector2 MeasureCore(Vector2 availableSize)
        {
            // retrieve all props at once at the start to reduce overhead.
            var width = Width;
            var height = Height;
            var minWidth = MinWidth;
            var minHeight = MinHeight;
            var maxWidth = MaxWidth;
            var maxHeight = MaxHeight;

            var horizontalAlign = HorizontalAlignment;
            var verticalAlign = VerticalAlignment;
            var marginSize = Margin.Size;

            // The margin surrounds the element, so it is not part of the space for the element itself.
            availableSize -= marginSize;

            if (!float.IsNaN(width))
            {
                availableSize.X = width;
            }

            if (!float.IsNaN(height))
            {
                availableSize.Y = height;
            }

            if (minWidth == 0)
            {
                minWidth = float.MinValue;
            }

            if (minHeight == 0)
            {
                minHeight = float.MinValue;
            }

            if (maxWidth == 0)
            {
                maxWidth = float.MaxValue;
            }

            if (maxHeight == 0)
            {
                maxHeight = float.MaxValue;
            }

            availableSize = Vector2.Clamp(availableSize, new(minWidth, minHeight), new(maxWidth, maxHeight));

            Vector2 desiredSize = MeasureOverride(availableSize);

            if (horizontalAlign == HorizontalAlignment.Stretch)
            {
                desiredSize.X = availableSize.X;
            }

            if (verticalAlign == VerticalAlignment.Stretch)
            {
                desiredSize.Y = availableSize.Y;
            }

            if (!float.IsNaN(width))
            {
                desiredSize.X = width;
            }

            if (!float.IsNaN(height))
            {
                desiredSize.Y = height;
            }

            desiredSize = Vector2.Clamp(desiredSize, new(minWidth, minHeight), new(maxWidth, maxHeight));

            // Parents reserve this much, including the margin.
            return desiredSize + marginSize;
        }

        protected virtual Vector2 MeasureOverride(Vector2 availableSize)
        {
            return default;
        }

        protected override sealed void ArrangeCore(RectangleF finalRect)
        {
            // retrieve all props at once at the start to reduce overhead.
            var horizontalAlign = HorizontalAlignment;
            var verticalAlign = VerticalAlignment;
            var margin = Margin;

            Vector2 slotOrigin = new(finalRect.Left + margin.Left, finalRect.Top + margin.Top);
            Vector2 slotSize = finalRect.Size - margin.Size;
            Vector2 size = Vector2.Max(DesiredSize - margin.Size, Vector2.Zero);
            Vector2 position = slotOrigin;

            switch (horizontalAlign)
            {
                case HorizontalAlignment.Right:
                    position.X = slotOrigin.X + slotSize.X - size.X;
                    break;

                case HorizontalAlignment.Center:
                    position.X = slotOrigin.X + (slotSize.X - size.X) / 2;
                    break;
            }

            switch (verticalAlign)
            {
                case VerticalAlignment.Bottom:
                    position.Y = slotOrigin.Y + slotSize.Y - size.Y;
                    break;

                case VerticalAlignment.Center:
                    position.Y = slotOrigin.Y + (slotSize.Y - size.Y) / 2;
                    break;
            }

            Vector2 contentPosition = position;

            BaseOffset = Matrix3x2.CreateTranslation(position);
            ContentOffset = Matrix3x2.CreateTranslation(contentPosition);

            size = ArrangeOverwrite(size);

            Vector2 positionExtend = position + size;

            Vector2 contentPositionExtend = positionExtend;
            Vector2 contentSize = contentPositionExtend - contentPosition;

            ActualWidth = size.X;
            ActualHeight = size.Y;
            RenderSize = size;
            BoundingBox = VisualClip = new RectangleF(position, size);
            InnerContentBounds = new RectangleF(contentPosition, contentSize);
        }

        protected virtual Vector2 ArrangeOverwrite(Vector2 size)
        {
            return size;
        }
    }
}
