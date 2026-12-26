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
      mods/           only what can't be downloaded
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
    "sha1": "<hash of the game jar>",
    "from": [{ "url": "<its official address>" }]
  },
  "loader": {
    "type": "neoforge",
    "version": "<exact version>",
    "sha1": "<hash of its installer or profile>",
    "from": [{ "url": "<its official address>" }]
  },
  "downloads": [
    {
      "path": "mods/my-mod-1.2.jar",
      "sha1": "<its hash>",
      "from": [
        { "type": "google-drive", "id": "<file id>" },
        { "type": "curseforge", "project": 1234, "file": 5678 },
        { "url": "https://example.com/my-mod-1.2.jar" }
      ]
    }
  ],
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
- `downloads` is for mods, shader packs, texture packs and any other file that can
  be fetched from somewhere. `files/` is for the rest, such as configs. A path
  can't be in both.
- GitHub refuses files over 100 MB, so bigger ones must be in `downloads`.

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

## Getting files

This part depends on servers and formats we don't control, so it will break
sometimes. The rule is that when it does, only this part breaks.

### `Downloads`: one file, from wherever it can be found

Minecraft, loaders, Java, mods, shader packs and texture packs all come through
this one module. It is given a file's hash and the places to get it from, and
tries these until one of them delivers a file with that hash:

1. **This PC**: other packs, lunch's shared folder, XMCL and `.minecraft`.
2. **The places listed under `from`**, in the order they are written.
3. **Lookup by hash**: services that can find a file by its hash alone, such as
   Modrinth. This can save a file even when every listed place is gone.

Each kind of place has its own **handler**. `type` picks the handler, and the other
fields are whatever that handler needs:

| `type` | Other fields | What the handler does |
|---|---|---|
| none | `url` | The default: downloads the address as it is |
| `google-drive` | `id` | Gets past the warning page shown for large files |
| `curseforge` | `project`, `file` | Asks CurseForge for the file, using a key |

- **A handler only fetches.** Checking the hash, time limits, retries and moving on
  to the next place are the module's job. A broken handler can fail, but it can't
  put a wrong file into a pack.
- **A handler checks its own fields** when the blueprint is read, so a mistake
  shows up before anything is downloaded.
- **An unknown `type` is skipped, but never silently.** The next place is tried, and
  the player is told what was skipped, for which file, and that a newer lunch may
  know it. This way a new handler doesn't break older versions of lunch or need a
  new `formatVersion`.
- **Falling back is reported too.** If a place fails and another one saves the file,
  the install finishes with a warning instead of looking perfect.
- **Every place must have the exact same file.** If someone replaces the file with a
  new version, lunch refuses it until the blueprint is updated.
- **No secrets in blueprints**, because anyone can read them. A place must also work
  without the player logging in.

### `GameFiles`: a working Minecraft

The rest of lunch can ask this module for one thing:

> Prepare this exact Minecraft and loader in this folder.

It gets its files from `Downloads` and hands them to a **loader installer**, a
replaceable part that sets up one kind of loader. For example, NeoForge for 1.20.1
is published under a different name than all later versions. Only the NeoForge part
knows that.

### What both guarantee

- **Nothing unchecked is used.** Every file must match its known hash.
- **All or nothing.** Files are prepared in a temporary folder and moved into the
  pack only when everything is complete and checked. A failure, a crash or
  closing lunch halfway leaves the pack as it was.
- **Installed packs are safe.** Play doesn't use the network for game files, so
  no outage can break a pack that already works.
- **No endless waiting.** Downloads have time limits, retry a few times, continue
  where they stopped, and then move on to the next place.
- **No half packs.** If one mod can't be found anywhere, the install or update
  stops and the pack stays as it was. A pack with a missing mod may not start, or
  may not be able to join the server.
- **Clear errors.** If no place works, the message names the file and lists every
  place with the exact reason it failed or was skipped.
- **Trying again is always safe.** Files that already passed are kept.

### How we know it holds

Tests run on every pull request, without the internet, using fake handlers that
fail on purpose: server down, very slow, connection cut halfway, wrong file,
disk full, lunch closed halfway. After each one, the pack must be unchanged and
the error readable.

A separate weekly job uses the real servers. It installs what our blueprints need,
tries every place and not just the first that works, and reports a dead link,
unknown `type` or changed format before a friend runs into it. It never blocks a pull request.

### First version

Only what Chesuya needs:

- **Places**: this PC, and the default handler for plain web addresses. That covers
  direct links to files on Modrinth and GitHub.
- **Loader**: NeoForge for Minecraft 1.20.1.
- **Java**: from Mojang.

### Later, as new parts

- **Handlers**: Google Drive, lookup by hash on Modrinth, and Eclipse Temurin for
  Java. CurseForge is harder: it requires a key, and authors can opt out.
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

To add a file from the web, paste its normal link. lunch works out the `type` and
fields, downloads the file once and saves its hash.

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

**Install.** Turn a blueprint into a pack: copy `files/`, get everything in
`downloads`, get the exact Minecraft and loader, and record the path and hash of
every file lunch put there. That record is how lunch tells its own files from
the player's.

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

One or more small pull requests each, in this order. Steps 1 to 10 make the first
usable version.

1. Test project, plus reading and checking `blueprint.json`
2. Read `from` and `downloads` in `blueprint.json`
3. Download and refresh a blueprint repo
4. `Downloads`: the module, this PC, the default handler and the failure tests
5. Install and update a pack's files, following the table above
6. Fix saving, and use it for the username and selected pack
7. `GameFiles`: complete vanilla Minecraft with Java, plus the weekly job
8. `GameFiles`: NeoForge for 1.20.1
9. Start the game with a username
10. Connect it all to the window: pack list, username, Update, Play

After that:

11. Handlers for Google Drive and for lookup by hash on Modrinth
12. Create a new pack
13. Import from XMCL
14. Import from `.minecraft`
15. More loaders and handlers, when someone needs them

The CmlLib.Core library (MIT) may be used inside `GameFiles` and for starting the
game, but never outside those two places, so it can be replaced. Step 9 needs a
real test on Windows.

Blueprints live in the `chesuya` repo during testing and move to a new repo
before lunch is handed out. The repo address is a setting, not hardcoded.
