namespace lunch.Languages
{
    /// <summary>Bokmål.</summary>
    internal sealed class Norwegian : Texts
    {
        public override string Code => "nb";
        public override string LanguageName => "Norsk";
        public override string AppName => "lunch";

        // The window

        public override string LanguageLabel => "Språk";
        public override string Username => "Spillernavn";
        public override string UsernameHint => "Skriv et spillernavn for å spille";
        public override string MakeABlueprint => "Lag en byggeplan";
        public override string WhatLunchDid => "Hva lunch gjorde";
        public override string Close => "Lukk";

        // The list of blueprints

        public override string Blueprints => "Byggeplaner";
        public override string LookAgain => "Se på nytt";
        public override string UseGitHub => "Bruk GitHub";
        public override string ChooseFolder => "Velg mappe";
        public override string ChooseBlueprintFolder => "Velg mappen som byggeplanene dine ligger i";
        public override string Install => "Installer";
        public override string Update => "Oppdater";
        public override string Repair => "Reparer";
        public override string Play => "Spill";
        public override string PlayAnyway => "Spill likevel";
        public override string Playing => "Spiller nå";
        public override string LookingForBlueprints => "Ser etter byggeplaner...";
        public override string LookingForChanges => "Ser etter endringer...";
        public override string Installing => "Installerer...";
        public override string Updating => "Oppdaterer...";
        public override string Repairing => "Reparerer...";

        public override string InstallingFiles(int finished, int total) =>
            $"Installerer, {finished} av {total} filer lastet ned";

        public override string UpdatingFiles(int finished, int total) =>
            $"Oppdaterer, {finished} av {total} filer lastet ned";

        public override string RepairingFiles(int finished, int total) =>
            $"Reparerer, {finished} av {total} filer lastet ned";

        public override string GettingMinecraft(int finished, int total) =>
            $"Henter Minecraft, {finished} av {total} filer klare";

        public override string UpdateNote(string change) =>
            $"Oppdateringen går {change}. Verdenene dine blir først kopiert til et trygt sted.";

        public override string ModsDamaged =>
            $"Noen modder eller pakker mangler eller er skadet. «{Repair}» henter tilbake akkurat de samme.";

        public override string GameDamaged =>
            $"Noen av spillets filer mangler eller er skadet. «{Repair}» henter tilbake de samme versjonene.";

        public override string NoBlueprintsInRepo(string repo, string folderName) =>
            $"Det er ingen byggeplaner i {repo} ennå. De dukker opp her når eieren legger til en mappe som heter "
                + $"«{folderName}», med én mappe for hver byggeplan.";

        public override string NoBlueprintsInFolder(string folder, string folderName) =>
            $"Det er ingen byggeplaner i «{folder}». Velg en mappe som har en mappe som heter «{folderName}» i "
                + "seg, med én mappe for hver byggeplan.";

        // Usernames

        public override string UsernameLetters =>
            "Et spillernavn kan bare ha bokstavene A til Z, sifre og understreker.";

        public override string UsernameTooShort(int min) => $"Et spillernavn må ha minst {min} tegn.";

        public override string UsernameTooLong(int max) => $"Et spillernavn kan ha høyst {max} tegn.";

        // The event log

        public override string LunchStarted => "lunch ble startet.";

        public override string LunchCrashed(string details) =>
            "lunch måtte lukkes på grunn av en feil i selve lunch. "
                + $"Start det på nytt, og send denne meldingen til noen som kan hjelpe:\n{details}";

        public override string CopyAll => "Kopier alt";
        public override string Copied => "Kopiert";
        public override string Details => "Detaljer";
        public override string Dismiss => "Skjul";
        public override string Info => "Info";
        public override string Warning => "Advarsel";
        public override string Problem => "Problem";

        public override string AndMore(int count) => $"og {count} til";

        public override string AboutPack(string pack) => $"Modpakke: {pack}";

        public override string AboutFile(string file) => $"Fil: {file}";

        public override string AboutPackAndFile(string pack, string file) => $"Modpakke: {pack}, fil: {file}";

        public override string EntryDamaged => "Denne oppføringen i loggen er skadet og kan ikke vises.";

        public override string LogNotRead(string reason) =>
            "Loggen kan ikke åpnes eller lagres. Eldre hendelser kan ikke vises, og nye kan være borte etter en "
                + "omstart, men lunch fortsetter å virke. Sjekk at disken ikke er full, og at lunch har lov til å "
                + $"bruke denne filen. Årsak: {reason}";

        public override string LogNotSaved(string reason) =>
            "Loggen kan ikke åpnes eller lagres. Det som skjer nå, kan være borte etter en omstart, men lunch "
                + "fortsetter å virke. Sjekk at disken ikke er full, og at lunch har lov til å bruke denne filen. "
                + $"Årsak: {reason}";

        public override string LogNotCopied(string reason) =>
            $"Loggen kunne ikke kopieres. Prøv igjen. Årsak: {reason}";

        public override string NoClipboard => "Utklippstavlen er ikke tilgjengelig.";

        // The settings

