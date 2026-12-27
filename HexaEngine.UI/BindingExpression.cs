namespace HexaEngine.UI
{
    using System.ComponentModel;

    public abstract class BindingExpression : Binding
    {
        internal static readonly DependencyProperty<List<BindingExpression>> BindingsProperty = DependencyProperty.RegisterAttached<DependencyObject, List<BindingExpression>>("Bindings", false);

        internal DependencyProperty? TargetProperty;

        internal abstract void Refresh();

        internal abstract void UpdateSource();

        internal abstract void Detach();

        internal static void RefreshSubtree(Visual visual)
        {
            var bindings = visual.GetValue(BindingsProperty);
            if (bindings != null)
            {
                for (int i = 0; i < bindings.Count; i++)
                {
                    bindings[i].Refresh();
                }
            }

            var children = visual.VisualChildren;
            for (int i = 0; i < children.Count; i++)
            {
                    if (children[i] is FrameworkElement element && element.DataContext != null)
                {
                    continue;
                }

                RefreshSubtree(children[i]);
            }
        }

        internal static void DetachSubtree(Visual visual)
        {
            var bindings = visual.GetValue(BindingsProperty);
            if (bindings != null)
            {
                for (int i = 0; i < bindings.Count; i++)
                {
                    bindings[i].Detach();
                }
            }

            var children = visual.VisualChildren;
            for (int i = 0; i < children.Count; i++)
            {
                DetachSubtree(children[i]);
            }
        }
    }
}
