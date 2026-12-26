# 02: See what lunch did

**What to build:** The player can open a list of what lunch did and what went wrong, in plain words. Warnings and problems also show up in the window right away. Starting lunch is the first thing that gets logged.

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

**Tested at:** the event log, and what the window shows after an event

- [ ] Every event has a time, a level (info, warning or problem) and a message, and can name a pack and a file.
- [ ] A warning or problem is visible in the window without opening the log, and leads to its details.
- [ ] Events are still there after a restart, and can be copied as text.
- [ ] lunch keeps working if the log can't be written, and says so once.
- [ ] Events can be reported from any thread.
