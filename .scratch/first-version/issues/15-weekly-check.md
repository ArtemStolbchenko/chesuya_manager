# 15: Hear about dead links before friends do

**What to build:** Once a week, GitHub installs every blueprint from the real servers and reports what no longer works.

**Blocked by:** 10 (Get blueprints from a GitHub repo), 13 (Play a NeoForge 1.20.1 pack)

**Status:** ready-for-agent

**Tested at:** the job itself, by running it by hand once

- [ ] Every place of every file is tried, not only the first that works.
- [ ] Dead links, wrong files, unknown types and failed installs make the job fail, with a readable summary.
- [ ] It can also be started by hand, and never blocks a pull request.
