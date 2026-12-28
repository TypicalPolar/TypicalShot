# Building TypicalShot

The projects, folders and libraries keep their Greenshot names, so changes of Greenshot can still be merged. Where this document says
Greenshot, it is about code which both have.

## What you need

* Windows
* Visual Studio 2026 or its Build Tools (the native projects use the v145 C++ toolset), with the **Desktop development with C++** workload, MSVC v145 x64/x86 build tools, and a Windows 10 SDK
* .NET SDK 10.0.114 or newer (Greenshot.Mcp targets .NET 10; older SDKs carry an ILCompiler with the Brotli vulnerability GHSA-p3jp-9v83-76w9)
* .NET Framework 4.8 Developer Pack / targeting pack

Clone the repository with its history (no `--depth`): the version number is made from it.

## Build

In Visual Studio open `src\Greenshot.sln` and choose *Build*, *Build Solution*.

On the command line use MSBuild of Visual Studio, not `dotnet build`:

```powershell
msbuild src\Greenshot.sln /restore /p:Configuration=Debug /t:Build /v:minimal
```

Then start `src\Greenshot\bin\Debug\net480\TypicalShot.exe`.

For the installers and the portable versions build `Release` instead, they are written to `installer\`. They aren't signed, so Windows
warns when one is started.

## Solution configurations

| Configuration | Builds | Output |
|---|---|---|
| Debug (the default) | Everything but the installer project: TypicalShot, the plugins, the command line program, the proxy, the MCP server and the tests | `src\Greenshot\bin\Debug` |
| Release | Everything, plus the release files: checksum.SHA256, the SBOM, TypicalShot Light, the installers, the portable versions and the MCP server | `src\Greenshot\bin\Release` and `installer\` |
| Debug Light | TypicalShot Light only: Greenshot, Greenshot.Base, Greenshot.Editor (and the build tasks) | `src\Greenshot\bin\Debug-Light` |
| Release Light | The same, optimized | `src\Greenshot\bin\Release-Light` |

Debug never makes checksums, an SBOM or installers; only Release does.

## Run the tests

The xUnit test project is `src\Greenshot.Tests\Greenshot.Tests.csproj`. Build the solution with Visual Studio MSBuild first, then run the tests:

```powershell
dotnet test src\Greenshot.Tests\Greenshot.Tests.csproj --configuration Debug
```

Tests that need clipboard or desktop interaction require an active, unlocked Windows session; interactive-desktop tests are skipped when the session is locked or inactive.

## TypicalShot Light

TypicalShot Light is the basics only: no plugins, no AI tools (greenshot-mcp) and no browser extension. That code is not in its TypicalShot.exe at all: it is left out with `#if !GREENSHOT_LIGHT` and `<Compile Remove>` in Greenshot.csproj, and the build fails when one of those types is still in the exe. Pick "Debug Light" in the solution configuration dropdown to run it with F5. On the command line, `dotnet build src\Greenshot\Greenshot.csproj -c DebugLight` (or `/p:GreenshotEdition=Light`) does the same.

The edition is in TypicalShot.exe (`[AssemblyMetadata("GreenshotEdition", "Light")]` and the product name in its file properties); `Greenshot.Base.Core.EditionInfo` reads it, for the About window, the tray icon, the log and the bug reports. Another edition is another value of the `GreenshotEdition` property (see `src\Directory.Build.props`).

## Adding images

Images, icons and sounds for Windows Forms are embedded as plain files, not in .resx files: binary data in a .resx needs System.Resources.Extensions and its dependencies in the output, and the build fails when a .resx contains anything but strings.

* An image of the editor goes to `src\Greenshot.Editor\Resources\<control>.Image.png`, e.g. `btnSave.Image.png`. The wildcard `EmbeddedResource` in Greenshot.Editor.csproj (LogicalName `Greenshot.Editor.Forms.ImageEditorForm.%(Filename)`) picks it up, nothing else to add there. The icons of the tray menu work the same way with `src\Greenshot\Resources\Tray` (LogicalName `Greenshot.Shell.TrayMenu.%(Filename)`).
* Anything else: `<EmbeddedResource Include="..." LogicalName="<Namespace>.<Type>.<name>" />` in the project, the type being the one the resource belongs to.
* Load it with `EmbeddedResources.GetImage`, `GetIcon` or `GetBytes(typeof(<Type>), "<name>")`; the caller disposes what it gets.
* Never set an image with the Image property in the Windows Forms designer, it writes the image into the .resx. Assign it in the code of the form, e.g. in `ApplyImages()` of ImageEditorForm.cs.
* WPF is not affected: its images are `Resource` items with pack URIs, as before.

## Known vulnerability warnings

Some NuGet audit warnings are suppressed with `NuGetAuditSuppress` in `src\Directory.Build.props`, because they don't apply to Greenshot or are worked around. The reasons are listed here. Remove the suppression when the package is updated.

**SixLabors.ImageSharp 2.1.13.** These advisories are fixed only in 4.1.2, which no longer supports .NET Framework, and there is no 2.1.x fix. Greenshot saves PNG, WebP, TGA and PBM files with ImageSharp (`ImageSharpFileFormatHandler`, PNG is written by `PngOptimizer`); JPEG, BMP, GIF and TIFF are saved with the Windows Imaging Component (`WicFileFormatHandler`), ImageSharp saves them only when WIC fails. Images are loaded with the Windows Imaging Component (`WicFileFormatHandler`); ImageSharp loads only what WIC can't on that PC: TGA, PBM, and WebP when the Store codec isn't installed, or an image WIC fails to read (never TIFF).

| Advisory | Severity | What it is | Why Greenshot is not affected |
|---|---|---|---|
| [GHSA-wmxv-xphr-5c9g](https://github.com/advisories/GHSA-wmxv-xphr-5c9g) | Moderate | A crafted BigTIFF makes the EXIF reader loop for a long time | Worked around: ImageSharp doesn't load .tif/.tiff, WIC does (PR #1472) |
| [GHSA-gwg2-r3hj-4w44](https://github.com/advisories/GHSA-gwg2-r3hj-4w44) | Moderate | A crafted ICC profile causes a large allocation | In 2.x only reached by reading `IccProfile.Entries`, which Greenshot doesn't do |
| [GHSA-j3p4-wp97-rph4](https://github.com/advisories/GHSA-j3p4-wp97-rph4) | High | Out-of-bounds write in `HistogramEqualization` on a float TIFF decoded as `HalfVector4` | Greenshot uses neither, and no longer decodes TIFF with ImageSharp |
| [GHSA-j9gm-c75j-xc9q](https://github.com/advisories/GHSA-j9gm-c75j-xc9q) | High | Out-of-bounds write in the TIFF encoder with CCITT Group 3 compression | Needs a 1-bit CCITT encode, set directly or kept from a decoded TIFF; Greenshot saves 8 or 24 bit with default compression from a GDI+ bitmap |
| [GHSA-jjfr-hcj7-qf5w](https://github.com/advisories/GHSA-jjfr-hcj7-qf5w) | High | Out-of-bounds write in the TIFF encoder with CCITT Group 4 compression | Same as above |

