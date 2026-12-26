# 11: Install the exact Minecraft for a pack

**What to build:** Installing a pack also prepares the exact Minecraft it was built with: the game, its libraries, its assets and Java. This introduces `GameFiles`.

**Blocked by:** 06 (Install mods from web addresses)

**Status:** ready-for-agent

**Tested at:** asking `GameFiles` to prepare a version in a folder, using a small made-up version

- [ ] Every file is checked against a hash that follows from the blueprint: the blueprint locks Mojang's version file, and that file lists the rest.
- [ ] Java comes from Mojang, in the version that this Minecraft asks for.
- [ ] The pack has its own copy of the Minecraft jar. Libraries, assets and Java are shared between packs.
- [ ] A failure leaves no half-prepared version behind.
- [ ] The rest of lunch only knows "prepare this version in this folder".
- [ ] A separate test, not part of the pull request checks, installs the real 1.20.1.
