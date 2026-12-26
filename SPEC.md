# lunch: spec

Draft for review. It describes the target, not what the code does today.

## What it is

A Windows launcher that lets a small group of friends run the same modded
Minecraft without setting anything up. You type a username, pick a pack and
press Play.

It works with any modpack. Chesuya is one specific modpack, and the first one
lunch will be tested with.

Not planned: Microsoft login, other operating systems, public distribution.

## Words

- **Blueprint**: a modpack as listed in a source, before it is installed.
- **Pack**: a modpack installed on one PC, with that player's worlds and changes.
- **Source**: where blueprints come from, such as a GitHub repo or a folder.

In the code today, `Modpack` is closest to a blueprint and `Installation` to a
pack.

## Blueprint format

A source holds one folder per blueprint:

```
blueprints/
  chesuya/
    blueprint.json
    files/            copied into the pack as is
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
  "minecraft": {
    "version": "1.20.1",
    "url": "<official address of the game jar>",
    "sha1": "<its hash>"
  },
  "loader": {
    "type": "neoforge",
    "version": "<exact version>",
    "url": "<official address of its installer or profile>",
    "sha1": "<its hash>"
  },
  "memoryMb": 6144
}
```

- The folder name is the blueprint's permanent id. `name` can change freely.
- `formatVersion`, `name` and `minecraft` are required. No `loader` means
  vanilla. Everything under `files/` is optional.
- lunch fills in addresses and hashes when a blueprint is created. Nobody types
  them.
- A field lunch doesn't know is an error, so a typo can't silently remove the
  loader. Adding a field therefore means raising `formatVersion`.
- `files/` holds normal files and folders only, no links.
- A blueprint that is invalid, or that would write outside its pack's folder, is
  rejected with a readable message.
- GitHub refuses files over 100 MB.

## No version drift

A pack must keep running on exactly the Minecraft and loader it was built with.

- Every installed pack has its own copy of the Minecraft jar and loader.
- lunch gets a game version from the official servers in three cases only:
  creating a pack, changing a pack's versions by hand, and installing or
  repairing a pack that needs a jar this PC doesn't have.
- Versions are always exact, never "latest". Each download must match the hash
  in the blueprint, or lunch stops and says so.
- Play never downloads or changes a game version. If files are missing or
  damaged, it offers Repair, which restores the same version.

The Minecraft jar itself is not in the blueprint, because Mojang's terms don't
allow giving copies of the game to others. The hash guarantees the same file.

## Getting game files

This part depends on servers and formats we don't control, so it will break
sometimes. The rule is that when it does, only this part breaks.

### One door

All of it lives in one module, `GameFiles`. The rest of lunch can ask it for one
thing:

> Prepare this exact Minecraft and loader in this folder.

The answer is either a complete, checked version, or an error that says what
failed. Nothing outside the module knows about addresses, hashes, mirrors or
installers. Inside, there are two kinds of replaceable parts:

- **File source**: given a file's hash and address, tries to get it.
- **Loader installer**: given checked files, sets up one kind of loader.

A server moving or a loader changing its format means changing one of these parts
and nothing else. For example, NeoForge for 1.20.1 is published under a different
name than all later versions. Only the NeoForge part knows that.

### What it guarantees

- **Nothing unchecked is used.** Every file must match its known hash.
- **All or nothing.** Files are prepared in a temporary folder and moved into the
  pack only when everything is complete and checked. A failure, a crash or
  closing lunch halfway leaves the pack as it was.
- **Installed packs are safe.** Play doesn't use the network for game files, so
  no outage can break a pack that already works.
- **No endless waiting.** Downloads have time limits, retry a few times, continue
  where they stopped, and then move on to the next source.
- **Clear errors.** The message names the file, the sources tried and what each
  one answered. A log file has the details.
- **Trying again is always safe.** Files that already passed are kept.

### How we know it holds

Tests run on every pull request, without the internet, using fake sources that
fail on purpose: server down, very slow, connection cut halfway, wrong file,
disk full, lunch closed halfway. After each one, the pack must be unchanged and
the error readable.

A separate weekly job uses the real servers. It installs what our blueprints need
and reports a dead link or changed format before a friend runs into it. It never
blocks a pull request.

### First version

Only what Chesuya needs:

- **Sources**: this PC (other packs, XMCL, `.minecraft`), then the official
  address saved in the blueprint.
- **Loader**: NeoForge for Minecraft 1.20.1.
- **Java**: from Mojang.

### Later, as new parts