        public override string SettingsNotOpened(string reason) =>
            "Innstillingene kan ikke åpnes, så lunch starter uten dem. Lukk andre programmer som kanskje bruker "
                + $"denne filen, og start lunch på nytt. Årsak: {reason}";

        public override string SettingsDamaged(string keptAs, string reason) =>
            "Innstillingene er skadet, så lunch starter uten dem. Skriv inn spillernavnet ditt på nytt. Den "
                + $"skadde filen ble tatt vare på som {keptAs}. Årsak: {reason}";

        public override string SettingsDamagedAndNotRenamed(string renaming, string reason) =>
            "Innstillingene er skadet, så lunch starter uten dem. Skriv inn spillernavnet ditt på nytt. Den "
                + $"skadde filen kunne ikke gis nytt navn: {renaming} Årsak: {reason}";

        public override string SettingsNotSaved(string reason) =>
            "Innstillingene kan ikke lagres. lunch bruker dem til det lukkes, og prøver igjen ved neste endring. "
                + $"Sjekk at disken ikke er full, og at lunch har lov til å bruke denne filen. Årsak: {reason}";

        // Where blueprints come from

        public override string FolderNotFound(string folder) =>
            $"Mappen «{folder}» ble ikke funnet. Hvis den ligger på en annen disk, koble til disken og se på "
                + "nytt. Ellers velger du mappen en gang til.";

        public override string FolderNotRead(string folder, string reason) =>
            $"Mappen «{folder}» kan ikke leses. Sjekk at lunch har lov til å åpne den, og se på nytt. Årsak: "
                + $"{reason}";

        public override string BlueprintsFetched(string address) => $"De nyeste byggeplanene ble hentet fra {address}.";

        public override string BlueprintsNotFetched(string address, string reason) =>
            $"Byggeplanene kan ikke hentes fra {address}. {reason} Se på nytt senere, eller velg en mappe som har "
                + "byggeplaner i seg.";

        public override string ChangesNotFound(string reason, string age) =>
            $"lunch kunne ikke se etter endringer. {reason} Disse byggeplanene ble sist sjekket {age}.";

        public override string LessThanAnHourAgo => "for mindre enn en time siden";
        public override string AnHourAgo => "for en time siden";
        public override string ADayAgo => "for en dag siden";

        public override string HoursAgo(int count) => $"for {count} timer siden";

        public override string DaysAgo(int count) => $"for {count} dager siden";

        public override string CopyReplaced(string address) =>
            $"Kopien av {address} på denne PC-en var skadet eller endret, så lunch bytter den ut med en fersk. "
                + "Det påvirker ikke de installerte modpakkene dine.";

        public override string OtherWindowIsLooking(string reason) =>
            $"Kanskje et annet lunch-vindu gjør det akkurat nå. Årsak: {reason}";

        // What is wrong with a blueprint, or with another file that has fields

        public override string BlueprintUnusable(string id, string problem) =>
            $"Byggeplanen «{id}» kan ikke brukes: {problem}";

        public override string FilesNotRead(string reason) => $"filene kan ikke leses. {reason}";

        public override string FileMissing(string file) => $"{file} mangler.";

        public override string NotJson(string file, long line) => $"{file} er ikke gyldig JSON (linje {line}).";

        public override string TextDamaged(string file) => $"{file} inneholder skadet tekst.";

        public override string NeedsNewerLunch => "den krever en nyere versjon av lunch.";

        public override string ItemIsLink(string path) =>
            $"«{path}» er en lenke. Bare vanlige filer og mapper er tillatt.";

        public override string DownloadAlsoBundled(string field, string path, string folder) =>
            $"«{field}» er «{path}», som også ligger i «{folder}».";

        public override string NotAnObject => "filen må inneholde et JSON-objekt.";
        public override string FileIsEmpty => "Filen er tom.";
        public override string SettingsAreEmpty => "Det er ingen innstillinger i filen.";

        public override string FieldInvalid(string field, string problem) => $"«{field}» {problem}.";

        public override string MustBeObject => "må være et JSON-objekt";
        public override string UnknownField => "er ikke et kjent felt";
        public override string WrittenTwice => "står der to ganger";
        public override string IsMissing => "mangler";
        public override string CannotBeEmpty => "kan ikke være tomt";
        public override string MustBeInsidePack => "må være et sted inne i modpakken, for eksempel «mods/my-mod.jar»";
        public override string NotAFolderName => "kan ikke brukes som mappenavn";
        public override string MustBeHttps => "må være en https-adresse";
        public override string MustBeSha1 => "må være 40 tegn, bare 0-9 og a-f";
        public override string MustBeText => "må være tekst";
        public override string MustBeWholeNumber => "må være et helt tall";
        public override string MustBeList => "må være en liste";
        public override string MustBeTexts => "må være tekst eller en liste med tekster";
        public override string MustListAPlace => "må oppgi minst ett sted";
        public override string MustBeExactVersion => "må være en nøyaktig versjon, ikke «latest»";
        public override string MustBeAboveZero => "må være over 0";
        public override string MustAllowOrDisallow => "må være «allow» eller «disallow»";
        public override string NewerKindOfInstaller => "er av en nyere type enn denne versjonen av lunch kjenner";
        public override string UnknownWindows => "er en versjon av Windows som lunch ikke kjenner";

