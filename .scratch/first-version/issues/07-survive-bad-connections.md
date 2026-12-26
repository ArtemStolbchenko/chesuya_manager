# 07: Survive bad connections

**What to build:** Installing over a poor connection works, or fails clearly, but never hangs and never starts over from zero.

**Blocked by:** 06 (Install mods from web addresses)

**Status:** resolved

**Tested at:** asking `Downloads` for a file from a local test server that misbehaves

- [x] A server that stops answering is given up on after a time limit, then the next place is tried.
- [x] A short failure is retried a few times. A final answer, such as "not found", is not.
- [x] A download that was cut off continues where it stopped if the server allows it, and starts over if not.
- [x] After a failed install, trying again reuses the files that already passed the check.
- [x] Several files are fetched at the same time, with a limit.
