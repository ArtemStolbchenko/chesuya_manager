namespace lunch.Languages
{
    internal sealed class Dutch : Texts
    {
        public override string Code => "nl";
        public override string LanguageName => "Nederlands";
        public override string AppName => "lunch";

        // The window

        public override string LanguageLabel => "Taal";
        public override string Username => "Spelersnaam";
        public override string UsernameHint => "Typ een spelersnaam om te spelen";
        public override string MakeABlueprint => "Blauwdruk maken";
        public override string WhatLunchDid => "Wat lunch deed";
        public override string Close => "Sluiten";

        // The list of blueprints

        public override string Blueprints => "Blauwdrukken";
        public override string LookAgain => "Opnieuw zoeken";
        public override string UseGitHub => "GitHub gebruiken";
        public override string ChooseFolder => "Map kiezen";
        public override string ChooseBlueprintFolder => "Kies de map waar je blauwdrukken in staan";
        public override string Install => "Installeren";
        public override string Update => "Bijwerken";
        public override string Repair => "Repareren";
        public override string Play => "Spelen";
        public override string PlayAnyway => "Toch spelen";
        public override string Playing => "Bezig met spelen";
        public override string LookingForBlueprints => "Blauwdrukken zoeken...";
        public override string LookingForChanges => "Wijzigingen zoeken...";
        public override string Installing => "Installeren...";
        public override string Updating => "Bijwerken...";
        public override string Repairing => "Repareren...";

        public override string InstallingFiles(int finished, int total) =>
            $"Installeren, {finished} van {total} bestanden gedownload";

        public override string UpdatingFiles(int finished, int total) =>
            $"Bijwerken, {finished} van {total} bestanden gedownload";

        public override string RepairingFiles(int finished, int total) =>
            $"Repareren, {finished} van {total} bestanden gedownload";

        public override string GettingMinecraft(int finished, int total) =>
            $"Minecraft ophalen, {finished} van {total} bestanden klaar";

        public override string UpdateNote(string change) =>
            $"De update gaat {change}. Je werelden worden eerst naar een veilige plek gekopieerd.";

        public override string ModsDamaged =>
            $"Sommige mods of pakketten ontbreken of zijn beschadigd. \"{Repair}\" zet precies dezelfde terug.";

        public override string GameDamaged =>
            $"Sommige bestanden van het spel ontbreken of zijn beschadigd. \"{Repair}\" zet dezelfde versies "
                + "terug.";

        public override string NoBlueprintsInRepo(string repo, string folderName) =>
            $"Er zijn nog geen blauwdrukken in {repo}. Ze verschijnen hier zodra de eigenaar een map met de naam "
                + $"\"{folderName}\" toevoegt, met een map voor elke blauwdruk.";

        public override string NoBlueprintsInFolder(string folder, string folderName) =>
            $"Er zijn geen blauwdrukken in \"{folder}\". Kies een map met daarin een map \"{folderName}\", met "
                + "een map voor elke blauwdruk.";

        // Usernames

        public override string UsernameLetters =>
            "Een spelersnaam mag alleen de letters A tot Z, cijfers en liggende streepjes bevatten.";

        public override string UsernameTooShort(int min) => $"Een spelersnaam heeft minstens {min} tekens nodig.";

        public override string UsernameTooLong(int max) => $"Een spelersnaam mag hoogstens {max} tekens hebben.";

        // The event log

        public override string LunchStarted => "lunch is gestart.";

        public override string LunchCrashed(string details) =>
            "lunch moest sluiten door een fout in lunch zelf. "
                + $"Start het opnieuw en stuur deze melding naar iemand die kan helpen:\n{details}";

        public override string CopyAll => "Alles kopiëren";
        public override string Copied => "Gekopieerd";
        public override string Details => "Details";
        public override string Dismiss => "Verbergen";
        public override string Info => "Info";
        public override string Warning => "Let op";
        public override string Problem => "Probleem";

        public override string AndMore(int count) => $"en nog {count}";

        public override string AboutPack(string pack) => $"Modpack: {pack}";

        public override string AboutFile(string file) => $"Bestand: {file}";

        public override string AboutPackAndFile(string pack, string file) => $"Modpack: {pack}, bestand: {file}";

        public override string EntryDamaged => "Deze regel van het logboek is beschadigd en kan niet worden getoond.";

        public override string LogNotRead(string reason) =>
            "Het logboek kan niet worden geopend of opgeslagen. Oudere gebeurtenissen kunnen niet worden "
                + "getoond, en nieuwe zijn na een herstart misschien weg, maar lunch werkt gewoon door. Controleer "
                + $"of de schijf niet vol is en of lunch dit bestand mag gebruiken. Reden: {reason}";

        public override string LogNotSaved(string reason) =>
            "Het logboek kan niet worden geopend of opgeslagen. Wat er nu gebeurt, is na een herstart misschien "
                + "weg, maar lunch werkt gewoon door. Controleer of de schijf niet vol is en of lunch dit bestand "
                + $"mag gebruiken. Reden: {reason}";

        public override string LogNotCopied(string reason) =>
            $"Het logboek kon niet worden gekopieerd. Probeer het opnieuw. Reden: {reason}";

        public override string NoClipboard => "Het klembord is niet beschikbaar.";

        // The settings

        public override string SettingsNotOpened(string reason) =>
            "De instellingen kunnen niet worden geopend, dus lunch start zonder. Sluit andere programma's die "
                + $"dit bestand misschien gebruiken en start lunch opnieuw. Reden: {reason}";

        public override string SettingsDamaged(string keptAs, string reason) =>
            "De instellingen zijn beschadigd, dus lunch start zonder. Vul je spelersnaam opnieuw in. Het "
                + $"beschadigde bestand is bewaard als {keptAs}. Reden: {reason}";

        public override string SettingsDamagedAndNotRenamed(string renaming, string reason) =>
            "De instellingen zijn beschadigd, dus lunch start zonder. Vul je spelersnaam opnieuw in. Het "
                + $"beschadigde bestand kon niet worden hernoemd: {renaming} Reden: {reason}";

        public override string SettingsNotSaved(string reason) =>
            "De instellingen kunnen niet worden opgeslagen. lunch gebruikt ze tot het wordt gesloten, en "
                + "probeert het bij de volgende wijziging opnieuw. Controleer of de schijf niet vol is en of lunch "
                + $"dit bestand mag gebruiken. Reden: {reason}";

        // Where blueprints come from

        public override string FolderNotFound(string folder) =>
            $"De map \"{folder}\" is niet gevonden. Staat die op een andere schijf, sluit die schijf dan aan en "
                + "zoek opnieuw. Kies anders de map opnieuw.";

        public override string FolderNotRead(string folder, string reason) =>
            $"De map \"{folder}\" kan niet worden gelezen. Controleer of lunch die mag openen en zoek opnieuw. "
                + $"Reden: {reason}";

        public override string BlueprintsFetched(string address) =>
            $"De nieuwste blauwdrukken zijn opgehaald van {address}.";

        public override string BlueprintsNotFetched(string address, string reason) =>
            $"De blauwdrukken kunnen niet worden opgehaald van {address}. {reason} Zoek later opnieuw, of kies "
                + "een map met blauwdrukken.";

        public override string ChangesNotFound(string reason, string age) =>
            $"lunch kon niet naar wijzigingen zoeken. {reason} Deze blauwdrukken zijn {age} voor het laatst "
                + "gecontroleerd.";

        public override string LessThanAnHourAgo => "minder dan een uur geleden";
        public override string AnHourAgo => "een uur geleden";
        public override string ADayAgo => "een dag geleden";

        public override string HoursAgo(int count) => $"{count} uur geleden";

        public override string DaysAgo(int count) => $"{count} dagen geleden";

        public override string CopyReplaced(string address) =>
            $"De kopie van {address} op deze pc was beschadigd of gewijzigd, dus lunch vervangt die door een "
                + "verse. Je geïnstalleerde modpacks blijven zoals ze zijn.";

        public override string OtherWindowIsLooking(string reason) =>
            $"Misschien is een ander venster van lunch daar nu mee bezig. Reden: {reason}";

        // What is wrong with a blueprint, or with another file that has fields

        public override string BlueprintUnusable(string id, string problem) =>
            $"Blauwdruk \"{id}\" kan niet worden gebruikt: {problem}";

        public override string FilesNotRead(string reason) => $"de bestanden kunnen niet worden gelezen. {reason}";

        public override string FileMissing(string file) => $"{file} ontbreekt.";

        public override string NotJson(string file, long line) => $"{file} is geen geldige JSON (regel {line}).";

        public override string TextDamaged(string file) => $"{file} bevat beschadigde tekst.";

        public override string NeedsNewerLunch => "er is een nieuwere versie van lunch voor nodig.";

        public override string ItemIsLink(string path) =>
            $"\"{path}\" is een koppeling. Alleen gewone bestanden en mappen zijn toegestaan.";

        public override string DownloadAlsoBundled(string field, string path, string folder) =>
            $"\"{field}\" is \"{path}\", en dat staat ook in \"{folder}\".";

        public override string NotAnObject => "het bestand moet een JSON-object bevatten.";
        public override string FileIsEmpty => "Het bestand is leeg.";
        public override string SettingsAreEmpty => "Er staan geen instellingen in het bestand.";

        public override string FieldInvalid(string field, string problem) => $"\"{field}\" {problem}.";

        public override string MustBeObject => "moet een JSON-object zijn";
        public override string UnknownField => "is geen bekend veld";
        public override string WrittenTwice => "staat er twee keer in";
        public override string IsMissing => "ontbreekt";
        public override string CannotBeEmpty => "mag niet leeg zijn";
        public override string MustBeInsidePack => "moet een plek in het modpack zijn, zoals \"mods/my-mod.jar\"";
        public override string NotAFolderName => "kan niet als mapnaam worden gebruikt";
        public override string MustBeHttps => "moet een https-adres zijn";
        public override string MustBeSha1 => "moet uit 40 tekens bestaan, alleen 0-9 en a-f";
        public override string MustBeText => "moet tekst zijn";
        public override string MustBeWholeNumber => "moet een geheel getal zijn";
        public override string MustBeList => "moet een lijst zijn";
        public override string MustBeTexts => "moet tekst of een lijst met teksten zijn";
        public override string MustListAPlace => "moet minstens één plek noemen";
        public override string MustBeExactVersion => "moet een exacte versie zijn, niet \"latest\"";
        public override string MustBeAboveZero => "moet hoger dan 0 zijn";
        public override string MustAllowOrDisallow => "moet \"allow\" of \"disallow\" zijn";
        public override string NewerKindOfInstaller => "is van een nieuwere soort dan deze versie van lunch kent";
        public override string UnknownWindows => "is een versie van Windows die lunch niet kent";

        public override string MustBe(int value) => $"moet {value} zijn";

        public override string PathUsedTwice(string path) => $"is \"{path}\", en dat gebruikt een andere download al";

        public override string NotUsedOnWindows(string value) =>
            $"is \"{value}\", en dat wordt op Windows niet gebruikt";

        // Internet

        public override string NoInternet => "Er is geen internet.";
        public override string ServerSilent => "De server antwoordde niet op tijd.";
        public override string RepoNotFound => "De repo bestaat niet, of niet iedereen mag die lezen.";
        public override string NoLogin => "lunch logt nooit in.";

        public override string ServerNotReached(string reason) => $"De server is niet bereikbaar. {reason}";

        public override string FileGone(string status) =>
            $"Het bestand is er niet meer. De server antwoordde \"{status}\".";

        public override string ServerAnswered(string status) => $"De server antwoordde \"{status}\".";

        public override string RepoNotReached(string reason) => $"De repo is niet bereikbaar. Reden: {reason}.";

        public override string CopyDamaged(string reason) => $"De kopie op deze pc is beschadigd. {reason}";

        // Downloads

        public override string PlaceUnknown =>
            "Overgeslagen, omdat deze versie van lunch dit soort plek niet kent. Een nieuwere misschien wel.";

        public override string PlaceNotTried => "Niet geprobeerd, omdat er geen internet is.";
        public override string WrongFile => "Er staat een ander bestand dan waarmee deze blauwdruk is gemaakt.";
        public override string NearbyCopyDamaged => "Deze kopie is beschadigd of net gewijzigd.";

        public override string CutOffByServer =>
            "De download werd afgebroken. De server stuurde niets meer, of was veel te traag.";

        public override string CutOff(string reason) => $"De download werd afgebroken. {reason}";

        public override string DownloadedElsewhere(string name, string place, string failures) =>
            $"{name} is gedownload van {place}, omdat dit niet werkte:\n{failures}";

        public override string NoGoodCopy(string name) =>
            $"{name} hoort bij de blauwdruk en kan niet worden gedownload, en er staat geen goede kopie van op "
                + "deze pc. Als de blauwdruk is gewijzigd, werk dan het modpack bij.";

        public override string NotDownloadedOffline(string name, string failures) =>
            $"{name} kan niet worden gedownload, omdat er geen internet is. Maak verbinding en probeer het "
                + $"opnieuw. Dit is geprobeerd:\n{failures}";

        public override string NotDownloaded(string name, string failures) =>
            $"{name} kan van geen enkele plek worden gedownload. Probeer het later opnieuw, of vraag de maker van "
                + $"de blauwdruk om hulp. Dit is geprobeerd:\n{failures}";

        public override string AlreadyExists(string path) => $"\"{path}\" bestaat al.";

        public override string NearbyNotRead(string files) =>
            "Sommige bestanden op deze pc konden niet worden gelezen, dus lunch downloadt misschien dingen die "
                + "er al zijn. Sluit andere launchers en probeer het opnieuw als dat uitmaakt. Dit kon niet worden "
                + $"gelezen:\n{files}";

        // The names of Minecraft's files, for the messages about downloads

        public override string MojangVersionFile => "Mojangs versiebestand";
        public override string MojangJavaList => "Mojangs lijst met Java-bestanden";
        public override string MojangAssetList => "Mojangs lijst met spelinhoud";
        public override string MojangVersionList => "Mojangs lijst met versies";
        public override string MojangNames => "Mojangs namenlijst";
        public override string MinecraftAssetList => "Minecrafts lijst met spelinhoud";
        public override string NeoForgeInstaller => "Het installatieprogramma van NeoForge";
        public override string LoaderInstaller => "Het installatieprogramma van de loader";

        public override string VersionFileFor(string version) => $"Mojangs versiebestand voor Minecraft {version}";

        public override string InstallerOf(string loader, string version) =>
            $"Het installatieprogramma van {loader} {version}";

        public override string LibraryFile(string path) => $"Bibliotheek {path}";

        public override string AssetFile(string path) => $"Spelinhoud {path}";

        public override string JavaFile(string path) => $"Java-bestand {path}";

        public override string LoaderFile(string path) => $"Loaderbestand {path}";

        public override string InstallerStep(string step) => $"Stap \"{step}\" van de installatie van de loader";

        // Minecraft and its loaders

        public override string LoaderUnknown(string type) =>
            $"Het modpack heeft een loader nodig die deze versie van lunch niet kent, namelijk \"{type}\". Haal "
                + "een nieuwere lunch en probeer het opnieuw.";

        public override string LoaderNotInstallable(string type) =>
            $"Deze versie van lunch kan de loader \"{type}\" niet installeren. Haal een nieuwere lunch en probeer "
                + "het opnieuw.";

        public override string NeoForgeOnlyFor(string supported, string wanted) =>
            $"Deze versie van lunch kan NeoForge alleen installeren voor Minecraft {supported}, en het modpack "
                + $"gebruikt {wanted}. Haal een nieuwere lunch en probeer het opnieuw.";

        public override string GameFileChanged(string path) =>
            $"Een bestand dat nodig is, ontbreekt of is gewijzigd: \"{path}\".";

        public override string WrongVersionFile(string wanted, string found) =>
            $"In de blauwdruk staat Minecraft {wanted}, maar het versiebestand is voor {found}. Vraag de maker "
                + "van de blauwdruk om dat te verbeteren.";

        public override string WrongInstaller(string version) =>
            $"In de blauwdruk staat NeoForge {version}, maar het installatieprogramma is voor iets anders. Vraag "
                + "de maker van de blauwdruk om dat te verbeteren.";

        public override string JavaUnknown(string version, string java) =>
            $"Minecraft {version} heeft een Java nodig die deze versie van lunch niet kent, namelijk \"{java}\". "
                + "Haal een nieuwere lunch en probeer het opnieuw.";

        public override string ReplacedDamaged(string name) =>
            $"{name} was beschadigd of gewijzigd en is vervangen door het juiste bestand.";

        public override string GameFileUnusable(string name, string reason) =>
            $"{name} kan niet worden gebruikt. Vraag de maker van de blauwdruk om de versies te controleren, of "
                + $"haal een nieuwere lunch. Reden: {reason}";

        public override string InstallerDamaged(string name, string reason) =>
            $"{name} is beschadigd. Vraag de maker van de blauwdruk om dat te verbeteren. Reden: {reason}";

        public override string LoaderAdvice =>
            "Probeer het opnieuw. Als het blijft mislukken, houdt een virusscanner het misschien tegen, of moet "
                + "de maker van de blauwdruk een andere versie van de loader kiezen.";

        public override string InstallerDidNotMake(string file) =>
            $"Het installatieprogramma van de loader heeft \"{file}\" niet gemaakt. {LoaderAdvice}";

        public override string MadeWrongFile(string maker, string file) =>
            $"{maker} heeft niet de juiste \"{file}\" gemaakt. {LoaderAdvice}";

        public override string LoaderJavaRefused(string reason) =>
            "De loader kan niet worden geïnstalleerd, omdat Windows weigerde zijn Java te starten. "
                + $"{LoaderAdvice} Reden: {reason}";

        public override string LoaderStepFailed(string step, int code, string lastWords) =>
            $"De loader kan niet worden geïnstalleerd, omdat de stap \"{step}\" mislukte (code {code}). "
                + $"{LoaderAdvice} De laatste woorden: {lastWords}";

        public override string ToolTooSlow(double minutes) =>
            $"Het is gestopt, omdat het langer dan {minutes} minuten duurde.";

        public override string NotAProgram(string file) =>
            $"Het installatieprogramma van de loader gebruikt \"{file}\", en dat is geen programma. Vraag de "
                + "maker van de blauwdruk om een andere versie van de loader te kiezen.";

        public override string MissingInside(string name) => $"\"{name}\" ontbreekt erin.";

        public override string InstallerForOther(string found, string wanted) =>
            $"het is voor Minecraft {found}, en het modpack gebruikt {wanted}.";

        public override string StepDownloads(string step) =>
            $"de stap \"{step}\" downloadt iets op een manier die deze versie van lunch niet kent.";

        public override string StepUnknown(string step) =>
            $"de stap \"{step}\" is van een soort die deze versie van lunch niet kent.";

        public override string NoListOfNames => "Mojangs namenlijst is nodig, en deze Minecraft heeft er geen.";

        public override string AsksForUnknown(string name) =>
            $"er wordt om \"{name}\" gevraagd, en dat kent deze versie van lunch niet.";

        public override string GameAsksForUnknown(string name) =>
            $"Het spel vraagt om \"{name}\", en dat kent deze versie van lunch niet. Haal een nieuwere lunch en "
                + "probeer het opnieuw.";

        public override string NotALibrary(string name) => $"\"{name}\" is geen naam van een bibliotheek.";

        public override string NotAFileName(string name) => $"\"{name}\" kan niet als bestandsnaam worden gebruikt.";

        public override string MinecraftTooOld =>
            "deze Minecraft is ouder dan 1.19, en die kan lunch nog niet starten.";

        public override string TwoFilesFor(string path) => $"er staan twee verschillende bestanden in voor \"{path}\".";

        public override string MinecraftUnknown(string version) =>
            $"Mojang kent geen Minecraft {version}. Verbeter de versie en probeer het opnieuw.";

        public override string InstallerNotFound(string loader, string version, string minecraft, string address, string reason) =>
            $"Het installatieprogramma van {loader} {version} voor Minecraft {minecraft} is niet gevonden. "
                + $"Controleer de versie en probeer het opnieuw. Het adres zou {address} zijn. Reden: {reason}";

        public override string NoUsableHash(string loader, string version) =>
            $"De server van {loader} gaf geen bruikbare hash voor versie {version}. Probeer het later opnieuw.";

        // Installing

        public override string PacksNotRead(string reason) =>
            "De geïnstalleerde modpacks kunnen niet worden gelezen. Controleer of lunch hun map mag openen en "
                + $"start lunch opnieuw. Reden: {reason}";

        public override string PackUnusable(string reason) =>
            "Dit modpack kan niet worden gebruikt, omdat de bestandenlijst ontbreekt of beschadigd is. Er is "
                + $"niets in de map gewijzigd, dus de werelden zijn er nog. Reden: {reason}";

        public override string PackWithoutMinecraft(string folder) =>
            "Dit modpack kan niet worden gespeeld, omdat een oudere lunch het zonder Minecraft heeft "
                + $"geïnstalleerd. Verplaats de map \"{folder}\" naar een andere plek, druk op \"{LookAgain}\" en "
                + "installeer het opnieuw. De werelden blijven in de verplaatste map, onder \"game\\saves\".";

        public override string PackWithoutLoader(string loader, string folder) =>
            $"Dit modpack kan niet worden gespeeld, omdat een oudere lunch het zonder de loader, {loader}, heeft "
                + $"geïnstalleerd. Verplaats de map \"{folder}\" naar een andere plek, druk op \"{LookAgain}\" en "
                + "installeer het opnieuw. De werelden blijven in de verplaatste map, onder \"game\\saves\".";

        public override string Installed(string name) => $"{name} is geïnstalleerd.";

        public override string NotInstalled(string name, string reason) => $"{name} is niet geïnstalleerd. {reason}";

        public override string FilesNotSaved(string reason) =>
            "De bestanden kunnen niet worden opgeslagen. Controleer of de schijf niet vol is en of lunch zijn "
                + $"eigen map mag gebruiken, en probeer het opnieuw. Reden: {reason}";

        public override string AlreadyInstalled => "Het is al geïnstalleerd.";

        public override string PlaceIsTaken =>
            "Op de plek waar het moet komen, staat al iets anders. Verplaats dat naar een andere plek en probeer "
                + "het opnieuw. Als het vroeger een modpack was, zitten er misschien nog werelden in.";

        public override string BlueprintFileIsLink =>
            "Een van de bestanden van de blauwdruk is een koppeling, en alleen gewone bestanden en mappen zijn "
                + "toegestaan. Vraag de maker van de blauwdruk om die te vervangen.";

        public override string FileUsedAsFolder(string file, string path) =>
            $"De blauwdruk heeft een bestand \"{file}\", en heeft ook een map met die naam nodig voor \"{path}\". "
                + "Vraag de maker van de blauwdruk om een van de twee te hernoemen.";

        public override string BlueprintFileNotRead(string reason) =>
            "Een van de bestanden van de blauwdruk kan niet worden gelezen. Controleer of het nog bestaat en "
                + $"niet in een ander programma open is, en probeer het opnieuw. Reden: {reason}";

        public override string UnfinishedCleanedUp =>
            "Een installatie of update die vorige keer niet klaar was, is opgeruimd.";

        public override string LeftoversStay(string reason) =>
            "Restanten van een installatie of update konden niet worden opgeruimd. Ze nemen alleen ruimte in, en "
                + $"lunch probeert het bij de volgende start opnieuw. Reden: {reason}";

        // Updating and repairing

        public override string BlueprintGone =>
            "De blauwdruk is er niet meer. Controleer of de map of schijf verbonden is en zoek dan opnieuw.";

        public override string UpdateNotChecked(string name, string reason) =>
            $"lunch kon niet controleren of er een update is voor {name}, omdat de bestanden van de blauwdruk "
                + $"niet kunnen worden gelezen. Druk op \"{LookAgain}\" om het nog eens te proberen. Reden: {reason}";

        public override string NotUpdatedInUse(string name, string reason) =>
            $"{name} is niet bijgewerkt, omdat de map niet kan worden gebruikt. Controleer of het niet wordt "
                + "gespeeld of in een ander venster van lunch wordt gewijzigd, en probeer het opnieuw. Reden: "
                + $"{reason}";

        public override string NotRepairedInUse(string name, string reason) =>
            $"{name} is niet gerepareerd, omdat de map niet kan worden gebruikt. Controleer of het niet wordt "
                + "gespeeld of in een ander venster van lunch wordt gewijzigd, en probeer het opnieuw. Reden: "
                + $"{reason}";

        public override string NotUpdated(string name, string reason) => $"{name} is niet bijgewerkt. {reason}";

        public override string NotRepaired(string name, string reason) => $"{name} is niet gerepareerd. {reason}";

        public override string NotUpdatedAndUnchanged(string name, string reason) =>
            $"{name} is niet bijgewerkt en is nog zoals het was. {reason}";

        public override string NotRepairedAndUnchanged(string name, string reason) =>
            $"{name} is niet gerepareerd en is nog zoals het was. {reason}";

        public override string VersionChange(string before, string after) => $"van {before} naar {after}";

        public override string MinecraftWithout(string version) => $"Minecraft {version} zonder loader";

        public override string MinecraftWith(string version, string loader, string loaderVersion) =>
            $"Minecraft {version} met {loader} {loaderVersion}";

        public override string EditionChange(string version) => $"van de ene uitgave van {version} naar een andere";

        public override string FolderIsLink(string target) =>
            $"Een van de mappen van het modpack is een koppeling naar \"{target}\", en lunch wijzigt geen "
                + "bestanden buiten het modpack. Vervang de koppeling door een gewone map en probeer het opnieuw.";

        public override string ListOfChangesEmpty => "De lijst met wijzigingen is leeg.";

        public override string PutBack =>
            "De laatste update of reparatie van dit modpack werd afgebroken, dus lunch heeft alles teruggezet "
                + "zoals het was. Je kunt het opnieuw proberen.";

        public override string Stuck(string reason) =>
            "Een update of reparatie van dit modpack is halverwege gestopt, en lunch kan de oude bestanden nog "
                + "niet terugzetten. Ze staan veilig in de map \"update\" in de map van het modpack, dus verwijder "
                + $"die niet. Los de reden hieronder op en druk op \"{LookAgain}\". Reden: {reason}";

        public override string Updated(string name) => $"{name} is bijgewerkt.";

        public override string WentTo(string change) => $"Het ging {change}.";

        public override string UpdatedFiles(int added, int replaced, int removed) =>
            $"Bestanden toegevoegd: {added}, vervangen: {replaced}, verwijderd: {removed}.";

        public override string SettingsKept(int count, string files) =>
            $"{(count == 1 ? "Eén instellingenbestand dat op deze pc was gewijzigd, is" : $"{count} instellingenbestanden die op deze pc waren gewijzigd, zijn")} "
                + $"behouden: {files}.";

        public override string WorldsCopied =>
            "Kopieën van de werelden van vóór de update staan in de map \"backups\" van het modpack. lunch "
                + "verwijdert die nooit, dus doe dat zelf als je ze niet meer nodig hebt.";

        public override string YoursKeptAfterRemoval(string path) =>
            $"{path} staat niet meer in de blauwdruk, maar die van jou is behouden.";

        public override string ChangedKeptAfterRemoval(string path) =>
            $"{path} staat niet meer in de blauwdruk, maar is behouden omdat het op deze pc is gewijzigd. "
                + "Verwijder het als je het niet nodig hebt.";

        public override string YoursKeptOverNewer(string path) =>
            $"De blauwdruk heeft een nieuwe versie van {path}, maar die van jou is behouden omdat lunch die niet "
                + "heeft geïnstalleerd. Verwijder die van jou vóór de volgende update om de versie van de "
                + "blauwdruk te krijgen.";

        public override string YoursInTheWay(string path) =>
            $"De blauwdruk heeft nu {path}, maar je had op die plek al iets van jezelf. Dat van jou is behouden, "
                + "dus het modpack werkt misschien niet zoals dat van de blauwdruk.";

        public override string FileChangedMeanwhile =>
            "Een van de bestanden van het modpack is tijdens de update gewijzigd. Sluit Minecraft als het draait "
                + "en probeer het opnieuw.";

        public override string PackFileInUse(string reason) =>
            "Een van de bestanden van het modpack kan niet worden gewijzigd. Sluit Minecraft en andere "
                + $"programma's die de map van het modpack gebruiken, en probeer het opnieuw. Reden: {reason}";

        public override string NothingToRepair(string name) =>
            $"Aan {name} valt niets te repareren. Alle bestanden zijn er.";

        public override string Repaired(string name, int count) =>
            $"{name} is gerepareerd, met dezelfde versies als eerst. Bestanden die ontbraken of beschadigd waren: "
                + $"{count}.";

        public override string WorldsNotCopied(string reason) =>
            "De update wijzigt de versie van Minecraft of de loader, en lunch kon niet eerst een kopie van de "
                + "werelden maken. Controleer of de schijf niet vol is en geen ander programma de werelden "
                + $"gebruikt, en probeer het opnieuw. Reden: {reason}";

        // Playing

        public override string StillRunning =>
            "Het spel draait nog. Sluit het, of het programma dat het logboek van het spel open heeft, en "
                + "probeer het opnieuw.";

        public override string PackInUse(string reason) =>
            "Het modpack is niet gestart, omdat de map niet kan worden gebruikt. Controleer of het niet wordt "
                + "gespeeld of in een ander venster van lunch wordt gewijzigd, en probeer het opnieuw. Reden: "
                + $"{reason}";

        public override string NotStarted(string name, string reason) => $"{name} is niet gestart. {reason}";

        public override string NotStartedReinstall(string name, string reason) =>
            $"{name} is niet gestart. {reason} Als dit blijft gebeuren, verplaats dan de map van het modpack naar "
                + $"een andere plek, druk op \"{LookAgain}\" en installeer het opnieuw. De werelden blijven in de "
                + "verplaatste map, onder \"game\\saves\".";

        public override string Started(string name) => $"{name} is gestart.";

        public override string Closed(string name) => $"{name} is gesloten.";

        public override string JavaRefused(string name, string reason) =>
            $"{name} is niet gestart, omdat Windows weigerde de Java ervan te starten. Misschien houdt een "
                + $"virusscanner het tegen. Reden: {reason}";

        public override string NoProgramStarted => "Er is geen nieuw programma gestart.";

        public override string Crashed(string name, int code) =>
            $"{name} is gestopt met een fout (code {code}). In het logboek van het spel zelf staat wat er "
                + "gebeurde. Bekijk de laatste regels, of stuur het naar iemand die helpt.";

        public override string CrashedEarly(string name, int code) =>
            $"{name} is gestopt met een fout (code {code}), nog voordat het spel een eigen logboek schreef. Start "
                + "de pc opnieuw op en probeer het nog eens. Als dat niet helpt, heeft het modpack misschien meer "
                + "geheugen nodig dan deze pc vrij heeft.";

        public override string GameFolderMissing(string folder) => $"De spelmap ontbreekt: \"{folder}\".";

        public override string NotStartedGameDamaged(string name, string files) =>
            $"{name} is niet gestart, omdat sommige bestanden ontbreken of beschadigd zijn. Druk op \"{Repair}\" "
                + "om precies dezelfde terug te zetten. Je werelden, instellingen en eigen mods blijven zoals ze "
                + $"zijn. Dit ontbreekt of is beschadigd:\n{files}";

        public override string NotStartedModsDamaged(string name, string files) =>
            $"{name} is niet gestart, omdat sommige bestanden ontbreken of beschadigd zijn. Druk op \"{Repair}\" "
                + "om precies dezelfde terug te zetten. Je werelden, instellingen en eigen mods blijven zoals ze "
                + $"zijn. Heb je ze met opzet verwijderd, druk dan op \"{PlayAnyway}\". Dit ontbreekt of is "
                + $"beschadigd:\n{files}";

        // The questions about a new blueprint

        public override string MakeIntro =>
            "Maakt van een spelmap, zoals een instantie van XMCL, een blauwdruk. De spelmap blijft zoals die is, "
                + "en er wordt niets gepubliceerd.";

        public override string ChooseGameFolder => "Spelmap kiezen";
        public override string GameFolder => "Spelmap";
        public override string PickGameFolder => "Kies de spelmap, met \"mods\" en \"config\" erin";
        public override string Name => "Naam";
        public override string FolderName => "Mapnaam";

        public override string FolderNameTip =>
            "Verander die niet meer als vrienden het modpack al hebben, anders krijgen ze een tweede.";

        public override string SuchAsVersion => "Zoals 1.20.1";
        public override string SuchAsLoader => "Zoals 47.1.106, of leeg voor geen";
        public override string ChooseWhereToSave => "Opslagplek kiezen";
        public override string PickWhereToSave => "Kies waar de blauwdruk wordt opgeslagen";
        public override string SaveItIn => "Opslaan in, zoals je kopie van de repo met blauwdrukken";
        public override string NotMadeSeeNotice => "Het is niet gelukt. De melding hieronder zegt waarom.";
        public override string MakeBlueprint => "Blauwdruk maken";
        public override string ChooseGameFolderFirst => "Kies eerst de spelmap.";
        public override string TypeAName => "Typ een naam.";
        public override string TypeAFolderName => "Typ een mapnaam.";
        public override string TypeAVersion => "Typ de versie van Minecraft, zoals 1.20.1.";
        public override string ChooseWhereToSaveIt => "Kies waar je hem opslaat.";

        public override string Progress(string what, int finished, int total) => $"{what}: {finished} van {total}";

        public override string LookingUpVersions => "Versies opzoeken";
        public override string ReadingMods => "Mods en pakketten lezen";
        public override string AskingModrinth => "Modrinth vragen welke mods het heeft";
        public override string CopyingFiles => "De andere bestanden kopiëren";

        // Making a blueprint

        public override string NotAGameFolder(string path) =>
            $"\"{path}\" lijkt geen spelmap. Kies de map waar \"mods\" en \"config\" in staan.";

        public override string OtherLoader(string loader, string version) =>
            $"Deze spelmap gebruikt {loader} {version}, en deze versie van lunch kan alleen NeoForge installeren. "
                + "Kies een andere map.";

        public override string BlueprintNotMade(string name, string reason) =>
            $"De blauwdruk van {name} is niet gemaakt. {reason}";

        public override string MakingNeedsInternet =>
            "Er is geen internet, en lunch heeft dat nodig om de versies en mods op te zoeken. Maak verbinding "
                + "en probeer het opnieuw.";

        public override string AddressNotFound(string reason) =>
            "Het officiële adres van Minecraft of NeoForge kan niet worden opgezocht. Probeer het later opnieuw. "
                + $"Reden: {reason}";

        public override string FileNotReadOrSaved(string reason) =>
            "Een bestand kan niet worden gelezen of opgeslagen. Sluit het spel en andere programma's die het "
                + $"gebruiken, controleer of de schijf niet vol is, en probeer het opnieuw. Reden: {reason}";

        public override string FileNotReadOrCopied(string path, string reason) =>
            $"{path} kan niet worden gelezen of gekopieerd. Sluit het spel en andere programma's die het "
                + $"gebruiken, controleer of de schijf niet vol is, en probeer het opnieuw. Reden: {reason}";

        public override string BadFolderName(string name) =>
            $"\"{name}\" kan geen mapnaam zijn. Gebruik letters, cijfers en streepjes.";

        public override string NotInsideGameFolder =>
            "De blauwdruk kan niet in de spelmap worden opgeslagen, omdat lunch die laat zoals die is. Kies een "
                + "andere map om hem in op te slaan.";

        public override string BlueprintExists(string path) =>
            $"Er staat al iets in \"{path}\". lunch vervangt het niet, omdat je het misschien met de hand hebt "
                + "gewijzigd. Verplaats of verwijder het eerst, of kies een andere mapnaam.";

        public override string ModrinthSilent(string reason) =>
            "Er kan niet aan Modrinth worden gevraagd welke mods het heeft. Probeer het later opnieuw. Reden: "
                + $"{reason}";

        public override string AnswerNotUnderstood(string reason) =>
            $"Er kwam een antwoord dat deze versie van lunch niet begrijpt. {reason}";

        public override string MakingLeftoversStay(string reason) =>
            "Restanten van het maken van een blauwdruk konden niet worden verwijderd. Verwijder ze zelf, zodat "
                + $"ze niet per ongeluk worden gepubliceerd. Reden: {reason}";

        // What ended up where in a new blueprint

        public override string TryItNow =>
            "De lijst met blauwdrukken toont nu deze map, dus je kunt het modpack installeren en uitproberen. "
                + $"\"{UseGitHub}\" gaat terug.";

        public override string CheckBeforePublishing => "Controleer dit voordat je hem publiceert";
        public override string WhatEndedUpWhere => "Wat waar terechtkwam";

        public override string CheckTheseThings(string folder, string name) =>
            $"Controleer deze dingen in \"{folder}\" voordat je {name} publiceert.";

        public override string MadeWithMemory(string name, string folder, string versions, int memory) =>
            $"{name} is nu een blauwdruk in \"{folder}\". Die gebruikt {versions} en {memory} MB geheugen.";

        public override string MadeWithUsualMemory(string name, string folder, string versions, int memory) =>
            $"{name} is nu een blauwdruk in \"{folder}\". Die gebruikt {versions} en de voor lunch gebruikelijke "
                + $"{memory} MB geheugen. Voeg voor een andere hoeveelheid \"memoryMb\" toe aan de blueprint.json.";

        public override string NotOnModrinth => "Niet op Modrinth";

        public override string NotOnModrinthAdvice =>
            "Misschien staan de makers niet toe dat ze worden gedeeld, en een openbare repo deelt ze met "
                + "iedereen. Als je over een ervan twijfelt, verwijder het dan uit \"files\". Voeg het daarna toe "
                + "aan \"downloads\" in blueprint.json met de sha1 en een officieel adres, of zet het bestand van "
                + "dezelfde mod van Modrinth in je spel en maak de blauwdruk opnieuw.";

        public override string TooLargeForGitHub => "Groter dan GitHub toestaat";

        public override string TooLargeForGitHubAdvice =>
            "GitHub weigert bestanden boven 100 MB, dus publiceren zal mislukken. Verwijder ze uit \"files\" en "
                + "voeg ze toe aan \"downloads\" in blueprint.json, met hun sha1 en een adres.";

        public override string MaybePrivate => "Bevatten misschien iets privés";

        public override string MaybePrivateAdvice =>
            "Open ze en haal weg wat anderen niet mogen zien. lunch kan niet alles vinden, dus bekijk ook de "
                + "andere instellingen.";

        public override string LeftOutForName => "Weggelaten vanwege een spelersnaam";

        public override string LeftOutForNameAdvice =>
            "Als het modpack er een nodig heeft, kopieer het dan zelf naar \"files\" en haal de naam weg.";

        public override string UnusualPlace => "Op een ongewone plek";

        public override string UnusualPlaceAdvice =>
            "lunch weet niet waar deze voor zijn. Verwijder ze uit \"files\" als het modpack ze niet nodig heeft.";

        public override string FromSharedFolder => "Uit een gedeelde map";

        public override string FromSharedFolderAdvice =>
            "Deze mappen zijn koppelingen, dus er kunnen ook dingen van je andere modpacks in zitten. Verwijder "
                + "wat dit modpack niet nodig heeft uit \"files\" en uit \"downloads\" in blueprint.json.";

        public override string IsReally(string path, string target) => $"{path} is in werkelijkheid {target}";

        public override string DownloadedFromModrinth => "Gedownload van Modrinth";
        public override string CopiedIntoFiles => "Gekopieerd naar \"files\"";
        public override string LeftOut => "Weggelaten";

        public override string LeftOutAdvice =>
            "Als het modpack hier toch iets van nodig heeft, kopieer het dan zelf naar \"files\".";

        public override string FolderWithFiles(string folder, int count) =>
            $"{folder} ({count} {(count == 1 ? "bestand" : "bestanden")})";

        // Why a file was left out, or has to be checked. Each comes after the name of the file and a colon.

        public override string WorldsAndBackups => "werelden en back-ups";
        public override string ScreenshotsAndRecordings => "schermafbeeldingen en opnamen";
        public override string Logs => "logboeken";
        public override string MinecraftFiles => "bestanden van Minecraft zelf";
        public override string MadeAgain => "wordt opnieuw gemaakt door het spel of de mods";
        public override string SaysWhoPlays => "verraadt wie er speelt, of waar";
        public override string OfTheLauncher => "hoort bij de launcher";
        public override string OfTheSystem => "gemaakt door het systeem";
        public override string OfGit => "gemaakt voor git";
        public override string ModSwitchedOff => "een uitgeschakelde mod";
        public override string LinkToNothing => "een koppeling naar iets dat er niet meer is";
        public override string LinkInACircle => "een koppeling naar een map waar die zelf in staat";
        public override string HasPlayerName => "bevat een spelersnaam";
        public override string HasPlayerNameInside => "er staat een spelersnaam in";
        public override string HasMinecraftCode => "bevat code van Minecraft zelf";
        public override string TooLargeToLookInside => "te groot voor lunch om in te kijken";
        public override string PasswordOrKey => "een wachtwoord of sleutel";
        public override string ServerAddress => "het adres van een server";
        public override string WindowsUserFolder => "een map van een Windows-gebruiker";

        public override string OnLine(string what, int line) => $"{what} (regel {line})";

        public override string OnLines(string what, string lines) => $"{what} (regels {lines})";
    }
}
