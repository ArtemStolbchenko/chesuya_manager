# 16: Turn an existing folder into a blueprint

**What to build:** Chesuya becomes a blueprint without typing a hash for every mod. Given an existing game folder, such as an XMCL instance, lunch writes a blueprint: files that Modrinth knows by their hash become `downloads`, everything else goes to `files/`, and a list shows what ended up where.

**Blocked by:** 06 (Install mods from web addresses)

**Status:** resolved

**Tested at:** turning a test folder into a blueprint, with a fake Modrinth

- [x] The result is accepted when lunch reads it back.
- [x] Worlds, logs, screenshots, the username and the Minecraft jar are never included.
- [x] Files in `files/` that are larger than GitHub allows are named in a warning.
- [x] The original folder isn't changed.

**Decided:** Artem wants this in the first version. It takes a small part of steps 12 and 13 in `SPEC.md` forward, because writing Chesuya's blueprint by hand isn't realistic.

**Tried:** with real mods, Modrinth, Mojang and NeoForge on Linux, up to an installed pack. Not tried on Windows or with the real Chesuya folder.
