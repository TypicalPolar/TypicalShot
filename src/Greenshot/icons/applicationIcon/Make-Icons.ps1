# Draws the TypicalShot icon, the "Dot Matrix T", into every file which shows it: run it after a change here and commit the files.
#   pwsh -File src/Greenshot/icons/applicationIcon/Make-Icons.ps1
#
# The large sizes are the full design (Draw-Full). The small ones have their own grid on whole pixels, else the dots blur together.
# An odd number of pixels can't be centred in an even icon: these have a tile which is a pixel smaller, and all is centred in it.
# The files keep the names Greenshot gave them, so a newer Greenshot can be merged easily.

Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$root = (Resolve-Path "$here/../../../..").Path

$stops = @(@(182, 240, 78), @(95, 213, 146), @(34, 192, 204))
$dim = [Drawing.Color]::FromArgb(0x33, 0x60, 0x5f)
$tileFrom = [Drawing.Color]::FromArgb(0x26, 0x3c, 0x4d)
$tileTo = [Drawing.Color]::FromArgb(0x11, 0x1f, 0x2d)
$badges = [ordered]@{ '' = $null; '-MCP' = @('MCP', '#8E24AA'); '-cli' = @('CLI', '#1E88E5'); '-Proxy' = @('PROXY', '#FB8C00') }
$iconSizes = 16, 20, 24, 32, 40, 48, 64, 256

# The colour of the T at t, 0 = top left and 1 = bottom right
function Get-Mix([double]$t) {
    $t = [Math]::Max(0.0, [Math]::Min(1.0, $t))  # 1.0: with 1 PowerShell takes the overload for int
    $i = $t -lt 0.5 ? 0 : 1
    $u = $t * 2 - $i
    $c = 0..2 | ForEach-Object { [int]($stops[$i][$_] + ($stops[$i + 1][$_] - $stops[$i][$_]) * $u) }
    [Drawing.Color]::FromArgb($c[0], $c[1], $c[2])
}

function New-Canvas([int]$width, [int]$height, $format = 'Format32bppArgb') {
    $bitmap = [Drawing.Bitmap]::new($width, $height, [Drawing.Imaging.PixelFormat]$format)
    $g = [Drawing.Graphics]::FromImage($bitmap)
    $g.SmoothingMode = 'AntiAlias'
    $g.PixelOffsetMode = 'Half'
    $g.TextRenderingHint = 'AntiAliasGridFit'
    $bitmap, $g
}

function New-Gradient([double]$from, [double]$toX, [double]$toY) {
    $brush = [Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.PointF]::new($from, $from), [Drawing.PointF]::new($toX, $toY), [Drawing.Color]::White, [Drawing.Color]::Black)
    $blend = [Drawing.Drawing2D.ColorBlend]::new(3)
    $blend.Colors = (Get-Mix 0), (Get-Mix 0.5), (Get-Mix 1)
    $blend.Positions = 0, 0.5, 1
    $brush.InterpolationColors = $blend
    $brush.WrapMode = 'TileFlipXY'
    $brush
}

function New-RoundRect([double]$x, [double]$y, [double]$w, [double]$h, [double]$r) {
    $path = [Drawing.Drawing2D.GraphicsPath]::new()
    $d = 2 * $r
    $path.AddArc($x, $y, $d, $d, 180, 90)
    $path.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $path.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $path.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $path.CloseFigure()
    $path
}

function Draw-Tile($g, [double]$size) {
    $brush = [Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.PointF]::new(0, 0), [Drawing.PointF]::new($size, $size), $tileFrom, $tileTo)
    $brush.WrapMode = 'TileFlipXY'
    $g.FillPath($brush, (New-RoundRect 0 0 $size $size ($size * 0.21)))
}

function Test-Lit([int]$row, [int]$column, [int]$columns) {
    $columns -eq 8 ? (($row -lt 2 -and $column -gt 0 -and $column -lt 7) -or $column -in 3, 4) : ($row -lt 2 -or $column -in 2, 3)
}

