# 09: Update a pack without losing the player's changes

**What to build:** When a blueprint has changed, the player sees an Update button. Pressing it brings the pack up to date and keeps everything the player added or changed, following the "On update" table in `SPEC.md`.

**Blocked by:** 06 (Install mods from web addresses)

**Status:** ready-for-agent

**Tested at:** updating an installed pack

- [ ] Every row of the table has a test, except the Minecraft and loader row, which ticket 14 covers. Until then, an update that needs it is refused with a clear message.
- [ ] Mods, shader packs and texture packs that the player added are kept. Those that came from the blueprint are added, replaced or removed.
- [ ] A changed setting is replaced only if the player didn't touch that file. `options.txt` is never touched after the first install.
- [ ] If a new blueprint file would overwrite a file the player added, the player's file stays and a warning says so.
- [ ] If the update fails, a file is in use, or lunch is closed halfway, the pack is exactly as it was.
- [ ] Updates are never forced.
