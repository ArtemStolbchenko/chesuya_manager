# 13: Play a NeoForge 1.20.1 pack

**What to build:** A pack with NeoForge installs and starts, with its mods loaded.

**Blocked by:** 12 (Press Play)

**Status:** ready-for-agent

**Tested at:** asking `GameFiles` to prepare a version with a loader

- [ ] The NeoForge installer's steps run without opening a window.
- [ ] Steps that would download something by themselves go through `Downloads`, so installing works without internet if all files are nearby.
- [ ] The different name under which NeoForge for 1.20.1 is published is known only to the NeoForge part.
- [ ] An unknown kind of loader is refused with a clear message.
- [ ] A separate test, not part of the pull request checks, installs the real thing.
- [ ] **On a Windows PC, by Artem:** a pack with NeoForge and one mod reaches the main menu, and the mod is listed.