        public override string MustBe(int value) => $"må være {value}";

        public override string PathUsedTwice(string path) => $"er «{path}», som en annen nedlasting allerede bruker";

        public override string NotUsedOnWindows(string value) => $"er «{value}», som ikke brukes på Windows";

        // Internet

        public override string NoInternet => "Det er ikke noe internett.";
        public override string ServerSilent => "Serveren svarte ikke i tide.";
        public override string RepoNotFound => "Repoet finnes ikke, eller ikke alle har lov til å lese det.";
        public override string NoLogin => "lunch logger aldri inn.";

        public override string ServerNotReached(string reason) => $"Får ikke kontakt med serveren. {reason}";

        public override string FileGone(string status) => $"Filen er ikke der lenger. Serveren svarte «{status}».";

        public override string ServerAnswered(string status) => $"Serveren svarte «{status}».";

        public override string RepoNotReached(string reason) => $"Får ikke kontakt med repoet. Årsak: {reason}.";

        public override string CopyDamaged(string reason) => $"Kopien på denne PC-en er skadet. {reason}";

        // Downloads

        public override string PlaceUnknown =>
            "Hoppet over, fordi denne versjonen av lunch ikke kjenner denne typen sted. Kanskje en nyere gjør "
                + "det.";

        public override string PlaceNotTried => "Ikke prøvd, fordi det ikke er noe internett.";
        public override string WrongFile => "Der lå det en annen fil enn den som denne byggeplanen ble laget med.";
        public override string NearbyCopyDamaged => "Denne kopien er skadet eller ble nettopp endret.";

        public override string CutOffByServer =>
            "Nedlastingen ble avbrutt. Serveren sluttet å sende, eller var altfor treg.";

        public override string CutOff(string reason) => $"Nedlastingen ble avbrutt. {reason}";

        public override string DownloadedElsewhere(string name, string place, string failures) =>
            $"{name} ble lastet ned fra {place}, fordi dette ikke virket:\n{failures}";

        public override string NoGoodCopy(string name) =>
            $"{name} fulgte med byggeplanen og kan ikke lastes ned, og det finnes ingen god kopi på denne PC-en. "
                + "Hvis byggeplanen har endret seg, oppdater modpakken i stedet.";

        public override string NotDownloadedOffline(string name, string failures) =>
            $"{name} kan ikke lastes ned, fordi det ikke er noe internett. Koble til og prøv igjen. Dette ble "
                + $"prøvd:\n{failures}";

        public override string NotDownloaded(string name, string failures) =>
            $"{name} kan ikke lastes ned fra noen av stedene. Prøv igjen senere, eller be den som laget "
                + $"byggeplanen om hjelp. Dette ble prøvd:\n{failures}";

        public override string AlreadyExists(string path) => $"«{path}» finnes allerede.";

        public override string NearbyNotRead(string files) =>
            "Noen filer på denne PC-en kunne ikke leses, så lunch laster kanskje ned ting som allerede er her. "
                + $"Lukk andre launchere og prøv igjen hvis det betyr noe. Dette kunne ikke leses:\n{files}";

        // The names of Minecraft's files, for the messages about downloads

        public override string MojangVersionFile => "Mojangs versjonsfil";
        public override string MojangJavaList => "Mojangs liste over Java-filer";
        public override string MojangAssetList => "Mojangs liste over spillinnhold";
        public override string MojangVersionList => "Mojangs liste over versjoner";
        public override string MojangNames => "Mojangs navneliste";
        public override string MinecraftAssetList => "Minecrafts liste over spillinnhold";
        public override string NeoForgeInstaller => "Installasjonsprogrammet til NeoForge";
        public override string LoaderInstaller => "Installasjonsprogrammet til loaderen";

        public override string VersionFileFor(string version) => $"Mojangs versjonsfil for Minecraft {version}";

        public override string InstallerOf(string loader, string version) =>
            $"Installasjonsprogrammet til {loader} {version}";

        public override string LibraryFile(string path) => $"Biblioteket {path}";

        public override string AssetFile(string path) => $"Spillinnholdet {path}";

        public override string JavaFile(string path) => $"Java-filen {path}";

        public override string LoaderFile(string path) => $"Loader-filen {path}";

        public override string InstallerStep(string step) => $"Trinnet «{step}» i installasjonen av loaderen";

        // Minecraft and its loaders

        public override string LoaderUnknown(string type) =>
            $"Modpakken trenger en loader som denne versjonen av lunch ikke kjenner, nemlig «{type}». Skaff en "
                + "nyere lunch og prøv igjen.";

        public override string LoaderNotInstallable(string type) =>
            $"Denne versjonen av lunch kan ikke installere loaderen «{type}». Skaff en nyere lunch og prøv igjen.";

