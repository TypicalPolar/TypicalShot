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
- The editor has one row with the menu, undo, redo, copy and save instead of a title bar, a menu and a row of buttons. The tools have the whole height on the left
- Every destination which is switched on has its icon next to *Save*: T3 Code, email, Office, uploads and the others. The zoom is only at the bottom right, its menu is gone
- The options of a tool are in one bar, always in the same order: color, fill, line thickness, what only this tool has, shadow. The line thickness has a menu with the usual ones next to the number
- Rest the mouse on a color for a moment, or click it, for the pinned, the standard and the last used colors. A right click pins, unpins, copies or removes one. The arrow opens the full picker, a change shows on the capture right away
- The select tool has its own buttons in the bar: move an element to the top, up, down or to the bottom, save elements to a file and load them. The bar stays when the tool changes, so the capture doesn't move. The *Object* menu is gone, *Select all* and *Delete* are in the Edit menu, the draw tools on the left
- The destinations have icons in the same style as the tools, in the editor, the menus and the settings
- The list of fonts shows the names in a readable font, with a sample of each one next to it
- The recipes are in the *Plugins* menu instead of a menu of their own, with a line between the entries of each plugin
- The place of a text in its box is picked in a grid, both directions with one click
- The row with the captures only shows from the second one on. *New image* is in the File menu too
- The editor uses TypicalShot's colors in light too, not only in dark. High contrast keeps the colors of Windows
- *Settings, Editor* can hide the name of the capture in the top row

**Destinations and printing**
- *Settings, Destination* sets the order of the destinations, by dragging or with the arrows. The menus, the destination window and the editor use it
- Printing is a plugin now and can be switched off. TypicalShot then never talks to printers or the print spooler. Switched on, it lists the printers only when their menu is opened, before it did that each time a menu with destinations was shown
- The OCR destination is called *Copy text to clipboard (OCR)* instead of *Windows OCR*: it uses the engine chosen in the settings

**Send to T3 Code, as image or as text**
- New destinations add a capture, or the text the OCR finds in it, to the message box of a T3 Code thread. The text is shown first, to correct, send or discard it
- Pick the thread in a list with search, or start a new thread in a project. The message waits in T3 Code until you send it (see [t3-code.md](../vNext/t3-code.md))
- *Send to T3 Code as image, last thread* adds the picture to the thread you picked the last time for an image, without asking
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

