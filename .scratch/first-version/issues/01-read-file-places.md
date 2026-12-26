# 01: Read where files come from

**What to build:** A blueprint can say where each of its files comes from. lunch reads `from` for Minecraft and the loader, and the whole `downloads` list, and rejects mistakes with a message that names the field. This prepares the ground for downloading and shows nothing new in the window.

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

**Tested at:** reading a blueprint folder

- [ ] Minecraft, the loader and every download need a `sha1` and at least one place in `from`. The old single `url` field is rejected.
- [ ] A place without a `type` needs an https `url`. A mistake in its fields is reported with the full field name, such as `downloads[2].from[0].url`.
- [ ] A place with an unknown `type` is kept and marked as unknown. It is not an error, whatever other fields it has.
- [ ] A download's `path` can't leave the pack, can't be used twice (upper and lower case count as the same), and can't also exist in `files/`.
- [ ] The example in `SPEC.md` is accepted once its placeholders are filled in.
