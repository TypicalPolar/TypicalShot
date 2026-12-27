# Send to T3 Code

The `T3Code` plugin adds two destinations, in the editor and after a capture:

| Destination | What it does |
|---|---|
| **Send to T3 Code as image** (`T3CodeImage`) | Adds the capture, with what you drew on it, to a message |
| **Send to T3 Code as text (OCR)** (`T3CodeText`) | Reads the text in the capture and shows it first: correct it, **Send** it or **Discard** it |

A window lists the projects of T3 Code with their threads, the latest first. Type to search in the titles, pick a thread or
**+ New thread** in a project. The thread you used last is selected. Settled threads are hidden until you tick **Show settled threads**.

**The message is never sent.** The image or text is added to the message box of the thread, after what is already there. The agent
starts when you send the message in T3 Code yourself.

*Discard* only throws the text away and ends a new capture; an image in the editor stays as it is. *Cancel* in the window for an
image goes back to the choice of the destination.

## What it needs

- The T3 Code desktop app, running on the same computer.
- The text comes only from the pixels of the picture, with everything you drew on it: what isn't visible in it isn't sent. The text
  TypicalShot reads from the applications themselves (see [text-recognition.md](text-recognition.md)) isn't used here.
- For the text: RapidOCR, the most accurate engine TypicalShot has. Its plugin must be switched on (*Settings*, *Plugins*), and the
  first *Send to T3 Code as text* offers its download, about 30 MB. After *Not now* the next offer comes after a restart. Without
  RapidOCR the engine chosen for text recognition in the settings (Windows OCR by default) reads the text, and the window says so.
  See [text-recognition.md](text-recognition.md).

## When the capture isn't in the message box

TypicalShot only pastes when Windows says that the T3 Code window shows the chosen thread and that its message box has the focus. If
that doesn't happen within 12 seconds nothing is pasted, and a notification tells you to click the message box and press Ctrl+V.

The capture goes over the clipboard, so it replaces what was there, and it stays there afterwards.

## How it works

T3 Code has no official way for another program to do this, so an update of T3 Code can break it. Tried with T3 Code 0.1.18.

1. `T3CodeClient` reads the address of the local server from `~/.t3/userdata/server-runtime.json` (or `T3CODE_HOME`), gets a key which
   can only read and ends by itself from `t3 auth session issue`, and reads the thread list. The key is kept in memory only and
   only sent to this computer.
2. It opens the thread with a `t3code://threads/...` link, or a new thread with `t3 app <project folder>`.
3. `T3CodeComposer` waits with UI Automation until the window shows the thread, then presses Ctrl+V. A message which isn't sent exists
   only in the window of T3 Code, the server can't add to it.

The settings are in the `[T3Code]` section of `greenshot.ini`: `LastTarget`, `ShowSettled` and `OcrEngine` (`RapidOcr` by default,
`Windows`, or empty for the engine chosen for text recognition in the settings). The texts are only in English for now.
