namespace HexaEngine.UI
{
    using Hexa.NET.Logging;
    using System.ComponentModel;

    public sealed class BindingExpression<TTarget, TSource, TValue> : BindingExpression where TTarget : FrameworkElement where TSource : class
    {
        private readonly TTarget target;
        private readonly string path;
        private readonly Func<TSource, TValue> getSource;
        private readonly Action<TTarget, TValue> setTarget;
        private readonly Func<TTarget, TValue>? getTarget;
        private readonly Action<TSource, TValue>? setSource;
        private readonly Func<TSource, object?>[]? steps;
        private readonly string[]? names;
        private readonly object?[]? nodes;
        private TSource? source;
        private bool updating;
        private PropertyChangedEventHandler? handler;

        internal BindingExpression(TTarget target, string path, Func<TSource, TValue> getSource, Action<TTarget, TValue> setTarget, BindingMode mode, DependencyProperty? targetProperty, Func<TTarget, TValue>? getTarget, Action<TSource, TValue>? setSource, Func<TSource, object?>[]? steps)
        {
            this.target = target;
            this.path = path;
            this.getSource = getSource;
            this.setTarget = setTarget;
            this.getTarget = getTarget;
            this.setSource = setSource;
            Mode = mode;
            TargetProperty = targetProperty;

            if (steps != null)
            {
                this.steps = steps;
                names = path.Split('.');
                nodes = new object?[steps.Length];
            }
        }

        private int Depth => names?.Length ?? 1;

        private bool IsResolved => source != null && (nodes == null || nodes[^1] != null);

        private object? Node(int level) => level == 0 ? source : nodes![level - 1];

        private bool Listens(int level) => Mode switch
        {
            BindingMode.OneTime => false,
            BindingMode.OneWayToSource => level < Depth - 1,
            _ => true,
        };

        private void Subscribe(int from)
        {
            for (int i = from; i < Depth; i++)
            {
                if (i > 0)
                {
                    try
                    {
                        if (Node(i - 1) != null)
                        {
                            nodes![i - 1] = steps![i - 1](source!);
                        }
                        else
                        {
                            nodes![i - 1] = null;
                        }
                    }
                    catch (Exception e)
                    {
                        LoggerFactory.General.Log(e);
                        nodes![i - 1] = null;
                    }
                }

                if (Listens(i) && Node(i) is INotifyPropertyChanged notifier)
                {
                    notifier.PropertyChanged += handler ??= OnSourcePropertyChanged;
                }
            }
        }

        private void Unsubscribe(int from)
        {
            for (int i = from; i < Depth; i++)
            {
                if (Node(i) is INotifyPropertyChanged notifier)
                {
                    notifier.PropertyChanged -= handler;
                }

                if (i > 0)
                {
                    nodes![i - 1] = null;
                }
            }
        }

        internal override void Refresh()
        {
            if (!target.IsInitialized)
            {
                return;
            }

            TSource? newSource = null;
            for (DependencyObject? current = target; current != null; current = current.Parent)
            {
                if (current is FrameworkElement element && element.DataContext != null)
                {
                    newSource = element.DataContext as TSource;
                    break;
                }
            }

            if (!ReferenceEquals(source, newSource))
            {
                Detach();
                source = newSource;
                if (source != null)
                {
                    Subscribe(0);
                }
            }
            else if (Mode == BindingMode.OneTime)
            {
                return;
            }

            if (Mode == BindingMode.OneWayToSource)
            {
                UpdateSource();
            }
            else
            {
                UpdateTarget();
            }
        }

        private void OnSourcePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            for (int i = 0; i < Depth; i++)
            {
                if (!ReferenceEquals(Node(i), sender) || !(string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == (names?[i] ?? path)))
                {
                    continue;
                }

                if (i < Depth - 1)
                {
                    Unsubscribe(i + 1);
                    Subscribe(i + 1);
                }

                if (Mode != BindingMode.OneWayToSource)
                {
                    UpdateTarget();
                }
                else if (i < Depth - 1)
                {
                    UpdateSource();
                }

                return;
            }
        }

        private void UpdateTarget()
        {
            if (updating || source == null)
            {
                return;
            }

            updating = true;
            try
            {
                TValue value = default!;
                if (IsResolved)
                {
                    value = getSource(source);
                }

                setTarget(target, value);
            }
            catch (Exception e)
            {
                LoggerFactory.General.Log(e);
            }
            finally
            {
                updating = false;
            }
        }

        internal override void UpdateSource()
        {
            if (Mode is not (BindingMode.TwoWay or BindingMode.OneWayToSource) || updating || !IsResolved || setSource == null || getTarget == null)
            {
                return;
            }

            updating = true;
            try
            {
                setSource(source!, getTarget(target));
            }
            catch (Exception e)
            {
                LoggerFactory.General.Log(e);
            }
            finally
            {
                updating = false;
            }
        }

        internal override void Detach()
        {
            if (source != null)
            {
                Unsubscribe(0);
                source = null;
            }
        }
    }
}