        public override string NeoForgeOnlyFor(string supported, string wanted) =>
            $"Denne versjonen av lunch kan bare installere NeoForge for Minecraft {supported}, og modpakken "
                + $"bruker {wanted}. Skaff en nyere lunch og prøv igjen.";

        public override string GameFileChanged(string path) => $"En fil som trengs, mangler eller er endret: «{path}».";

        public override string WrongVersionFile(string wanted, string found) =>
            $"Byggeplanen sier Minecraft {wanted}, men versjonsfilen er for {found}. Be den som laget byggeplanen "
                + "om å rette det.";

        public override string WrongInstaller(string version) =>
            $"Byggeplanen sier NeoForge {version}, men installasjonsprogrammet er for noe annet. Be den som laget "
                + "byggeplanen om å rette det.";

        public override string JavaUnknown(string version, string java) =>
            $"Minecraft {version} trenger en Java som denne versjonen av lunch ikke kjenner, nemlig «{java}». "
                + "Skaff en nyere lunch og prøv igjen.";

        public override string ReplacedDamaged(string name) =>
            $"{name} var skadet eller endret, og ble byttet ut med riktig fil.";

        public override string GameFileUnusable(string name, string reason) =>
            $"{name} kan ikke brukes. Be den som laget byggeplanen om å sjekke versjonene, eller skaff en nyere "
                + $"lunch. Årsak: {reason}";

        public override string InstallerDamaged(string name, string reason) =>
            $"{name} er skadet. Be den som laget byggeplanen om å rette det. Årsak: {reason}";

        public override string LoaderAdvice =>
            "Prøv igjen. Hvis det fortsatt ikke går, er det kanskje et antivirusprogram som blokkerer det, eller "
                + "så må den som laget byggeplanen velge en annen versjon av loaderen.";

        public override string InstallerDidNotMake(string file) =>
            $"Installasjonsprogrammet til loaderen laget ikke «{file}». {LoaderAdvice}";

        public override string MadeWrongFile(string maker, string file) =>
            $"{maker} laget ikke riktig «{file}». {LoaderAdvice}";

        public override string LoaderJavaRefused(string reason) =>
            $"Loaderen kan ikke installeres, fordi Windows nektet å starte Java for den. {LoaderAdvice} Årsak: "
                + $"{reason}";

        public override string LoaderStepFailed(string step, int code, string lastWords) =>
            $"Loaderen kan ikke installeres, fordi trinnet «{step}» mislyktes (kode {code}). {LoaderAdvice} De "
                + $"siste ordene: {lastWords}";

        public override string ToolTooSlow(double minutes) =>
            $"Det ble stoppet, fordi det tok lengre tid enn {minutes} minutter.";

        public override string NotAProgram(string file) =>
            $"Installasjonsprogrammet til loaderen bruker «{file}», som ikke er et program. Be den som laget "
                + "byggeplanen om å velge en annen versjon av loaderen.";

        public override string MissingInside(string name) => $"«{name}» mangler i den.";

        public override string InstallerForOther(string found, string wanted) =>
            $"det er for Minecraft {found}, og modpakken bruker {wanted}.";

        public override string StepDownloads(string step) =>
            $"trinnet «{step}» laster ned noe på en måte som denne versjonen av lunch ikke kjenner.";

        public override string StepUnknown(string step) =>
            $"trinnet «{step}» er av en type som denne versjonen av lunch ikke kjenner.";

        public override string NoListOfNames => "Mojangs navneliste trengs, og denne Minecraft har ingen.";

        public override string AsksForUnknown(string name) =>
            $"det spørres etter «{name}», som denne versjonen av lunch ikke kjenner.";

        public override string GameAsksForUnknown(string name) =>
            $"Spillet spør etter «{name}», som denne versjonen av lunch ikke kjenner. Skaff en nyere lunch og "
                + "prøv igjen.";

        public override string NotALibrary(string name) => $"«{name}» er ikke navnet på et bibliotek.";

        public override string NotAFileName(string name) => $"«{name}» kan ikke brukes som filnavn.";

        public override string MinecraftTooOld =>
            "denne Minecraft er eldre enn 1.19, og slike kan lunch ikke starte ennå.";

        public override string TwoFilesFor(string path) => $"to forskjellige filer er oppført for «{path}».";

        public override string MinecraftUnknown(string version) =>
            $"Mojang kjenner ikke til Minecraft {version}. Rett versjonen og prøv igjen.";

        public override string InstallerNotFound(string loader, string version, string minecraft, string address, string reason) =>
            $"Installasjonsprogrammet til {loader} {version} for Minecraft {minecraft} ble ikke funnet. Sjekk "
                + $"versjonen og prøv igjen. Adressen ville vært {address}. Årsak: {reason}";

        public override string NoUsableHash(string loader, string version) =>
            $"Serveren til {loader} ga ingen brukbar hash for versjon {version}. Prøv igjen senere.";

        // Installing

        public override string PacksNotRead(string reason) =>
            "De installerte modpakkene kan ikke leses. Sjekk at lunch har lov til å åpne mappen deres, og start "
                + $"lunch på nytt. Årsak: {reason}";

