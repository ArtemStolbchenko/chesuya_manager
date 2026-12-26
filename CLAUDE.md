# chesuya_manager ("lunch")

Desktop launcher that installs, updates and starts Minecraft modpacks. The app is
called lunch. Chesuya is one modpack, the first one it is tested with. C# /
.NET 9, Avalonia 12, CommunityToolkit.Mvvm, LibGit2Sharp.

`SPEC.md` says what to build, in what order, and what the words mean. Read it
before working on a feature. If the spec turns out wrong or unclear, ask instead
of guessing.

Tickets are markdown files, one per ticket, in `.scratch/<feature>/issues/`. The
`README.md` next to them has the order, the critical path and what each status
means. Work on one ticket at a time and update its status and checkboxes.

## Commands

- Build: `dotnet build lunch.sln`
- Test: `dotnet test lunch.sln`
- Run: `dotnet run --project lunch`
- Test with the real servers: the same as Test, with `LUNCH_REAL_SERVERS=1` set. Downloads
  a whole Minecraft and NeoForge, so it isn't part of CI. Outside Windows it needs `java`

`.github/workflows/weekly-check.yml` runs `lunch.Tests/WeeklyCheck` against the real servers every
Monday: it tries every place in the blueprints on GitHub and installs each one, on Windows.

CI builds and tests Debug and Release on every pull request. If you can't build locally
(no NuGet access), say so and rely on CI. Never report a build as passing
without having seen it pass.

## Layout

- `lunch/Domain/Blueprints`: reads and checks a blueprint folder
- `lunch/Domain/Events`: the event log. Report what lunch does and what goes wrong
  through `EventLog`, not the console
- `lunch/Domain/Sources`: where blueprints come from. Each kind implements
  `IBlueprintSource`: `FolderSource`, and `GitSource` for a repo on GitHub
- `lunch/Domain/Packs`: the installed packs, and installing one from a blueprint. For
  updates, `UpdatePlan` decides what happens to each file, and `FileSwap` changes them all
  at once or not at all. `InstalledPacks.Play.cs` checks a pack's files,
  starts it and waits for the game. `InstalledPacks.Repair.cs` brings back missing and damaged
  files, and copies the worlds before an update changes Minecraft or the loader
- `lunch/Domain/Downloading`: `Downloads` gets a file by its hash from a list of
  places, and does the time limits, retries and resuming. Each kind of place has an
  `IPlaceHandler`, like `WebHandler`. `NearbyFiles` finds files already on this PC,
  in the folders that `NearbyFolders` lists
- `lunch/Domain/Games`: `GameFiles` prepares one exact Minecraft, with its libraries,
  assets and Java for 64-bit Windows. The exact Java is chosen in `JavaLists`. Each kind of
  loader has an `ILoaderInstaller`, like `NeoForge`, which runs the steps of an `InstallerJar`.
  `StartCommand` is what Windows is asked to start
- `lunch/Domain/Creating`: turns a game folder into a blueprint. `BlueprintMaker` does it,
  `FolderScan` knows what never goes in, `PrivateThings` finds names and secrets, and
  `Modrinth` looks files up by hash. `OfficialVersions` in `Games` finds the versions to lock
- `lunch/Domain/Internet`: `Network`, the only code that may open a connection, and
  `GitCopy`, the copy of a git repo that it fetches into. A
  test fails if other code uses `System.Net` or `LibGit2Sharp`
- `lunch/Domain/Players`: what counts as a valid username, and the player id that belongs to it
- `lunch/Persistence`: `Settings`, what lunch remembers between starts. To remember
  something new, add a property to `SettingsValues`. `LunchFolder` decides where all of lunch's files are
- `lunch/Languages`: everything lunch says. `Texts` has it in English, and each other language is a class
  that overrides all of it. To add a language, add its class and list it in `Language.All`
- `lunch/ViewModels`, `lunch/Views`: UI
- `lunch/ServiceCollectionExtensions.cs`: dependency injection registrations
- `lunch.Tests`: tests, in folders that mirror `lunch/Domain` and the
  rest of `lunch`

## Conventions

- Files under `Domain/` use the namespace `lunch.Models.*`, not `lunch.Domain.*`.
- Register new services in `ServiceCollectionExtensions` and inject them through
  the constructor. Don't `new` them up inside other services.
- Never write words for players in the code or a view. Add them to `Texts` and every language, and use
  `Texts.Now.Something`, or `{Binding Texts.Something, Source={x:Static lang:Language.Current}}` in a view.
  Don't keep them in a constant or static field, because the language can change.
- Tests run in English. One that switches the language belongs in `SwitchLanguageTests`, which runs alone.
- Views use compiled bindings, so set `x:DataType`.
- Git and file work must not block the UI thread. Use `AsyncRelayCommand`.
- Never hardcode paths from one machine.

## Working rules

- Every change, however small, starts on a new branch from the latest `main` and
  goes through a pull request. Never push to `main`.
- One pull request per batch of tickets, with separate commits for each ticket.
  Batches are listed in the tickets' `README.md`. Work outside a batch gets its own
  pull request.
- When CI is green, stop and hand over. Artem reviews and merges. Never merge or
  turn on auto-merge yourself.
- A bug fix comes with a test that fails without it.
- Don't refactor, rename or add packages beyond what the task needs.
- If a change makes this file wrong, fix it in the same pull request.
