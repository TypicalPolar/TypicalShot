# TypicalShot Changelog

What TypicalShot changes compared with the Greenshot version it is based on, see [UPSTREAM.md](../../UPSTREAM.md). The changes of
Greenshot itself are in [CHANGELOG-1.4.md](CHANGELOG-1.4.md).

## 0.1.0 (in development)

Based on Greenshot 1.4.577.

**A program of its own next to Greenshot**
- TypicalShot has its own name, installer, settings, start with Windows and links, so it is installed and runs next to Greenshot (see [typicalshot.md](../vNext/typicalshot.md))
- It has its own version. The About window and the bug report also show the Greenshot version it is based on

**Send to T3 Code, as image or as text**
- Two new destinations add a capture, or the text the OCR finds in it, to the message box of a T3 Code thread. The text is shown first, to correct, send or discard it
- Pick the thread in a list with search, or start a new thread in a project. The message waits in T3 Code until you send it (see [t3-code.md](../vNext/t3-code.md))

**Switch every plugin on or off after the installation**
- The installer installs all plugins, the ones you don't choose are only switched off: switch them on later in the settings, without the installer
- **Restart now** on the Plugins tab saves the settings and restarts TypicalShot, so a change applies right away

**Show or hide the keys from the settings**
- *Show the keys during a capture* on the Capture tab switches the Keys panel on or off, until now only `F1` during a capture did

**A click on an entry with a sub menu uses it**
- *Open in image editor*, *Send to printer* and the Office destinations work with one click, pointing at them still opens the sub menu

**No empty row above the tabs of the editor**
- The bar with the properties of the tools is hidden while there is nothing to show in it, e.g. for a new capture. It stays once something with properties is drawn, so the image doesn't move while you select