        public override string PackUnusable(string reason) =>
            "Denne modpakken kan ikke brukes, fordi fillisten mangler eller er skadet. Ingenting i mappen ble "
                + $"endret, så verdenene er der fortsatt. Årsak: {reason}";

        public override string PackWithoutMinecraft(string folder) =>
            "Denne modpakken kan ikke spilles, fordi en eldre lunch installerte den uten Minecraft. Flytt mappen "
                + $"«{folder}» til et annet sted, trykk på «{LookAgain}» og installer den på nytt. Verdenene blir "
                + "værende i mappen du flyttet, under «game\\saves».";

        public override string PackWithoutLoader(string loader, string folder) =>
            $"Denne modpakken kan ikke spilles, fordi en eldre lunch installerte den uten loaderen, {loader}. "
                + $"Flytt mappen «{folder}» til et annet sted, trykk på «{LookAgain}» og installer den på nytt. "
                + "Verdenene blir værende i mappen du flyttet, under «game\\saves».";

        public override string Installed(string name) => $"{name} ble installert.";

        public override string NotInstalled(string name, string reason) => $"{name} ble ikke installert. {reason}";

        public override string FilesNotSaved(string reason) =>
            "Filene kan ikke lagres. Sjekk at disken ikke er full, og at lunch har lov til å bruke sin egen "
                + $"mappe, og prøv igjen. Årsak: {reason}";

        public override string AlreadyInstalled => "Den er allerede installert.";

        public override string PlaceIsTaken =>
            "Det ligger allerede noe annet der den skal være. Flytt det til et annet sted og prøv igjen. Hvis "
                + "det var en modpakke før, kan verdenene fortsatt ligge der.";

        public override string BlueprintFileIsLink =>
            "En av byggeplanens filer er en lenke, og bare vanlige filer og mapper er tillatt. Be den som laget "
                + "byggeplanen om å bytte den ut.";

        public override string FileUsedAsFolder(string file, string path) =>
            $"Byggeplanen har en fil «{file}», og trenger også en mappe med det navnet for «{path}». Be den som "
                + "laget byggeplanen om å gi en av dem nytt navn.";

        public override string BlueprintFileNotRead(string reason) =>
            "En av byggeplanens filer kan ikke leses. Sjekk at den fortsatt finnes og ikke er åpen i et annet "
                + $"program, og prøv igjen. Årsak: {reason}";

        public override string UnfinishedCleanedUp =>
            "En installasjon eller oppdatering som ikke ble ferdig sist, ble ryddet opp.";

        public override string LeftoversStay(string reason) =>
            "Rester etter en installasjon eller oppdatering kunne ikke ryddes opp. De tar bare plass, og lunch "
                + $"prøver igjen ved neste start. Årsak: {reason}";

        // Updating and repairing

        public override string BlueprintGone =>
            "Byggeplanen er ikke der lenger. Sjekk at mappen eller disken er koblet til, og se på nytt.";

        public override string UpdateNotChecked(string name, string reason) =>
            $"lunch kunne ikke sjekke om det finnes en oppdatering for {name}, fordi byggeplanens filer ikke kan "
                + $"leses. Trykk på «{LookAgain}» for å prøve en gang til. Årsak: {reason}";

        public override string NotUpdatedInUse(string name, string reason) =>
            $"{name} ble ikke oppdatert, fordi mappen ikke kan brukes. Sjekk at den ikke spilles eller endres i "
                + $"et annet lunch-vindu, og prøv igjen. Årsak: {reason}";

        public override string NotRepairedInUse(string name, string reason) =>
            $"{name} ble ikke reparert, fordi mappen ikke kan brukes. Sjekk at den ikke spilles eller endres i et "
                + $"annet lunch-vindu, og prøv igjen. Årsak: {reason}";

        public override string NotUpdated(string name, string reason) => $"{name} ble ikke oppdatert. {reason}";

        public override string NotRepaired(string name, string reason) => $"{name} ble ikke reparert. {reason}";

        public override string NotUpdatedAndUnchanged(string name, string reason) =>
            $"{name} ble ikke oppdatert, og er fortsatt som før. {reason}";

        public override string NotRepairedAndUnchanged(string name, string reason) =>
            $"{name} ble ikke reparert, og er fortsatt som før. {reason}";

        public override string VersionChange(string before, string after) => $"fra {before} til {after}";

        public override string MinecraftWithout(string version) => $"Minecraft {version} uten loader";

        public override string MinecraftWith(string version, string loader, string loaderVersion) =>
            $"Minecraft {version} med {loader} {loaderVersion}";

        public override string EditionChange(string version) => $"fra én utgave av {version} til en annen";

        public override string FolderIsLink(string target) =>
            $"En av modpakkens mapper er en lenke til «{target}», og lunch endrer ikke filer utenfor modpakken. "
                + "Bytt ut lenken med en vanlig mappe og prøv igjen.";

        public override string ListOfChangesEmpty => "Listen over endringer er tom.";

