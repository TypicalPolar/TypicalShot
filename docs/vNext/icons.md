# Icons of the windows

`Greenshot.Base/Wpf/UiIcons.cs` has the icons of the settings window as vector outlines. `SymbolIcon` shows one by its name in the
`Foreground` of its parent, so it is sharp at every scaling and follows the theme:

```xaml
<wpf:SymbolIcon Symbol="Settings" Width="17" Height="17"/>
```

They come from two icon sets:

| Set | License | In `UiIcons.cs` |
|---|---|---|
| [Tabler Icons](https://tabler.io/icons) | MIT, Copyright (c) 2020-2026 Paweł Kuna | `Tabler(...)`, drawn with a line of 1.5 units |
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
