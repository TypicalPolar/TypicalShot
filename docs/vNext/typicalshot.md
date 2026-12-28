# TypicalShot next to Greenshot

TypicalShot is a modified version of [Greenshot](https://github.com/greenshot/greenshot), forked from the 1.4 development version. It has its own version number, [UPSTREAM.md](../../UPSTREAM.md) says which Greenshot version it is based on. It is installed and runs next to Greenshot: nothing below is shared, so neither one replaces, closes or reconfigures the other.

| | TypicalShot |
|---|---|
| Programs | `TypicalShot.exe`, `typicalshot-cli.exe`, `typicalshot-proxy.exe`, `typicalshot-mcp.exe` |
| Installer | AppId `TypicalShot`, `Program Files\TypicalShot` |
| Settings | `%APPDATA%\TypicalShot\greenshot.ini` (the file keeps its name) |
| Log and caches | `%LOCALAPPDATA%\TypicalShot`, `%TEMP%\TypicalShot` |
| Videos | `Videos\TypicalShot` |
| Single instance, named pipe, toasts | own mutex GUID, `TypicalShot_<SID>`, own app id and COM class |
| Start with Windows | `TypicalShot` value in the Run key, own Active Setup GUID |
| Links | `typicalshot:` is registered. `greenshot:` links still open Greenshot; they are understood on the command line |
| File types | Only added to "Open with", also for `.greenshot`: Greenshot stays the default application |
| Windows policies | `SOFTWARE\Policies\TypicalShot\TypicalShot`, `typicalshot.admx` |

What they do share is the keyboard: only one of two running programs gets a hotkey such as Print. The other one reports that it couldn't register it.

## Kept from Greenshot

So changes of Greenshot can still be merged: the project folders, namespaces and libraries (`Greenshot.Base.dll`, `Greenshot.Plugin.*`), the names of the ini and language files, and the `.greenshot` format. Also the copyright notices, the license and the credits. The other documents here say Greenshot where TypicalShot behaves the same.

## Not there yet

- **Updates**: TypicalShot has no update feed, `UpdateService` doesn't check. The feed of Greenshot would offer Greenshot as an update.
- **Icon and logo**: still the ones of Greenshot. They are trademarks (see README.md), replace them before TypicalShot is given to others.
- **Recipe catalog**: the Install button on getgreenshot.org opens a `greenshot:` link, so it reaches Greenshot.
- **Browser extension**: still registered as `org.greenshot.proxy`, which the extension asks for. No installer includes it.
