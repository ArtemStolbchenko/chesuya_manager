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
    "type": "forge",
    "version": "47.2.0",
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

## Where game files come from

lunch tries these in order and accepts a file only if its hash matches, so it
doesn't matter which one answers:

1. **This PC**: other packs, lunch's shared folder, XMCL and `.minecraft`.
2. **The official address** saved in the blueprint: Mojang for the game, the
   loader's own server for the loader.
3. **A backup copy** in the blueprint repo. Loader files only, and only if that
   loader's licence allows it. Never the Minecraft jar.
4. **Extra mirrors** from the settings. None are set by default.

Java comes from Mojang, or from Eclipse Temurin if Mojang doesn't answer.

A weekly GitHub Actions job checks that every file our blueprints need can still
be downloaded and still matches its hash, so we hear about a dead link before a
friend does.

## Minecraft versions and loaders

Any Minecraft release and any loader version should work. lunch has no list of
supported versions. It knows ways to install a loader instead:

| Way | Used by |
|---|---|
| Ready-made launch profile | Fabric, Quilt |
| Installer jar with a list of steps | NeoForge, Forge for Minecraft 1.13 and newer |
| Old installer or zip | Forge for older Minecraft |
| Already installed version folder | Anything else |

- Each loader is an entry in a settings file: its name, addresses and which way
  it uses. A new loader that uses a known way needs a new entry, not new code.
- The last row is the safety net. Loaders install themselves into the official
  launcher as a version folder in a common format, and lunch can start any such
  folder. A brand new loader works that way until it gets its own entry.
- lunch carries out the installer's steps itself, because many older installers
  can't install the game client without opening a window.
- GitHub Actions installs a spread of old and new versions with each loader to
  catch breakage. Starting the game still needs a real PC.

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

One pull request each, in this order:

1. Test project, plus reading and checking `blueprint.json`
2. Download and refresh a blueprint repo
3. Install and update a pack's files, following the table above
4. Fix saving, and use it for the username and selected pack
5. Get game files from several places, checked by hash
6. Start vanilla Minecraft and any already installed version folder
7. Install Fabric and Quilt
8. Install NeoForge and newer Forge
9. Install older Forge
10. Connect it all to the window: pack list, username, Update, Play
11. Create a new pack
12. Import from XMCL
13. Import from `.minecraft`

Steps 7 to 9 can be reordered: whichever loader Chesuya uses goes first, and
step 10 can follow right after it.

Step 6 plans to use the CmlLib.Core library (MIT) for downloading libraries and
starting the game. Steps 7 to 9 don't depend on its loader add-ons, so their
version limits don't become ours. Step 6 needs a real test on Windows.

Blueprints live in the `chesuya` repo during testing and move to a new repo
before lunch is handed out. The repo address is a setting, not hardcoded.

## Open questions

1. Which Minecraft version and mod loader does Chesuya use? It decides which
   loader is built first.
2. Is the app called lunch or Chesuya Manager? It decides the folder name above.
