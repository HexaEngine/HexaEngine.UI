# HexaEngine.UI TODO

Compiled 2026-12-27, last checked against the source 2026-12-28. The library builds with 0 errors. The bugs were found and the open items checked by reading the code. Fixes to text, input, rendering and the runtime `XamlReader` have not been run.

Priority: **P1** broken or misleading now, **P2** missing core feature, **P3** polish.

## P1: Bugs

### Property system
- [x] `ScrollViewer` float properties use `int` defaults (`new PropertyMetadata(0)`, `(1)`), so reading one before it is set should throw `InvalidCastException` (`Controls/ScrollViewer.cs`)
- [x] `Timeline` value-type properties have a `null` default, so reading one before it is set should throw (`Animation/Timeline.cs`)
- [x] Generic `SetValue<T>` ignores `AffectsRender`; the untyped overload handles it (`DependencyObject.cs`)
- [x] Change callbacks run before the new value is stored, and also run when the value did not change
- [x] `ReadOnly` is never enforced (no property registers as read-only today; enforcing it needs a key for owners to set values)
- [x] Metadata overrides for derived types are never picked, because the first assignable owner wins (`DependencyProperty.GetMetadata`)
- [x] Styles bypass CLR setter side effects, so a styled `FontFamilyName`, `FontSize` etc. may not reach an existing `TextFormat` (`Controls/Control.cs`)
- [x] `Window.Title` and `Window.BackgroundColor` are plain properties that bypass their dependency properties

### Layout and visual tree
- [x] Grid star weights are inverted: `available / (value * starCount)` should be `available * value / sumOfValues` (`Controls/Grid.cs`)
- [x] `Decorator`/`Border` never initializes its child, so the child gets no routed events
- [x] Plain `Panel` does not initialize its children (only `Grid` and `StackPanel` do)
- [x] `UIElementCollection`: `Insert`, the indexer setter, `AddRange` and `CopyTo` handle parent, visual children and initialization incorrectly
- [x] `Visual.VisualParent` is never assigned, so `VisualTreeHelper.GetParent` always returns null
- [x] Hit testing picks the first matching child, not the topmost one
- [x] `StackPanel.Direction` is not a dependency property, so changing it does not relayout

### Text
- [x] With `NoWrap`, overflowing one line drops all following lines (`TextLayout.Measure`)
- [x] Caret position ignores center and trailing alignment
- [x] `CreateTextFormat` still assigns `Format` to a disposed layout after removing it (`Controls/Control.cs`)
- [x] Setting `TextBox.Text` from code does not update an existing layout, and the cursor is not clamped
- [x] Missing `$` on the unsupported font type message (`TextFactory.cs`)

### Input and rendering
- [x] `IsEnabled` has no effect on input
- [x] `fontSampler` is bound to the pipelines before it is created (`UIRenderer.CreateDeviceObjects`)
- [x] `Button` hover overwrites `Background`, including style values

### XAML
- [x] Code generator does not escape element text, so quotes, backslashes or newlines produce broken C# (`XamlCodeGenerator.cs`)
- [x] Code generator creates a field for `Name` but never sets the object's `Name` property
- [x] Code generator silently ignores unknown attributes outside property elements
- [x] Runtime `XamlReader` has no null checks for unknown attached or property elements, and keeps `rootNamespaceUri` between `Parse` calls

## Known limitations

- `Uninitialize` clears event handlers, so an element that is removed and added again loses them
- Caret and selection positions ignore justified alignment

## Found while fixing

- [x] Typing over a selection in `TextBox` does not remove the selected text (`OnTextInput` uses `Text` instead of the edited copy)
- [x] `WrapWord` leaves extra `characterMetrics` entries after wrapping back to a space, which shifts caret positions

## P2: Missing or stubbed features

### Data binding
- [x] Binding engine (`BindingOperations.Bind`)
- [x] `DataContext` inheritance
- [x] `{Binding}` in the code generator
- [ ] `UpdateSourceTrigger` and `IValueConverter` are declarations only

### Animation
- [x] `Storyboard.Update` throws `NotImplementedException`
- [x] `AnimationScheduler.Tick` does nothing
- [x] Define `IAnimatable`; add concrete animations and easing

### Controls
- [x] `ScrollViewer`: vertical offset, extent and viewport values, thumb dragging, redraw on wheel, touch panning
- [x] `ScrollViewer`: horizontal scrolling
- [ ] `ScrollViewer`: `ScrollChanged` is never raised
- [x] `ScrollBar`: thumb drawing and dragging, vertical and horizontal
- [ ] `ScrollBar`: no track click paging, and `SmallChange`/`LargeChange` are unused
- [ ] `RangeBase` has no range coercion
- [x] `Border`: border drawing and `CornerRadius`
- [ ] `TextBox`: `TextChanged` and `SelectionChanged` are never raised
- [ ] `TextBox`: Home/End, Shift selection, word navigation, caret blink, hide caret when unfocused, scrolling
- [ ] `TextBoxBase` properties with no behavior: `AutoWordSelection`, `IsCaretVisible`, `IsInactiveSelectionHighlightEnabled`, `SelectionTextBrush`, scrollbar visibility
- [ ] Make `ContentControl.Content` a dependency property

### Styling and resources
- [ ] `Style`: the `IAddChild`, `INameScope` and `IQueryAmbient` members throw
- [ ] Triggers, control templates, data templates
- [ ] `SetterGen.GenerateCode` is empty

### Input
- [x] Touch events are declared but `Window` never raises them
- [x] Mouse capture API (`Captured` is never set), so drags break outside the element
- [ ] Tab focus navigation
- [ ] IME composition (`TextCompositionManager` is unused)

### Rendering and text
- [ ] `GradientBrush` is empty
- [ ] `ParagraphAlignment` is stored but not used by layout
- [ ] Finish right-to-left and bottom-to-top layout

## P3: Project hygiene

- [x] Commit or discard the working changes (`nointerpolation` in the vector shaders, asset item removed from the csproj, rebuilt `.assets`)
- [ ] Packaging: `build/HexaEngine.UI.targets` blocks the generated `HexaEngine.UI.Assets.g.targets` (NU5118 warnings); keep only one
- [ ] Defer layout: outside animation updates, each invalidation runs measure and arrange immediately (`Window.InvalidateMeasure`)
- [ ] Add a test project (property system, layout, text layout, code generator)
- [ ] Add CI
- [ ] Code generator logs a successful namespace registration at Error level
- [ ] Remove or finish the empty `TestApp/UIEditor.cs`
- [ ] Optimize glyph drawing loops (`FIXME-OPT` in `DrawHelper.cs`)

## P3: README corrections

- [x] Data binding and animation are listed as features but are not implemented
- [x] Examples use `UIWindow` (the class is `Window`), `SetBinding` (does not exist) and a static `XamlReader.Parse(xaml)` (it is an instance method that takes a file path)
- [x] Example namespace `http://hexaengine.com/ui` differs from the one the generator accepts, `http://hexaengine.com/ui/v0/xaml`
