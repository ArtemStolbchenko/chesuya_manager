# First version: order of work

The spec is `SPEC.md`. Each file in `issues/` is one ticket.

**Goal:** ticket 17, playing Chesuya with lunch.

**Critical path:** 02 → 03 → 04 → 05 → 06 → 11 → 12 → 13 → 17. A delay in one of
these delays the goal. 16 is needed for 17 too, but has room to move.

| Can start after | Tickets |
|---|---|
| Nothing | 01, 02 |
| 02 | 03 |
| 03 | 04 |
| 04 | 05 |
| 01 and 05 | 06 |
| 06 | 07, 08, 09, 10, 11, 16 |
| 11 | 12 |
| 12 | 13 |
| 09 and 13 | 14 |
| 10 and 13 | 15 |
| 08, 10, 13 and 16 | 17 |

**Batches**, each ending in something to try out:

| Batch | Tickets | What works afterwards |
|---|---|---|
| A | 01 to 06 | Pick a folder, install a pack with its mods |
| B | 07 to 13 | Blueprints from GitHub, updates, and playing with NeoForge |
| C | 14 to 17 | Repair, weekly check, and Chesuya for real |

## Status

`ready-for-agent`, `ready-for-human`, `needs-info`, `claimed` or `resolved`. A
ticket can start when everything in its "Blocked by" is `resolved`.

## Names

Use these for the main parts, so that tickets built at the same time fit together:
`EventLog`, `Settings`, `Network`, `Downloads`, `GameFiles`, and `Blueprint`, `Pack`
and `Source` as `SPEC.md` defines them.
