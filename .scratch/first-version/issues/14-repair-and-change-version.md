# 14: Repair a pack, and follow a Minecraft change

**What to build:** A damaged pack offers Repair instead of failing to start. When the author has moved the blueprint to another Minecraft or loader version, the update says so, saves the worlds and then follows.

**Blocked by:** 09 (Update a pack without losing the player's changes), 13 (Play a NeoForge 1.20.1 pack)

**Status:** resolved

**Tested at:** updating and repairing an installed pack

- [x] Missing or damaged files are noticed when Play is pressed. Repair brings back exactly the same versions, and leaves the player's files alone.
- [x] An update that changes Minecraft or the loader names the old and new version before it starts.
- [x] Worlds are backed up first. If the backup fails, the update doesn't happen.
- [x] If anything fails later, the pack still has its old version and starts.

**Decided while building, by Claude:**

- Play reads every file of the pack each time, so damage that keeps a file's size and date is found too.
- A mod that was replaced by another one that works is the player's choice. Only a missing one, or an archive that
  can't be unpacked, counts as damaged. If only mods are missing, "Play anyway" starts the pack without them.
- The copies of the worlds go to `backups` in the pack's folder. lunch never deletes one after an update that worked.
