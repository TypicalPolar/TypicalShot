# TypicalShot and Greenshot versions

TypicalShot has its own version. The Greenshot version it is based on is written next to it: *TypicalShot 0.1.0, based on Greenshot 1.4.577*.

## Based on

| TypicalShot | Greenshot | Commit |
|---|---|---|
| 0.1.0 | 1.4.577 | [c51715c0](https://github.com/greenshot/greenshot/commit/c51715c05ec7c0496ef89347b86664a077272f25) |

Greenshot 1.4 is not released yet, 1.4.577 is a development version of its `main` branch.

## Taken over one by one

Changes of a newer Greenshot (or of a pull request there) which were taken over without merging everything up to them. When a later
merge contains them, they stay in the list.

| TypicalShot | Date | Greenshot commit or pull request | What |
|---|---|---|---|
| | | | none yet |

## The number of TypicalShot

`src/version.json` has the version, `major.minor.patch`, changed by hand:

- **patch** (0.1.1): only fixes
- **minor** (0.2.0): something new. Before 1.0.0 also for changes which break something
- **major** (1.0.0): it isn't an experiment any more, and later for changes which break something

A merge or a change taken over from Greenshot counts like one of our own: a security fix is a patch, new features are a minor version.
Builds which aren't from a `release/` branch have the commit in their name, e.g. `0.1.0-gd26738c6ea`.

## Merge a newer Greenshot

1. `git fetch https://github.com/greenshot/greenshot main`, then merge the commit. Keep our `src/version.json`.
2. The version of that commit is in the Greenshot release made from it (`v1.4.600-g...`), or `nbgv get-version <commit>` says it.
3. Set `EnvironmentInfo.GreenshotBaseVersion` to it, and add a row to *Based on* above.
4. Look for new places which compare versions, see below.

## Take over one change

`git cherry-pick -x <commit>`: `-x` writes the original commit into the message. Add a row to *Taken over one by one*.
`GreenshotBaseVersion` stays as it is.

## Where the Greenshot version still counts

These use `EnvironmentInfo.GreenshotBaseVersion`, because they are about what Greenshot can do, not about TypicalShot:

- recipes: `minGreenshot` in the catalog, and `minVersion` of a required plugin which comes with TypicalShot
- the marker at the end of `.greenshot` files, so Greenshot opens them
- the version for the browser extension and for the pages on getgreenshot.org

Greenshot also changes a few settings when the file was saved by its version 1.1 or 1.2 (`LastSaveWithVersion` and `LoadedWithVersion`, in
the core, Box and Dropbox configurations). Remove that before TypicalShot gets to 1.1 itself.
