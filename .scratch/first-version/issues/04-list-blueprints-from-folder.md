# 04: See the blueprints in a folder

**What to build:** The player picks a folder and sees the blueprints in it by name and description. A broken blueprint is listed too, with the reason it can't be used. This is the first real blueprint source, and replaces the old source lookup.

**Blocked by:** 03 (Remember the username)

**Status:** resolved

**Tested at:** asking a source for its blueprints, and what the window lists

- [x] Every folder under `blueprints/` is listed. One broken blueprint doesn't hide the others.
- [x] The chosen folder is remembered.
- [x] A folder that is missing or has no blueprints gives a clear message, not an empty window.
- [x] The source says that it doesn't need the internet.
- [x] The window stays responsive while a slow folder is read.
- [x] The old `Modpack` and source lookup classes and the path to one specific PC are gone. `CLAUDE.md` no longer describes them.
