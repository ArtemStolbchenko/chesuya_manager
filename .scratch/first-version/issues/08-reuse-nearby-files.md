# 08: Use files that are already on this PC

**What to build:** A friend who already plays the pack in XMCL installs it in lunch almost without downloading. lunch looks at other packs, its own shared folder, XMCL, `.minecraft` and next to the blueprint before it goes online.

**Blocked by:** 06 (Install mods from web addresses)

**Status:** resolved

**Tested at:** asking `Downloads` for a file, with test folders in place of the real ones

- [x] A file is found by its hash, whatever its name is.
- [x] An install works without internet if every file is nearby.
- [x] XMCL is found through its own settings, including instances kept elsewhere and linked folders. A PC without XMCL or `.minecraft` is normal, not a warning.
- [x] lunch never changes anything in XMCL's folders or `.minecraft`.
- [x] An unchanged file is hashed only once, not at every install.