- **Sources**: a backup of loader files in the blueprint repo where the licence
  allows it (never the Minecraft jar), extra mirrors from the settings, and
  Eclipse Temurin for Java.
- **Loaders**: any Minecraft release and loader version should be possible.

| Kind of installer | Used by |
|---|---|
| Installer jar with a list of steps | NeoForge, Forge for Minecraft 1.13 and newer |
| Ready-made launch profile | Fabric, Quilt |
| Old installer or zip | Forge for older Minecraft |
| Already installed version folder | Anything else, including loaders that don't exist yet |

## Folders on the PC

```
%LOCALAPPDATA%\lunch\
  sources\            local copies of blueprint repos
  shared\             libraries, assets, Java
  packs\<id>\
    pack.json         versions, hashes, and which files came from the blueprint
    versions\         this pack's Minecraft jar and loader
    game\             mods, config, worlds and everything else
```

lunch never writes to `.minecraft` or to XMCL's folders.

## Flow 1: create

Start a new pack: choose a name, a Minecraft version and optionally a loader.
lunch downloads them once, locks the versions and hashes, and gives you an empty
pack to add mods to.

Changing the Minecraft or loader version later is a separate, manual action by
the pack's author. lunch never does or suggests it by itself.

## Flow 2: import

Copies an existing setup into a new pack and leaves the original alone. If the
jar is already on the PC and its hash is right, it is copied, not downloaded. An
imported pack is local and gets no updates.

- **XMCL** (`MinecraftX` in the code): `%APPDATA%\xmcl\root` holds the location
  of XMCL's data folder. Each `instances\<name>\instance.json` there gives the
  Minecraft and loader versions. `%APPDATA%\xmcl\instances.json` lists instances
  kept elsewhere. Some folders may be links, so copy what they point to.
- **`.minecraft`** (`MinecraftRoot`): one folder can't show which version its
  mods are for, so read the launcher's profiles and let the player confirm.

Worlds are copied by default, with an option to skip them.

## Flow 3: usage

**Install.** Turn a blueprint into a pack: copy `files/`, get the exact Minecraft
and loader, and record the path and hash of every file lunch put there. That
record is how lunch tells its own files from the player's.

**Update.** At startup, lunch checks the source. If the blueprint changed, it
shows an Update button. It never forces an update, and if the source can't be
reached, Play still works.

| Files | On update |
|---|---|
| `mods`, `resourcepacks`, `shaderpacks` | lunch's own files are added, replaced or removed to match the blueprint. Files the player added stay. |
| `config` and other settings | Replaced only if the player hasn't changed that file. |
| `options.txt` (video settings, keybinds) | Written on first install, then never touched. |
| Minecraft and loader | Changed only if the author changed them in the blueprint. lunch names the change and backs up worlds first. |
| Worlds, screenshots, anything else | Never touched. |

If a new blueprint file has the same path as a file the player added, the
player's file stays and lunch says so. An update that fails halfway must leave
the pack as it was.

**Play.** Start the installed pack with the saved username.

- No password or token is ever asked for or stored.
- The player id is derived from the username the way offline servers and XMCL do
  it (`OfflinePlayer:<name>`). A different spelling, including upper and lower
  case, is a different player with a different inventory.
- Works in singleplayer and on servers with `online-mode=false`. Such servers
  can't verify who is joining, so anyone who can reach one can use any name.
- lunch doesn't check that a player owns the game. It is meant for people who do.

## Flow 4: export (later)

Publish a pack as a blueprint. It must never include the Minecraft jar, worlds
or the username. Undecided: how friends get write access. With one shared token,
anyone holding it can overwrite or delete every blueprint.

## Plan

One pull request each, in this order. Steps 1 to 9 make the first usable version.

1. Test project, plus reading and checking `blueprint.json`
2. Download and refresh a blueprint repo
3. Install and update a pack's files, following the table above
4. Fix saving, and use it for the username and selected pack
5. `GameFiles`: the module, its two first sources and the failure tests
6. `GameFiles`: complete vanilla Minecraft with Java, plus the weekly job
7. `GameFiles`: NeoForge for 1.20.1
8. Start the game with a username
9. Connect it all to the window: pack list, username, Update, Play

After that:

10. Create a new pack
11. Import from XMCL
12. Import from `.minecraft`
13. More loaders and sources, when someone needs them

The CmlLib.Core library (MIT) may be used inside `GameFiles` and for starting the
game, but never outside those two places, so it can be replaced. Step 8 needs a
real test on Windows.

Blueprints live in the `chesuya` repo during testing and move to a new repo
before lunch is handed out. The repo address is a setting, not hardcoded.
