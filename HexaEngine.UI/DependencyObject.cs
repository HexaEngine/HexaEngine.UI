namespace HexaEngine.UI
{
    public abstract class DependencyObject : DispatcherObject, IDependencyElement
    {
        public string? Name { get; set; }

        public DependencyObject? Parent { get; set; }

        public abstract Type DependencyObjectType { get; }

        /// <summary>
        /// Searches for the first <typeparamref name="T"/> in the tree including self testing.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T? FindFirstObject<T>() where T : DependencyObject
        {
            if (this is T tSelf)
            {
                return tSelf;
            }

            if (Parent is null)
            {
                return null;
            }

            if (Parent is T t)
            {
                return t;
            }

            return Parent.ResolveObject<T>();
        }

        public T? ResolveObject<T>() where T : DependencyObject
        {
            if (Parent is null)
            {
                return null;
            }

            if (Parent is T t)
            {
                return t;
            }

            return Parent.ResolveObject<T>();
        }

        public DependencyObject? ResolveObject(string name)
        {
            if (Parent is null)
            {
                return null;
            }

            if (Parent.Name == name)
            {
                return Parent;
            }

            return Parent.ResolveObject(name);
        }

        protected virtual void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
        }

        private readonly Dictionary<DependencyProperty, object?> properties = new();
        private HashSet<DependencyProperty>? styledProperties;

        public object? GetValue(DependencyProperty dp)
        {
            PropertyMetadata metadata = dp.GetMetadata(this) ?? throw new ArgumentException($"'{dp.Name}' is not registered with type '{DependencyObjectType}'");

            if (properties.TryGetValue(dp, out var value))
            {
                return value;
            }

            return metadata.DefaultValue;
        }

        public void SetValue(DependencyProperty dp, object? value)
        {
            styledProperties?.Remove(dp);
            PropertyMetadata metadata = dp.GetMetadata(this) ?? throw new ArgumentException($"'{dp.Name}' is not registered with type '{DependencyObjectType}'");

            if (dp.ValidateValueCallback != null && !dp.ValidateValueCallback(value))
            {
                if (metadata.CoerceValueCallback == null)
                {
                    return;
                }

                value = metadata.CoerceValueCallback(this, value);
            }

            StoreValue(dp, metadata, value);
        }

        public TType? GetValue<TType>(DependencyProperty<TType> dp)
        {
            PropertyMetadata metadata = dp.GetMetadata(this) ?? throw new ArgumentException($"'{dp.Name}' is not registered with type '{DependencyObjectType}'");

            if (properties.TryGetValue(dp, out var value))
            {
                return (TType?)value;
            }

            return (TType?)metadata.DefaultValue;
        }

        public void SetValue<TType>(DependencyProperty<TType> dp, TType? value)
        {
            styledProperties?.Remove(dp);
            PropertyMetadata metadata = dp.GetMetadata(this) ?? throw new ArgumentException($"'{dp.Name}' is not registered with type '{DependencyObjectType}'");

            if (dp.ValidateValueCallback != null && !dp.ValidateValueCallback(value))
            {
                if (metadata.CoerceValueCallback == null)
                {
                    return;
                }

                value = (TType?)metadata.CoerceValueCallback(this, value);
            }

            StoreValue(dp, metadata, value);
        }

        private void StoreValue(DependencyProperty dp, PropertyMetadata metadata, object? value)
        {
            if (!properties.TryGetValue(dp, out var oldValue))
            {
                oldValue = metadata.DefaultValue;
            }

            // Store first, so callbacks and layout see the new value.
            if (metadata.DefaultValue != null && metadata.DefaultValue.Equals(value))
            {
                properties.Remove(dp);
            }
            else
            {
                properties[dp] = value;
            }

            if (!Equals(oldValue, value))
            {
                NotifyValueChanged(dp, metadata, oldValue, value);
            }
        }

        private void NotifyValueChanged(DependencyProperty dp, PropertyMetadata metadata, object? oldValue, object? newValue)
        {
            DependencyPropertyChangedEventArgs e = new(dp, oldValue, newValue);

            OnPropertyChanged(e);
            metadata.PropertyChangedCallback?.Invoke(this, e);

            if (properties.TryGetValue(BindingExpression.BindingsProperty, out object? bindings))
            {
                var list = (List<BindingExpression>)bindings!;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].TargetProperty == dp)
                    {
                        list[i].UpdateSource();
                    }
                }
            }

            if (metadata is FrameworkMetadata frameworkMetadata && this is UIElement element)
            {
                if (frameworkMetadata.AffectsMeasure)
                {
                    element.InvalidateMeasure();
                }

                if (frameworkMetadata.AffectsArrange)
                {
                    element.InvalidateArrange();
                }

                if (frameworkMetadata.AffectsRender)
                {
                    element.InvalidateVisual();
                }
            }
        }

        internal void SetStyleValue(DependencyProperty dp, object? value)
        {
            if (properties.ContainsKey(dp) && (styledProperties == null || !styledProperties.Contains(dp)))
            {
                return;
            }

            SetValue(dp, value);
            (styledProperties ??= []).Add(dp);
        }

        internal void ClearStyleValues()
        {
            if (styledProperties == null)
            {
                return;
            }

            foreach (DependencyProperty property in styledProperties)
            {
                properties.Remove(property);
            }

            styledProperties.Clear();
        }

        public void ClearValue(DependencyProperty dp)
        {
            styledProperties?.Remove(dp);
            PropertyMetadata metadata = dp.GetMetadata(this) ?? throw new ArgumentException($"'{dp.Name}' is not registered with type '{DependencyObjectType}'");
            if (properties.Remove(dp, out var oldValue) && !Equals(oldValue, metadata.DefaultValue))
            {
                NotifyValueChanged(dp, metadata, oldValue, metadata.DefaultValue);
            }
        }

        public void CoerceValue(DependencyProperty dp)
        {
            PropertyMetadata metadata = dp.GetMetadata(this) ?? throw new ArgumentException($"'{dp.Name}' is not registered with type '{DependencyObjectType}'");

            if (metadata.CoerceValueCallback == null)
            {
                return;
            }

            if (!properties.TryGetValue(dp, out object? oldValue))
            {
                oldValue = metadata.DefaultValue;
            }

            var newValue = metadata.CoerceValueCallback.Invoke(this, oldValue);

            properties[dp] = newValue;

            if (!Equals(newValue, oldValue))
            {
                NotifyValueChanged(dp, metadata, oldValue, newValue);
            }
        }
    }
}
