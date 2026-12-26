# 12: Press Play

**What to build:** The player presses Play and the installed pack starts, with the saved username and without any login or internet.

**Blocked by:** 11 (Install the exact Minecraft for a pack)

**Status:** resolved

**Tested at:** the start command that lunch builds for a pack

- [x] The player id follows the offline rule. Worked examples: `Notch` is `b50ad385-829d-3141-a216-7e7d7539ba7f`, `notch` is `42653081-a90e-3475-b3d6-3550cdb43f8e`.
- [x] Play uses no internet at all. A test runs it with `Network` refusing everything.
- [x] The pack's own folder is the game folder, and its memory setting is used.
- [x] Play is off until there is a valid username.
- [x] If the game stops with an error, a problem is reported that leads to the game's own log.
- [ ] **On a Windows PC, by Artem:** a vanilla 1.20.1 pack reaches the main menu, opens a world, and joins a server with `online-mode=false`.

The last box waits for Artem's test on Windows. Ticket 13 can start without it.
