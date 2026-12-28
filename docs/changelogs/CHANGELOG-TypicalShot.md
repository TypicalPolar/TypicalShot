# TypicalShot Changelog

What TypicalShot changes compared with the Greenshot version it is based on, see [UPSTREAM.md](../../UPSTREAM.md). The changes of
Greenshot itself are in [CHANGELOG-1.4.md](CHANGELOG-1.4.md).

## 0.1.0 (in development)

Based on Greenshot 1.4.577.

**A program of its own next to Greenshot**
- Its own icon, a T of dots between the corners of a capture: in the tray, the windows, the installer and the browser extension
- TypicalShot has its own name, installer, settings, start with Windows and links, so it is installed and runs next to Greenshot (see [typicalshot.md](../vNext/typicalshot.md))
- It has its own version. The About window and the bug report also show the Greenshot version it is based on

**A look of its own, in the settings and the editor**
- TypicalShot has its own colors, dark and light, in all its windows, instead of the accent color of Windows
- The settings have their pages in a list with icons on the left, the options in groups with a switch for everything which is on or off
- The Plugins page shows a card for each plugin with what it does, enabled and disabled ones apart. *Options* opens the settings of a plugin
- The editor has new icons, sharp at every size and scaling. The tools are filled, the selected tool and options which are on are green
- The editor uses TypicalShot's colors in light too, not only in dark. High contrast keeps the colors of Windows

**Send to T3 Code, as image or as text**
- Two new destinations add a capture, or the text the OCR finds in it, to the message box of a T3 Code thread. The text is shown first, to correct, send or discard it
- Pick the thread in a list with search, or start a new thread in a project. The message waits in T3 Code until you send it (see [t3-code.md](../vNext/t3-code.md))
- *Other computers...* also lists the threads of T3 Code on your other computers. Each is paired once with a link, TypicalShot can only read its threads

**Recognized text is what the picture shows**
- Greenshot also reads the text of a capture from the applications (UI Automation). TypicalShot has that switched off: it can give more than is visible, and in another order. *Read the text of the programs in a capture through UI Automation* on the Expert tab switches it on
- When it is on: of a line which goes past the selection only the words in the selection stay. Before, all of it was kept, e.g. the date and the size next to a file name
- *Send to T3 Code as text* only reads the picture itself, with RapidOCR: it is more accurate than Windows OCR, which still reads the text when RapidOCR is switched off or not downloaded

**Windows OCR leaves out fewer lines in small captures**
- Regions are enlarged for the OCR, which often skipped whole lines of text at the normal size (100% scaling)

**Switch every plugin on or off after the installation**
- The installer installs all plugins, the ones you don't choose are only switched off: switch them on later in the settings, without the installer
- **Restart now** on the Plugins tab saves the settings and restarts TypicalShot, so a change applies right away

**Show or hide the keys from the settings**
- *Show the keys during a capture* on the Capture tab switches the Keys panel on or off, until now only `F1` during a capture did

**A click on an entry with a sub menu uses it**
- *Open in image editor*, *Send to printer* and the Office destinations work with one click on the icon or the text, pointing at them still opens the sub menu

**No empty row above the tabs of the editor**
- The bar with the properties of the tools is hidden while there is nothing to show in it, e.g. for a new capture. It stays once something with properties is drawn, so the image doesn't move while you select