# The corners of a capture as round lines $w thick, along the box which is given. $l is the length, half of it is the bend
function Draw-RoundCorners($g, $brush, [double]$left, [double]$top, [double]$right, [double]$bottom, [double]$w, [double]$l) {
    $pen = [Drawing.Pen]::new($brush, $w)
    $pen.StartCap = $pen.EndCap = 'Round'
    $r = $l / 2
    $c = $r * 0.4477
    foreach ($corner in @($left, $top, 1, 1), @($right, $top, -1, 1), @($right, $bottom, -1, -1), @($left, $bottom, 1, -1)) {
        $x, $y, $dx, $dy = $corner
        $path = [Drawing.Drawing2D.GraphicsPath]::new()
        $path.AddLine([single]$x, [single]($y + $l * $dy), [single]$x, [single]($y + $r * $dy))
        $path.AddBezier([single]$x, [single]($y + $r * $dy), [single]$x, [single]($y + $c * $dy), [single]($x + $c * $dx), [single]$y, [single]($x + $r * $dx), [single]$y)
        $path.AddLine([single]($x + $r * $dx), [single]$y, [single]($x + $l * $dx), [single]$y)
        $g.DrawPath($pen, $path)
    }
}

# The full design in a box of 128 x 128
function Draw-Full($g, [double]$size) {
    $state = $g.Save()
    $g.ScaleTransform($size / 128, $size / 128)
    Draw-Tile $g 128
    Draw-RoundCorners $g (New-Gradient 15 113 113) 14.8 14.8 113.2 113.2 3.6 16
    foreach ($row in 0..6) {
        foreach ($column in 0..7) {
            $x = 64 + ($column - 3.5) * 10.8; $y = 64 + ($row - 3) * 11.2
            $color = (Test-Lit $row $column 8) ? (Get-Mix (($x + $y - 46) / 160)) : $dim
            $g.FillEllipse([Drawing.SolidBrush]::new($color), [single]($x - 4), [single]($y - 4), 8, 8)
        }
    }
    $g.Restore($state)
}

# The corners on whole pixels: a box from $a to $b, lines $w thick and $l long, the outermost quarter left out
function Draw-Corners($g, $brush, [double]$left, [double]$top, [double]$right, [double]$bottom, [double]$w, [double]$l) {
    foreach ($isLeft in $true, $false) {
        foreach ($isTop in $true, $false) {
            $g.FillRectangle($brush, [single]($isLeft ? $left + $w : $right - $l), [single]($isTop ? $top : $bottom - $w), [single]($l - $w), [single]$w)
            $g.FillRectangle($brush, [single]($isLeft ? $left : $right - $w), [single]($isTop ? $top + $w : $bottom - $l), [single]$w, [single]($l - $w))
            $g.FillRectangle($brush, [single]($isLeft ? $left + $w / 2 : $right - $w), [single]($isTop ? $top + $w / 2 : $bottom - $w), [single]($w / 2), [single]($w / 2))
        }
    }
}

# size = tile, grid, dot, pitch, first dot, corners (from, to, thickness, length)
$grids = @{
    24 = 23, 6, 2, 3, 3, 1, 22, 1, 5
    32 = 31, 8, 2, 3, 4, 2, 29, 1, 6
    40 = 39, 8, 2, 3, 8, 4, 35, 2, 8
    48 = 47, 8, 3, 4, 8, 4, 43, 2, 8
    58 = 57, 8, 4, 5, 9, 4, 53, 2, 9
    64 = 63, 8, 4, 5, 12, 6, 57, 2, 10
}

