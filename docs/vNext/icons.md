# Icons of the windows

`Greenshot.Base/Wpf/UiIcons.cs` has the icons of the settings window and the editor as vector outlines. `SymbolIcon` shows one by its name in the
`Foreground` of its parent, so it is sharp at every scaling and follows the theme:

```xaml
<wpf:SymbolIcon Symbol="Settings" Width="17" Height="17"/>
```

They come from two icon sets:

| Set | License | In `UiIcons.cs` |
|---|---|---|
| [Tabler Icons](https://tabler.io/icons) | MIT, Copyright (c) 2020-2026 Paweł Kuna | `Tabler(...)`, drawn with a line of 1.5 units; `TablerFilled(...)` for the ones named "-filled" |
| [Material Symbols Rounded](https://fonts.google.com/icons) | [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0), Google | `Material(...)`, a filled outline |

Both use a grid of 24 units. To add an icon, copy the `d` of the paths from its SVG, all paths of a Tabler icon in one text.
`UiIconsTests` checks that every icon can be read and fits the grid.

## License of Tabler Icons

> MIT License
>
> Copyright (c) 2020-2026 Paweł Kuna
>
> Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the
> "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish,
> distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to
> the following conditions:
>
> The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
>
> THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
> MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY
> CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
> SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

`Rotated("Name", 90)` turns another icon clockwise.

## In the editor

WinForms needs bitmaps. `EditorIcons.Bind(item, "Save")` shows an icon on a menu item or button in the color of the `EditorTheme`,
`EditorIcons.BindTool` with the gradient of the tools. A checked button gets the green one, and everything is drawn again when the theme
changes. `SymbolBitmap` draws the outline in exactly the size `IconBinder` asks for, so nothing is scaled. `Number:7` is the box with the
number of the next counter.

## Of the destinations

`DestinationIcons.Symbol("SaveFilled")` is the icon key of a destination with one of these icons. The editor, the menus, the settings and the
destination window draw it in the color of their text, notifications of Windows show it in teal. The programs of *External command* and
the single services of the *Custom uploader* keep their own pictures: there the picture tells which one it is.
Use the filled icon where the set has one. `FilledWithAi(...)` makes one from the lines of a Tabler icon with the letters AI.

To look at a change, set `GREENSHOT_EDITOR_ICONS_PREVIEW` to a folder and run `EditorIconsTests`.
