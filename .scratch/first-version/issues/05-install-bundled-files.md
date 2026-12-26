# 05: Install a pack from its bundled files

**What to build:** The player presses Install and gets a pack: its own folder with everything from the blueprint's `files/`. The window shows which blueprints are installed. Nothing is downloaded yet, so a blueprint that needs downloads says that this can't be installed yet.

**Blocked by:** 04 (See the blueprints in a folder)

**Status:** ready-for-agent

**Tested at:** installing a pack into a folder

- [ ] The pack's folder matches the layout in `SPEC.md`, and records the path and hash of every file lunch put there.
- [ ] If anything fails, or lunch is closed halfway, no half-installed pack is left behind. Leftovers are cleaned up at the next start.
- [ ] Tests cover: a file that can't be read, a full disk, and closing halfway.
- [ ] Links in the blueprint are refused at the moment of copying too, not only when it is read.
- [ ] Installed packs are recognised after a restart, even if the source is gone.
