# 03: Remember the username

**What to build:** The player types a username, closes lunch, and finds it again next time. This replaces the current saving code, which can't save anything.

**Blocked by:** 02 (See what lunch did)

**Status:** resolved

**Tested at:** saving and loading settings

- [x] The username survives a restart. Upper and lower case are kept exactly as typed.
- [x] A username Minecraft wouldn't accept (it must be 3 to 16 letters, digits or underscores) is refused with a reason.
- [x] If lunch is closed or crashes while saving, either the old or the new settings are there, never half of them.
- [x] A damaged settings file doesn't stop lunch. It starts with defaults, keeps the damaged file under another name, and reports a warning.
- [x] The old `.glek` queue and everything only it used is gone.
