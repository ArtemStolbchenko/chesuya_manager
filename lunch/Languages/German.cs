namespace lunch.Languages
{
    internal sealed class German : Texts
    {
        public override string Code => "de";
        public override string LanguageName => "Deutsch";
        public override string AppName => "lunch";

        // The window

        public override string LanguageLabel => "Sprache";
        public override string Username => "Spielername";
        public override string UsernameHint => "Gib einen Namen ein, um zu spielen";
        public override string MakeABlueprint => "Bauplan erstellen";
        public override string WhatLunchDid => "Was lunch getan hat";
        public override string Close => "Schließen";

        // The list of blueprints

        public override string Blueprints => "Baupläne";
        public override string LookAgain => "Neu suchen";
        public override string UseGitHub => "GitHub verwenden";
        public override string ChooseFolder => "Ordner wählen";
        public override string ChooseBlueprintFolder => "Wähle den Ordner mit deinen Bauplänen";
        public override string Install => "Installieren";
        public override string Update => "Aktualisieren";
        public override string Repair => "Reparieren";
        public override string Play => "Spielen";
        public override string PlayAnyway => "Trotzdem spielen";
        public override string Playing => "Läuft gerade";
        public override string LookingForBlueprints => "Baupläne werden gesucht...";
        public override string LookingForChanges => "Änderungen werden gesucht...";
        public override string Installing => "Wird installiert...";
        public override string Updating => "Wird aktualisiert...";
        public override string Repairing => "Wird repariert...";

        public override string InstallingFiles(int finished, int total) =>
            $"Wird installiert, {finished} von {total} Dateien geladen";

        public override string UpdatingFiles(int finished, int total) =>
            $"Wird aktualisiert, {finished} von {total} Dateien geladen";

        public override string RepairingFiles(int finished, int total) =>
            $"Wird repariert, {finished} von {total} Dateien geladen";

        public override string GettingMinecraft(int finished, int total) =>
            $"Minecraft wird geholt, {finished} von {total} Dateien bereit";

        public override string UpdateNote(string change) =>
            $"Das Update wechselt {change}. Deine Welten werden vorher an einen sicheren Ort kopiert.";

        public override string ModsDamaged =>
            $"Einige Mods oder Pakete fehlen oder sind beschädigt. „{Repair}“ bringt genau dieselben zurück.";

        public override string GameDamaged =>
            $"Einige Dateien des Spiels fehlen oder sind beschädigt. „{Repair}“ bringt dieselben Versionen zurück.";

        public override string NoBlueprintsInRepo(string repo, string folderName) =>
            $"In {repo} gibt es noch keine Baupläne. Sie erscheinen hier, sobald der Besitzer einen Ordner namens "
                + $"„{folderName}“ anlegt, mit einem Ordner für jeden Bauplan.";

        public override string NoBlueprintsInFolder(string folder, string folderName) =>
            $"In „{folder}“ gibt es keine Baupläne. Wähle einen Ordner, der einen Ordner namens „{folderName}“ "
                + "enthält, mit einem Ordner für jeden Bauplan.";

        // Usernames

        public override string UsernameLetters =>
            "Ein Spielername darf nur die Buchstaben A bis Z, Ziffern und Unterstriche enthalten.";

        public override string UsernameTooShort(int min) => $"Ein Spielername braucht mindestens {min} Zeichen.";

        public override string UsernameTooLong(int max) => $"Ein Spielername darf höchstens {max} Zeichen haben.";

        // The event log

        public override string LunchStarted => "lunch wurde gestartet.";

        public override string LunchCrashed(string details) =>
            "lunch musste wegen eines Fehlers in lunch selbst schließen. "
                + $"Starte es neu und schick diese Meldung an jemanden, der helfen kann:\n{details}";

        public override string CopyAll => "Alles kopieren";
        public override string Copied => "Kopiert";
        public override string Details => "Details";
        public override string Dismiss => "Ausblenden";
        public override string Info => "Info";
        public override string Warning => "Warnung";
        public override string Problem => "Problem";

        public override string AndMore(int count) => $"und {count} weitere";

        public override string AboutPack(string pack) => $"Modpack: {pack}";

        public override string AboutFile(string file) => $"Datei: {file}";

        public override string AboutPackAndFile(string pack, string file) => $"Modpack: {pack}, Datei: {file}";

        public override string EntryDamaged =>
            "Dieser Eintrag des Protokolls ist beschädigt und kann nicht angezeigt werden.";

        public override string LogNotRead(string reason) =>
            "Das Protokoll kann nicht geöffnet oder gespeichert werden. Ältere Einträge können nicht angezeigt "
                + "werden, und neue sind nach einem Neustart vielleicht weg, aber lunch läuft weiter. Prüfe, ob "
                + $"die Festplatte voll ist und ob lunch diese Datei benutzen darf. Grund: {reason}";

        public override string LogNotSaved(string reason) =>
            "Das Protokoll kann nicht geöffnet oder gespeichert werden. Was jetzt passiert, ist nach einem "
                + "Neustart vielleicht weg, aber lunch läuft weiter. Prüfe, ob die Festplatte voll ist und ob "
                + $"lunch diese Datei benutzen darf. Grund: {reason}";

        public override string LogNotCopied(string reason) =>
            $"Das Protokoll konnte nicht kopiert werden. Versuche es noch einmal. Grund: {reason}";

        public override string NoClipboard => "Die Zwischenablage ist nicht verfügbar.";

        // The settings

        public override string SettingsNotOpened(string reason) =>
            "Die Einstellungen können nicht geöffnet werden, deshalb startet lunch ohne sie. Schließe andere "
                + $"Programme, die diese Datei vielleicht benutzen, und starte lunch neu. Grund: {reason}";

        public override string SettingsDamaged(string keptAs, string reason) =>
            "Die Einstellungen sind beschädigt, deshalb startet lunch ohne sie. Gib deinen Spielernamen noch "
                + $"einmal ein. Die beschädigte Datei wurde als {keptAs} aufgehoben. Grund: {reason}";

        public override string SettingsDamagedAndNotRenamed(string renaming, string reason) =>
            "Die Einstellungen sind beschädigt, deshalb startet lunch ohne sie. Gib deinen Spielernamen noch "
                + $"einmal ein. Die beschädigte Datei konnte nicht umbenannt werden: {renaming} Grund: {reason}";

        public override string SettingsNotSaved(string reason) =>
            "Die Einstellungen können nicht gespeichert werden. lunch benutzt sie, bis es geschlossen wird, und "
                + "versucht es bei der nächsten Änderung noch einmal. Prüfe, ob die Festplatte voll ist und ob "
                + $"lunch diese Datei benutzen darf. Grund: {reason}";

        // Where blueprints come from

        public override string FolderNotFound(string folder) =>
            $"Der Ordner „{folder}“ wurde nicht gefunden. Wenn er auf einem anderen Laufwerk liegt, schließe es "
                + "an und suche neu. Sonst wähle den Ordner noch einmal.";

        public override string FolderNotRead(string folder, string reason) =>
            $"Der Ordner „{folder}“ kann nicht gelesen werden. Prüfe, ob lunch ihn öffnen darf, und suche neu. "
                + $"Grund: {reason}";

        public override string BlueprintsFetched(string address) =>
            $"Die neuesten Baupläne wurden von {address} geholt.";

        public override string BlueprintsNotFetched(string address, string reason) =>
            $"Die Baupläne können nicht von {address} geholt werden. {reason} Suche später neu, oder wähle einen "
                + "Ordner mit Bauplänen.";

        public override string ChangesNotFound(string reason, string age) =>
            $"lunch konnte nicht nach Änderungen suchen. {reason} Diese Baupläne wurden zuletzt {age} geprüft.";

        public override string LessThanAnHourAgo => "vor weniger als einer Stunde";
        public override string AnHourAgo => "vor einer Stunde";
        public override string ADayAgo => "vor einem Tag";

        public override string HoursAgo(int count) => $"vor {count} Stunden";

        public override string DaysAgo(int count) => $"vor {count} Tagen";

        public override string CopyReplaced(string address) =>
            $"Die Kopie von {address} auf diesem PC war beschädigt oder verändert, deshalb ersetzt lunch sie "
                + "durch eine frische. Deine installierten Modpacks sind nicht betroffen.";

        public override string OtherWindowIsLooking(string reason) =>
            $"Vielleicht macht das gerade ein anderes Fenster von lunch. Grund: {reason}";

        // What is wrong with a blueprint, or with another file that has fields

        public override string BlueprintUnusable(string id, string problem) =>
            $"Der Bauplan „{id}“ kann nicht benutzt werden: {problem}";

        public override string FilesNotRead(string reason) => $"die Dateien können nicht gelesen werden. {reason}";

        public override string FileMissing(string file) => $"{file} fehlt.";

        public override string NotJson(string file, long line) => $"{file} ist kein gültiges JSON (Zeile {line}).";

        public override string TextDamaged(string file) => $"{file} enthält beschädigten Text.";

        public override string NeedsNewerLunch => "dafür ist eine neuere Version von lunch nötig.";

        public override string ItemIsLink(string path) =>
            $"„{path}“ ist eine Verknüpfung. Nur normale Dateien und Ordner sind erlaubt.";

        public override string DownloadAlsoBundled(string field, string path, string folder) =>
            $"„{field}“ ist „{path}“, und das gibt es auch in „{folder}“.";

        public override string NotAnObject => "die Datei muss ein JSON-Objekt enthalten.";
        public override string FileIsEmpty => "Die Datei ist leer.";
        public override string SettingsAreEmpty => "In der Datei stehen keine Einstellungen.";

        public override string FieldInvalid(string field, string problem) => $"„{field}“ {problem}.";

        public override string MustBeObject => "muss ein JSON-Objekt sein";
        public override string UnknownField => "ist kein bekanntes Feld";
        public override string WrittenTwice => "kommt zweimal vor";
        public override string IsMissing => "fehlt";
        public override string CannotBeEmpty => "darf nicht leer sein";
        public override string MustBeInsidePack => "muss ein Ort im Modpack sein, zum Beispiel „mods/my-mod.jar“";
        public override string NotAFolderName => "kann nicht als Ordnername benutzt werden";
        public override string MustBeHttps => "muss eine https-Adresse sein";
        public override string MustBeSha1 => "muss aus 40 Zeichen bestehen, nur 0-9 und a-f";
        public override string MustBeText => "muss Text sein";
        public override string MustBeWholeNumber => "muss eine ganze Zahl sein";
        public override string MustBeList => "muss eine Liste sein";
        public override string MustBeTexts => "muss Text oder eine Liste von Texten sein";
        public override string MustListAPlace => "muss mindestens eine Quelle nennen";
        public override string MustBeExactVersion => "muss eine genaue Version sein, nicht „latest“";
        public override string MustBeAboveZero => "muss größer als 0 sein";
        public override string MustAllowOrDisallow => "muss „allow“ oder „disallow“ sein";
        public override string NewerKindOfInstaller => "ist von einer neueren Art, als diese Version von lunch kennt";
        public override string UnknownWindows => "ist eine Windows-Version, die lunch nicht kennt";

        public override string MustBe(int value) => $"muss {value} sein";

        public override string PathUsedTwice(string path) =>
            $"ist „{path}“, und das benutzt schon ein anderer Download";

        public override string NotUsedOnWindows(string value) => $"ist „{value}“, und das gibt es unter Windows nicht";

        // Internet

        public override string NoInternet => "Es gibt kein Internet.";
        public override string ServerSilent => "Der Server hat nicht rechtzeitig geantwortet.";
        public override string RepoNotFound => "Das Repo existiert nicht, oder nicht jeder darf es lesen.";
        public override string NoLogin => "lunch meldet sich nie an.";

        public override string ServerNotReached(string reason) => $"Der Server ist nicht erreichbar. {reason}";

        public override string FileGone(string status) =>
            $"Die Datei ist nicht mehr da. Der Server hat „{status}“ geantwortet.";

        public override string ServerAnswered(string status) => $"Der Server hat „{status}“ geantwortet.";

        public override string RepoNotReached(string reason) => $"Das Repo ist nicht erreichbar. Grund: {reason}.";

        public override string CopyDamaged(string reason) => $"Die Kopie auf diesem PC ist beschädigt. {reason}";

        // Downloads

        public override string PlaceUnknown =>
            "Übersprungen, weil diese Version von lunch diese Art von Quelle nicht kennt. Eine neuere vielleicht "
                + "schon.";

        public override string PlaceNotTried => "Nicht versucht, weil es kein Internet gibt.";

        public override string WrongFile =>
            "Dort liegt eine andere Datei als die, mit der dieser Bauplan erstellt wurde.";

        public override string NearbyCopyDamaged => "Diese Kopie ist beschädigt oder wurde gerade verändert.";

        public override string CutOffByServer =>
            "Der Download wurde unterbrochen. Der Server hat nichts mehr gesendet oder war viel zu langsam.";

        public override string CutOff(string reason) => $"Der Download wurde unterbrochen. {reason}";

        public override string DownloadedElsewhere(string name, string place, string failures) =>
            $"{name} wurde von {place} geladen, weil das hier nicht geklappt hat:\n{failures}";

        public override string NoGoodCopy(string name) =>
            $"{name} kam mit dem Bauplan und kann nicht heruntergeladen werden, und auf diesem PC gibt es keine "
                + "gute Kopie davon. Wenn sich der Bauplan geändert hat, aktualisiere stattdessen das Modpack.";

        public override string NotDownloadedOffline(string name, string failures) =>
            $"{name} kann nicht heruntergeladen werden, weil es kein Internet gibt. Stell eine Verbindung her und "
                + $"versuche es noch einmal. Das wurde versucht:\n{failures}";

        public override string NotDownloaded(string name, string failures) =>
            $"{name} kann von keiner Quelle heruntergeladen werden. Versuche es später noch einmal, oder bitte "
                + $"den Autor des Bauplans um Hilfe. Das wurde versucht:\n{failures}";

        public override string AlreadyExists(string path) => $"„{path}“ gibt es schon.";

        public override string NearbyNotRead(string files) =>
            "Einige Dateien auf diesem PC konnten nicht gelesen werden, deshalb lädt lunch vielleicht Dinge "
                + "herunter, die schon da sind. Wenn dich das stört, schließe andere Launcher und versuche es noch "
                + $"einmal. Das konnte nicht gelesen werden:\n{files}";

        // The names of Minecraft's files, for the messages about downloads

        public override string MojangVersionFile => "Mojangs Versionsdatei";
        public override string MojangJavaList => "Mojangs Liste der Java-Dateien";
        public override string MojangAssetList => "Mojangs Liste der Spielinhalte";
        public override string MojangVersionList => "Mojangs Liste der Versionen";
        public override string MojangNames => "Mojangs Namensliste";
        public override string MinecraftAssetList => "Minecrafts Liste der Spielinhalte";
        public override string NeoForgeInstaller => "Der Installer von NeoForge";
        public override string LoaderInstaller => "Der Installer des Loaders";

        public override string VersionFileFor(string version) => $"Mojangs Versionsdatei für Minecraft {version}";

        public override string InstallerOf(string loader, string version) => $"Der Installer von {loader} {version}";

        public override string LibraryFile(string path) => $"Die Bibliothek {path}";

        public override string AssetFile(string path) => $"Der Spielinhalt {path}";

        public override string JavaFile(string path) => $"Die Java-Datei {path}";

        public override string LoaderFile(string path) => $"Die Loader-Datei {path}";

        public override string InstallerStep(string step) => $"Der Schritt „{step}“ des Loader-Installers";

        // Minecraft and its loaders

        public override string LoaderUnknown(string type) =>
            $"Das Modpack braucht einen Loader namens „{type}“, den diese Version von lunch nicht kennt. Hol dir "
                + "ein neueres lunch und versuche es noch einmal.";

        public override string LoaderNotInstallable(string type) =>
            $"Diese Version von lunch kann den Loader „{type}“ nicht installieren. Hol dir ein neueres lunch und "
                + "versuche es noch einmal.";

        public override string NeoForgeOnlyFor(string supported, string wanted) =>
            $"Diese Version von lunch kann NeoForge nur für Minecraft {supported} installieren, und das Modpack "
                + $"benutzt {wanted}. Hol dir ein neueres lunch und versuche es noch einmal.";

        public override string GameFileChanged(string path) =>
            $"Eine nötige Datei fehlt oder wurde verändert: „{path}“.";

        public override string WrongVersionFile(string wanted, string found) =>
            $"Im Bauplan steht Minecraft {wanted}, aber die Versionsdatei ist für {found}. Bitte den Autor des "
                + "Bauplans, das zu korrigieren.";

        public override string WrongInstaller(string version) =>
            $"Im Bauplan steht NeoForge {version}, aber der Installer ist für etwas anderes. Bitte den Autor des "
                + "Bauplans, das zu korrigieren.";

        public override string JavaUnknown(string version, string java) =>
            $"Minecraft {version} braucht ein Java namens „{java}“, das diese Version von lunch nicht kennt. Hol "
                + "dir ein neueres lunch und versuche es noch einmal.";

        public override string ReplacedDamaged(string name) =>
            $"{name} war beschädigt oder verändert und wurde durch die richtige Datei ersetzt.";

        public override string GameFileUnusable(string name, string reason) =>
            $"{name} kann nicht benutzt werden. Bitte den Autor des Bauplans, die Versionen zu prüfen, oder hol "
                + $"dir ein neueres lunch. Grund: {reason}";

        public override string InstallerDamaged(string name, string reason) =>
            $"{name} ist beschädigt. Bitte den Autor des Bauplans, das zu korrigieren. Grund: {reason}";

        public override string LoaderAdvice =>
            "Versuche es noch einmal. Wenn es immer wieder scheitert, blockiert es vielleicht ein Virenscanner, "
                + "oder der Autor des Bauplans muss eine andere Version des Loaders wählen.";

        public override string InstallerDidNotMake(string file) =>
            $"Der Installer des Loaders hat „{file}“ nicht erstellt. {LoaderAdvice}";

        public override string MadeWrongFile(string maker, string file) =>
            $"{maker} hat nicht das richtige „{file}“ erstellt. {LoaderAdvice}";

        public override string LoaderJavaRefused(string reason) =>
            "Der Loader kann nicht installiert werden, weil Windows sein Java nicht starten wollte. "
                + $"{LoaderAdvice} Grund: {reason}";

        public override string LoaderStepFailed(string step, int code, string lastWords) =>
            $"Der Loader kann nicht installiert werden, weil sein Schritt „{step}“ gescheitert ist (Code {code}). "
                + $"{LoaderAdvice} Seine letzten Worte: {lastWords}";

        public override string ToolTooSlow(double minutes) =>
            $"Es wurde angehalten, weil es länger als {minutes} Minuten gedauert hat.";

        public override string NotAProgram(string file) =>
            $"Der Installer des Loaders benutzt „{file}“, und das ist kein Programm. Bitte den Autor des "
                + "Bauplans, eine andere Version des Loaders zu wählen.";

        public override string MissingInside(string name) => $"„{name}“ fehlt darin.";

        public override string InstallerForOther(string found, string wanted) =>
            $"das ist für Minecraft {found}, und das Modpack benutzt {wanted}.";

        public override string StepDownloads(string step) =>
            $"der Schritt „{step}“ lädt etwas auf eine Weise herunter, die diese Version von lunch nicht kennt.";

        public override string StepUnknown(string step) =>
            $"der Schritt „{step}“ ist von einer Art, die diese Version von lunch nicht kennt.";

        public override string NoListOfNames => "dafür ist Mojangs Namensliste nötig, und dieses Minecraft hat keine.";

        public override string AsksForUnknown(string name) =>
            $"es verlangt „{name}“, und das kennt diese Version von lunch nicht.";

        public override string GameAsksForUnknown(string name) =>
            $"Es verlangt „{name}“, und das kennt diese Version von lunch nicht. Hol dir ein neueres lunch und "
                + "versuche es noch einmal.";

        public override string NotALibrary(string name) => $"„{name}“ ist kein Name einer Bibliothek.";

        public override string NotAFileName(string name) => $"„{name}“ kann nicht als Dateiname benutzt werden.";

        public override string MinecraftTooOld =>
            "dieses Minecraft ist älter als 1.19, und das kann lunch noch nicht starten.";

        public override string TwoFilesFor(string path) => $"für „{path}“ sind zwei verschiedene Dateien aufgeführt.";

        public override string MinecraftUnknown(string version) =>
            $"Mojang kennt kein Minecraft {version}. Korrigiere die Version und versuche es noch einmal.";

        public override string InstallerNotFound(string loader, string version, string minecraft, string address, string reason) =>
            $"Der Installer von {loader} {version} für Minecraft {minecraft} wurde nicht gefunden. Prüfe die "
                + $"Version und versuche es noch einmal. Die Adresse wäre {address}. Grund: {reason}";

        public override string NoUsableHash(string loader, string version) =>
            $"Der Server von {loader} hat keinen brauchbaren Hash für Version {version} geliefert. Versuche es "
                + "später noch einmal.";

        // Installing

        public override string PacksNotRead(string reason) =>
            "Die installierten Modpacks können nicht gelesen werden. Prüfe, ob lunch ihren Ordner öffnen darf, "
                + $"und starte lunch neu. Grund: {reason}";

        public override string PackUnusable(string reason) =>
            "Dieses Modpack kann nicht benutzt werden, weil seine Dateiliste fehlt oder beschädigt ist. In "
                + $"seinem Ordner wurde nichts verändert, die Welten sind also noch da. Grund: {reason}";

        public override string PackWithoutMinecraft(string folder) =>
            "Dieses Modpack kann nicht gespielt werden, weil ein älteres lunch es ohne Minecraft installiert "
                + $"hat. Verschiebe seinen Ordner „{folder}“ woandershin, drücke „{LookAgain}“ und installiere es "
                + "neu. Die Welten bleiben im verschobenen Ordner, unter „game\\saves“.";

        public override string PackWithoutLoader(string loader, string folder) =>
            $"Dieses Modpack kann nicht gespielt werden, weil ein älteres lunch es ohne seinen Loader, {loader}, "
                + $"installiert hat. Verschiebe seinen Ordner „{folder}“ woandershin, drücke „{LookAgain}“ und "
                + "installiere es neu. Die Welten bleiben im verschobenen Ordner, unter „game\\saves“.";

        public override string Installed(string name) => $"{name} wurde installiert.";

        public override string NotInstalled(string name, string reason) => $"{name} wurde nicht installiert. {reason}";

        public override string FilesNotSaved(string reason) =>
            "Die Dateien können nicht gespeichert werden. Prüfe, ob die Festplatte voll ist und ob lunch seinen "
                + $"eigenen Ordner benutzen darf, und versuche es noch einmal. Grund: {reason}";

        public override string AlreadyInstalled => "Es ist schon installiert.";

        public override string PlaceIsTaken =>
            "Da, wo es hin soll, ist schon etwas anderes. Verschiebe das woandershin und versuche es noch "
                + "einmal. Falls es früher ein Modpack war, sind vielleicht noch Welten darin.";

        public override string BlueprintFileIsLink =>
            "Eine der Dateien des Bauplans ist eine Verknüpfung, und nur normale Dateien und Ordner sind "
                + "erlaubt. Bitte den Autor des Bauplans, sie zu ersetzen.";

        public override string FileUsedAsFolder(string file, string path) =>
            $"Der Bauplan hat eine Datei „{file}“ und braucht auch einen Ordner mit diesem Namen für „{path}“. "
                + "Bitte den Autor des Bauplans, eines davon umzubenennen.";

        public override string BlueprintFileNotRead(string reason) =>
            "Eine der Dateien des Bauplans kann nicht gelesen werden. Prüfe, ob sie noch da ist und nicht in "
                + $"einem anderen Programm offen ist, und versuche es noch einmal. Grund: {reason}";

        public override string UnfinishedCleanedUp =>
            "Eine Installation oder ein Update, das letztes Mal nicht fertig wurde, wurde aufgeräumt.";

        public override string LeftoversStay(string reason) =>
            "Reste einer Installation oder eines Updates konnten nicht aufgeräumt werden. Sie brauchen nur "
                + $"Platz, und lunch versucht es beim nächsten Start noch einmal. Grund: {reason}";

        // Updating and repairing

        public override string BlueprintGone =>
            "Der Bauplan ist nicht mehr da. Prüfe, ob der Ordner oder das Laufwerk verbunden ist, und suche dann neu.";

        public override string UpdateNotChecked(string name, string reason) =>
            $"lunch konnte nicht prüfen, ob es ein Update für {name} gibt, weil die Dateien des Bauplans nicht "
                + $"gelesen werden können. Drücke „{LookAgain}“, um es noch einmal zu versuchen. Grund: {reason}";

        public override string NotUpdatedInUse(string name, string reason) =>
            $"{name} wurde nicht aktualisiert, weil der Ordner nicht benutzt werden kann. Prüfe, ob es gerade "
                + "gespielt oder in einem anderen Fenster von lunch geändert wird, und versuche es noch einmal. "
                + $"Grund: {reason}";

        public override string NotRepairedInUse(string name, string reason) =>
            $"{name} wurde nicht repariert, weil der Ordner nicht benutzt werden kann. Prüfe, ob es gerade "
                + "gespielt oder in einem anderen Fenster von lunch geändert wird, und versuche es noch einmal. "
                + $"Grund: {reason}";

        public override string NotUpdated(string name, string reason) => $"{name} wurde nicht aktualisiert. {reason}";

        public override string NotRepaired(string name, string reason) => $"{name} wurde nicht repariert. {reason}";

        public override string NotUpdatedAndUnchanged(string name, string reason) =>
            $"{name} wurde nicht aktualisiert und ist noch so, wie es war. {reason}";

        public override string NotRepairedAndUnchanged(string name, string reason) =>
            $"{name} wurde nicht repariert und ist noch so, wie es war. {reason}";

        public override string VersionChange(string before, string after) => $"von {before} zu {after}";

        public override string MinecraftWithout(string version) => $"Minecraft {version} ohne Loader";

        public override string MinecraftWith(string version, string loader, string loaderVersion) =>
            $"Minecraft {version} mit {loader} {loaderVersion}";

        public override string EditionChange(string version) => $"von einer Ausgabe von {version} zu einer anderen";

        public override string FolderIsLink(string target) =>
            $"Einer der Ordner des Modpacks ist eine Verknüpfung zu „{target}“, und lunch ändert keine Dateien "
                + "außerhalb des Modpacks. Ersetze die Verknüpfung durch einen normalen Ordner und versuche es "
                + "noch einmal.";

        public override string ListOfChangesEmpty => "Die Liste der Änderungen ist leer.";

        public override string PutBack =>
            "Das letzte Update oder die letzte Reparatur dieses Modpacks wurde unterbrochen, deshalb hat lunch "
                + "alles in den alten Zustand zurückversetzt. Du kannst es noch einmal versuchen.";

        public override string Stuck(string reason) =>
            "Ein Update oder eine Reparatur dieses Modpacks ist auf halbem Weg stehen geblieben, und lunch kann "
                + "die alten Dateien noch nicht zurücklegen. Sie sind sicher im Ordner „update“ im Ordner des "
                + $"Modpacks, also lösche den nicht. Behebe den Grund unten und drücke „{LookAgain}“. Grund: "
                + $"{reason}";

        public override string Updated(string name) => $"{name} wurde aktualisiert.";

        public override string WentTo(string change) => $"Gewechselt wurde {change}.";

        public override string UpdatedFiles(int added, int replaced, int removed) =>
            $"Dateien hinzugefügt: {added}, ersetzt: {replaced}, entfernt: {removed}.";

        public override string SettingsKept(int count, string files) =>
            $"{(count == 1 ? "Eine Einstellungsdatei, die auf diesem PC geändert wurde, wurde" : $"{count} Einstellungsdateien, die auf diesem PC geändert wurden, wurden")} "
                + $"behalten: {files}.";

        public override string WorldsCopied =>
            "Kopien der Welten von vorher liegen im Ordner „backups“ des Modpacks. lunch löscht sie nie, mach "
                + "das also selbst, wenn du sie nicht mehr brauchst.";

        public override string YoursKeptAfterRemoval(string path) =>
            $"{path} ist nicht mehr im Bauplan, aber deine eigene Datei wurde behalten.";

        public override string ChangedKeptAfterRemoval(string path) =>
            $"{path} ist nicht mehr im Bauplan, wurde aber behalten, weil die Datei auf diesem PC geändert wurde. "
                + "Lösche sie, wenn du sie nicht brauchst.";

        public override string YoursKeptOverNewer(string path) =>
            $"Der Bauplan hat eine neue Version von {path}, aber deine wurde behalten, weil es nicht die ist, die "
                + "lunch installiert hat. Um die Version des Bauplans zu bekommen, lösche deine vor dem nächsten "
                + "Update.";

        public override string YoursInTheWay(string path) =>
            $"Der Bauplan enthält jetzt {path}, aber du hattest dort schon etwas Eigenes. Deins wurde behalten, "
                + "deshalb läuft das Modpack vielleicht nicht so wie im Bauplan.";

        public override string FileChangedMeanwhile =>
            "Eine der Dateien des Modpacks wurde während des Updates geändert. Schließe Minecraft, falls es "
                + "läuft, und versuche es noch einmal.";

        public override string PackFileInUse(string reason) =>
            "Eine der Dateien des Modpacks kann nicht geändert werden. Schließe Minecraft und andere Programme, "
                + $"die den Ordner des Modpacks benutzen, und versuche es noch einmal. Grund: {reason}";

        public override string NothingToRepair(string name) =>
            $"Bei {name} gibt es nichts zu reparieren. Alle Dateien sind da.";

        public override string Repaired(string name, int count) =>
            $"{name} wurde repariert, mit denselben Versionen wie vorher. Dateien, die fehlten oder beschädigt "
                + $"waren: {count}.";

        public override string WorldsNotCopied(string reason) =>
            "Das Update ändert die Version von Minecraft oder dem Loader, und lunch konnte vorher keine Kopie "
                + "der Welten machen. Prüfe, ob die Festplatte voll ist und ob ein anderes Programm die Welten "
                + $"benutzt, und versuche es noch einmal. Grund: {reason}";

        // Playing

        public override string StillRunning =>
            "Das Spiel läuft noch. Schließe es, oder jedes Programm, in dem das Protokoll des Spiels offen ist, "
                + "und versuche es noch einmal.";

        public override string PackInUse(string reason) =>
            "Das Modpack wurde nicht gestartet, weil sein Ordner nicht benutzt werden kann. Prüfe, ob es gerade "
                + "gespielt oder in einem anderen Fenster von lunch geändert wird, und versuche es noch einmal. "
                + $"Grund: {reason}";

        public override string NotStarted(string name, string reason) => $"{name} wurde nicht gestartet. {reason}";

        public override string NotStartedReinstall(string name, string reason) =>
            $"{name} wurde nicht gestartet. {reason} Wenn das immer wieder passiert, verschiebe den Ordner des "
                + $"Modpacks woandershin, drücke „{LookAgain}“ und installiere es neu. Die Welten bleiben im "
                + "verschobenen Ordner, unter „game\\saves“.";

        public override string Started(string name) => $"{name} wurde gestartet.";

        public override string Closed(string name) => $"{name} wurde geschlossen.";

        public override string JavaRefused(string name, string reason) =>
            $"{name} wurde nicht gestartet, weil Windows das nötige Java nicht starten wollte. Vielleicht "
                + $"blockiert es ein Virenscanner. Grund: {reason}";

        public override string NoProgramStarted => "Es wurde kein neues Programm gestartet.";

        public override string Crashed(string name, int code) =>
            $"{name} wurde mit einem Fehler beendet (Code {code}). Im Protokoll des Spiels steht, was passiert "
                + "ist. Sieh dir die letzten Zeilen an, oder schick es jemandem, der hilft.";

        public override string CrashedEarly(string name, int code) =>
            $"{name} wurde mit einem Fehler beendet (Code {code}), noch bevor das Spiel sein eigenes Protokoll "
                + "geschrieben hat. Starte den PC neu und versuche es noch einmal. Wenn das nicht hilft, braucht "
                + "das Modpack vielleicht mehr Arbeitsspeicher, als dieser PC frei hat.";

        public override string GameFolderMissing(string folder) => $"Der Spielordner fehlt: „{folder}“.";

        public override string NotStartedGameDamaged(string name, string files) =>
            $"{name} wurde nicht gestartet, weil einige Dateien fehlen oder beschädigt sind. Drücke „{Repair}“, "
                + "um genau dieselben zurückzuholen. Deine Welten, Einstellungen und eigenen Mods bleiben, wie sie "
                + $"sind. Das fehlt oder ist beschädigt:\n{files}";

        public override string NotStartedModsDamaged(string name, string files) =>
            $"{name} wurde nicht gestartet, weil einige Dateien fehlen oder beschädigt sind. Drücke „{Repair}“, "
                + "um genau dieselben zurückzuholen. Deine Welten, Einstellungen und eigenen Mods bleiben, wie sie "
                + $"sind. Wenn du sie absichtlich entfernt hast, drücke „{PlayAnyway}“. Das fehlt oder ist "
                + $"beschädigt:\n{files}";

        // The questions about a new blueprint

        public override string MakeIntro =>
            "Macht aus einem Spielordner, zum Beispiel einer XMCL-Instanz, einen Bauplan. Der Spielordner "
                + "bleibt, wie er ist, und nichts wird veröffentlicht.";

        public override string ChooseGameFolder => "Spielordner wählen";
        public override string GameFolder => "Spielordner";
        public override string PickGameFolder => "Wähle den Spielordner, in dem „mods“ und „config“ liegen";
        public override string Name => "Name";
        public override string FolderName => "Ordnername";

        public override string FolderNameTip =>
            "Ändere ihn nicht mehr, wenn Freunde das Modpack schon haben, sonst bekommen sie ein zweites.";

        public override string SuchAsVersion => "Zum Beispiel 1.20.1";
        public override string SuchAsLoader => "Zum Beispiel 47.1.106, oder leer für keins";
        public override string ChooseWhereToSave => "Speicherort wählen";
        public override string PickWhereToSave => "Wähle, wo der Bauplan gespeichert werden soll";
        public override string SaveItIn => "Speicherort, zum Beispiel deine Kopie des Bauplan-Repos";
        public override string NotMadeSeeNotice => "Er wurde nicht erstellt. Der Hinweis unten sagt, warum.";
        public override string MakeBlueprint => "Bauplan erstellen";
        public override string ChooseGameFolderFirst => "Wähle zuerst den Spielordner.";
        public override string TypeAName => "Gib einen Namen ein.";
        public override string TypeAFolderName => "Gib einen Ordnernamen ein.";
        public override string TypeAVersion => "Gib die Version von Minecraft ein, zum Beispiel 1.20.1.";
        public override string ChooseWhereToSaveIt => "Wähle, wo er gespeichert werden soll.";

        public override string Progress(string what, int finished, int total) => $"{what}: {finished} von {total}";

        public override string LookingUpVersions => "Versionen werden nachgeschlagen";
        public override string ReadingMods => "Mods und Pakete werden gelesen";
        public override string AskingModrinth => "Modrinth wird gefragt, welche Mods es hat";
        public override string CopyingFiles => "Die anderen Dateien werden kopiert";

        // Making a blueprint

        public override string NotAGameFolder(string path) =>
            $"„{path}“ sieht nicht wie ein Spielordner aus. Wähle den Ordner, in dem „mods“ und „config“ liegen.";

        public override string OtherLoader(string loader, string version) =>
            $"Dieser Spielordner benutzt {loader} {version}, und diese Version von lunch kann nur NeoForge "
                + "installieren. Wähle einen anderen Ordner.";

        public override string BlueprintNotMade(string name, string reason) =>
            $"Der Bauplan von {name} wurde nicht erstellt. {reason}";

        public override string MakingNeedsInternet =>
            "Es gibt kein Internet, und lunch braucht es, um die Versionen und Mods nachzuschlagen. Stell eine "
                + "Verbindung her und versuche es noch einmal.";

        public override string AddressNotFound(string reason) =>
            "Die offizielle Adresse von Minecraft oder NeoForge kann nicht nachgeschlagen werden. Versuche es "
                + $"später noch einmal. Grund: {reason}";

        public override string FileNotReadOrSaved(string reason) =>
            "Eine Datei kann nicht gelesen oder gespeichert werden. Schließe das Spiel und andere Programme, die "
                + $"sie benutzen, prüfe, ob die Festplatte voll ist, und versuche es noch einmal. Grund: {reason}";

        public override string FileNotReadOrCopied(string path, string reason) =>
            $"{path} kann nicht gelesen oder kopiert werden. Schließe das Spiel und andere Programme, die die "
                + $"Datei benutzen, prüfe, ob die Festplatte voll ist, und versuche es noch einmal. Grund: {reason}";

        public override string BadFolderName(string name) =>
            $"„{name}“ kann kein Ordnername sein. Benutze Buchstaben, Ziffern und Bindestriche.";

        public override string NotInsideGameFolder =>
            "Er kann nicht im Spielordner gespeichert werden, weil lunch den so lässt, wie er ist. Wähle einen "
                + "anderen Ordner zum Speichern.";

        public override string BlueprintExists(string path) =>
            $"In „{path}“ ist schon etwas. lunch ersetzt es nicht, weil du es vielleicht von Hand geändert hast. "
                + "Verschiebe oder lösche es zuerst, oder wähle einen anderen Ordnernamen.";

        public override string ModrinthSilent(string reason) =>
            "Modrinth kann nicht gefragt werden, welche Mods es hat. Versuche es später noch einmal. Grund: "
                + $"{reason}";

        public override string AnswerNotUnderstood(string reason) =>
            $"Die Antwort versteht diese Version von lunch nicht. {reason}";

        public override string MakingLeftoversStay(string reason) =>
            "Reste vom Erstellen eines Bauplans konnten nicht gelöscht werden. Lösche sie selbst, damit sie "
                + $"nicht aus Versehen veröffentlicht werden. Grund: {reason}";

        // What ended up where in a new blueprint

        public override string TryItNow =>
            "Die Liste der Baupläne zeigt jetzt diesen Ordner, du kannst das Modpack also installieren und "
                + $"ausprobieren. „{UseGitHub}“ führt zurück.";

        public override string CheckBeforePublishing => "Prüfe das, bevor du ihn veröffentlichst";
        public override string WhatEndedUpWhere => "Was wo gelandet ist";

        public override string CheckTheseThings(string folder, string name) =>
            $"Prüfe diese Dinge in „{folder}“, bevor du {name} veröffentlichst.";

        public override string MadeWithMemory(string name, string folder, string versions, int memory) =>
            $"{name} ist jetzt ein Bauplan in „{folder}“. Benutzt werden {versions} und {memory} MB "
                + "Arbeitsspeicher.";

        public override string MadeWithUsualMemory(string name, string folder, string versions, int memory) =>
            $"{name} ist jetzt ein Bauplan in „{folder}“. Benutzt werden {versions} und die bei lunch üblichen "
                + $"{memory} MB Arbeitsspeicher. Für eine andere Menge füge „memoryMb“ in blueprint.json ein.";

        public override string NotOnModrinth => "Nicht auf Modrinth";

        public override string NotOnModrinthAdvice =>
            "Vielleicht erlauben die Autoren nicht, sie weiterzugeben, und ein öffentliches Repo gibt sie an "
                + "alle weiter. Wenn du dir bei einer Datei nicht sicher bist, lösche sie aus „files“. Trage sie "
                + "dann in blueprint.json unter „downloads“ ein, mit ihrem sha1 und einer offiziellen Adresse, "
                + "oder lege Modrinths Datei derselben Mod in dein Spiel und erstelle den Bauplan noch einmal.";

        public override string TooLargeForGitHub => "Größer, als GitHub erlaubt";

        public override string TooLargeForGitHubAdvice =>
            "GitHub lehnt Dateien über 100 MB ab, das Veröffentlichen wird also scheitern. Lösche sie aus "
                + "„files“ und trage sie in blueprint.json unter „downloads“ ein, mit ihrem sha1 und einer Adresse.";

        public override string MaybePrivate => "Enthält vielleicht etwas Privates";

        public override string MaybePrivateAdvice =>
            "Öffne sie und entferne, was andere nicht sehen sollen. lunch findet nicht alles, sieh dir also auch "
                + "die anderen Einstellungen an.";

        public override string LeftOutForName => "Weggelassen wegen eines Spielernamens";

        public override string LeftOutForNameAdvice =>
            "Wenn das Modpack eine davon braucht, kopiere sie selbst nach „files“ und entferne den Namen.";

        public override string UnusualPlace => "An einem ungewöhnlichen Ort";

        public override string UnusualPlaceAdvice =>
            "lunch weiß nicht, wofür diese sind. Lösche sie aus „files“, wenn das Modpack sie nicht braucht.";

        public override string FromSharedFolder => "Aus einem geteilten Ordner";

        public override string FromSharedFolderAdvice =>
            "Diese Ordner sind Verknüpfungen, sie können also auch Dinge aus deinen anderen Modpacks enthalten. "
                + "Entferne, was dieses Modpack nicht braucht, aus „files“ und in blueprint.json aus „downloads“.";

        public override string IsReally(string path, string target) => $"{path} ist in Wirklichkeit {target}";

        public override string DownloadedFromModrinth => "Von Modrinth heruntergeladen";
        public override string CopiedIntoFiles => "Nach „files“ kopiert";
        public override string LeftOut => "Weggelassen";

        public override string LeftOutAdvice =>
            "Wenn das Modpack doch etwas davon braucht, kopiere es selbst nach „files“.";

        public override string FolderWithFiles(string folder, int count) =>
            $"{folder} ({count} {(count == 1 ? "Datei" : "Dateien")})";

        // Why a file was left out, or has to be checked. Each comes after the name of the file and a colon.

        public override string WorldsAndBackups => "Welten und Sicherungen";
        public override string ScreenshotsAndRecordings => "Screenshots und Aufnahmen";
        public override string Logs => "Protokolle";
        public override string MinecraftFiles => "Minecrafts eigene Dateien";
        public override string MadeAgain => "wird vom Spiel oder seinen Mods neu erstellt";
        public override string SaysWhoPlays => "verrät, wer spielt oder wo";
        public override string OfTheLauncher => "gehört zum Launcher";
        public override string OfTheSystem => "vom System erstellt";
        public override string OfGit => "für Git erstellt";
        public override string ModSwitchedOff => "eine ausgeschaltete Mod";
        public override string LinkToNothing => "eine Verknüpfung zu etwas, das nicht mehr da ist";
        public override string LinkInACircle => "eine Verknüpfung zu einem Ordner, in dem sie selbst liegt";
        public override string HasPlayerName => "enthält einen Spielernamen";
        public override string HasPlayerNameInside => "im Inhalt steht ein Spielername";
        public override string HasMinecraftCode => "enthält Minecrafts eigenen Code";
        public override string TooLargeToLookInside => "zu groß, um hineinzusehen";
        public override string PasswordOrKey => "ein Passwort oder Schlüssel";
        public override string ServerAddress => "die Adresse eines Servers";
        public override string WindowsUserFolder => "der Ordner eines Windows-Benutzers";

        public override string OnLine(string what, int line) => $"{what} (Zeile {line})";

        public override string OnLines(string what, string lines) => $"{what} (Zeilen {lines})";
    }
}
