# 13: Play a NeoForge 1.20.1 pack

**What to build:** A pack with NeoForge installs and starts, with its mods loaded.

**Blocked by:** 12 (Press Play)

**Status:** resolved

**Tested at:** asking `GameFiles` to prepare a version with a loader

- [x] The NeoForge installer's steps run without opening a window.
- [x] Steps that would download something by themselves go through `Downloads`, so installing works without internet if all files are nearby.
- [x] The different name under which NeoForge for 1.20.1 is published is known only to the NeoForge part.
- [x] An unknown kind of loader is refused with a clear message.
- [x] A separate test, not part of the pull request checks, installs the real thing.
- [ ] **On a Windows PC, by Artem:** a pack with NeoForge and one mod reaches the main menu, and the mod is listed.

The last box waits for Artem's test on Windows. Other tickets can start without it.
Tried so far with the Windows versions of Java and the game, through Wine on Linux.
