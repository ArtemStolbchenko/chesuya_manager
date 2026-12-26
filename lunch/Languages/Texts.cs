namespace lunch.Languages
{
    /// <summary>
    /// Everything that lunch says, in English. Every other language is a class that inherits from this one
    /// and overrides all of it. What it doesn't override stays English, and a test fails.
    /// </summary>
    /// <remarks>
    /// <para>To add a language, add its class and list it in <see cref="Language.All"/>.</para>
    /// <para>
    /// A "reason" can come from Windows or .NET, in whatever language they use. A text never says something
    /// about the grammar of a name or path in it, because those can be anything.
    /// </para>
    /// </remarks>
    internal class Texts
    {
        /// <summary>The texts in the language that lunch speaks now.</summary>
        public static Texts Now => Language.Current.Texts;

        /// <summary>What the settings remember. Never change it.</summary>
        public virtual string Code => "en";

        /// <summary>In the language itself, so that people can find their own.</summary>
        public virtual string LanguageName => "English";

        /// <summary>What the app calls itself. Folders and files are always called lunch.</summary>
        public virtual string AppName => "lunch";

        // The window

        public virtual string LanguageLabel => "Language";
        public virtual string Username => "Username";
        public virtual string UsernameHint => "Type a username to play";
        public virtual string MakeABlueprint => "Make a blueprint";
        public virtual string WhatLunchDid => "What lunch did";
        public virtual string Close => "Close";

        // The list of blueprints

        public virtual string Blueprints => "Blueprints";
        public virtual string LookAgain => "Look again";
        public virtual string UseGitHub => "Use GitHub";
        public virtual string ChooseFolder => "Choose folder";
        public virtual string ChooseBlueprintFolder => "Choose the folder that your blueprints are in";
        public virtual string Install => "Install";
        public virtual string Update => "Update";
        public virtual string Repair => "Repair";
        public virtual string Play => "Play";
        public virtual string PlayAnyway => "Play anyway";
        public virtual string Playing => "Playing";
        public virtual string LookingForBlueprints => "Looking for blueprints...";
        public virtual string LookingForChanges => "Looking for changes...";
        public virtual string Installing => "Installing...";
        public virtual string Updating => "Updating...";
        public virtual string Repairing => "Repairing...";

        public virtual string InstallingFiles(int finished, int total) =>
            $"Installing, {finished} of {total} files downloaded";

        public virtual string UpdatingFiles(int finished, int total) =>
            $"Updating, {finished} of {total} files downloaded";

        public virtual string RepairingFiles(int finished, int total) =>
            $"Repairing, {finished} of {total} files downloaded";

        public virtual string GettingMinecraft(int finished, int total) =>
            $"Getting Minecraft, {finished} of {total} files ready";

        /// <param name="change">Made by <see cref="VersionChange"/> or <see cref="EditionChange"/>.</param>
        public virtual string UpdateNote(string change) =>
            $"The update goes {change}. Your worlds are copied to a safe place first.";

        public virtual string ModsDamaged =>
            $"Some mods or packs are missing or damaged. {Repair} brings back the same ones.";

        public virtual string GameDamaged =>
            $"Some files of the game are missing or damaged. {Repair} brings back the same versions.";

        public virtual string NoBlueprintsInRepo(string repo, string folderName) =>
            $"There are no blueprints in {repo} yet. They appear here once its owner adds a folder named "
                + $"\"{folderName}\", with one folder for each blueprint.";

        public virtual string NoBlueprintsInFolder(string folder, string folderName) =>
            $"There are no blueprints in \"{folder}\". Choose a folder that has a folder named \"{folderName}\" "
                + "in it, with one folder for each blueprint.";

        // Usernames

        public virtual string UsernameLetters =>
            "A username can only have the letters A to Z, digits and underscores.";

        public virtual string UsernameTooShort(int min) => $"A username needs at least {min} characters.";

        public virtual string UsernameTooLong(int max) => $"A username can have at most {max} characters.";

        // The event log

        public virtual string LunchStarted => "lunch was started.";

        public virtual string LunchCrashed(string details) =>
            "lunch had to close because of a mistake in lunch itself. "
                + $"Start it again, and send this event to someone who can help:\n{details}";

        public virtual string CopyAll => "Copy all";
        public virtual string Copied => "Copied";
        public virtual string Details => "Details";
        public virtual string Dismiss => "Dismiss";
        public virtual string Info => "Info";
        public virtual string Warning => "Warning";
        public virtual string Problem => "Problem";

        public virtual string AndMore(int count) => $"and {count} more";

        public virtual string AboutPack(string pack) => $"Pack: {pack}";

        public virtual string AboutFile(string file) => $"File: {file}";

        public virtual string AboutPackAndFile(string pack, string file) => $"Pack: {pack}, file: {file}";

        public virtual string EntryDamaged => "This entry of the event log is damaged and can't be shown.";

        public virtual string LogNotRead(string reason) =>
            "The event log can't be opened or saved. Older events can't be shown, and new ones may be gone after a "
                + "restart, but lunch keeps working. Check that the disk isn't full and that lunch may use this "
                + $"file. Reason: {reason}";

        public virtual string LogNotSaved(string reason) =>
            "The event log can't be opened or saved. What happens now may be gone after a restart, but lunch keeps "
                + "working. Check that the disk isn't full and that lunch may use this file. "
                + $"Reason: {reason}";

        public virtual string LogNotCopied(string reason) =>
            $"The event log couldn't be copied. Try again. Reason: {reason}";

        public virtual string NoClipboard => "The clipboard isn't available.";

        // The settings

        public virtual string SettingsNotOpened(string reason) =>
            "The settings can't be opened, so lunch starts without them. Close other programs that may be using "
                + $"this file and restart lunch. Reason: {reason}";

        /// <param name="keptAs">The new name of the damaged file.</param>
        public virtual string SettingsDamaged(string keptAs, string reason) =>
            "The settings are damaged, so lunch starts without them. Enter your username again. The damaged file "
                + $"was kept as {keptAs}. Reason: {reason}";

        /// <param name="renaming">Why the damaged file couldn't be renamed.</param>
        public virtual string SettingsDamagedAndNotRenamed(string renaming, string reason) =>
            "The settings are damaged, so lunch starts without them. Enter your username again. The damaged file "
                + $"couldn't be renamed: {renaming} Reason: {reason}";

        public virtual string SettingsNotSaved(string reason) =>
            "The settings can't be saved. lunch uses them until it is closed, and tries again with the next change. "
                + $"Check that the disk isn't full and that lunch may use this file. Reason: {reason}";

        // Where blueprints come from

        public virtual string FolderNotFound(string folder) =>
            $"The folder \"{folder}\" can't be found. If it is on another drive, connect that drive and look again. "
                + "Otherwise choose the folder again.";

        public virtual string FolderNotRead(string folder, string reason) =>
            $"The folder \"{folder}\" can't be read. Check that lunch may open it, and look again. Reason: {reason}";

        public virtual string BlueprintsFetched(string address) =>
            $"The newest blueprints were fetched from {address}.";

        /// <param name="reason">A whole sentence.</param>
        public virtual string BlueprintsNotFetched(string address, string reason) =>
            $"The blueprints can't be fetched from {address}. {reason} Look again later, or choose a folder that has "
                + "blueprints in it.";

        /// <param name="reason">A whole sentence.</param>
        /// <param name="age">Made by one of the next five.</param>
        public virtual string ChangesNotFound(string reason, string age) =>
            $"lunch couldn't look for changes. {reason} These blueprints are from {age}.";

        public virtual string LessThanAnHourAgo => "less than an hour ago";
        public virtual string AnHourAgo => "an hour ago";
        public virtual string ADayAgo => "a day ago";

        /// <param name="count">2 or more.</param>
        public virtual string HoursAgo(int count) => $"{count} hours ago";

        /// <param name="count">2 or more.</param>
        public virtual string DaysAgo(int count) => $"{count} days ago";

        public virtual string CopyReplaced(string address) =>
            $"The copy of {address} on this PC was damaged or changed, so lunch replaces it with a fresh one. Your "
                + "installed packs aren't affected.";

        public virtual string OtherWindowIsLooking(string reason) =>
            $"Another lunch window may be doing that right now. Reason: {reason}";

        // What is wrong with a blueprint, or with another file that has fields

        /// <param name="problem">One of the texts below, in lower case and with a full stop.</param>
        public virtual string BlueprintUnusable(string id, string problem) =>
            $"Blueprint \"{id}\" can't be used: {problem}";

        public virtual string FilesNotRead(string reason) => $"its files can't be read. {reason}";

        public virtual string FileMissing(string file) => $"{file} is missing.";

        public virtual string NotJson(string file, long line) => $"{file} is not valid JSON (line {line}).";

        public virtual string TextDamaged(string file) => $"{file} contains damaged text.";

        public virtual string NeedsNewerLunch => "it needs a newer version of lunch.";

        public virtual string ItemIsLink(string path) =>
            $"\"{path}\" is a link. Only normal files and folders are allowed.";

        public virtual string DownloadAlsoBundled(string field, string path, string folder) =>
            $"\"{field}\" is \"{path}\", which is also in \"{folder}\".";

        public virtual string NotAnObject => "the file must contain a JSON object.";

        public virtual string FileIsEmpty => "The file is empty.";

        public virtual string SettingsAreEmpty => "The file has no settings in it.";

        /// <param name="problem">One of the texts below, which go on after the name of the field.</param>
        public virtual string FieldInvalid(string field, string problem) => $"\"{field}\" {problem}.";

        public virtual string MustBeObject => "must be a JSON object";
        public virtual string UnknownField => "is not a known field";
        public virtual string WrittenTwice => "is in there twice";
        public virtual string IsMissing => "is missing";
        public virtual string CannotBeEmpty => "can't be empty";
        public virtual string MustBeInsidePack => "must be a place inside the pack, such as \"mods/my-mod.jar\"";
        public virtual string NotAFolderName => "can't be used as a folder name";
        public virtual string MustBeHttps => "must be an https address";
        public virtual string MustBeSha1 => "must be 40 characters, using only 0-9 and a-f";
        public virtual string MustBeText => "must be text";
        public virtual string MustBeWholeNumber => "must be a whole number";
        public virtual string MustBeList => "must be a list";
        public virtual string MustBeTexts => "must be text or a list of texts";
        public virtual string MustListAPlace => "must list at least one place";
        public virtual string MustBeExactVersion => "must be an exact version, not \"latest\"";
        public virtual string MustBeAboveZero => "must be above 0";
        public virtual string MustAllowOrDisallow => "must be \"allow\" or \"disallow\"";
        public virtual string NewerKindOfInstaller => "is of a newer kind than this version of lunch knows";
        public virtual string UnknownWindows => "is a version of Windows that lunch doesn't know";

        public virtual string MustBe(int value) => $"must be {value}";

        public virtual string PathUsedTwice(string path) => $"is \"{path}\", which another download already uses";

        public virtual string NotUsedOnWindows(string value) => $"is \"{value}\", which isn't used on Windows";

        // Internet

        public virtual string NoInternet => "There is no internet.";
        public virtual string ServerSilent => "The server didn't answer in time.";
        public virtual string RepoNotFound => "The repo doesn't exist, or not everyone may read it.";
        public virtual string NoLogin => "lunch never logs in.";

        public virtual string ServerNotReached(string reason) => $"The server can't be reached. {reason}";

        public virtual string FileGone(string status) =>
            $"The file is no longer there. The server answered \"{status}\".";

        public virtual string ServerAnswered(string status) => $"The server answered \"{status}\".";

        public virtual string RepoNotReached(string reason) => $"The repo can't be reached. Reason: {reason}.";

        /// <param name="reason">Can be empty.</param>
        public virtual string CopyDamaged(string reason) => $"The copy on this PC is damaged. {reason}";

        // Downloads

        public virtual string PlaceUnknown =>
            "Skipped, because this version of lunch doesn't know this kind of place. A newer one may.";

        public virtual string PlaceNotTried => "Not tried, because there is no internet.";
        public virtual string WrongFile => "It gave a different file than the one this blueprint was made with.";
        public virtual string NearbyCopyDamaged => "This copy is damaged or was just changed.";

        public virtual string CutOffByServer =>
            "The download was cut off. The server stopped sending, or was much too slow.";

        public virtual string CutOff(string reason) => $"The download was cut off. {reason}";

        /// <param name="name">Such as "mods/my-mod.jar", or one of the names in the next part.</param>
        /// <param name="failures">One or more lines.</param>
        public virtual string DownloadedElsewhere(string name, string place, string failures) =>
            $"{name} was downloaded from {place}, because this didn't work:\n{failures}";

        public virtual string NoGoodCopy(string name) =>
            $"{name} came with the blueprint and can't be downloaded, and there is no good copy of it on this PC. "
                + "If the blueprint has changed, update the pack instead.";

        public virtual string NotDownloadedOffline(string name, string failures) =>
            $"{name} can't be downloaded, because there is no internet. Connect and try again. "
                + $"What was tried:\n{failures}";

        public virtual string NotDownloaded(string name, string failures) =>
            $"{name} can't be downloaded from any of its places. Try again later, or ask the blueprint's author for "
                + $"help. What was tried:\n{failures}";

        public virtual string AlreadyExists(string path) => $"\"{path}\" already exists.";

        public virtual string NearbyNotRead(string files) =>
            "Some files on this PC couldn't be read, so lunch may download things that are already here. Close other "
                + $"launchers and try again if that matters. What couldn't be read:\n{files}";

        // The names of Minecraft's files, for the messages about downloads

        public virtual string MojangVersionFile => "Mojang's version file";
        public virtual string MojangJavaList => "Mojang's list of Java's files";
        public virtual string MojangAssetList => "Mojang's list of assets";
        public virtual string MojangVersionList => "Mojang's list of versions";
        public virtual string MojangNames => "Mojang's list of names";
        public virtual string MinecraftAssetList => "Minecraft's list of assets";
        public virtual string NeoForgeInstaller => "NeoForge's installer";
        public virtual string LoaderInstaller => "The loader's installer";

        public virtual string VersionFileFor(string version) => $"Mojang's version file for Minecraft {version}";

        public virtual string InstallerOf(string loader, string version) => $"The installer of {loader} {version}";

        public virtual string LibraryFile(string path) => $"Library {path}";

        public virtual string AssetFile(string path) => $"Asset {path}";

        public virtual string JavaFile(string path) => $"Java's file {path}";

        public virtual string LoaderFile(string path) => $"The loader's file {path}";

        public virtual string InstallerStep(string step) => $"The step \"{step}\" of the loader's installer";

        // Minecraft and its loaders

        public virtual string LoaderUnknown(string type) =>
            $"The pack needs a loader that this version of lunch doesn't know, called \"{type}\". Get a newer lunch "
                + "and try again.";

        public virtual string LoaderNotInstallable(string type) =>
            $"This version of lunch can't install the loader \"{type}\". Get a newer lunch and try again.";

        public virtual string NeoForgeOnlyFor(string supported, string wanted) =>
            $"This version of lunch can only install NeoForge for Minecraft {supported}, and the pack uses {wanted}. "
                + "Get a newer lunch and try again.";

        public virtual string GameFileChanged(string path) =>
            $"A file it needs is missing or was changed: \"{path}\".";

        public virtual string WrongVersionFile(string wanted, string found) =>
            $"The blueprint says Minecraft {wanted}, but its version file is for {found}. Ask the blueprint's author "
                + "to correct it.";

        public virtual string WrongInstaller(string version) =>
            $"The blueprint says NeoForge {version}, but its installer is for something else. Ask the blueprint's "
                + "author to correct it.";

        public virtual string JavaUnknown(string version, string java) =>
            $"Minecraft {version} needs a Java that this version of lunch doesn't know, called \"{java}\". Get a "
                + "newer lunch and try again.";

        /// <param name="name">Such as "Mojang's version file".</param>
        public virtual string ReplacedDamaged(string name) =>
            $"{name} was damaged or changed, and was replaced with the right file.";

        public virtual string GameFileUnusable(string name, string reason) =>
            $"{name} can't be used. Ask the blueprint's author to check its versions, or get a newer lunch. "
                + $"Reason: {reason}";

        public virtual string InstallerDamaged(string name, string reason) =>
            $"{name} is damaged. Ask the blueprint's author to correct it. Reason: {reason}";

        /// <summary>The end of the messages about a loader that can't be installed.</summary>
        public virtual string LoaderAdvice =>
            "Try again. If it keeps failing, a virus scanner may be blocking it, or the blueprint's author has to "
                + "choose another version of the loader.";

        public virtual string InstallerDidNotMake(string file) =>
            $"The loader's installer didn't make \"{file}\". {LoaderAdvice}";

        /// <param name="maker">Such as "The loader's installer".</param>
        public virtual string MadeWrongFile(string maker, string file) =>
            $"{maker} didn't make the right \"{file}\". {LoaderAdvice}";

        public virtual string LoaderJavaRefused(string reason) =>
            $"The loader can't be installed, because Windows refused to start its Java. {LoaderAdvice} "
                + $"Reason: {reason}";

        public virtual string LoaderStepFailed(string step, int code, string lastWords) =>
            $"The loader can't be installed, because its step \"{step}\" failed (code {code}). {LoaderAdvice} "
                + $"Its last words: {lastWords}";

        public virtual string ToolTooSlow(double minutes) =>
            $"It was stopped, because it took longer than {minutes} minutes.";

        public virtual string NotAProgram(string file) =>
            $"The loader's installer uses \"{file}\", which isn't a program. Ask the blueprint's author to choose "
                + "another version of the loader.";

        public virtual string MissingInside(string name) => $"\"{name}\" is missing in it.";

        public virtual string InstallerForOther(string found, string wanted) =>
            $"it is for Minecraft {found}, and the pack uses {wanted}.";

        public virtual string StepDownloads(string step) =>
            $"its step \"{step}\" downloads something in a way that this version of lunch doesn't know.";

        public virtual string StepUnknown(string step) =>
            $"its step \"{step}\" is of a kind that this version of lunch doesn't know.";

        public virtual string NoListOfNames => "it needs Mojang's list of names, and this Minecraft has none.";

        public virtual string AsksForUnknown(string name) =>
            $"it asks for \"{name}\", which this version of lunch doesn't know.";

        public virtual string GameAsksForUnknown(string name) =>
            $"It asks for \"{name}\", which this version of lunch doesn't know. Get a newer lunch and try again.";

        public virtual string NotALibrary(string name) => $"\"{name}\" isn't the name of a library.";

        public virtual string NotAFileName(string name) => $"\"{name}\" can't be used as a file name.";

        public virtual string MinecraftTooOld => "this Minecraft is older than 1.19, and lunch can't run those yet.";

        public virtual string TwoFilesFor(string path) => $"it lists two different files for \"{path}\".";

        public virtual string MinecraftUnknown(string version) =>
            $"Mojang doesn't know a Minecraft {version}. Correct the version and try again.";

        public virtual string InstallerNotFound(
            string loader, string version, string minecraft, string address, string reason) =>
            $"The installer of {loader} {version} for Minecraft {minecraft} can't be found. Check the version and try "
                + $"again. Its address would be {address}. Reason: {reason}";

        public virtual string NoUsableHash(string loader, string version) =>
            $"The server of {loader} didn't give a usable hash for version {version}. Try again later.";

        // Installing

        public virtual string PacksNotRead(string reason) =>
            "The installed packs can't be read. Check that lunch may open their folder, and restart lunch. "
                + $"Reason: {reason}";

        public virtual string PackUnusable(string reason) =>
            "This pack can't be used, because its list of files is missing or damaged. Nothing in its folder was "
                + $"changed, so its worlds are still there. Reason: {reason}";

        public virtual string PackWithoutMinecraft(string folder) =>
            "This pack can't be played, because an older lunch installed it without Minecraft. Move its folder "
                + $"\"{folder}\" somewhere else, press {LookAgain}, and install it again. Its worlds stay in the "
                + "folder you moved, under \"game\\saves\".";

        public virtual string PackWithoutLoader(string loader, string folder) =>
            $"This pack can't be played, because an older lunch installed it without its loader, {loader}. Move its "
                + $"folder \"{folder}\" somewhere else, press {LookAgain}, and install it again. Its worlds stay in "
                + "the folder you moved, under \"game\\saves\".";

        public virtual string Installed(string name) => $"{name} was installed.";

        /// <param name="reason">One or more whole sentences.</param>
        public virtual string NotInstalled(string name, string reason) => $"{name} wasn't installed. {reason}";

        public virtual string FilesNotSaved(string reason) =>
            "Its files can't be saved. Check that the disk isn't full and that lunch may use its own folder, and try "
                + $"again. Reason: {reason}";

        public virtual string AlreadyInstalled => "It is already installed.";

        public virtual string PlaceIsTaken =>
            "There already is something else in the place where it should go. Move that somewhere else and try again. "
                + "If it was a pack before, its worlds may still be in it.";

        public virtual string BlueprintFileIsLink =>
            "One of the blueprint's files is a link, and only normal files and folders are allowed. Ask the "
                + "blueprint's author to replace it.";

        public virtual string FileUsedAsFolder(string file, string path) =>
            $"The blueprint has a file \"{file}\", and also needs a folder with that name for \"{path}\". Ask the "
                + "blueprint's author to rename one of them.";

        public virtual string BlueprintFileNotRead(string reason) =>
            "One of the blueprint's files can't be read. Check that it still exists and isn't open in another "
                + $"program, and try again. Reason: {reason}";

        public virtual string UnfinishedCleanedUp =>
            "An install or update that wasn't finished last time was cleaned up.";

        public virtual string LeftoversStay(string reason) =>
            "What is left of an install or update couldn't be cleaned up. It only takes up space, and lunch tries "
                + $"again at the next start. Reason: {reason}";

        // Updating and repairing

        public virtual string BlueprintGone =>
            "The blueprint isn't there anymore. Check that its folder or drive is connected, then look again.";

        public virtual string UpdateNotChecked(string name, string reason) =>
            $"lunch couldn't check if there is an update for {name}, because the blueprint's files can't be read. "
                + $"Look again to retry. Reason: {reason}";

        public virtual string NotUpdatedInUse(string name, string reason) =>
            $"{name} wasn't updated, because its folder can't be used. Check that it isn't being played or changed in "
                + $"another lunch window, and try again. Reason: {reason}";

        public virtual string NotRepairedInUse(string name, string reason) =>
            $"{name} wasn't repaired, because its folder can't be used. Check that it isn't being played or changed "
                + $"in another lunch window, and try again. Reason: {reason}";

        /// <param name="reason">One or more whole sentences.</param>
        public virtual string NotUpdated(string name, string reason) => $"{name} wasn't updated. {reason}";

        /// <param name="reason">One or more whole sentences.</param>
        public virtual string NotRepaired(string name, string reason) => $"{name} wasn't repaired. {reason}";

        /// <param name="reason">One or more whole sentences.</param>
        public virtual string NotUpdatedAndUnchanged(string name, string reason) =>
            $"{name} wasn't updated, and is still as it was. {reason}";

        /// <param name="reason">One or more whole sentences.</param>
        public virtual string NotRepairedAndUnchanged(string name, string reason) =>
            $"{name} wasn't repaired, and is still as it was. {reason}";

        /// <param name="before">Made by one of the next two.</param>
        /// <param name="after">Made by one of the next two.</param>
        public virtual string VersionChange(string before, string after) => $"from {before} to {after}";

        public virtual string MinecraftWithout(string version) => $"Minecraft {version} without a loader";

        public virtual string MinecraftWith(string version, string loader, string loaderVersion) =>
            $"Minecraft {version} with {loader} {loaderVersion}";

        /// <summary>For when the versions have the same name, but aren't the same.</summary>
        public virtual string EditionChange(string version) => $"from one edition of {version} to another";

        public virtual string FolderIsLink(string target) =>
            $"One of the pack's folders is a link to \"{target}\", and lunch doesn't change files outside the pack. "
                + "Replace the link by a normal folder and try again.";

        public virtual string ListOfChangesEmpty => "The list of changes is empty.";

        public virtual string PutBack =>
            "The last update or repair of this pack was cut off, so lunch put everything back as it was. You can try "
                + "it again.";

        public virtual string Stuck(string reason) =>
            "An update or repair of this pack stopped halfway, and lunch can't put its old files back yet. They are "
                + "safe in the folder \"update\" in the pack's folder, so don't delete that. Solve the reason below "
                + $"and press {LookAgain}. Reason: {reason}";

        public virtual string Updated(string name) => $"{name} was updated.";

        /// <summary>Comes after <see cref="Updated"/>, like the next three.</summary>
        /// <param name="change">Made by <see cref="VersionChange"/> or <see cref="EditionChange"/>.</param>
        public virtual string WentTo(string change) => $"It went {change}.";

        public virtual string UpdatedFiles(int added, int replaced, int removed) =>
            $"Files added: {added}, replaced: {replaced}, removed: {removed}.";

        public virtual string SettingsKept(int count, string files) => count == 1
            ? $"One settings file that was changed on this PC was kept: {files}."
            : $"{count} settings files that were changed on this PC were kept: {files}.";

        public virtual string WorldsCopied =>
            "Copies of the worlds from before are in its folder \"backups\". lunch never deletes those, so do that "
                + "yourself once you don't need them anymore.";

        public virtual string YoursKeptAfterRemoval(string path) =>
            $"The blueprint no longer has {path}, but yours was kept.";

        public virtual string ChangedKeptAfterRemoval(string path) =>
            $"The blueprint no longer has {path}, but it was kept because it was changed on this PC. Delete it if you "
                + "don't need it.";

        public virtual string YoursKeptOverNewer(string path) =>
            $"The blueprint has a new version of {path}, but yours was kept because it isn't the one lunch installed. "
                + "To get the blueprint's version, delete yours before the next update.";

        public virtual string YoursInTheWay(string path) =>
            $"The blueprint now has {path}, but you already had something of your own in that place. Yours was kept, "
                + "so the pack may not work like the blueprint's.";

        public virtual string FileChangedMeanwhile =>
            "One of the pack's files was changed during the update. Close Minecraft if it is running, and try again.";

        public virtual string PackFileInUse(string reason) =>
            "One of the pack's files can't be changed. Close Minecraft and other programs that use the pack's folder, "
                + $"and try again. Reason: {reason}";

        public virtual string NothingToRepair(string name) =>
            $"{name} has nothing to repair. All its files are there.";

        public virtual string Repaired(string name, int count) =>
            $"{name} was repaired, with the same versions as before. Files that were missing or damaged: {count}.";

        public virtual string WorldsNotCopied(string reason) =>
            "The update changes the version of Minecraft or its loader, and lunch couldn't make a copy of the worlds "
                + "first. Check that the disk isn't full and that no other program is using the worlds, and try "
                + $"again. Reason: {reason}";

        // Playing

        public virtual string StillRunning =>
            "Its game is still running. Close it, or any program that has the game's log open, and try again.";

        public virtual string PackInUse(string reason) =>
            "The pack wasn't started, because its folder can't be used. Check that it isn't being played or changed "
                + $"in another lunch window, and try again. Reason: {reason}";

        /// <param name="reason">One or more whole sentences.</param>
        public virtual string NotStarted(string name, string reason) => $"{name} wasn't started. {reason}";

        /// <param name="reason">One or more whole sentences.</param>
        public virtual string NotStartedReinstall(string name, string reason) =>
            $"{name} wasn't started. {reason} If this keeps happening, move the pack's folder somewhere else, press "
                + $"{LookAgain}, and install it again. Its worlds stay in the folder you moved, under "
                + "\"game\\saves\".";

        public virtual string Started(string name) => $"{name} was started.";

        public virtual string Closed(string name) => $"{name} was closed.";

        public virtual string JavaRefused(string name, string reason) =>
            $"{name} wasn't started, because Windows refused to start its Java. A virus scanner may be blocking it. "
                + $"Reason: {reason}";

        public virtual string NoProgramStarted => "No new program was started.";

        public virtual string Crashed(string name, int code) =>
            $"{name} stopped with an error (code {code}). The game's own log says what happened. Look at its last "
                + "lines, or send it to someone who helps.";

        public virtual string CrashedEarly(string name, int code) =>
            $"{name} stopped with an error (code {code}). It stopped before it wrote its own log. Restart the PC and "
                + "try again. If that doesn't help, the pack may need more memory than this PC has free.";

        public virtual string GameFolderMissing(string folder) => $"Its game folder is missing: \"{folder}\".";

        public virtual string NotStartedGameDamaged(string name, string files) =>
            $"{name} wasn't started, because some of its files are missing or damaged. Press {Repair} to bring back "
                + "exactly the same ones. Your worlds, settings and own mods stay as they are. What is missing or "
                + $"damaged:\n{files}";

        public virtual string NotStartedModsDamaged(string name, string files) =>
            $"{name} wasn't started, because some of its files are missing or damaged. Press {Repair} to bring back "
                + "exactly the same ones. Your worlds, settings and own mods stay as they are. If you removed them on "
                + $"purpose, press {PlayAnyway}. What is missing or damaged:\n{files}";

        // The questions about a new blueprint

        public virtual string MakeIntro =>
            "Turns a game folder, such as an instance of XMCL, into a blueprint. The game folder stays as it is, and "
                + "nothing is published.";

        public virtual string ChooseGameFolder => "Choose game folder";
        public virtual string GameFolder => "Game folder";
        public virtual string PickGameFolder => "Choose the game folder, with \"mods\" and \"config\" in it";
        public virtual string Name => "Name";
        public virtual string FolderName => "Folder name";

        public virtual string FolderNameTip =>
            "Don't change it once friends have the pack, or they get a second one.";

        public virtual string SuchAsVersion => "Such as 1.20.1";

        public virtual string SuchAsLoader => "Such as 47.1.106, or empty for none";

        public virtual string ChooseWhereToSave => "Choose where to save";
        public virtual string PickWhereToSave => "Choose where to save the blueprint";
        public virtual string SaveItIn => "Save it in, such as your copy of the blueprint repo";
        public virtual string NotMadeSeeNotice => "It wasn't made. The notice below says why.";
        public virtual string MakeBlueprint => "Make blueprint";
        public virtual string ChooseGameFolderFirst => "Choose the game folder first.";
        public virtual string TypeAName => "Type a name.";
        public virtual string TypeAFolderName => "Type a folder name.";
        public virtual string TypeAVersion => "Type the version of Minecraft, such as 1.20.1.";
        public virtual string ChooseWhereToSaveIt => "Choose where to save it.";

        /// <param name="what">One of the next four.</param>
        public virtual string Progress(string what, int finished, int total) => $"{what}: {finished} of {total}";

        public virtual string LookingUpVersions => "Looking up the versions";
        public virtual string ReadingMods => "Reading mods and packs";
        public virtual string AskingModrinth => "Asking Modrinth which mods it has";
        public virtual string CopyingFiles => "Copying the other files";

        // Making a blueprint

        public virtual string NotAGameFolder(string path) =>
            $"\"{path}\" doesn't look like a game folder. Choose the folder that has \"mods\" and \"config\" in it.";

        public virtual string OtherLoader(string loader, string version) =>
            $"This game folder uses {loader} {version}, and this version of lunch can only install NeoForge. Choose "
                + "another folder.";

        /// <param name="reason">One or more whole sentences.</param>
        public virtual string BlueprintNotMade(string name, string reason) =>
            $"The blueprint of {name} wasn't made. {reason}";

        public virtual string MakingNeedsInternet =>
            "There is no internet, and lunch needs it to look up the versions and mods. Connect and try again.";

        public virtual string AddressNotFound(string reason) =>
            $"The official address of Minecraft or NeoForge can't be looked up. Try again later. Reason: {reason}";

        public virtual string FileNotReadOrSaved(string reason) =>
            "A file can't be read or saved. Close the game and other programs that use it, check that the disk isn't "
                + $"full, and try again. Reason: {reason}";

        public virtual string FileNotReadOrCopied(string path, string reason) =>
            $"{path} can't be read or copied. Close the game and other programs that use it, check that the disk "
                + $"isn't full, and try again. Reason: {reason}";

        public virtual string BadFolderName(string name) =>
            $"\"{name}\" can't be the name of a folder. Use letters, digits and dashes.";

        public virtual string NotInsideGameFolder =>
            "It can't be saved inside the game folder, because lunch leaves that as it is. Choose another folder to "
                + "save it in.";

        public virtual string BlueprintExists(string path) =>
            $"There already is something in \"{path}\". lunch doesn't replace it, because you may have changed it by "
                + "hand. Move or delete it first, or choose another folder name.";

        public virtual string ModrinthSilent(string reason) =>
            $"Modrinth can't be asked which mods it has. Try again later. Reason: {reason}";

        public virtual string AnswerNotUnderstood(string reason) =>
            $"It gave an answer that this version of lunch doesn't understand. {reason}";

        public virtual string MakingLeftoversStay(string reason) =>
            "What is left of making a blueprint couldn't be deleted. Delete it yourself, so that it isn't published by "
                + $"accident. Reason: {reason}";

        // What ended up where in a new blueprint

        public virtual string TryItNow =>
            "The list of blueprints now shows this folder, so you can install the pack and try it. "
                + $"\"{UseGitHub}\" goes back.";

        public virtual string CheckBeforePublishing => "Check before you publish it";
        public virtual string WhatEndedUpWhere => "What ended up where";

        public virtual string CheckTheseThings(string folder, string name) =>
            $"Check these things in \"{folder}\" before you publish {name}.";

        /// <param name="versions">Made by <see cref="MinecraftWith"/> or <see cref="MinecraftWithout"/>.</param>
        public virtual string MadeWithMemory(string name, string folder, string versions, int memory) =>
            $"{name} is now a blueprint in \"{folder}\". It uses {versions} and {memory} MB of memory.";

        /// <param name="versions">Made by <see cref="MinecraftWith"/> or <see cref="MinecraftWithout"/>.</param>
        public virtual string MadeWithUsualMemory(string name, string folder, string versions, int memory) =>
            $"{name} is now a blueprint in \"{folder}\". It uses {versions} and lunch's usual {memory} MB of memory. "
                + "For another amount, add \"memoryMb\" to its blueprint.json.";

        public virtual string NotOnModrinth => "Not on Modrinth";

        public virtual string NotOnModrinthAdvice =>
            "Their authors may not allow sharing them, and a public repo shares them with everyone. If you aren't "
                + "sure about one, delete it from \"files\". Then add it to \"downloads\" in blueprint.json with its "
                + "sha1 and an official address, or put Modrinth's file of the same mod into your game and make the "
                + "blueprint again.";

        public virtual string TooLargeForGitHub => "Larger than GitHub allows";

        public virtual string TooLargeForGitHubAdvice =>
            "GitHub refuses files over 100 MB, so publishing will fail. Delete them from \"files\", and add them to "
                + "\"downloads\" in blueprint.json with their sha1 and an address.";

        public virtual string MaybePrivate => "May have something private in them";

        public virtual string MaybePrivateAdvice =>
            "Open them and remove what others shouldn't see. lunch can't find everything, so also look at the other "
                + "settings.";

        public virtual string LeftOutForName => "Left out because of a player's name";

        public virtual string LeftOutForNameAdvice =>
            "If the pack needs one of them, copy it to \"files\" yourself and remove the name.";

        public virtual string UnusualPlace => "In an unusual place";

        public virtual string UnusualPlaceAdvice =>
            "lunch doesn't know what these are for. Delete them from \"files\" if the pack doesn't need them.";

        public virtual string FromSharedFolder => "From a shared folder";

        public virtual string FromSharedFolderAdvice =>
            "These folders are links, so they can also have things from your other packs. Remove what this pack "
                + "doesn't need, from \"files\" and from \"downloads\" in blueprint.json.";

        public virtual string IsReally(string path, string target) => $"{path} is really {target}";

        public virtual string DownloadedFromModrinth => "Downloaded from Modrinth";
        public virtual string CopiedIntoFiles => "Copied into \"files\"";
        public virtual string LeftOut => "Left out";

        public virtual string LeftOutAdvice =>
            "If the pack needs one of these after all, copy it to \"files\" yourself.";

        public virtual string FolderWithFiles(string folder, int count) =>
            $"{folder} ({count} {(count == 1 ? "file" : "files")})";

        // Why a file was left out, or has to be checked. Each comes after the name of the file and a colon.

        public virtual string WorldsAndBackups => "worlds and backups";
        public virtual string ScreenshotsAndRecordings => "screenshots and recordings";
        public virtual string Logs => "logs";
        public virtual string MinecraftFiles => "Minecraft's own files";
        public virtual string MadeAgain => "made again by the game or its mods";
        public virtual string SaysWhoPlays => "says who plays, or where";
        public virtual string OfTheLauncher => "belongs to the launcher";
        public virtual string OfTheSystem => "made by the system";
        public virtual string OfGit => "made for git";
        public virtual string ModSwitchedOff => "a mod that is switched off";
        public virtual string LinkToNothing => "a link to something that is gone";
        public virtual string LinkInACircle => "a link to a folder that it is in itself";
        public virtual string HasPlayerName => "has a player's name";
        public virtual string HasPlayerNameInside => "has a player's name in it";
        public virtual string HasMinecraftCode => "has Minecraft's own code";
        public virtual string TooLargeToLookInside => "too large for lunch to look inside";
        public virtual string PasswordOrKey => "a password or key";
        public virtual string ServerAddress => "the address of a server";
        public virtual string WindowsUserFolder => "a folder of a Windows user";

        /// <param name="what">One of the last three above.</param>
        public virtual string OnLine(string what, int line) => $"{what} (line {line})";

        public virtual string OnLines(string what, string lines) => $"{what} (lines {lines})";
    }
}