function Draw-Mark($g, [int]$size) {
    if ($size -gt 64) { Draw-Full $g $size; return }
    $scale = $size / 128
    $brush = New-Gradient (15 * $scale) (113 * $scale) (113 * $scale)
    if ($grids.ContainsKey($size)) {
        $tile, $grid, $dot, $pitch, $first, $from, $to, $w, $l = $grids[$size]
        Draw-Tile $g $tile
        Draw-Corners $g $brush $from $from $to $to $w $l
        foreach ($row in 0..($grid - 1)) {
            foreach ($column in 0..($grid - 1)) {
                $color = (Test-Lit $row $column $grid) ? (Get-Mix (($row + $column) / (2 * $grid - 4))) : $dim
                $dotBrush = [Drawing.SolidBrush]::new($color)
                $x = $first + $column * $pitch; $y = $first + $row * $pitch
                if ($dot -lt 3) { $g.FillRectangle($dotBrush, $x, $y, $dot, $dot) } else { $g.FillEllipse($dotBrush, $x, $y, $dot, $dot) }
            }
        }
        return
    }
    # 16 and 20: there is no room for a grid, a solid T with a few dots beside it
    Draw-Tile $g $size
    $side = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(0x4b, 0x83, 0x80))
    if ($size -eq 16) {
        Draw-Corners $g $brush 1 1 15 15 1 4
        $g.FillRectangle($brush, 3, 3, 10, 3); $g.FillRectangle($brush, 6, 6, 4, 7)
        foreach ($y in 7, 9, 11) { foreach ($x in 4, 11) { $g.FillRectangle($side, $x, $y, 1, 1) } }
    } else {
        Draw-Corners $g $brush 1 1 19 19 1 5
        $g.FillRectangle($brush, 4, 4, 12, 4); $g.FillRectangle($brush, 8, 8, 4, 8)
        foreach ($y in 9, 11, 13, 15) { foreach ($x in 5, 14) { $g.FillRectangle($side, $x, $y, 1, 1) } }
    }
}

# The helper programs have a badge at the bottom right, with its name where that can be read
function Draw-Badge($g, [int]$size, $badge) {
    if (-not $badge) { return }
    $fill = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml($badge[1]))
    $hasText = $size -ge 40
    $width = $hasText ? $size * ($badge[0].Length -gt 3 ? 0.76 : 0.62) : [Math]::Round($size * 0.5)
    $height = $hasText ? $size * 0.3 : [Math]::Round($size * 0.4)
    $line = [Math]::Max(1.0, $size * 0.018)
    $g.FillPath([Drawing.Brushes]::White, (New-RoundRect ($size - $width) ($size - $height) $width $height ($height / 2)))
    $g.FillPath($fill, (New-RoundRect ($size - $width + $line) ($size - $height + $line) ($width - 2 * $line) ($height - 2 * $line) ($height / 2 - $line)))
    if ($hasText) {
        $format = [Drawing.StringFormat]::new([Drawing.StringFormat]::GenericTypographic)
        $format.Alignment = $format.LineAlignment = 'Center'
        $font = [Drawing.Font]::new('Segoe UI', [single]($size * ($badge[0].Length -gt 3 ? 0.17 : 0.2)), [Drawing.FontStyle]::Bold, [Drawing.GraphicsUnit]::Pixel)
        $g.DrawString($badge[0], $font, [Drawing.Brushes]::White, [Drawing.RectangleF]::new($size - $width, $size - $height, $width, $height), $format)
    }
}

function New-IconBitmap([int]$size, $badge) {
    $bitmap, $g = New-Canvas $size $size
    Draw-Mark $g $size
    Draw-Badge $g $size $badge
    $g.Dispose()
    $bitmap
}

# An .ico: a png for 256, else the bitmap format every reader of icons knows
function Save-Icon($bitmaps, [string]$path) {
    $images = foreach ($bitmap in $bitmaps) {
        $memory = [IO.MemoryStream]::new()
        $size = $bitmap.Width
        if ($size -ge 256) { $bitmap.Save($memory, [Drawing.Imaging.ImageFormat]::Png) }
        else {
            $writer = [IO.BinaryWriter]::new($memory)
            $maskStride = [int]([Math]::Ceiling($size / 32) * 4)
            $writer.Write([int]40); $writer.Write([int]$size); $writer.Write([int](2 * $size)); $writer.Write([int16]1); $writer.Write([int16]32)
            $writer.Write([int]0); $writer.Write([int]($size * $size * 4 + $maskStride * $size)); 1..4 | ForEach-Object { $writer.Write([int]0) }
            for ($y = $size - 1; $y -ge 0; $y--) { for ($x = 0; $x -lt $size; $x++) { $writer.Write([int]$bitmap.GetPixel($x, $y).ToArgb()) } }
            for ($y = $size - 1; $y -ge 0; $y--) {
                $line = [byte[]]::new($maskStride)
                for ($x = 0; $x -lt $size; $x++) { if ($bitmap.GetPixel($x, $y).A -eq 0) { $line[$x -shr 3] = $line[$x -shr 3] -bor (0x80 -shr ($x -band 7)) } }
                $writer.Write($line)
            }
        }
        , $memory.ToArray()
    }
    $file = [IO.BinaryWriter]::new([IO.File]::Create($path))
    $file.Write([int16]0); $file.Write([int16]1); $file.Write([int16]$bitmaps.Count)
    $offset = 6 + 16 * $bitmaps.Count
    for ($i = 0; $i -lt $bitmaps.Count; $i++) {
        $size = [byte]($bitmaps[$i].Width % 256)
        $file.Write($size); $file.Write($size); $file.Write([int16]0); $file.Write([int16]1); $file.Write([int16]32)
        $file.Write([int]$images[$i].Length); $file.Write([int]$offset)
        $offset += $images[$i].Length
    }
    foreach ($image in $images) { $file.Write([byte[]]$image) }
    $file.Dispose()
}