        public override string PutBack =>
            "Den siste oppdateringen eller reparasjonen av denne modpakken ble avbrutt, så lunch la alt tilbake "
                + "som det var. Du kan prøve igjen.";

        public override string Stuck(string reason) =>
            "En oppdatering eller reparasjon av denne modpakken stoppet halvveis, og lunch kan ikke legge "
                + "tilbake de gamle filene ennå. De ligger trygt i mappen «update» i modpakkens mappe, så ikke "
                + $"slett den. Løs årsaken nedenfor og trykk på «{LookAgain}». Årsak: {reason}";

        public override string Updated(string name) => $"{name} ble oppdatert.";

        public override string WentTo(string change) => $"Den gikk {change}.";

        public override string UpdatedFiles(int added, int replaced, int removed) =>
            $"Filer lagt til: {added}, byttet ut: {replaced}, fjernet: {removed}.";

        public override string SettingsKept(int count, string files) =>
            $"{(count == 1 ? "Én innstillingsfil" : $"{count} innstillingsfiler")} som var endret på denne PC-en, "
                + $"ble beholdt: {files}.";

        public override string WorldsCopied =>
            "Kopier av verdenene fra før oppdateringen ligger i modpakkens mappe «backups». lunch sletter dem "
                + "aldri, så gjør det selv når du ikke trenger dem lenger.";

        public override string YoursKeptAfterRemoval(string path) =>
            $"Byggeplanen har ikke lenger {path}, men din ble beholdt.";

        public override string ChangedKeptAfterRemoval(string path) =>
            $"Byggeplanen har ikke lenger {path}, men den ble beholdt fordi den var endret på denne PC-en. Slett "
                + "den hvis du ikke trenger den.";

        public override string YoursKeptOverNewer(string path) =>
            $"Byggeplanen har en ny versjon av {path}, men din ble beholdt fordi det ikke er den lunch "
                + "installerte. Slett din før neste oppdatering for å få byggeplanens versjon.";

        public override string YoursInTheWay(string path) =>
            $"Byggeplanen har nå {path}, men du hadde allerede noe eget på det stedet. Ditt ble beholdt, så "
                + "modpakken virker kanskje ikke som i byggeplanen.";

        public override string FileChangedMeanwhile =>
            "En av modpakkens filer ble endret under oppdateringen. Lukk Minecraft hvis det kjører, og prøv "
                + "igjen.";

        public override string PackFileInUse(string reason) =>
            "En av modpakkens filer kan ikke endres. Lukk Minecraft og andre programmer som bruker modpakkens "
                + $"mappe, og prøv igjen. Årsak: {reason}";

        public override string NothingToRepair(string name) => $"{name} har ingenting å reparere. Alle filene er der.";

        public override string Repaired(string name, int count) =>
            $"{name} ble reparert, med de samme versjonene som før. Filer som manglet eller var skadet: {count}.";

        public override string WorldsNotCopied(string reason) =>
            "Oppdateringen endrer versjonen av Minecraft eller loaderen, og lunch kunne ikke kopiere verdenene "
                + "først. Sjekk at disken ikke er full og at ingen andre programmer bruker verdenene, og prøv "
                + $"igjen. Årsak: {reason}";

        // Playing

        public override string StillRunning =>
            "Spillet kjører fortsatt. Lukk det, eller programmet som har spillets logg åpen, og prøv igjen.";

        public override string PackInUse(string reason) =>
            "Modpakken ble ikke startet, fordi mappen ikke kan brukes. Sjekk at den ikke spilles eller endres i "
                + $"et annet lunch-vindu, og prøv igjen. Årsak: {reason}";

        public override string NotStarted(string name, string reason) => $"{name} ble ikke startet. {reason}";

        public override string NotStartedReinstall(string name, string reason) =>
            $"{name} ble ikke startet. {reason} Hvis dette fortsetter å skje, flytt modpakkens mappe til et annet "
                + $"sted, trykk på «{LookAgain}» og installer den på nytt. Verdenene blir værende i mappen du "
                + "flyttet, under «game\\saves».";

        public override string Started(string name) => $"{name} ble startet.";

        public override string Closed(string name) => $"{name} ble lukket.";

        public override string JavaRefused(string name, string reason) =>
            $"{name} ble ikke startet, fordi Windows nektet å starte Java for den. Kanskje et antivirusprogram "
                + $"blokkerer det. Årsak: {reason}";

        public override string NoProgramStarted => "Ingen nye programmer ble startet.";

        public override string Crashed(string name, int code) =>
            $"{name} stoppet med en feil (kode {code}). Spillets egen logg sier hva som skjedde. Se på de siste "
                + "linjene, eller send den til noen som kan hjelpe.";

        public override string CrashedEarly(string name, int code) =>
            $"{name} stoppet med en feil (kode {code}) før spillet skrev sin egen logg. Start PC-en på nytt og "
                + "prøv igjen. Hvis det ikke hjelper, trenger modpakken kanskje mer minne enn denne PC-en har "
                + "ledig.";

        public override string GameFolderMissing(string folder) => $"Spillmappen mangler: «{folder}».";

