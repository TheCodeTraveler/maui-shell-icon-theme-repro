# .NET MAUI: Shell tab icons keep their light color after a change to dark

Repro for https://github.com/dotnet/maui/issues/42429.

An `AppThemeBinding` on `FontImageSource.Color` sets the right color once and never follows a theme change when the icon belongs to a `ShellContent`, `Tab` or `Page`. The same icon in a `ToolbarItem`, `Image` or `Button` does. A brush in `Shadow.Brush` has the same problem.

Needs only the .NET SDK 11.0.100 ([global.json](global.json)): no workload, device or emulator. Uses Microsoft.Maui.Controls 11.0.20. All code is in [Program.cs](Program.cs). It checks the property values, not the pixels on a device.

```sh
dotnet run -c Release
```

```text
MAUI 11.0.20, .NET 11.0.0
bug: ShellContent.Icon in XAML | light = #000000 | after the change to dark = #000000
bug: Icon of its Tab | light = #000000 | after the change to dark = #000000
control: ToolbarItem.IconImageSource in XAML | light = #000000 | after the change to dark = #FFFFFF
bug: Page.IconImageSource | light = #000000 | after the change to dark = #000000
bug: Page.BackgroundImageSource | light = #000000 | after the change to dark = #000000
bug: Slider.ThumbImageSource | light = #000000 | after the change to dark = #000000
control: Image.Source | light = #000000 | after the change to dark = #FFFFFF
control: Button.ImageSource | light = #000000 | after the change to dark = #FFFFFF
bug: Shadow.Brush | light = #000000 | after the change to dark = #000000
control: Border.Stroke | light = #000000 | after the change to dark = #FFFFFF
control: VisualElement.Background | light = #000000 | after the change to dark = #FFFFFF
workaround: ShellContent.Icon in XAML | light = #000000 | after the change to dark = #FFFFFF
workaround: Icon of its Tab | light = #000000 | after the change to dark = #FFFFFF
```

- **Bug:** the `bug` lines should change like the `control` lines.
- **Regression:** 8.0.14 changes these colors, 8.0.20 doesn't. Try `dotnet run -c Release -p:MauiVersion=8.0.14 -- bug`.
- **Workaround:** two icons, with the `AppThemeBinding` on `Icon` itself (`workaroundXaml` in Program.cs).
- **Possible fix:** [fix.patch](fix.patch), against dotnet/maui [`c508a27`](https://github.com/dotnet/maui/tree/c508a27bf47b0b5cdc63922c63e92fb812dc8183) (`main` on 2026-12-24), with tests.

The [workflow](.github/workflows/repro.yml) runs `bug`, `control`, `workaround` and the two .NET 8 versions. It is green only when the bug shows and the control is clean.