function Get-Hex($color) { '#{0:x2}{1:x2}{2:x2}' -f $color.R, $color.G, $color.B }

function Save-Svg($badge, [string]$path) {
    $n = [Globalization.CultureInfo]::InvariantCulture
    $dots = foreach ($row in 0..6) { foreach ($column in 0..7) {
        $x = 64 + ($column - 3.5) * 10.8; $y = 64 + ($row - 3) * 11.2
        $color = (Test-Lit $row $column 8) ? (Get-Mix (($x + $y - 46) / 160)) : $dim
        '  <circle cx="{0}" cy="{1}" r="4" fill="{2}"/>' -f $x.ToString('0.##', $n), $y.ToString('0.##', $n), (Get-Hex $color)
    } }
    $label = ''
    if ($badge) {
        $width = $badge[0].Length -gt 3 ? 97 : 79
        $label = "  <rect x=""$(127 - $width)"" y=""90"" width=""$width"" height=""37"" rx=""18.5"" fill=""$($badge[1])"" stroke=""#fff"" stroke-width=""2.3""/>`n" +
            "  <text x=""$((127 - $width / 2).ToString($n))"" y=""117.5"" font-family=""Segoe UI,sans-serif"" font-weight=""700"" font-size=""$($badge[0].Length -gt 3 ? 21.8 : 25.6)"" text-anchor=""middle"" fill=""#fff"">$($badge[0])</text>`n"
    }
    $svg = @"
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 128 128">
  <defs>
    <linearGradient id="tile" x1="0" y1="0" x2="1" y2="1"><stop stop-color="$(Get-Hex $tileFrom)"/><stop offset="1" stop-color="$(Get-Hex $tileTo)"/></linearGradient>
    <linearGradient id="t" gradientUnits="userSpaceOnUse" x1="15" y1="15" x2="113" y2="113"><stop stop-color="$(Get-Hex (Get-Mix 0))"/><stop offset=".5" stop-color="$(Get-Hex (Get-Mix 0.5))"/><stop offset="1" stop-color="$(Get-Hex (Get-Mix 1))"/></linearGradient>
  </defs>
  <rect width="128" height="128" rx="26.9" fill="url(#tile)"/>
  <path d="M14.8 30.8V22.8a8 8 0 0 1 8-8H30.8M97.2 14.8h8a8 8 0 0 1 8 8V30.8M113.2 97.2v8a8 8 0 0 1-8 8H97.2M30.8 113.2H22.8a8 8 0 0 1-8-8V97.2" fill="none" stroke="url(#t)" stroke-width="3.6" stroke-linecap="round"/>
$($dots -join "`n")
$label</svg>
"@
    [IO.File]::WriteAllText($path, $svg.Replace("`r", '') + "`n")
}