        public override string NotStartedGameDamaged(string name, string files) =>
            $"{name} ble ikke startet, fordi noen av filene mangler eller er skadet. Trykk på «{Repair}» for å "
                + "hente tilbake akkurat de samme. Verdenene, innstillingene og de egne moddene dine blir som de "
                + $"er. Dette mangler eller er skadet:\n{files}";

        public override string NotStartedModsDamaged(string name, string files) =>
            $"{name} ble ikke startet, fordi noen av filene mangler eller er skadet. Trykk på «{Repair}» for å "
                + "hente tilbake akkurat de samme. Verdenene, innstillingene og de egne moddene dine blir som de "
                + $"er. Hvis du fjernet dem med vilje, trykk på «{PlayAnyway}». Dette mangler eller er "
                + $"skadet:\n{files}";

        // The questions about a new blueprint

        public override string MakeIntro =>
            "Gjør en spillmappe, for eksempel en instans fra XMCL, om til en byggeplan. Spillmappen blir som den "
                + "er, og ingenting publiseres.";

        public override string ChooseGameFolder => "Velg spillmappe";
        public override string GameFolder => "Spillmappe";
        public override string PickGameFolder => "Velg spillmappen, med «mods» og «config» i";
        public override string Name => "Navn";
        public override string FolderName => "Mappenavn";
        public override string FolderNameTip => "Ikke endre det når venner har modpakken, ellers får de en til.";
        public override string SuchAsVersion => "For eksempel 1.20.1";
        public override string SuchAsLoader => "For eksempel 47.1.106, eller tomt for ingen";
        public override string ChooseWhereToSave => "Velg lagringssted";
        public override string PickWhereToSave => "Velg hvor byggeplanen skal lagres";
        public override string SaveItIn => "Lagres i, for eksempel din kopi av repoet med byggeplaner";
        public override string NotMadeSeeNotice => "Den ble ikke laget. Meldingen nedenfor sier hvorfor.";
        public override string MakeBlueprint => "Lag byggeplan";
        public override string ChooseGameFolderFirst => "Velg spillmappen først.";
        public override string TypeAName => "Skriv et navn.";
        public override string TypeAFolderName => "Skriv et mappenavn.";
        public override string TypeAVersion => "Skriv versjonen av Minecraft, for eksempel 1.20.1.";
        public override string ChooseWhereToSaveIt => "Velg hvor den skal lagres.";

        public override string Progress(string what, int finished, int total) => $"{what}: {finished} av {total}";

        public override string LookingUpVersions => "Slår opp versjonene";
        public override string ReadingMods => "Leser modder og pakker";
        public override string AskingModrinth => "Spør Modrinth hvilke modder det har";
        public override string CopyingFiles => "Kopierer de andre filene";

        // Making a blueprint

        public override string NotAGameFolder(string path) =>
            $"«{path}» ser ikke ut som en spillmappe. Velg mappen som har «mods» og «config» i seg.";

        public override string OtherLoader(string loader, string version) =>
            $"Denne spillmappen bruker {loader} {version}, og denne versjonen av lunch kan bare installere "
                + "NeoForge. Velg en annen mappe.";

        public override string BlueprintNotMade(string name, string reason) =>
            $"Byggeplanen for {name} ble ikke laget. {reason}";

        public override string MakingNeedsInternet =>
            "Det er ikke noe internett, og lunch trenger det for å slå opp versjonene og moddene. Koble til og "
                + "prøv igjen.";

        public override string AddressNotFound(string reason) =>
            "Den offisielle adressen til Minecraft eller NeoForge kan ikke slås opp. Prøv igjen senere. Årsak: "
                + $"{reason}";

        public override string FileNotReadOrSaved(string reason) =>
            "En fil kan ikke leses eller lagres. Lukk spillet og andre programmer som bruker den, sjekk at "
                + $"disken ikke er full, og prøv igjen. Årsak: {reason}";

        public override string FileNotReadOrCopied(string path, string reason) =>
            $"{path} kan ikke leses eller kopieres. Lukk spillet og andre programmer som bruker den, sjekk at "
                + $"disken ikke er full, og prøv igjen. Årsak: {reason}";

        public override string BadFolderName(string name) =>
            $"«{name}» kan ikke være navnet på en mappe. Bruk bokstaver, sifre og bindestreker.";

        public override string NotInsideGameFolder =>
            "Den kan ikke lagres inne i spillmappen, fordi lunch lar den være som den er. Velg en annen mappe å "
                + "lagre i.";

        public override string BlueprintExists(string path) =>
            $"Det ligger allerede noe i «{path}». lunch bytter det ikke ut, fordi du kanskje har endret det for "
                + "hånd. Flytt eller slett det først, eller velg et annet mappenavn.";

        public override string ModrinthSilent(string reason) =>
            $"Modrinth kan ikke spørres om hvilke modder det har. Prøv igjen senere. Årsak: {reason}";

        public override string AnswerNotUnderstood(string reason) =>
            $"Det kom et svar som denne versjonen av lunch ikke forstår. {reason}";

