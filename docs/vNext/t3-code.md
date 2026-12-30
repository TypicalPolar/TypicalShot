# Send to T3 Code

The `T3Code` plugin adds three destinations, in the editor and after a capture:

| Destination | What it does |
|---|---|
| **Send to T3 Code as image** (`T3CodeImage`) | Adds the capture, with what you drew on it, to a message |
| **Send to T3 Code as image, last thread** (`T3CodeLastThread`) | The same without the window: it goes to the thread you picked the last time for an image |
| **Send to T3 Code as text (OCR)** (`T3CodeText`) | Reads the text in the capture and shows it first: correct it, **Send** it or **Discard** it |

A window lists the projects of T3 Code with their threads, the latest first. Type to search in the titles, pick a thread or
**+ New thread** in a project. The thread you used last is selected. Settled threads are hidden until you tick **Show settled threads**.

*Last thread* asks like the first one when there is no such thread: before the first image, after **+ New thread** (T3 Code only creates
that thread when you send its first message), when the thread is archived or deleted, and when its computer doesn't answer.

**The message is never sent.** The image or text is added to the message box of the thread, after what is already there. The agent
starts when you send the message in T3 Code yourself.

*Discard* only throws the text away and ends a new capture; an image in the editor stays as it is. *Cancel* in the window for an
image goes back to the choice of the destination.

## Threads on another computer

T3 Code can be connected to other computers, and its window then shows their threads too. TypicalShot asks each computer itself, so
it has to be paired once with each of them:

1. On the other computer create a pairing link: in its T3 Code under *Settings*, *Sharing & access*, or run `t3 pair` there. The link
   works once and only for a few minutes. `t3 pair --scope orchestration:read` makes one which can't be used for more than reading.
2. In the window of *Send to T3 Code* choose **Other computers...**, paste the link and choose **Add**.

Its projects are then in the list, with the name of the computer behind them.

- **The T3 Code on this computer must be connected to that computer as well**: the capture is pasted into its window.
- TypicalShot asks for a key which can only read, whatever the link allows, and refuses one which can do more. It is stored encrypted
  for your Windows user and only works together with a second key which is never sent. The other T3 Code lists it as *TypicalShot*
  (or with the label of the link) under *Sharing & access*; revoke it there.
- The key is renewed when it is used. After 30 days without use the computer has to be added again.
- The address in the link must be reachable from this computer. Without https it is only accepted in your own network (or Tailscale).
- **+ New thread** works there too: T3 Code first shows the latest thread of the project, then TypicalShot presses the T3 Code shortcut
  for a new thread in the same project (Ctrl+Shift+N, or what you chose in T3 Code). A project there without any thread isn't in the
  list, start its first thread in T3 Code.
- A computer which doesn't answer within 10 seconds is named above the buttons, the others are listed anyway.

## What it needs

- The T3 Code desktop app, running on the computer you make the capture on.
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
   only sent to this computer. The lists of paired computers come from `T3Computers`: a token of `/oauth/token` with the scope
   `orchestration:read`, bound to a key pair (DPoP).
2. It opens the thread with a `t3code://threads/...` link, or a new thread with `t3 app <project folder>`. For a new thread
   on another computer it opens the latest thread of the project, and `T3CodeComposer` presses the keys of `chat.newLocal` (from
   `keybindings.json` of T3 Code) once that thread is shown.
3. `T3CodeComposer` waits with UI Automation until the window shows the thread, then presses Ctrl+V. A message which isn't sent exists
   only in the window of T3 Code, the server can't add to it.

The settings are in the `[T3Code]` section of `greenshot.ini`: `LastTarget`, `LastImageThread`, `ShowSettled`, `Computers` (encrypted) and
`OcrEngine` (`RapidOcr` by default,
`Windows`, or empty for the engine chosen for text recognition in the settings). The texts are only in English for now.