# The left pane of the installer: the pane is the capture area, with the T lit in dots which fade towards its ends.
# The dots are on whole pixels, their size and distance are chosen so the grid is exactly in the middle.
function Save-InstallerPane([int]$width, [int]$height, [string]$path) {
    # Drawn four times as large and reduced: smoother round edges than the ones of GDI+
    $n = 4
    $large, $g = New-Canvas ($width * $n) ($height * $n) 'Format24bppRgb'
    $g.ScaleTransform($n, $n)
    $g.FillRectangle([Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.PointF]::new(0, 0), [Drawing.PointF]::new($width, $height), $tileFrom, $tileTo), 0, 0, $width, $height)

    $scale = $width / 164
    $pitch = [int][Math]::Round(13.2 * $scale)
    if (($pitch + $width + $height) % 2) { $pitch++ }
    $dot = [int][Math]::Round($pitch * 0.72)
    if (($dot + $height) % 2) { $dot++ }
    $left = ($width - 9 * $pitch - $dot) / 2
    $top = ($height - 20 * $pitch - $dot) / 2
    foreach ($row in 0..20) {
        foreach ($column in 0..9) {
            $isLit = $row -in 7..13 -and $column -in 1..8 -and (Test-Lit ($row - 7) ($column - 1) 8)
            $fade = [int](255 * [Math]::Max(0.25, 1 - [Math]::Max(0, [Math]::Abs($row - 10) - 3) * 0.12))
            $color = $isLit ? (Get-Mix (($row - 7 + $column - 2) / 11)) : [Drawing.Color]::FromArgb($fade, $dim)
            $g.FillEllipse([Drawing.SolidBrush]::new($color), [single]($left + $column * $pitch), [single]($top + $row * $pitch), $dot, $dot)
        }
    }
    $edge = 8 * $scale
    Draw-RoundCorners $g (New-Gradient $edge ($width - $edge) ($height - $edge)) $edge $edge ($width - $edge) ($height - $edge) (3 * $scale) (22 * $scale)
    $g.Dispose()

    $bitmap, $g = New-Canvas $width $height 'Format24bppRgb'
    $g.InterpolationMode = 'HighQualityBilinear'
    $g.DrawImage($large, [Drawing.Rectangle]::new(0, 0, $width, $height), 0, 0, $width * $n, $height * $n, 'Pixel')
    $g.Dispose()
    $bitmap.Save($path, [Drawing.Imaging.ImageFormat]::Png)
}

foreach ($name in $badges.Keys) {
    $file = "Greenshot$name"
    $bitmaps = foreach ($size in $iconSizes) { New-IconBitmap $size $badges[$name] }
    foreach ($bitmap in $bitmaps) { $bitmap.Save("$here/png/$file/$file-$($bitmap.Width).png", [Drawing.Imaging.ImageFormat]::Png) }
    Save-Icon $bitmaps "$here/$file.ico"
    Save-Svg $badges[$name] "$here/$file.svg"
}
Copy-Item "$here/Greenshot.ico" "$here/icon.ico"
Copy-Item "$here/Greenshot.ico" "$root/src/Greenshot.Base/Resources/GreenshotResources/Greenshot.Icon.ico"

$portable = "$root/installer/portable/App/AppInfo"
Copy-Item "$here/Greenshot.ico" "$portable/appicon.ico"
foreach ($size in 16, 32) { Copy-Item "$here/png/Greenshot/Greenshot-$size.png" "$portable/appicon_$size.png" }

$extension = "$root/src/Greenshot.BrowserExtension/icons"
foreach ($size in 16, 32, 48, 128) { (New-IconBitmap $size $null).Save("$extension/icon-$size.png", [Drawing.Imaging.ImageFormat]::Png) }
Copy-Item "$here/Greenshot.svg" "$extension/g.svg"

# The images of the installer, one for each scaling of Windows from 100% to 250%: Inno Setup takes the one with the size it needs,
# another size would be stretched and blurred. The sizes are the ones in its help (WizardImageFile, WizardSmallImageFile).
$wizard = "$root/src/Greenshot-Installer/wizard"
New-Item -ItemType Directory -Force $wizard | Out-Null
foreach ($size in @(202, 386), @(269, 515), @(336, 643), @(403, 772), @(430, 824), @(498, 953), @(534, 1022)) {
    Save-InstallerPane $size[0] $size[1] "$wizard/pane-$($size[0]).png"
}
foreach ($size in 58, 77, 97, 116, 124, 143, 159) { (New-IconBitmap $size $null).Save("$wizard/small-$size.png", [Drawing.Imaging.ImageFormat]::Png) }
