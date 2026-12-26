# 15: Hear about dead links before friends do

**What to build:** Once a week, GitHub installs every blueprint from the real servers and reports what no longer works.

**Blocked by:** 10 (Get blueprints from a GitHub repo), 13 (Play a NeoForge 1.20.1 pack)

**Status:** resolved

**Tested at:** the job itself, by running it by hand once

- [x] Every place of every file is tried, not only the first that works.
- [x] Dead links, wrong files, unknown types and failed installs make the job fail, with a readable summary.
- [x] It can also be started by hand, and never blocks a pull request.

## Notes

- Tried on GitHub's own Windows machine, started by a temporary push trigger. A sample with NeoForge and
  one mod was installed. A sample with a dead link, a wrong file and an unknown type made the job fail, and
  the summary named each of them.
- Until the `chesuya` repo has a blueprint, the job passes and its summary says that nothing was checked.
- After the merge, on GitHub under Actions > Weekly check: press "Run workflow" once, because the button only
  exists on `main`. Then choose "Disable workflow" and "Enable workflow" in the menu, because GitHub sends the
  mails to whoever last enabled it or changed its schedule, and Claude wrote the schedule.
- GitHub stops the weekly runs after 60 days without activity in this repo. The same page turns them on again.
