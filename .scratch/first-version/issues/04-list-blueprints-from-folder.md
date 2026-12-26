# 04: See the blueprints in a folder

**What to build:** The player picks a folder and sees the blueprints in it by name and description. A broken blueprint is listed too, with the reason it can't be used. This is the first real blueprint source, and replaces the old source lookup.

**Blocked by:** 03 (Remember the username)

**Status:** ready-for-agent

**Tested at:** asking a source for its blueprints, and what the window lists

- [ ] Every folder under `blueprints/` is listed. One broken blueprint doesn't hide the others.
- [ ] The chosen folder is remembered.
- [ ] A folder that is missing or has no blueprints gives a clear message, not an empty window.
- [ ] The source says that it doesn't need the internet.
- [ ] The window stays responsive while a slow folder is read.
- [ ] The old `Modpack` and source lookup classes and the path to one specific PC are gone. `CLAUDE.md` no longer describes them.
