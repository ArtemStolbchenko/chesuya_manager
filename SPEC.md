# lunch: spec

Draft for review. It describes the target, not what the code does today.

## What it is

A Windows launcher that lets a small group of friends run the same modded
Minecraft without setting anything up. You type a username, pick a preset and
press Play.

Not planned: Microsoft login, other operating systems, public distribution.

## Words

- **Preset**: a shared recipe for a modded game. Stored in the presets repo.
- **Instance**: a preset installed on one PC, in its own folder, with that
  player's worlds and changes.

## Preset format

One GitHub repo holds all presets, one folder each:

```
presets/
  chesuya/
    preset.json
    files/            copied into the instance as is
      mods/
      resourcepacks/
      shaderpacks/
      config/
      options.txt
```

```json
{
  "formatVersion": 1,
  "name": "Chesuya",
  "description": "Main pack",
  "minecraft": "1.20.1",
  "loader": { "type": "forge", "version": "47.2.0" },
  "memoryMb": 6144
}
```

- The folder name is the preset's permanent id. `name` can change freely.
- `formatVersion`, `name` and `minecraft` are required. No `loader` means
  vanilla. Everything under `files/` is optional.
- The Minecraft `.jar`, its libraries and Java are never in the repo. lunch
  downloads them from the official sources, using the versions above.
- A preset that is invalid, or that would write outside its instance folder, is
  rejected with a readable message.
- GitHub refuses files over 100 MB.

## Folders on the PC

```
%LOCALAPPDATA%\lunch\
  presets-repo\       local copy of the presets repo
  game\               Minecraft versions, libraries, assets, Java (shared)
  instances\<id>\     one game folder per instance
```

lunch never writes to `.minecraft` or to XMCL's folders.

## Flow 1: usage

**Install.** Copy `files/` into a new instance and record the path and hash of
every file lunch put there. That record is how lunch tells its own files from
the player's.

**Update.** At startup, lunch fetches the presets repo. If the preset's folder
changed, it shows an Update button. It never forces an update, and if GitHub
can't be reached, Play still works.

| Files | On update |
|---|---|
| `mods`, `resourcepacks`, `shaderpacks` | lunch's own files are added, replaced or removed to match the preset. Files the player added stay. |
| `config` and other settings | Replaced only if the player hasn't changed that file. |
| `options.txt` (video settings, keybinds) | Written on first install, then never touched. |
| Worlds, screenshots, anything else | Never touched. |

If a new preset file has the same path as a file the player added, the player's
file stays and lunch says so. An update that fails halfway must leave the
instance as it was.

**Play.** Download whatever is missing, then start the game with the saved
username.

- No password or token is ever asked for or stored.
- The player id is derived from the username the way offline servers and XMCL do
  it (`OfflinePlayer:<name>`). A different spelling, including upper and lower
  case, is a different player with a different inventory.
- Works in singleplayer and on servers with `online-mode=false`. Such servers
  can't verify who is joining, so anyone who can reach one can use any name.
- lunch doesn't check that a player owns the game. It is meant for people who do.

## Flow 2: import

Copies an existing setup into a new instance and leaves the original alone. An
imported instance is local and gets no updates.

- **XMCL** (`MinecraftX` in the code): `%APPDATA%\xmcl\root` holds the location
  of XMCL's data folder. Each `instances\<name>\instance.json` there gives the
  Minecraft and loader versions. `%APPDATA%\xmcl\instances.json` lists instances
  kept elsewhere. Some folders may be links, so copy what they point to.
- **`.minecraft`** (`MinecraftRoot`): one folder can't show which version its
  mods are for, so read the launcher's profiles and let the player confirm.

Worlds are copied by default, with an option to skip them.

## Flow 3: export (later)

Publishing your own preset from lunch. Undecided: how friends get write access.
With one shared token, anyone holding it can overwrite or delete every preset.

## Plan

One pull request each, in this order:

1. Test project, plus reading and checking `preset.json`
2. Download and refresh the presets repo
3. Install and update an instance, following the table above
4. Fix saving, and use it for the username and selected preset
5. Start the game with a username
6. Connect it all to the window: preset list, username, Update, Play
7. Import from XMCL
8. Import from `.minecraft`

Step 5 plans to use the CmlLib.Core library (MIT) instead of writing the
download and launch code from scratch. It needs a real test on Windows.

## Open questions

1. Which Minecraft versions and mod loaders do the current packs use?
2. Do presets go in the existing `chesuya` repo or a new one?
