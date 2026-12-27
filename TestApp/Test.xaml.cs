using HexaEngine.Core.Input.Events;
using HexaEngine.Core.Windows.Events;
using HexaEngine.UI;
using HexaEngine.UI.Animation;
using HexaEngine.UI.Controls;
using HexaEngine.UI.Controls.Primitives;
using HexaEngine.UI.Graphics;

namespace TestApp
{
    public partial class Test
    {
        private int counter;
        private int itemCount;
        private float dragX;
        private float dragY;
        private ImageSource? image;

        private void OnEchoClick(object? sender, RoutedEventArgs e)
        {
            var text = echoInput.Text;
            if (string.IsNullOrEmpty(text))
            {
                echoLabel.Content = "Type something first";
            }
            else
            {
                echoLabel.Content = text;
            }
        }

        private void OnFillClick(object? sender, RoutedEventArgs e) => echoInput.Text = "set from code";

        private void OnDecrementClick(object? sender, RoutedEventArgs e) => SetCounter(counter - 1);

        private void OnIncrementClick(object? sender, RoutedEventArgs e) => SetCounter(counter + 1);

        private void OnResetClick(object? sender, RoutedEventArgs e) => SetCounter(0);

        private void SetCounter(int value)
        {
            counter = value;
            counterLabel.Content = value.ToString();
        }

        private void OnAnimateClick(object? sender, RoutedEventArgs e)
        {
            FloatAnimation grow = new()
            {
                From = 100,
                To = 260,
                Duration = Duration.FromSeconds(0.8),
                AutoReverse = true,
                EasingFunction = EasingFunction.Bounce,
                FillBehavior = FillBehavior.Stop,
            };
            grow.Completed += OnGrowCompleted;

            ThicknessAnimation slide = new()
            {
                From = new Thickness(0, 0, 0, 0),
                To = new Thickness(40, 0, 0, 0),
                Duration = Duration.FromSeconds(0.8),
                AutoReverse = true,
                EasingFunction = EasingFunction.Cubic,
                EasingMode = EasingMode.InOut,
                FillBehavior = FillBehavior.Stop,
            };

            animationLabel.Content = "Running";
            animateButton.BeginAnimation(UIElement.WidthProperty, grow);
            animateButton.BeginAnimation(UIElement.MarginProperty, slide);
        }

        private void OnGrowCompleted(object? sender, EventArgs e) => animationLabel.Content = "Completed";

        private void OnReleaseClick(object? sender, RoutedEventArgs e) => clickModeLabel.Content = "Released";

        private void OnPressClick(object? sender, RoutedEventArgs e) => clickModeLabel.Content = "Pressed";

        private void OnHoverClick(object? sender, RoutedEventArgs e) => clickModeLabel.Content = "Hovered";

        private void OnBumpClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is DemoViewModel viewModel)
            {
                viewModel.Ticks++;
                viewModel.Name = $"Name {viewModel.Ticks}";
            }
        }

        private void OnNewProfileClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is DemoViewModel viewModel)
            {
                viewModel.Profile = new();
            }
        }

        private void OnScrolledClick(object? sender, RoutedEventArgs e) => scrolledLabel.Content = "Clicked while scrolled";

        private void OnTargetClick(object? sender, RoutedEventArgs e) => targetButton.Content = "Clicked!";

        private void OnToggleEnabledClick(object? sender, RoutedEventArgs e)
        {
            targetButton.IsEnabled = !targetButton.IsEnabled;
            targetButton.Content = targetButton.IsEnabled ? "Click me" : "Disabled";
        }

        private void OnCycleVisibilityClick(object? sender, RoutedEventArgs e)
        {
            targetButton.Visibility = targetButton.Visibility switch
            {
                Visibility.Visible => Visibility.Hidden,
                Visibility.Hidden => Visibility.Collapsed,
                _ => Visibility.Visible,
            };
            visibilityLabel.Content = targetButton.Visibility.ToString();
        }

        private Label CreateItem() => new() { Content = $"Item {++itemCount}" };

        private void OnAddClick(object? sender, RoutedEventArgs e) => itemsPanel.Children.Add(CreateItem());

        private void OnInsertClick(object? sender, RoutedEventArgs e) => itemsPanel.Children.Insert(0, CreateItem());

        private void OnRemoveClick(object? sender, RoutedEventArgs e)
        {
            if (itemsPanel.Children.Count > 0)
            {
                itemsPanel.Children.RemoveAt(itemsPanel.Children.Count - 1);
            }
        }

        private void OnClearClick(object? sender, RoutedEventArgs e) => itemsPanel.Children.Clear();

        private void OnDirectionClick(object? sender, RoutedEventArgs e)
        {
            itemsPanel.Direction = itemsPanel.Direction == StackPanelDirection.Vertical ? StackPanelDirection.Horizontal : StackPanelDirection.Vertical;
        }

        private void OnDragStarted(object? sender, DragStartedEventArgs e) => dragLabel.Content = "Dragging";

        private void OnDragDelta(object? sender, DragDeltaEventArgs e)
        {
            dragX = Math.Clamp(dragX + (float)e.HorizontalChange, 0, 200);
            dragY = Math.Clamp(dragY + (float)e.VerticalChange, 0, 70);
            ((Thumb)sender!).Margin = new(dragX, dragY, 0, 0);
            dragLabel.Content = $"Moved {dragX:0}, {dragY:0}";
        }

        private void OnDragCompleted(object? sender, DragCompletedEventArgs e) => dragLabel.Content = $"Dropped at {dragX:0}, {dragY:0}";

        private void OnLoadImageClick(object? sender, RoutedEventArgs e)
        {
            image ??= CreateCheckerboard(64, 8);
            sampleImage.ImageSource = image;
            sampleImage.InvalidateVisual();
        }

        private static ImageSource CreateCheckerboard(int size, int cell)
        {
            byte[] pixels = new byte[size * size * 4];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int offset = (y * size + x) * 4;
                    byte shade = (x / cell + y / cell) % 2 == 0 ? (byte)230 : (byte)60;
                    pixels[offset] = shade;
                    pixels[offset + 1] = shade;
                    pixels[offset + 2] = shade;
                    pixels[offset + 3] = 255;
                }
            }

            return ImageSource.CreateFromMemory(pixels.AsSpan(), size, size, HexaEngine.Core.Graphics.Format.R8G8B8A8UNorm);
        }

        private void OnHoverEnter(object? sender, MouseEventArgs e) => eventLabel.Content = "Mouse entered";

        private void OnHoverLeave(object? sender, MouseEventArgs e) => eventLabel.Content = "Mouse left";

        private void OnHoverFocus(object? sender, FocusGainedEventArgs e) => eventLabel.Content = "Button focused";
    }
}
