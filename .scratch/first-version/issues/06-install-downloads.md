# 06: Install mods from web addresses

**What to build:** Installing a pack also fetches everything in its `downloads`, so mods, shader packs and texture packs no longer need to be in the blueprint repo. The window shows progress. This introduces `Network` and `Downloads`.

**Blocked by:** 01 (Read where files come from), 05 (Install a pack from its bundled files)

**Status:** ready-for-agent

**Tested at:** asking `Downloads` for a file, using fake handlers, and installing a pack

- [ ] Places are tried in the order they are written, until one gives a file with the right hash.
- [ ] A wrong file counts as a failed place, and never reaches the pack.
- [ ] If a place fails or has an unknown `type` and another one works, the pack is installed with a warning that names the file, the place and the reason.
- [ ] If no place works, nothing is installed, and the problem lists every place with its exact reason.
- [ ] Handlers only fetch. The hash check and the order can't be influenced by a handler.
- [ ] All internet access goes through `Network`. A test fails if other code opens a connection.
- [ ] "No internet" is reported as such, quickly.
