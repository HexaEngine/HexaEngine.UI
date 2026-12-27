namespace HexaEngine.UI
{
    using System;
    using System.Collections;

    public class UIElementCollection : IList<UIElement>, ICollection<UIElement>, IEnumerable<UIElement>, IList, ICollection, IEnumerable
    {
        private readonly List<UIElement> objects = new();
        private readonly UIElement parent;

        public UIElementCollection(UIElement parent)
        {
            this.parent = parent;
        }

        public UIElement this[int index]
        {
            get => objects[index];
            set
            {
                var old = objects[index];
                if (old == value)
                {
                    return;
                }

                ThrowIfHasParent(value);
                parent.RemoveVisualChild(old);
                old.Uninitialize();
                objects[index] = value;
                ElementRemoved?.Invoke(this, old);
                Attach(value, index);
                parent.InvalidateMeasure();
            }
        }

        public int Count => ((ICollection<UIElement>)objects).Count;

        public bool IsReadOnly => ((ICollection<UIElement>)objects).IsReadOnly;

        bool IList.IsFixedSize => false;

        bool ICollection.IsSynchronized => false;

        object ICollection.SyncRoot => this;

        object? IList.this[int index] { get => this[index]; set => this[index] = (UIElement)value!; }

        public event EventHandler<UIElement>? ElementAdded;

        public event EventHandler<UIElement>? ElementRemoved;

        public void Add(UIElement item)
        {
            ThrowIfHasParent(item);
            objects.Add(item);
            Attach(item, objects.Count - 1);
            parent.InvalidateMeasure();
        }

        private static void ThrowIfHasParent(UIElement item)
        {
            if (item.Parent != null)
            {
                throw new InvalidOperationException("The UIElement element already has a parent and cannot be added as a child to another UIElement.");
            }
        }

        private void Attach(UIElement item, int index)
        {
            parent.AddVisualChild(item);

            // Keep the visual order equal to the child order, it decides which element is on top.
            var visuals = parent.VisualChildren;
            if (index < visuals.Count - 1)
            {
                visuals.RemoveAt(visuals.Count - 1);
                visuals.Insert(index, item);
            }

            ElementAdded?.Invoke(this, item);
            if (parent.IsInitialized && !item.IsInitialized)
            {
                item.Initialize();
            }
        }

        public void Clear()
        {
            foreach (var element in objects)
            {
                parent.RemoveVisualChild(element);
                element.Uninitialize();
                element.Parent = null;
                ElementRemoved?.Invoke(this, element);
            }
            objects.Clear();
            parent.InvalidateMeasure();
        }

        public void AddRange(UIElement[] items)
        {
            foreach (var item in items)
            {
                ThrowIfHasParent(item);
                objects.Add(item);
                Attach(item, objects.Count - 1);
            }
            parent.InvalidateMeasure();
        }

        public bool Remove(UIElement item)
        {
            if (objects.Remove(item))
            {
                parent.RemoveVisualChild(item);
                item.Uninitialize();
                item.Parent = null;

                ElementRemoved?.Invoke(this, item);
                return true;
            }

            return false;
        }

        public void RemoveAt(int index)
        {
            var item = objects[index];
            parent.RemoveVisualChild(item);
            item.Uninitialize();
            item.Parent = null;

            objects.RemoveAt(index);
            ElementRemoved?.Invoke(this, item);
        }

        public bool Contains(UIElement item)
        {
            return ((ICollection<UIElement>)objects).Contains(item);
        }

        public void CopyTo(UIElement[] array, int arrayIndex)
        {
            objects.CopyTo(array, arrayIndex);
        }

        public IEnumerator<UIElement> GetEnumerator()
        {
            return ((IEnumerable<UIElement>)objects).GetEnumerator();
        }

        public int IndexOf(UIElement item)
        {
            return ((IList<UIElement>)objects).IndexOf(item);
        }

        public void Insert(int index, UIElement item)
        {
            ThrowIfHasParent(item);
            objects.Insert(index, item);
            Attach(item, index);
            parent.InvalidateMeasure();
        }

        public void ForEach(Action<UIElement> p)
        {
            foreach (var obj in objects)
            {
                p.Invoke(obj);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)objects).GetEnumerator();
        }

        public void InitializeComponent()
        {
            ForEach(obj => obj.InitializeComponent());
        }

        int IList.Add(object? value)
        {
            if (value is UIElement element)
            {
                int index = Count;
                Add(element);
                return index;
            }
            return -1;
        }

        bool IList.Contains(object? value)
        {
            if (value is UIElement element)
            {
                return Contains(element);
            }

            return false;
        }

        int IList.IndexOf(object? value)
        {
            if (value is UIElement element)
            {
                return IndexOf(element);
            }

            return -1;
        }

        void IList.Insert(int index, object? value)
        {
            if (value is UIElement element)
            {
                Insert(index, element);
            }
        }

        void IList.Remove(object? value)
        {
            if (value is UIElement element)
            {
                Remove(element);
            }
        }

        void ICollection.CopyTo(Array array, int index)
        {
            ((ICollection)objects).CopyTo(array, index);
        }
    }
}