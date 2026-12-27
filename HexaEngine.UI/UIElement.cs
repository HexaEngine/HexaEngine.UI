namespace HexaEngine.UI
{
    using HexaEngine.Core.Windows.Events;
    using System.Diagnostics.CodeAnalysis;
    using System.Numerics;

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public partial class UIElement : Visual
    {
        private readonly List<EventRoute> eventRoutes = [];
        private ElementState state;

        [Flags]
        private enum ElementState : byte
        {
            None = 0,
            RoutesCreated = 1,
            Initialized = 2,
        }

        public event EventHandler<EventArgs>? Initialized;

        public event EventHandler<EventArgs>? Uninitialized;

        public bool IsInitialized => (state & ElementState.Initialized) != 0;

        public static readonly DependencyProperty<Visibility> VisibilityProperty = DependencyProperty.Register<UIElement, Visibility>(nameof(Visibility), false, new FrameworkMetadata(Visibility.Visible) { AffectsMeasure = true, AffectsArrange = true, AffectsRender = true });

        public Visibility Visibility
        {
            get => GetValue(VisibilityProperty);
            set => SetValue(VisibilityProperty, value);
        }

        public static readonly DependencyProperty<bool> IsEnabledProperty = DependencyProperty.Register<UIElement, bool>(nameof(IsEnabled), false, new FrameworkMetadata(true) { AffectsRender = true });

        public bool IsEnabled
        {
            get => GetValue(IsEnabledProperty);
            set => SetValue(IsEnabledProperty, value);
        }

        public static readonly DependencyProperty<bool> FocusableProperty = DependencyProperty.Register<UIElement, bool>(nameof(Focusable), false, new FrameworkMetadata(true) { AffectsRender = true });

        public bool Focusable
        {
            get => GetValue(FocusableProperty);
            set => SetValue(FocusableProperty, value);
        }

        public Vector2 RenderSize { get; set; }

        protected virtual void OnInitialized()
        {
            Initialized?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnUninitialized()
        {
            Uninitialized?.Invoke(this, EventArgs.Empty);
        }

        public virtual void Initialize()
        {
            if (IsInitialized)
            {
                return;
            }

            CreateRoutes();
            for (int i = 0; i < eventRoutes.Count; i++)
            {
                BuildRoute(eventRoutes[i]);
            }

            state |= ElementState.Initialized;
            OnInitialized();
            InitializeComponent();
            OnLoaded();
        }

        /// <summary>
        /// Called at the end of <see cref="Initialize"/>, when the content declared in XAML exists.
        /// </summary>
        protected virtual void OnLoaded()
        {
        }

        // Creates the routes for this element only, ancestors are added by Initialize.
        private void CreateRoutes()
        {
            if ((state & ElementState.RoutesCreated) != 0)
            {
                return;
            }

            foreach (var even in EventManager.GetRoutedEventsForOwnerIterator(DependencyObjectType))
            {
                eventRoutes.Add(even.CreateEventRoute(this));
            }

            state |= ElementState.RoutesCreated;
        }

        private void BuildRoute(EventRoute route)
        {
            // `this` is already added by CreateEventRoute; only ancestors remain.
            DependencyObject? current = Parent;
            while (current != null)
            {
                if (current is UIElement element)
                {
                    element.AddToEventRoute(route);
                }

                current = current.Parent;
            }
        }

        public void AddToEventRoute(EventRoute route)
        {
            foreach (var even in EventManager.GetRoutedEventsForOwnerIterator(DependencyObjectType))
            {
                if (route.RoutedEvent != even)
                {
                    continue;
                }
                even.AddToEventRoute(route, this);
            }
        }

        internal virtual void Uninitialize()
        {
            if (!IsInitialized)
            {
                return;
            }
            foreach (var route in eventRoutes)
            {
                route.Clear();
            }
            eventRoutes.Clear();
            state = ElementState.None;
            ReleaseMouseCapture();
            OnUninitialized();
            UninitializeComponent();
        }

        public virtual void InitializeComponent()
        {
        }

        public virtual void UninitializeComponent()
        {
        }

        public void AddHandler<T>(RoutedEvent<T> routedEvent, RoutedEventHandler<T> value) where T : RoutedEventArgs
        {
            CreateRoutes();

            for (int i = 0; i < eventRoutes.Count; i++)
            {
                var route = eventRoutes[i];
                if (route.RoutedEvent == routedEvent)
                {
                    ((EventRoute<T>)route).Add(this, value);
                }
            }
        }

        public void RemoveHandler<T>(RoutedEvent<T> routedEvent, RoutedEventHandler<T> value) where T : RoutedEventArgs
        {
            for (int i = 0; i < eventRoutes.Count; i++)
            {
                var route = eventRoutes[i];
                if (route.RoutedEvent == routedEvent)
                {
                    ((EventRoute<T>)route).Remove(this, value);
                }
            }
        }

        public void RaiseEvent(RoutedEventArgs args)
        {
            if (args.RoutedEvent == null || !IsInitialized)
            {
                return;
            }

            args.Source = this;

            for (int i = 0; i < eventRoutes.Count; i++)
            {
                var route = eventRoutes[i];
                if (route.RoutedEvent == args.RoutedEvent)
                {
                    route.Invoke(args);
                }
            }
        }

        public void RouteEvent(RoutedEventArgs args, object? stop)
        {
            if (args.RoutedEvent == null || !IsInitialized)
            {
                return;
            }

            args.Source = this;

            for (int i = 0; i < eventRoutes.Count; i++)
            {
                var route = eventRoutes[i];
                if (route.RoutedEvent == args.RoutedEvent)
                {
                    route.Invoke(args, stop);
                }
            }
        }
    }
}