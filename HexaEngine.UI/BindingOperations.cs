namespace HexaEngine.UI
{
    public static class BindingOperations
    {
        public static void Bind<TTarget, TSource, TValue>(TTarget target, string path, Func<TSource, TValue> getSource, Action<TTarget, TValue> setTarget, BindingMode mode = BindingMode.OneWay, DependencyProperty? targetProperty = null, Func<TTarget, TValue>? getTarget = null, Action<TSource, TValue>? setSource = null, Func<TSource, object?>[]? steps = null) where TTarget : FrameworkElement where TSource : class
        {
            BindingExpression<TTarget, TSource, TValue> expression = new(target, path, getSource, setTarget, mode, targetProperty, getTarget, setSource, steps);
            var bindings = target.GetValue(BindingExpression.BindingsProperty);
            if (bindings == null)
            {
                bindings = new(1);
                target.SetValue(BindingExpression.BindingsProperty, bindings);
            }

            bindings.Add(expression);
            expression.Refresh();
        }
    }
}
