# HexaEngine.UI

<p align="center">
  <img width="300" height="300" src="https://raw.githubusercontent.com/HexaEngine/HexaEngine.UI/main/icon.png">
</p>

[![NuGet](https://img.shields.io/nuget/v/HexaEngine.UI.svg)](https://www.nuget.org/packages/HexaEngine.UI/)

A high-performance retained-mode UI framework for **HexaEngine** — a cross-platform 3D game engine. HexaEngine.UI provides a complete UI solution for building in-engine editors, game interfaces, and interactive applications with a familiar XAML-inspired workflow.

## Community
- Discord: [https://discord.gg/VawN5d8HMh](https://discord.gg/VawN5d8HMh)

## Features

### 🎨 **Retained-Mode Architecture**
- Declarative UI tree with automatic layout and rendering
- XAML-based markup for defining UI hierarchies
- Resource dictionaries for reusable styles and templates

### 🧩 **Rich Widget Library**
Built-in controls for common UI patterns:
- **Layout Containers**: `Grid`, `StackPanel`, `Border`, `Panel`
- **Content Controls**: `Button`, `Label`, `ContentControl`
- **Text Input**: `TextBox`, `TextBoxBase`
- **Image Display**: `Image` with various stretch modes
- **Scrolling**: `ScrollViewer`, `ScrollBar` with customizable behavior
- **Primitives**: `Thumb`, `ButtonBase`, `RangeBase` for building custom controls

### 📐 **Flexible Layout System**
- Automatic layout calculation with measure/arrange passes
- Support for margins, padding, and alignment
- Grid-based layouts with row/column definitions
- Stack-based layouts (horizontal/vertical)
- Thickness and corner radius for borders

### 🖌️ **Advanced Rendering**
- Hardware-accelerated rendering with command list batching
- Custom brush system for fills and strokes
- Clipping and transformation support
- Vector and sprite font rendering
- Retained rendering: only the rectangles that changed are drawn again
- Text layout with word wrapping, alignment, and flow control

### 📝 **Typography & Text**
- FreeType-based font rendering (sprite and vector fonts)
- Advanced text layout with metrics
- Support for text alignment, wrapping, and direction
- Paragraph alignment and incremental tab stops
- Glyph-level control and custom text formatting

### 🎬 **Animation System**
- Animate `float`, `Vector2`, `Thickness` and color dependency properties
- Storyboards from C# or XAML, single animations with `BeginAnimation`
- Duration, easing, repeat, auto-reverse, fill behavior and completion events

### 🔗 **Data Binding**
- Dependency property system for reactive updates
- Binding support with multiple modes (OneWay, TwoWay, OneTime, OneWayToSource)
- Value converters for data transformation
- Update source triggers for fine-grained control

### 🖱️ **Input Handling**
- Mouse and keyboard event routing
- Focus management and text composition
- Drag operations with delta tracking
- Click modes (Press, Release, Hover)

### 🎯 **Modern .NET Features**
- Built for **.NET 10**
- Nullable reference types enabled
- Trim and AOT analysis enabled
- Unsafe code support for performance-critical paths

## Installation

### NuGet Package
```bash
dotnet add package HexaEngine.UI
```

### Package Manager Console
```powershell
Install-Package HexaEngine.UI
```

## Quick Start

### Creating a UI Window in C#

```csharp
using HexaEngine.UI;
using HexaEngine.UI.Controls;

var grid = new Grid();
grid.RowDefinitions.Add(new RowDefinition(new GridLength(1, GridUnitType.Star)));
grid.RowDefinitions.Add(new RowDefinition(new GridLength(1, GridUnitType.Auto)));

var label = new Label
{
    Content = "Hello, HexaEngine.UI!",
    FontSize = 24,
    HorizontalAlignment = HorizontalAlignment.Center,
    VerticalAlignment = VerticalAlignment.Center
};
Grid.SetRow(label, 0);
grid.Children.Add(label);

var button = new Button
{
    Content = "Click Me",
    Width = 120,
    Height = 40,
    HorizontalAlignment = HorizontalAlignment.Center
};
button.Click += (s, e) => label.Content = "Clicked";
Grid.SetRow(button, 1);
grid.Children.Add(button);

var window = new Window("Hello", 800, 600) { Content = grid };
window.Show();
```

A window is drawn by the host application, see [Hosting and Rendering](#hosting-and-rendering).

### Using XAML Markup

```xml
<Window
    xmlns="http://hexaengine.com/ui/v0/xaml"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    x:DataType="MyApp.ViewModel"
    Title="Main" Width="800" Height="600">
    <StackPanel Margin="8">
        <Label Content="{Binding Name}" />
        <TextBox Text="{Binding Name, Mode=TwoWay}" MinWidth="200" />
        <Button Click="OnResetClick">Reset</Button>
    </StackPanel>
</Window>
```

`HexaEngine.UI.XamlGenCli` turns the file into C# ahead of compilation, which keeps applications trim and AOT safe:

```bash
dotnet run --project HexaEngine.UI.XamlGenCli -- -rf refs.txt -f MyApp/Main.xaml -n MyApp -o MyApp/Main.g.cs
```

`refs.txt` lists the assemblies the project references. Event handlers such as `OnResetClick` go into the other half of the generated partial class.

### Data Binding

`x:DataType` names the type of the data context, so the generator can emit bindings without reflection. The source reports changes through `INotifyPropertyChanged`:

```csharp
public class ViewModel : INotifyPropertyChanged
{
    private string name = "World";

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name
    {
        get => name;
        set
        {
            name = value;
            PropertyChanged?.Invoke(this, new(nameof(Name)));
        }
    }
}
```

```csharp
var window = new Main { DataContext = new ViewModel() };
```

### Animation

Single properties are animated from C#. Passing `null` removes the animation again:

```csharp
using HexaEngine.UI.Animation;

var grow = new FloatAnimation
{
    From = 100,
    To = 260,
    Duration = Duration.FromSeconds(0.8),
    AutoReverse = true,
    EasingFunction = EasingFunction.Cubic,
    EasingMode = EasingMode.InOut
};
grow.Completed += (s, e) => Console.WriteLine("Done");

button.BeginAnimation(UIElement.WidthProperty, grow);
```

Storyboards can be declared in XAML and started when an element is loaded. This needs the code generator, and the property cannot be set on the root window:

```xml
<Window.Resources>
    <Storyboard x:Key="Pulse">
        <FloatAnimation TargetName="pulseButton" TargetProperty="Width" From="100" To="260"
                        Duration="1.2s" AutoReverse="true" RepeatBehavior="Forever" />
        <ColorAnimation TargetName="pulseButton" TargetProperty="Background" From="#FF3A7BD5" To="#FFD53A7B"
                        Duration="2s" AutoReverse="true" RepeatBehavior="Forever" />
    </Storyboard>
</Window.Resources>

<StackPanel LoadedStoryboard="{StaticResource Pulse}">
    <Button Name="pulseButton" Width="100">Pulse</Button>
</StackPanel>
```

Colors in XAML are written as `#AARRGGBB`, `#RRGGBB` or `#RGB`.

## Hosting and Rendering

The host drives animations once per frame and draws the window when it asks for it through `OnInvalidateVisual`. `UIRetainedRenderer` draws only what changed into a render target that keeps its content between frames:

```csharp
var renderer = new UIRenderer();
var retained = new UIRetainedRenderer(renderer);
bool invalidated = true;
window.OnInvalidateVisual += (s, e) => invalidated = true;

// Every frame:
AnimationScheduler.Tick();
if (invalidated)
{
    invalidated = false;
    if (retained.Render(context, window, target.RTV!, width, height, transform))
    {
        // Copy the target to the back buffer and present.
    }
}
```

`transform` is the orthographic projection from window units to the target, [TestApp/TestWindow.cs](TestApp/TestWindow.cs) shows the full setup.

- Call `retained.Invalidate()` after recreating the target.
- Call `InvalidateVisual()` on an element when the texture of its image got a new frame or a brush it uses was changed directly.
- Custom elements that draw outside their arranged size have to override `PaintBounds`.

`UIRenderer.RenderDrawData` remains available to draw a whole `UICommandList` every frame.

## Architecture

### Core Components

- **`UIElement`**: Base class for all visual elements with layout and input handling
- **`FrameworkElement`**: Extends UIElement with data binding and styling
- **`DependencyObject`**: Provides dependency property system for reactive properties
- **`Visual`**: Low-level rendering primitive with transformation and clipping
- **`UIRenderer`**: Manages rendering of UI trees to graphics device
- **`UICommandList`**: Command buffer for batched rendering operations
- **`UIRetainedRenderer`**: Redraws the changed areas of a window into a persistent render target

### Layout Pipeline

1. **Measure**: Elements calculate their desired size
2. **Arrange**: Elements are positioned and sized within available space
3. **Render**: Visual tree is traversed and rendered to command list

### Rendering Pipeline

HexaEngine.UI uses a custom rendering pipeline optimized for UI:
- **Primitive Rendering**: Basic shapes (rectangles, lines)
- **Texture Rendering**: Images and sprite fonts
- **Vector Rendering**: Vector graphics and vector fonts
- **Shader Support**: Customizable HLSL shaders for advanced effects

Shaders included:
- `assets/HexaEngine.UI/shaders/prim/` - Primitive rendering shaders
- `assets/HexaEngine.UI/shaders/tex/` - Texture rendering shaders
- `assets/HexaEngine.UI/shaders/vec/` - Vector rendering shaders

## Requirements

- **.NET 10** or higher
- Graphics device supporting DirectX/Vulkan/OpenGL (via HexaEngine.Core)

## Performance Considerations

- Command list batching reduces draw calls
- Only changed areas are drawn again, so unchanged vector text costs nothing on the GPU
- Layout invalidation is propagated efficiently through the visual tree
- Text layout caching minimizes re-computation
- Resource pooling for graphics objects
- Unsafe code paths for critical rendering operations

## Documentation

For detailed API documentation, visit [https://docs.hexa-studios.net/](https://docs.hexa-studios.net/)

### Key Namespaces

- `HexaEngine.UI` - Core UI classes and framework
- `HexaEngine.UI.Controls` - Built-in UI controls
- `HexaEngine.UI.Controls.Primitives` - Base classes for custom controls
- `HexaEngine.UI.Graphics` - Rendering and graphics resources
- `HexaEngine.UI.Graphics.Text` - Text rendering and typography
- `HexaEngine.UI.Markup` - XAML parsing and markup extensions
- `HexaEngine.UI.Animation` - Animation system
- `HexaEngine.UI.Xaml` - XAML schema and type system

## Contributing

Contributions are welcome! Please visit the [HexaEngine GitHub repository](https://github.com/HexaEngine/HexaEngine) for contribution guidelines.

## License

This project is licensed under the terms specified in the [LICENSE.txt](LICENSE.txt) file.

## Acknowledgments

- **FreeType** for font rendering support

## Related Projects

- [HexaEngine](https://github.com/HexaEngine/HexaEngine) - Main game engine

---

For more information, visit [https://hexa-studios.net/](https://hexa-studios.net/)
