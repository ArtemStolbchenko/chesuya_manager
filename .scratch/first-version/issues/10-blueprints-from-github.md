# 10: Get blueprints from a GitHub repo

**What to build:** lunch shows the blueprints of a GitHub repo without the player doing anything, and notices when they change.

**Blocked by:** 06 (Install mods from web addresses)

**Status:** ready-for-agent

**Tested at:** asking a source for its blueprints, using a git repo on disk in place of GitHub

- [ ] The repo's address is a setting. For now it starts as the `chesuya` repo.
- [ ] lunch starts right away and checks the repo in the background.
- [ ] A second check only fetches what changed.
- [ ] Without internet, the last known blueprints are shown, with a note about how old they are.
- [ ] A damaged local copy is replaced by a fresh one, with a warning.
- [ ] Git goes through `Network` like everything else, and never asks for a login.
