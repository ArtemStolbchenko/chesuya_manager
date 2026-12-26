# 14: Repair a pack, and follow a Minecraft change

**What to build:** A damaged pack offers Repair instead of failing to start. When the author has moved the blueprint to another Minecraft or loader version, the update says so, saves the worlds and then follows.

**Blocked by:** 09 (Update a pack without losing the player's changes), 13 (Play a NeoForge 1.20.1 pack)

**Status:** ready-for-agent

**Tested at:** updating and repairing an installed pack

- [ ] Missing or damaged files are noticed when Play is pressed. Repair brings back exactly the same versions, and leaves the player's files alone.
- [ ] An update that changes Minecraft or the loader names the old and new version before it starts.
- [ ] Worlds are backed up first. If the backup fails, the update doesn't happen.
- [ ] If anything fails later, the pack still has its old version and starts.