        public override string MakingLeftoversStay(string reason) =>
            "Rester etter å ha laget en byggeplan kunne ikke slettes. Slett dem selv, så de ikke blir publisert "
                + $"ved et uhell. Årsak: {reason}";

        // What ended up where in a new blueprint

        public override string TryItNow =>
            "Listen over byggeplaner viser nå denne mappen, så du kan installere modpakken og prøve den. "
                + $"«{UseGitHub}» går tilbake.";

        public override string CheckBeforePublishing => "Sjekk dette før du publiserer den";
        public override string WhatEndedUpWhere => "Hva som havnet hvor";

        public override string CheckTheseThings(string folder, string name) =>
            $"Sjekk disse tingene i «{folder}» før du publiserer {name}.";

        public override string MadeWithMemory(string name, string folder, string versions, int memory) =>
            $"{name} er nå en byggeplan i «{folder}». Den bruker {versions} og {memory} MB minne.";

        public override string MadeWithUsualMemory(string name, string folder, string versions, int memory) =>
            $"{name} er nå en byggeplan i «{folder}». Den bruker {versions} og de {memory} MB minne som er vanlig "
                + "for lunch. Legg til «memoryMb» i blueprint.json for en annen mengde.";

        public override string NotOnModrinth => "Ikke på Modrinth";

        public override string NotOnModrinthAdvice =>
            "De som laget dem, tillater kanskje ikke at de deles, og et offentlig repo deler dem med alle. Hvis "
                + "du er usikker på en av dem, slett den fra «files». Legg den så til i «downloads» i "
                + "blueprint.json med sha1 og en offisiell adresse, eller legg Modrinths fil av samme modd i "
                + "spillet ditt og lag byggeplanen på nytt.";

        public override string TooLargeForGitHub => "Større enn GitHub tillater";

        public override string TooLargeForGitHubAdvice =>
            "GitHub avviser filer over 100 MB, så publiseringen vil mislykkes. Slett dem fra «files», og legg "
                + "dem til i «downloads» i blueprint.json med sha1 og en adresse.";

        public override string MaybePrivate => "Har kanskje noe privat i seg";

        public override string MaybePrivateAdvice =>
            "Åpne dem og fjern det andre ikke bør se. lunch finner ikke alt, så se også på de andre "
                + "innstillingene.";

        public override string LeftOutForName => "Utelatt på grunn av et spillernavn";

        public override string LeftOutForNameAdvice =>
            "Hvis modpakken trenger en av dem, kopier den til «files» selv og fjern navnet.";

        public override string UnusualPlace => "På et uvanlig sted";

        public override string UnusualPlaceAdvice =>
            "lunch vet ikke hva disse er til. Slett dem fra «files» hvis modpakken ikke trenger dem.";

        public override string FromSharedFolder => "Fra en delt mappe";

        public override string FromSharedFolderAdvice =>
            "Disse mappene er lenker, så de kan også ha ting fra de andre modpakkene dine. Fjern det denne "
                + "modpakken ikke trenger, fra «files» og fra «downloads» i blueprint.json.";

        public override string IsReally(string path, string target) => $"{path} er egentlig {target}";

        public override string DownloadedFromModrinth => "Lastes ned fra Modrinth";
        public override string CopiedIntoFiles => "Kopiert til «files»";
        public override string LeftOut => "Utelatt";

        public override string LeftOutAdvice =>
            "Hvis modpakken likevel trenger noe av dette, kopier det til «files» selv.";

        public override string FolderWithFiles(string folder, int count) =>
            $"{folder} ({count} {(count == 1 ? "fil" : "filer")})";

        // Why a file was left out, or has to be checked. Each comes after the name of the file and a colon.

        public override string WorldsAndBackups => "verdener og sikkerhetskopier";
        public override string ScreenshotsAndRecordings => "skjermbilder og opptak";
        public override string Logs => "logger";
        public override string MinecraftFiles => "Minecrafts egne filer";
        public override string MadeAgain => "lages på nytt av spillet eller moddene";
        public override string SaysWhoPlays => "sier hvem som spiller, eller hvor";
        public override string OfTheLauncher => "hører til launcheren";
        public override string OfTheSystem => "laget av systemet";
        public override string OfGit => "laget for git";
        public override string ModSwitchedOff => "en modd som er slått av";
        public override string LinkToNothing => "en lenke til noe som er borte";
        public override string LinkInACircle => "en lenke til en mappe som den selv ligger i";
        public override string HasPlayerName => "har et spillernavn";
        public override string HasPlayerNameInside => "har et spillernavn i seg";
        public override string HasMinecraftCode => "har Minecrafts egen kode";
        public override string TooLargeToLookInside => "for stor til at lunch kan se inni";
        public override string PasswordOrKey => "et passord eller en nøkkel";
        public override string ServerAddress => "adressen til en server";
        public override string WindowsUserFolder => "mappen til en Windows-bruker";

        public override string OnLine(string what, int line) => $"{what} (linje {line})";

        public override string OnLines(string what, string lines) => $"{what} (linjer {lines})";
    }
}
