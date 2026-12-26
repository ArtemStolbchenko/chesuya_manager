namespace lunch.Languages
{
    internal sealed class Polish : Texts
    {
        public override string Code => "pl";
        public override string LanguageName => "Polski";
        public override string AppName => "lunch";

        // The window

        public override string LanguageLabel => "Język";
        public override string Username => "Nazwa gracza";
        public override string UsernameHint => "Wpisz nazwę gracza, aby zagrać";
        public override string MakeABlueprint => "Utwórz schemat";
        public override string WhatLunchDid => "Co zrobił lunch";
        public override string Close => "Zamknij";

        // The list of blueprints

        public override string Blueprints => "Schematy";
        public override string LookAgain => "Sprawdź ponownie";
        public override string UseGitHub => "Użyj GitHuba";
        public override string ChooseFolder => "Wybierz folder";
        public override string ChooseBlueprintFolder => "Wybierz folder, w którym są twoje schematy";
        public override string Install => "Zainstaluj";
        public override string Update => "Zaktualizuj";
        public override string Repair => "Napraw";
        public override string Play => "Graj";
        public override string PlayAnyway => "Graj mimo to";
        public override string Playing => "Gra trwa";
        public override string LookingForBlueprints => "Szukanie schematów...";
        public override string LookingForChanges => "Szukanie zmian...";
        public override string Installing => "Instalowanie...";
        public override string Updating => "Aktualizowanie...";
        public override string Repairing => "Naprawianie...";

        public override string InstallingFiles(int finished, int total) =>
            $"Instalowanie, pobrane pliki: {finished} z {total}";

        public override string UpdatingFiles(int finished, int total) =>
            $"Aktualizowanie, pobrane pliki: {finished} z {total}";

        public override string RepairingFiles(int finished, int total) =>
            $"Naprawianie, pobrane pliki: {finished} z {total}";

        public override string GettingMinecraft(int finished, int total) =>
            $"Przygotowywanie Minecrafta, gotowe pliki: {finished} z {total}";

        public override string UpdateNote(string change) =>
            $"Aktualizacja przejdzie {change}. Twoje światy zostaną najpierw skopiowane w bezpieczne miejsce.";

        public override string ModsDamaged =>
            $"Brakuje niektórych modów lub pakietów albo są uszkodzone. „{Repair}” przywróci dokładnie te same.";

        public override string GameDamaged =>
            $"Brakuje niektórych plików gry albo są uszkodzone. „{Repair}” przywróci te same wersje.";

        public override string NoBlueprintsInRepo(string repo, string folderName) =>
            $"W {repo} nie ma jeszcze schematów. Pojawią się tutaj, gdy właściciel doda folder o nazwie "
                + $"„{folderName}”, a w nim po jednym folderze na każdy schemat.";

        public override string NoBlueprintsInFolder(string folder, string folderName) =>
            $"W „{folder}” nie ma schematów. Wybierz folder, w którym jest folder o nazwie „{folderName}”, a w "
                + "nim po jednym folderze na każdy schemat.";

        // Usernames

        public override string UsernameLetters =>
            "Nazwa gracza może zawierać tylko litery od A do Z, cyfry i podkreślenia.";

        public override string UsernameTooShort(int min) =>
            $"Nazwa gracza musi mieć co najmniej {min} {Plural(min, "znak", "znaki", "znaków")}.";

        public override string UsernameTooLong(int max) =>
            $"Nazwa gracza może mieć najwyżej {max} {Plural(max, "znak", "znaki", "znaków")}.";

        // The event log

        public override string LunchStarted => "Uruchomiono lunch.";

        public override string LunchCrashed(string details) =>
            "lunch musiał się zamknąć z powodu błędu w samym lunch. "
                + $"Uruchom go ponownie i wyślij to zdarzenie komuś, kto może pomóc:\n{details}";

        public override string CopyAll => "Kopiuj wszystko";
        public override string Copied => "Skopiowano";
        public override string Details => "Szczegóły";
        public override string Dismiss => "Ukryj";
        public override string Info => "Informacja";
        public override string Warning => "Uwaga";
        public override string Problem => "Problem";

        public override string AndMore(int count) => $"i jeszcze {count}";

        public override string AboutPack(string pack) => $"Paczka: {pack}";

        public override string AboutFile(string file) => $"Plik: {file}";

        public override string AboutPackAndFile(string pack, string file) => $"Paczka: {pack}, plik: {file}";

        public override string EntryDamaged => "Ten wpis w dzienniku jest uszkodzony i nie można go pokazać.";

        public override string LogNotRead(string reason) =>
            "Nie można otworzyć lub zapisać dziennika. Starszych wpisów nie widać, a nowe mogą zniknąć po "
                + "ponownym uruchomieniu, ale lunch działa dalej. Sprawdź, czy dysk nie jest pełny i czy lunch "
                + $"może używać tego pliku. Powód: {reason}";

        public override string LogNotSaved(string reason) =>
            "Nie można otworzyć lub zapisać dziennika. To, co dzieje się teraz, może zniknąć po ponownym "
                + "uruchomieniu, ale lunch działa dalej. Sprawdź, czy dysk nie jest pełny i czy lunch może używać "
                + $"tego pliku. Powód: {reason}";

        public override string LogNotCopied(string reason) =>
            $"Nie udało się skopiować dziennika. Spróbuj ponownie. Powód: {reason}";

        public override string NoClipboard => "Schowek jest niedostępny.";

        // The settings

        public override string SettingsNotOpened(string reason) =>
            "Nie można otworzyć ustawień, więc lunch uruchamia się bez nich. Zamknij inne programy, które mogą "
                + $"używać tego pliku, i uruchom lunch ponownie. Powód: {reason}";

        public override string SettingsDamaged(string keptAs, string reason) =>
            "Ustawienia są uszkodzone, więc lunch uruchamia się bez nich. Wpisz ponownie nazwę gracza. "
                + $"Uszkodzony plik zachowano jako {keptAs}. Powód: {reason}";

        public override string SettingsDamagedAndNotRenamed(string renaming, string reason) =>
            "Ustawienia są uszkodzone, więc lunch uruchamia się bez nich. Wpisz ponownie nazwę gracza. Nie udało "
                + $"się zmienić nazwy uszkodzonego pliku: {renaming} Powód: {reason}";

        public override string SettingsNotSaved(string reason) =>
            "Nie można zapisać ustawień. lunch używa ich do zamknięcia i spróbuje ponownie przy następnej "
                + $"zmianie. Sprawdź, czy dysk nie jest pełny i czy lunch może używać tego pliku. Powód: {reason}";

        // Where blueprints come from

        public override string FolderNotFound(string folder) =>
            $"Nie znaleziono folderu „{folder}”. Jeśli jest na innym dysku, podłącz go i sprawdź ponownie. W "
                + "przeciwnym razie wybierz folder jeszcze raz.";

        public override string FolderNotRead(string folder, string reason) =>
            $"Nie można odczytać folderu „{folder}”. Upewnij się, że lunch może go otworzyć, i sprawdź ponownie. "
                + $"Powód: {reason}";

        public override string BlueprintsFetched(string address) => $"Najnowsze schematy pobrano z {address}.";

        public override string BlueprintsNotFetched(string address, string reason) =>
            $"Nie można pobrać schematów z {address}. {reason} Sprawdź ponownie później albo wybierz folder, w "
                + "którym są schematy.";

        public override string ChangesNotFound(string reason, string age) =>
            $"lunch nie mógł poszukać zmian. {reason} Ostatnio te schematy sprawdzono {age}.";

        public override string LessThanAnHourAgo => "mniej niż godzinę temu";
        public override string AnHourAgo => "godzinę temu";
        public override string ADayAgo => "dzień temu";

        public override string HoursAgo(int count) => $"{count} {Plural(count, "godzinę", "godziny", "godzin")} temu";

        public override string DaysAgo(int count) => $"{count} {Plural(count, "dzień", "dni", "dni")} temu";

        public override string CopyReplaced(string address) =>
            $"Kopia {address} na tym komputerze była uszkodzona lub zmieniona, więc lunch zastępuje ją świeżą. "
                + "Nie dotyczy to zainstalowanych paczek.";

        public override string OtherWindowIsLooking(string reason) =>
            $"Być może robi to właśnie inne okno lunch. Powód: {reason}";

        // What is wrong with a blueprint, or with another file that has fields

        public override string BlueprintUnusable(string id, string problem) =>
            $"Nie można użyć schematu „{id}”: {problem}";

        public override string FilesNotRead(string reason) => $"nie można odczytać jego plików. {reason}";

        public override string FileMissing(string file) => $"brakuje {file}.";

        public override string NotJson(string file, long line) =>
            $"{file} nie jest poprawnym plikiem JSON (wiersz {line}).";

        public override string TextDamaged(string file) => $"{file} zawiera uszkodzony tekst.";

        public override string NeedsNewerLunch => "wymaga nowszej wersji lunch.";

        public override string ItemIsLink(string path) =>
            $"„{path}” to dowiązanie. Dozwolone są tylko zwykłe pliki i foldery.";

        public override string DownloadAlsoBundled(string field, string path, string folder) =>
            $"„{field}” to „{path}”, a ten plik jest też w „{folder}”.";

        public override string NotAnObject => "plik musi zawierać obiekt JSON.";
        public override string FileIsEmpty => "Plik jest pusty.";
        public override string SettingsAreEmpty => "W pliku nie ma żadnych ustawień.";

        public override string FieldInvalid(string field, string problem) => $"„{field}” {problem}.";

        public override string MustBeObject => "musi być obiektem JSON";
        public override string UnknownField => "nie jest znanym polem";
        public override string WrittenTwice => "występuje dwa razy";
        public override string IsMissing => "nie zostało podane";
        public override string CannotBeEmpty => "nie może być puste";
        public override string MustBeInsidePack => "musi być miejscem wewnątrz paczki, na przykład „mods/my-mod.jar”";
        public override string NotAFolderName => "nie może być nazwą folderu";
        public override string MustBeHttps => "musi być adresem https";
        public override string MustBeSha1 => "musi mieć 40 znaków, tylko 0-9 i a-f";
        public override string MustBeText => "musi być tekstem";
        public override string MustBeWholeNumber => "musi być liczbą całkowitą";
        public override string MustBeList => "musi być listą";
        public override string MustBeTexts => "musi być tekstem albo listą tekstów";
        public override string MustListAPlace => "musi zawierać co najmniej jedno miejsce";
        public override string MustBeExactVersion => "musi być dokładną wersją, a nie „latest”";
        public override string MustBeAboveZero => "musi być większe od 0";
        public override string MustAllowOrDisallow => "musi mieć wartość „allow” lub „disallow”";
        public override string NewerKindOfInstaller => "jest nowszego rodzaju, niż zna ta wersja lunch";
        public override string UnknownWindows => "jest wersją Windows, której lunch nie zna";

        public override string MustBe(int value) => $"musi mieć wartość {value}";

        public override string PathUsedTwice(string path) => $"to „{path}”, a tej ścieżki używa już inne pobieranie";

        public override string NotUsedOnWindows(string value) => $"to „{value}”, a tego nie używa się w Windows";

        // Internet

        public override string NoInternet => "Brak internetu.";
        public override string ServerSilent => "Serwer nie odpowiedział na czas.";
        public override string RepoNotFound => "Repozytorium nie istnieje albo nie każdy może je odczytać.";
        public override string NoLogin => "lunch nigdy się nie loguje.";

        public override string ServerNotReached(string reason) => $"Nie można połączyć się z serwerem. {reason}";

        public override string FileGone(string status) => $"Tego pliku już tam nie ma. Serwer odpowiedział „{status}”.";

        public override string ServerAnswered(string status) => $"Serwer odpowiedział „{status}”.";

        public override string RepoNotReached(string reason) =>
            $"Nie można połączyć się z repozytorium. Powód: {reason}.";

        public override string CopyDamaged(string reason) => $"Kopia na tym komputerze jest uszkodzona. {reason}";

        // Downloads

        public override string PlaceUnknown =>
            "Pominięto, bo ta wersja lunch nie zna takiego rodzaju miejsca. Nowsza może je znać.";

        public override string PlaceNotTried => "Nie próbowano, bo nie ma internetu.";
        public override string WrongFile => "Jest tam inny plik niż ten, z którym powstał ten schemat.";
        public override string NearbyCopyDamaged => "Ta kopia jest uszkodzona albo właśnie się zmieniła.";

        public override string CutOffByServer =>
            "Pobieranie zostało przerwane. Serwer przestał wysyłać dane albo był o wiele za wolny.";

        public override string CutOff(string reason) => $"Pobieranie zostało przerwane. {reason}";

        public override string DownloadedElsewhere(string name, string place, string failures) =>
            $"Pobrano z {place}: {name}. Wcześniej to nie zadziałało:\n{failures}";

        public override string NoGoodCopy(string name) =>
            $"{name} pochodzi ze schematu i nie da się tego pobrać, a na tym komputerze nie ma dobrej kopii. "
                + "Jeśli schemat się zmienił, zamiast tego zaktualizuj paczkę.";

        public override string NotDownloadedOffline(string name, string failures) =>
            $"Nie można pobrać {name}, bo nie ma internetu. Połącz się i spróbuj ponownie. Czego "
                + $"próbowano:\n{failures}";

        public override string NotDownloaded(string name, string failures) =>
            $"Nie można pobrać {name} z żadnego miejsca. Spróbuj później albo poproś o pomoc autora schematu. "
                + $"Czego próbowano:\n{failures}";

        public override string AlreadyExists(string path) => $"„{path}” już istnieje.";

        public override string NearbyNotRead(string files) =>
            "Nie udało się odczytać niektórych plików na tym komputerze, więc lunch może pobierać rzeczy, które "
                + "już tu są. Jeśli to ważne, zamknij inne launchery i spróbuj ponownie. Czego nie udało się "
                + $"odczytać:\n{files}";

        // The names of Minecraft's files, for the messages about downloads

        public override string MojangVersionFile => "plik wersji od Mojang";
        public override string MojangJavaList => "lista plików Javy od Mojang";
        public override string MojangAssetList => "lista zasobów od Mojang";
        public override string MojangVersionList => "lista wersji od Mojang";
        public override string MojangNames => "lista nazw od Mojang";
        public override string MinecraftAssetList => "lista zasobów Minecrafta";
        public override string NeoForgeInstaller => "instalator NeoForge";
        public override string LoaderInstaller => "instalator loadera";

        public override string VersionFileFor(string version) => $"plik wersji Minecrafta {version} od Mojang";

        public override string InstallerOf(string loader, string version) => $"instalator {loader} {version}";

        public override string LibraryFile(string path) => $"plik biblioteki {path}";

        public override string AssetFile(string path) => $"plik zasobów {path}";

        public override string JavaFile(string path) => $"plik Javy {path}";

        public override string LoaderFile(string path) => $"plik loadera {path}";

        public override string InstallerStep(string step) => $"krok „{step}” instalatora loadera";

        // Minecraft and its loaders

        public override string LoaderUnknown(string type) =>
            $"Paczka wymaga loadera „{type}”, którego ta wersja lunch nie zna. Pobierz nowszą wersję lunch i "
                + "spróbuj ponownie.";

        public override string LoaderNotInstallable(string type) =>
            $"Ta wersja lunch nie potrafi zainstalować loadera „{type}”. Pobierz nowszą wersję lunch i spróbuj "
                + "ponownie.";

        public override string NeoForgeOnlyFor(string supported, string wanted) =>
            $"Ta wersja lunch potrafi zainstalować NeoForge tylko dla Minecrafta {supported}, a paczka używa "
                + $"{wanted}. Pobierz nowszą wersję lunch i spróbuj ponownie.";

        public override string GameFileChanged(string path) =>
            $"Brakuje potrzebnego pliku albo został zmieniony: „{path}”.";

        public override string WrongVersionFile(string wanted, string found) =>
            $"Schemat podaje Minecrafta {wanted}, ale plik wersji jest dla {found}. Poproś autora schematu, żeby "
                + "to poprawił.";

        public override string WrongInstaller(string version) =>
            $"Schemat podaje NeoForge {version}, ale instalator jest do czegoś innego. Poproś autora schematu, "
                + "żeby to poprawił.";

        public override string JavaUnknown(string version, string java) =>
            $"Minecraft {version} wymaga Javy „{java}”, której ta wersja lunch nie zna. Pobierz nowszą wersję "
                + "lunch i spróbuj ponownie.";

        public override string ReplacedDamaged(string name) =>
            $"Uszkodzone lub zmienione: {name}. Zastąpiono właściwym plikiem.";

        public override string GameFileUnusable(string name, string reason) =>
            $"Nie można tego użyć: {name}. Poproś autora schematu o sprawdzenie wersji albo pobierz nowszą wersję "
                + $"lunch. Powód: {reason}";

        public override string InstallerDamaged(string name, string reason) =>
            $"Uszkodzony plik: {name}. Poproś autora schematu, żeby to poprawił. Powód: {reason}";

        public override string LoaderAdvice =>
            "Spróbuj ponownie. Jeśli nadal się nie udaje, być może blokuje to program antywirusowy albo autor "
                + "schematu musi wybrać inną wersję loadera.";

        public override string InstallerDidNotMake(string file) =>
            $"Instalator loadera nie utworzył „{file}”. {LoaderAdvice}";

        public override string MadeWrongFile(string maker, string file) =>
            $"Plik „{file}” jest nieprawidłowy. Utworzył go {maker}. {LoaderAdvice}";

        public override string LoaderJavaRefused(string reason) =>
            $"Nie można zainstalować loadera, bo Windows nie pozwolił uruchomić jego Javy. {LoaderAdvice} Powód: "
                + $"{reason}";

        public override string LoaderStepFailed(string step, int code, string lastWords) =>
            $"Nie można zainstalować loadera, bo nie powiódł się jego krok „{step}” (kod {code}). {LoaderAdvice} "
                + $"Jego ostatnie słowa: {lastWords}";

        public override string ToolTooSlow(double minutes) => $"Zatrzymano go, bo trwał dłużej niż {minutes} min.";

        public override string NotAProgram(string file) =>
            $"Instalator loadera używa „{file}”, a to nie jest program. Poproś autora schematu, żeby wybrał inną "
                + "wersję loadera.";

        public override string MissingInside(string name) => $"w środku brakuje „{name}”.";

        public override string InstallerForOther(string found, string wanted) =>
            $"jest dla Minecrafta {found}, a paczka używa {wanted}.";

        public override string StepDownloads(string step) =>
            $"krok „{step}” pobiera coś w sposób, którego ta wersja lunch nie zna.";

        public override string StepUnknown(string step) =>
            $"krok „{step}” jest rodzaju, którego ta wersja lunch nie zna.";

        public override string NoListOfNames => "potrzebna jest lista nazw od Mojang, a ten Minecraft jej nie ma.";

        public override string AsksForUnknown(string name) =>
            $"potrzebna jest wartość „{name}”, której ta wersja lunch nie zna.";

        public override string GameAsksForUnknown(string name) =>
            $"Gra prosi o „{name}”, a ta wersja lunch tego nie zna. Pobierz nowszą wersję lunch i spróbuj "
                + "ponownie.";

        public override string NotALibrary(string name) => $"„{name}” nie jest nazwą biblioteki.";

        public override string NotAFileName(string name) => $"„{name}” nie może być nazwą pliku.";

        public override string MinecraftTooOld =>
            "ten Minecraft jest starszy niż 1.19, a takich lunch jeszcze nie potrafi uruchomić.";

        public override string TwoFilesFor(string path) => $"dla „{path}” podano dwa różne pliki.";

        public override string MinecraftUnknown(string version) =>
            $"Mojang nie zna Minecrafta {version}. Popraw wersję i spróbuj ponownie.";

        public override string InstallerNotFound(string loader, string version, string minecraft, string address, string reason) =>
            $"Nie znaleziono instalatora {loader} {version} dla Minecrafta {minecraft}. Sprawdź wersję i spróbuj "
                + $"ponownie. Jego adresem byłby {address}. Powód: {reason}";

        public override string NoUsableHash(string loader, string version) =>
            $"Serwer {loader} nie podał poprawnego hasha dla wersji {version}. Spróbuj później.";

        // Installing

        public override string PacksNotRead(string reason) =>
            "Nie można odczytać zainstalowanych paczek. Upewnij się, że lunch może otworzyć ich folder, i "
                + $"uruchom lunch ponownie. Powód: {reason}";

        public override string PackUnusable(string reason) =>
            "Nie można użyć tej paczki, bo brakuje listy jej plików albo jest ona uszkodzona. W folderze paczki "
                + $"nic nie zmieniono, więc jej światy nadal tam są. Powód: {reason}";

        public override string PackWithoutMinecraft(string folder) =>
            "W tę paczkę nie da się grać, bo starszy lunch zainstalował ją bez Minecrafta. Przenieś jej folder "
                + $"„{folder}” w inne miejsce, naciśnij „{LookAgain}” i zainstaluj ją ponownie. Światy zostaną w "
                + "przeniesionym folderze, w „game\\saves”.";

        public override string PackWithoutLoader(string loader, string folder) =>
            $"W tę paczkę nie da się grać, bo starszy lunch zainstalował ją bez loadera, {loader}. Przenieś jej "
                + $"folder „{folder}” w inne miejsce, naciśnij „{LookAgain}” i zainstaluj ją ponownie. Światy "
                + "zostaną w przeniesionym folderze, w „game\\saves”.";

        public override string Installed(string name) => $"Zainstalowano {name}.";

        public override string NotInstalled(string name, string reason) => $"Nie zainstalowano {name}. {reason}";

        public override string FilesNotSaved(string reason) =>
            "Nie można zapisać plików. Sprawdź, czy dysk nie jest pełny i czy lunch może używać własnego "
                + $"folderu, i spróbuj ponownie. Powód: {reason}";

        public override string AlreadyInstalled => "Ta paczka jest już zainstalowana.";

        public override string PlaceIsTaken =>
            "W miejscu, w którym ma się znaleźć, jest już coś innego. Przenieś to gdzie indziej i spróbuj "
                + "ponownie. Jeśli była to kiedyś paczka, nadal mogą tam być jej światy.";

        public override string BlueprintFileIsLink =>
            "Jeden z plików schematu jest dowiązaniem, a dozwolone są tylko zwykłe pliki i foldery. Poproś "
                + "autora schematu, żeby go zastąpił.";

        public override string FileUsedAsFolder(string file, string path) =>
            $"Schemat ma plik „{file}”, a do „{path}” potrzebuje też folderu o tej nazwie. Poproś autora "
                + "schematu, żeby zmienił jedną z tych nazw.";

        public override string BlueprintFileNotRead(string reason) =>
            "Nie można odczytać jednego z plików schematu. Sprawdź, czy nadal istnieje i czy nie jest otwarty w "
                + $"innym programie, i spróbuj ponownie. Powód: {reason}";

        public override string UnfinishedCleanedUp =>
            "Posprzątano po instalacji lub aktualizacji, która ostatnio się nie zakończyła.";

        public override string LeftoversStay(string reason) =>
            "Nie udało się usunąć pozostałości po instalacji lub aktualizacji. Tylko zajmują miejsce, a lunch "
                + $"spróbuje ponownie przy następnym uruchomieniu. Powód: {reason}";

        // Updating and repairing

        public override string BlueprintGone =>
            "Schematu już tam nie ma. Sprawdź, czy jego folder lub dysk jest podłączony, i spróbuj ponownie.";

        public override string UpdateNotChecked(string name, string reason) =>
            $"lunch nie mógł sprawdzić, czy jest aktualizacja {name}, bo nie można odczytać plików schematu. "
                + $"Naciśnij „{LookAgain}”, aby spróbować jeszcze raz. Powód: {reason}";

        public override string NotUpdatedInUse(string name, string reason) =>
            $"Nie zaktualizowano {name}, bo folder paczki jest zajęty. Sprawdź, czy ktoś w nią nie gra i czy nie "
                + $"zmienia jej inne okno lunch, i spróbuj ponownie. Powód: {reason}";

        public override string NotRepairedInUse(string name, string reason) =>
            $"Nie naprawiono {name}, bo folder paczki jest zajęty. Sprawdź, czy ktoś w nią nie gra i czy nie "
                + $"zmienia jej inne okno lunch, i spróbuj ponownie. Powód: {reason}";

        public override string NotUpdated(string name, string reason) => $"Nie zaktualizowano {name}. {reason}";

        public override string NotRepaired(string name, string reason) => $"Nie naprawiono {name}. {reason}";

        public override string NotUpdatedAndUnchanged(string name, string reason) =>
            $"Nie zaktualizowano {name}, wszystko zostało tak, jak było. {reason}";

        public override string NotRepairedAndUnchanged(string name, string reason) =>
            $"Nie naprawiono {name}, wszystko zostało tak, jak było. {reason}";

        public override string VersionChange(string before, string after) => $"z {before} na {after}";

        public override string MinecraftWithout(string version) => $"Minecraft {version} bez loadera";

        public override string MinecraftWith(string version, string loader, string loaderVersion) =>
            $"Minecraft {version} z {loader} {loaderVersion}";

        public override string EditionChange(string version) => $"z jednego wydania {version} na inne";

        public override string FolderIsLink(string target) =>
            $"Jeden z folderów paczki jest dowiązaniem do „{target}”, a lunch nie zmienia plików poza paczką. "
                + "Zastąp dowiązanie zwykłym folderem i spróbuj ponownie.";

        public override string ListOfChangesEmpty => "Lista zmian jest pusta.";

        public override string PutBack =>
            "Ostatnia aktualizacja lub naprawa tej paczki została przerwana, więc lunch przywrócił wszystko tak, "
                + "jak było. Możesz spróbować ponownie.";

        public override string Stuck(string reason) =>
            "Aktualizacja lub naprawa tej paczki zatrzymała się w połowie, a lunch nie może jeszcze przywrócić "
                + "starych plików. Są bezpieczne w folderze „update” w folderze paczki, więc go nie usuwaj. Usuń "
                + $"przyczynę podaną niżej i naciśnij „{LookAgain}”. Powód: {reason}";

        public override string Updated(string name) => $"Zaktualizowano {name}.";

        public override string WentTo(string change) => $"Paczka przeszła {change}.";

        public override string UpdatedFiles(int added, int replaced, int removed) =>
            $"Pliki dodane: {added}, zastąpione: {replaced}, usunięte: {removed}.";

        public override string SettingsKept(int count, string files) =>
            $"Zachowano {count} {Plural(count, "plik", "pliki", "plików")} ustawień ze zmianami z tego komputera: {files}.";

        public override string WorldsCopied =>
            "Kopie światów sprzed aktualizacji są w folderze „backups” paczki. lunch nigdy ich nie usuwa, więc "
                + "usuń je, gdy nie będą już potrzebne.";

        public override string YoursKeptAfterRemoval(string path) =>
            $"W schemacie nie ma już {path}, ale twój plik został zachowany.";

        public override string ChangedKeptAfterRemoval(string path) =>
            $"W schemacie nie ma już {path}, ale plik został zachowany, bo zmieniono go na tym komputerze. Usuń "
                + "go, jeśli nie jest potrzebny.";

        public override string YoursKeptOverNewer(string path) =>
            $"Schemat ma nową wersję {path}, ale twoja została zachowana, bo to nie lunch ją zainstalował. Aby "
                + "dostać wersję ze schematu, usuń swoją przed następną aktualizacją.";

        public override string YoursInTheWay(string path) =>
            $"Schemat ma teraz {path}, ale w tym miejscu było już coś twojego. Twoje zostało zachowane, więc "
                + "paczka może nie działać tak jak w schemacie.";

        public override string FileChangedMeanwhile =>
            "Jeden z plików paczki zmienił się podczas aktualizacji. Zamknij Minecrafta, jeśli jest uruchomiony, "
                + "i spróbuj ponownie.";

        public override string PackFileInUse(string reason) =>
            "Nie można zmienić jednego z plików paczki. Zamknij Minecrafta i inne programy, które używają "
                + $"folderu paczki, i spróbuj ponownie. Powód: {reason}";

        public override string NothingToRepair(string name) =>
            $"{name} nie wymaga naprawy. Wszystkie pliki są na miejscu.";

        public override string Repaired(string name, int count) =>
            $"Naprawiono {name}, z tymi samymi wersjami co wcześniej. Pliki, których brakowało lub które były "
                + $"uszkodzone: {count}.";

        public override string WorldsNotCopied(string reason) =>
            "Aktualizacja zmienia wersję Minecrafta lub loadera, a lunch nie mógł najpierw skopiować światów. "
                + "Sprawdź, czy dysk nie jest pełny i czy światów nie używa inny program, i spróbuj ponownie. "
                + $"Powód: {reason}";

        // Playing

        public override string StillRunning =>
            "Gra nadal działa. Zamknij ją albo program, w którym otwarty jest dziennik gry, i spróbuj ponownie.";

        public override string PackInUse(string reason) =>
            "Nie uruchomiono paczki, bo jej folder jest zajęty. Sprawdź, czy ktoś w nią nie gra i czy nie "
                + $"zmienia jej inne okno lunch, i spróbuj ponownie. Powód: {reason}";

        public override string NotStarted(string name, string reason) => $"Nie uruchomiono {name}. {reason}";

        public override string NotStartedReinstall(string name, string reason) =>
            $"Nie uruchomiono {name}. {reason} Jeśli to się powtarza, przenieś folder paczki w inne miejsce, "
                + $"naciśnij „{LookAgain}” i zainstaluj ją ponownie. Światy zostaną w przeniesionym folderze, w "
                + "„game\\saves”.";

        public override string Started(string name) => $"Uruchomiono {name}.";

        public override string Closed(string name) => $"Zamknięto {name}.";

        public override string JavaRefused(string name, string reason) =>
            $"Nie uruchomiono {name}, bo Windows nie pozwolił uruchomić Javy tej paczki. Być może blokuje ją "
                + $"program antywirusowy. Powód: {reason}";

        public override string NoProgramStarted => "Nie uruchomiono nowego programu.";

        public override string Crashed(string name, int code) =>
            $"Działanie {name} zakończyło się błędem (kod {code}). Co się stało, zapisano w dzienniku samej gry. "
                + "Przejrzyj ostatnie wiersze albo wyślij go komuś, kto pomoże.";

        public override string CrashedEarly(string name, int code) =>
            $"Działanie {name} zakończyło się błędem (kod {code}), zanim gra zapisała własny dziennik. Uruchom "
                + "ponownie komputer i spróbuj jeszcze raz. Jeśli to nie pomoże, paczka może potrzebować więcej "
                + "pamięci, niż jest wolne na tym komputerze.";

        public override string GameFolderMissing(string folder) => $"Brakuje folderu gry: „{folder}”.";

        public override string NotStartedGameDamaged(string name, string files) =>
            $"Nie uruchomiono {name}, bo brakuje niektórych plików albo są uszkodzone. Naciśnij „{Repair}”, aby "
                + "przywrócić dokładnie te same. Twoje światy, ustawienia i własne mody pozostaną bez zmian. Czego "
                + $"brakuje lub co jest uszkodzone:\n{files}";

        public override string NotStartedModsDamaged(string name, string files) =>
            $"Nie uruchomiono {name}, bo brakuje niektórych plików albo są uszkodzone. Naciśnij „{Repair}”, aby "
                + "przywrócić dokładnie te same. Twoje światy, ustawienia i własne mody pozostaną bez zmian. Jeśli "
                + $"usunięto je celowo, naciśnij „{PlayAnyway}”. Czego brakuje lub co jest uszkodzone:\n{files}";

        // The questions about a new blueprint

        public override string MakeIntro =>
            "Zamienia folder gry, na przykład instancję XMCL, w schemat. Folder gry pozostaje bez zmian i nic "
                + "nie jest publikowane.";

        public override string ChooseGameFolder => "Wybierz folder gry";
        public override string GameFolder => "Folder gry";
        public override string PickGameFolder => "Wybierz folder gry, w którym są „mods” i „config”";
        public override string Name => "Nazwa";
        public override string FolderName => "Nazwa folderu";
        public override string FolderNameTip => "Nie zmieniaj jej, gdy znajomi mają już paczkę, bo dostaną drugą.";
        public override string SuchAsVersion => "Na przykład 1.20.1";
        public override string SuchAsLoader => "Na przykład 47.1.106 albo puste, jeśli niepotrzebny";
        public override string ChooseWhereToSave => "Wybierz miejsce zapisu";
        public override string PickWhereToSave => "Wybierz, gdzie zapisać schemat";
        public override string SaveItIn => "Miejsce zapisu, na przykład twoja kopia repozytorium schematów";
        public override string NotMadeSeeNotice => "Nie utworzono. Powiadomienie poniżej mówi dlaczego.";
        public override string MakeBlueprint => "Utwórz schemat";
        public override string ChooseGameFolderFirst => "Najpierw wybierz folder gry.";
        public override string TypeAName => "Wpisz nazwę.";
        public override string TypeAFolderName => "Wpisz nazwę folderu.";
        public override string TypeAVersion => "Wpisz wersję Minecrafta, na przykład 1.20.1.";
        public override string ChooseWhereToSaveIt => "Wybierz, gdzie go zapisać.";

        public override string Progress(string what, int finished, int total) => $"{what}: {finished} z {total}";

        public override string LookingUpVersions => "Wyszukiwanie wersji";
        public override string ReadingMods => "Odczytywanie modów i pakietów";
        public override string AskingModrinth => "Pytanie Modrinth, jakie mody ma";
        public override string CopyingFiles => "Kopiowanie pozostałych plików";

        // Making a blueprint

        public override string NotAGameFolder(string path) =>
            $"„{path}” nie wygląda na folder gry. Wybierz folder, w którym są „mods” i „config”.";

        public override string OtherLoader(string loader, string version) =>
            $"Ten folder gry używa {loader} {version}, a ta wersja lunch potrafi zainstalować tylko NeoForge. "
                + "Wybierz inny folder.";

        public override string BlueprintNotMade(string name, string reason) =>
            $"Nie utworzono schematu {name}. {reason}";

        public override string MakingNeedsInternet =>
            "Nie ma internetu, a lunch potrzebuje go, żeby wyszukać wersje i mody. Połącz się i spróbuj ponownie.";

        public override string AddressNotFound(string reason) =>
            $"Nie można znaleźć oficjalnego adresu Minecrafta lub NeoForge. Spróbuj później. Powód: {reason}";

        public override string FileNotReadOrSaved(string reason) =>
            "Nie można odczytać lub zapisać pliku. Zamknij grę i inne programy, które go używają, sprawdź, czy "
                + $"dysk nie jest pełny, i spróbuj ponownie. Powód: {reason}";

        public override string FileNotReadOrCopied(string path, string reason) =>
            $"Nie można odczytać lub skopiować {path}. Zamknij grę i inne programy, które tego używają, sprawdź, "
                + $"czy dysk nie jest pełny, i spróbuj ponownie. Powód: {reason}";

        public override string BadFolderName(string name) =>
            $"„{name}” nie może być nazwą folderu. Użyj liter, cyfr i łączników.";

        public override string NotInsideGameFolder =>
            "Nie można zapisać go w folderze gry, bo lunch zostawia ten folder bez zmian. Wybierz inny folder do "
                + "zapisu.";

        public override string BlueprintExists(string path) =>
            $"W „{path}” już coś jest. lunch tego nie zastępuje, bo mogą tam być ręczne zmiany. Najpierw to "
                + "przenieś lub usuń albo wybierz inną nazwę folderu.";

        public override string ModrinthSilent(string reason) =>
            $"Nie można zapytać Modrinth, jakie mody ma. Spróbuj później. Powód: {reason}";

        public override string AnswerNotUnderstood(string reason) =>
            $"Ta wersja lunch nie rozumie otrzymanej odpowiedzi. {reason}";

        public override string MakingLeftoversStay(string reason) =>
            "Nie udało się usunąć pozostałości po tworzeniu schematu. Usuń je, żeby nie zostały przypadkiem "
                + $"opublikowane. Powód: {reason}";

        // What ended up where in a new blueprint

        public override string TryItNow =>
            "Lista schematów pokazuje teraz ten folder, więc możesz zainstalować paczkę i ją wypróbować. "
                + $"„{UseGitHub}” przywraca poprzednią listę.";

        public override string CheckBeforePublishing => "Sprawdź przed publikacją";
        public override string WhatEndedUpWhere => "Co gdzie trafiło";

        public override string CheckTheseThings(string folder, string name) =>
            $"Sprawdź te rzeczy w „{folder}”, zanim opublikujesz {name}.";

        public override string MadeWithMemory(string name, string folder, string versions, int memory) =>
            $"{name} jest teraz schematem w „{folder}”. Używa {versions} oraz {memory} MB pamięci.";

        public override string MadeWithUsualMemory(string name, string folder, string versions, int memory) =>
            $"{name} jest teraz schematem w „{folder}”. Używa {versions} oraz typowych dla lunch {memory} MB "
                + "pamięci. Aby to zmienić, dodaj „memoryMb” do jego blueprint.json.";

        public override string NotOnModrinth => "Nie ma na Modrinth";

        public override string NotOnModrinthAdvice =>
            "Ich autorzy mogą nie pozwalać na udostępnianie, a publiczne repozytorium udostępnia je wszystkim. "
                + "Jeśli któryś budzi wątpliwości, usuń go z „files”. Potem dodaj go do „downloads” w "
                + "blueprint.json z jego sha1 i oficjalnym adresem albo włóż do swojej gry plik tego samego moda z "
                + "Modrinth i utwórz schemat ponownie.";

        public override string TooLargeForGitHub => "Większe, niż pozwala GitHub";

        public override string TooLargeForGitHubAdvice =>
            "GitHub odrzuca pliki większe niż 100 MB, więc publikacja się nie uda. Usuń je z „files” i dodaj do "
                + "„downloads” w blueprint.json z ich sha1 i adresem.";

        public override string MaybePrivate => "Mogą zawierać coś prywatnego";

        public override string MaybePrivateAdvice =>
            "Otwórz je i usuń to, czego inni nie powinni widzieć. lunch nie znajdzie wszystkiego, więc przejrzyj "
                + "też inne ustawienia.";

        public override string LeftOutForName => "Pominięte z powodu nazwy gracza";

        public override string LeftOutForNameAdvice =>
            "Jeśli paczka potrzebuje któregoś z nich, skopiuj go do „files” i usuń nazwę gracza.";

        public override string UnusualPlace => "W nietypowym miejscu";

        public override string UnusualPlaceAdvice =>
            "lunch nie wie, do czego one służą. Usuń je z „files”, jeśli paczka ich nie potrzebuje.";

        public override string FromSharedFolder => "Z folderu współdzielonego";

        public override string FromSharedFolderAdvice =>
            "Te foldery są dowiązaniami, więc mogą zawierać też rzeczy z innych twoich paczek. Usuń to, czego ta "
                + "paczka nie potrzebuje, z „files” i z „downloads” w blueprint.json.";

        public override string IsReally(string path, string target) => $"{path} to w rzeczywistości {target}";

        public override string DownloadedFromModrinth => "Pobierane z Modrinth";
        public override string CopiedIntoFiles => "Skopiowane do „files”";
        public override string LeftOut => "Pominięte";
        public override string LeftOutAdvice => "Jeśli paczka jednak czegoś z tego potrzebuje, skopiuj to do „files”.";

        public override string FolderWithFiles(string folder, int count) =>
            $"{folder} ({count} {Plural(count, "plik", "pliki", "plików")})";

        // Why a file was left out, or has to be checked. Each comes after the name of the file and a colon.

        public override string WorldsAndBackups => "światy i kopie zapasowe";
        public override string ScreenshotsAndRecordings => "zrzuty ekranu i nagrania";
        public override string Logs => "dzienniki";
        public override string MinecraftFiles => "własne pliki Minecrafta";
        public override string MadeAgain => "gra lub jej mody utworzą to ponownie";
        public override string SaysWhoPlays => "zdradza, kto gra lub gdzie";
        public override string OfTheLauncher => "należy do launchera";
        public override string OfTheSystem => "utworzone przez system";
        public override string OfGit => "utworzone dla gita";
        public override string ModSwitchedOff => "wyłączony mod";
        public override string LinkToNothing => "dowiązanie do czegoś, czego już nie ma";
        public override string LinkInACircle => "dowiązanie do folderu, w którym samo się znajduje";
        public override string HasPlayerName => "zawiera nazwę gracza";
        public override string HasPlayerNameInside => "w środku jest nazwa gracza";
        public override string HasMinecraftCode => "zawiera kod samego Minecrafta";
        public override string TooLargeToLookInside => "za duże, żeby zajrzeć do środka";
        public override string PasswordOrKey => "hasło lub klucz";
        public override string ServerAddress => "adres serwera";
        public override string WindowsUserFolder => "folder użytkownika Windows";

        public override string OnLine(string what, int line) => $"{what} (wiersz {line})";

        public override string OnLines(string what, string lines) => $"{what} (wiersze {lines})";

        /// <summary>Such as "1 plik", "2 pliki" and "5 plików". Only 1 itself counts like 1, so 21 doesn't.</summary>
        private static string Plural(int count, string one, string few, string many) => (count % 10, count % 100) switch
        {
            _ when count == 1 => one,
            (2 or 3 or 4, not (12 or 13 or 14)) => few,
            _ => many,
        };
    }
}
