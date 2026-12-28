<p align="center">
  <img src="src/Greenshot/icons/applicationIcon/png/Greenshot/Greenshot-256.png" width="112" alt="">
</p>

<h1 align="center">TypicalShot</h1>

<p align="center">
  A screenshot tool for Windows: capture, mark up, send it where you need it.<br>
  An experimental fork of <a href="https://github.com/greenshot/greenshot">Greenshot</a> with its own look and a few ideas of its own.
</p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/editor-dark.png">
    <img src="docs/images/editor-light.png" alt="The editor of TypicalShot: a chart with a red frame, an arrow, a numbered label and a text drawn on it, and an email address made unreadable">
  </picture>
</p>

> [!NOTE]
> TypicalShot is not made or endorsed by the Greenshot team. For the original, stable program go to [getgreenshot.org](https://getgreenshot.org/).

## What it does

- **Capture** a region, a window or the whole screen
- **Mark up** with shapes, arrows, text, speech bubbles and numbered labels, highlight things or make them unreadable
- **Send it on**: save, copy, print, email, Office, uploads, your own commands, or T3 Code
- **Read text** in a capture with OCR, on your own computer

Nearly all of this comes from Greenshot, TypicalShot builds on its unreleased version 1.4.

## What is different from Greenshot

- **Runs next to Greenshot.** It has its own name, installer and settings, so you can try it without giving up Greenshot. [More](docs/vNext/typicalshot.md)
- **A look of its own**, light and dark: a compact editor with new icons, one slim bar for the options of a tool, and a new Settings window.
- **Send to T3 Code.** Adds a capture, or the text in it, to the message box of a thread. It never sends the message, you do. [More](docs/vNext/t3-code.md)
- **Plugins you can switch on or off** in the settings at any time, without the installer. Printing is one of them. [More](docs/vNext/plugins-and-destinations.md)
- **Destinations in your order**, in the menus and in the editor.
- **Recognized text is only what the picture shows.** Greenshot also asks the captured programs for their text, here that is off unless you switch it on. [More](docs/vNext/text-recognition.md)

Every change is in the [changelog](docs/changelogs/CHANGELOG-TypicalShot.md).

## Status

Version 0.1.0, an experiment: things change and can break.

- There is **no download yet**, you have to [build it yourself](docs/building.md). It needs Windows 10 (1809) or newer.
- It doesn't look for updates.
- The browser extension and the *Install* button of Greenshot's recipe catalog don't work with TypicalShot yet.
- While both programs run, only one of them gets a hotkey such as Print.

## Documentation

| | |
|---|---|
| [User and developer documentation](docs/vNext/README.md) | Written for Greenshot 1.4, most of it is the same in TypicalShot |
| [TypicalShot next to Greenshot](docs/vNext/typicalshot.md) | What the two share and what they don't |
| [Building TypicalShot](docs/building.md) | Requirements, build, tests, installers |
| [Coding style](CONTRIBUTING.md) | How the code is written |
| [Greenshot versions](UPSTREAM.md) | Which Greenshot version TypicalShot is based on, and how to take over newer changes |

## Credits and license

TypicalShot exists because of the work of the [Greenshot team and its contributors](https://github.com/greenshot/greenshot/graphs/contributors).
If you like it, [support Greenshot](https://getgreenshot.org/support/).

Licensed under the [GNU General Public License v3.0](LICENSE), like Greenshot. The Greenshot name and logo belong to the Greenshot
development team, their [usage policy](https://github.com/greenshot/greenshot#trademark-and-logo-usage-policy) applies to them.

Found a problem? Please [report it here](https://github.com/TypicalPolar/TypicalShot/issues), not to the Greenshot team, unless it happens in Greenshot too.
