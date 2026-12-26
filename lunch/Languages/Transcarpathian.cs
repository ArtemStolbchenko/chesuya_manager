namespace lunch.Languages
{
    /// <summary>
    /// A playful Ukrainian, in the way people talk in Transcarpathia. What it lacks is said in Ukrainian.
    /// </summary>
    internal sealed class Transcarpathian : Ukrainian
    {
        public override string Code => "uk-fun";
        public override string LanguageName => "Пудкарпатська";
        public override string AppName => "лунчір";

        // The window

        public override string LanguageLabel => "Бисіда";
        public override string Username => "Як тя кличуть";
        public override string UsernameHint => "Напиш, як тя кличуть, та й будеш ся бавити";
        public override string MakeABlueprint => "Змайструвати кресленя";
        public override string WhatLunchDid => "Што лунчір наробив";
        public override string Close => "Заперти";

        // The list of blueprints

        public override string Blueprints => "Кресленя";
        public override string LookAgain => "Никнути ищи раз";
        public override string UseGitHub => "Брати з GitHub";
        public override string ChooseFolder => "Выбрати папку";
        public override string ChooseBlueprintFolder => "Выбери папку, де суть твої кресленя";
        public override string Install => "Закласти";
        public override string Update => "Май новоє дай";
        public override string Repair => "Порихтувати";
        public override string Play => "Гайда ся бавити";
        public override string PlayAnyway => "Та най, бавиме ся й так";
        public override string Playing => "Бавиме ся";
        public override string LookingForBlueprints => "Никаву за кресленями...";
        public override string LookingForChanges => "Никаву, ци є дашто новоє...";
        public override string Installing => "Закладаву...";
        public override string Updating => "Обновляву...";
        public override string Repairing => "Рихтуву...";

        public override string InstallingFiles(int finished, int total) =>
            $"Закладаву, стягнуто файлув: {finished} из {total}";

        public override string UpdatingFiles(int finished, int total) =>
            $"Обновляву, стягнуто файлув: {finished} из {total}";

        public override string RepairingFiles(int finished, int total) =>
            $"Рихтуву, стягнуто файлув: {finished} из {total}";

        public override string GettingMinecraft(int finished, int total) =>
            $"Несу Minecraft, готово файлув: {finished} из {total}";

        public override string UpdateNote(string change) =>
            $"Обнова переведе збірку {change}. Твої світы лунчір наперед скопіює у безпечноє місто, не бануй.";

        public override string ModsDamaged =>
            $"Дакотрі моды вадь пакеты ся стратили вадь поломали. «{Repair}» верне точно такі самі.";

        public override string GameDamaged =>
            $"Дакотрі файлы гры ся стратили вадь поломали. «{Repair}» верне точно ті самі версії.";

        public override string NoBlueprintsInRepo(string repo, string folderName) =>
            $"У {repo} ищи неє ниякых креслень. Появлят ся туй, як ґазда додасть папку «{folderName}», а в нюй по "
                + "єднуй папці на каждоє кресленя.";

        public override string NoBlueprintsInFolder(string folder, string folderName) =>
            $"У «{folder}» неє ниякых креслень. Выбери папку, у котруй є папка «{folderName}», а в нюй по єднуй "
                + "папці на каждоє кресленя.";

        // Usernames

        public override string UsernameLetters => "У імени можут быти лем латинські букви A-Z, цифры и пудкресленя.";

        public override string UsernameTooShort(int min) =>
            $"Йой, закороткоє. У імени мусай быти хоть {min} {Plural(min, "знак", "знакы", "знакув")}.";

        public override string UsernameTooLong(int max) =>
            $"Йой, задовгоє. У імени може быти май булше {max} {Plural(max, "знак", "знакы", "знакув")}.";

        // The event log

        public override string LunchStarted => "Лунчір ся запустив. Дай Боже здоровля!";

        public override string LunchCrashed(string details) =>
            "Лунчір ся мусів заперти, бо сам дашто поплутав. "
                + $"Запусти го ищи раз и пошли сись запис тому, хто може помочи:\n{details}";

        public override string CopyAll => "Скопіювати вшитко";
        public override string Copied => "Є, скопійовано";
        public override string Details => "А што ся стало?";
        public override string Dismiss => "Най буде";
        public override string Info => "Новина";
        public override string Warning => "Позір";
        public override string Problem => "Біда";

        public override string AndMore(int count) => $"и ищи {count}";

        public override string AboutPack(string pack) => $"Збірка: {pack}";

        public override string AboutFile(string file) => $"Файл: {file}";

        public override string AboutPackAndFile(string pack, string file) => $"Збірка: {pack}, файл: {file}";

        public override string EntryDamaged => "Сись запис у журналі поломаный, та не мож го указати.";

        public override string LogNotRead(string reason) =>
            "Журнал ся не дає отворити вадь записати. Старі записы не видко, а нові ся можут стратити, як лунчір "
                + "перезапустиш, айбо лунчір робить дале. Позирай, ци диск не повный и ци лунчірови мож сись файл "
                + $"хосновати. Чом так: {reason}";

        public override string LogNotSaved(string reason) =>
            "Журнал ся не дає отворити вадь записати. Што ся тепирь діє, може ся стратити, як лунчір "
                + "перезапустиш, айбо лунчір робить дале. Позирай, ци диск не повный и ци лунчірови мож сись файл "
                + $"хосновати. Чом так: {reason}";

        public override string LogNotCopied(string reason) =>
            $"Журнал ся не скопіював. Спробуй ищи раз. Чом так: {reason}";

        public override string NoClipboard => "Буфер обміну ся не озыває.";

        // The settings

        public override string SettingsNotOpened(string reason) =>
            "Настройкы ся не отворили, та лунчір иде без них. Запри другі програмы, што можут сись файл тримати, "
                + $"и перезапусти лунчір. Чом так: {reason}";

        public override string SettingsDamaged(string keptAs, string reason) =>
            "Настройкы ся поломали, та лунчір иде без них. Напиш ищи раз, як тя кличуть. Поломаный файл лежить "
                + $"як {keptAs}. Чом так: {reason}";

        public override string SettingsDamagedAndNotRenamed(string renaming, string reason) =>
            "Настройкы ся поломали, та лунчір иде без них. Напиш ищи раз, як тя кличуть. Поломаный файл ся не "
                + $"дав переназвати: {renaming} Чом так: {reason}";

        public override string SettingsNotSaved(string reason) =>
            "Настройкы ся не записали. Лунчір їх тримле, докі го не запреш, а при другуй зміні спробує ищи раз. "
                + $"Позирай, ци диск не повный и ци лунчірови мож сись файл хосновати. Чом так: {reason}";

        // Where blueprints come from

        public override string FolderNotFound(string folder) =>
            $"Папкы «{folder}» нигде неє. Кідь она на другому диску, пудключи го и никни ищи раз. А кідь нє, "
                + "выбери папку наново.";

        public override string FolderNotRead(string folder, string reason) =>
            $"Папка «{folder}» ся не дає читати. Позирай, ци лунчірови мож ї отворити, и никни ищи раз. Чом так: "
                + $"{reason}";

        public override string BlueprintsFetched(string address) => $"Из {address} принесено май нові кресленя.";

        public override string BlueprintsNotFetched(string address, string reason) =>
            $"Кресленя ся не дают принести из {address}. {reason} Никни пузніше ищи раз вадь выбери папку, де "
                + "суть кресленя.";

        public override string ChangesNotFound(string reason, string age) =>
            $"Лунчір не годен быв позирати, ци є дашто новоє. {reason} Послідный раз кресленя перевірено {age}.";

        public override string LessThanAnHourAgo => "меньше годины тому";
        public override string AnHourAgo => "годину тому";
        public override string ADayAgo => "день тому";

        public override string HoursAgo(int count) => $"{count} {Plural(count, "годину", "годины", "годин")} тому";

        public override string DaysAgo(int count) => $"{count} {Plural(count, "день", "дні", "днюв")} тому";

        public override string CopyReplaced(string address) =>
            $"Копія {address} на сьому компутірови ся поломала вадь змінила, та лунчір бере свіжу. Твої збіркы "
                + "стоят, як стояли.";

        public override string OtherWindowIsLooking(string reason) =>
            $"Може, тото ипен робить другоє вокно лунчіра. Чом так: {reason}";

        // What is wrong with a blueprint, or with another file that has fields

        public override string BlueprintUnusable(string id, string problem) =>
            $"Кресленя «{id}» не йде хосновати: {problem}";

        public override string FilesNotRead(string reason) => $"файлы ся не дают читати. {reason}";

        public override string FileMissing(string file) => $"{file} неє.";

        public override string NotJson(string file, long line) => $"{file} не є добрый JSON (рядок {line}).";

        public override string TextDamaged(string file) => $"у {file} поломаный текст.";

        public override string NeedsNewerLunch => "туй треба май нового лунчіра.";

        public override string ItemIsLink(string path) => $"«{path}» є лем посиланя. Мож лем прості файлы и папкы.";

        public override string DownloadAlsoBundled(string field, string path, string folder) =>
            $"«{field}» є «{path}», а тото вже є и в «{folder}».";

        public override string NotAnObject => "у файлі мусай быти обєкт JSON.";
        public override string FileIsEmpty => "Файл пустый.";
        public override string SettingsAreEmpty => "У файлі неє ниякых настройок.";

        public override string FieldInvalid(string field, string problem) => $"«{field}» {problem}.";

        public override string MustBeObject => "мусай быти обєктом JSON";
        public override string UnknownField => "не є знаноє поле";
        public override string WrittenTwice => "є там два разы";
        public override string IsMissing => "ся десь стратило";
        public override string CannotBeEmpty => "не може быти пустоє";
        public override string MustBeInsidePack => "мусай быти містом усередині збіркы, як «mods/my-mod.jar»";
        public override string NotAFolderName => "не годит ся на имня папкы";
        public override string MustBeHttps => "мусай быти адресов https";
        public override string MustBeSha1 => "мусай мати 40 знакув, лем 0-9 и a-f";
        public override string MustBeText => "мусай быти текстом";
        public override string MustBeWholeNumber => "мусай быти цілым числом";
        public override string MustBeList => "мусай быти списком";
        public override string MustBeTexts => "мусай быти текстом вадь списком текстув";
        public override string MustListAPlace => "мусай мати хоть єдно місто, видкі брати";
        public override string MustBeExactVersion => "мусай быти точнов версійов, а не «latest»";
        public override string MustBeAboveZero => "мусай быти булше за 0";
        public override string MustAllowOrDisallow => "мусай быти «allow» вадь «disallow»";
        public override string NewerKindOfInstaller => "є май нового сорту, ги знає ся версія лунчіра";
        public override string UnknownWindows => "є версія Windows, котру лунчір не знає";

        public override string MustBe(int value) => $"мусай быти {value}";

        public override string PathUsedTwice(string path) => $"є «{path}», а тото місто вже має друга закачка";

        public override string NotUsedOnWindows(string value) => $"є «{value}», а на Windows такого неє";

        // Internet

        public override string NoInternet => "Неє інтернету.";
        public override string ServerSilent => "Сервер мовчить, ги риба.";
        public override string RepoNotFound => "Такого репо неє, вадь не каждому го мож читати.";
        public override string NoLogin => "Лунчір ся нигда нигде не логінить.";

        public override string ServerNotReached(string reason) => $"До сервера ся не добити. {reason}";

        public override string FileGone(string status) => $"Файла там уже неє. Сервер повів «{status}».";

        public override string ServerAnswered(string status) => $"Сервер повів «{status}».";

        public override string RepoNotReached(string reason) => $"До репо ся не добити. Чом так: {reason}.";

        public override string CopyDamaged(string reason) => $"Копія на сьому компутірови поломана. {reason}";

        // Downloads

        public override string PlaceUnknown =>
            "Перескочено, бо ся версія лунчіра такого міста не знає. Май нова, може, знає.";

        public override string PlaceNotTried => "Не пробовано, бо неє інтернету.";
        public override string WrongFile => "Дало не тот файл, з котрым сесе кресленя робили.";
        public override string NearbyCopyDamaged => "Ся копія поломана вадь ї ипен дахто змінив.";

        public override string CutOffByServer =>
            "Закачка ся урвала. Сервер перестав слати вадь быв помалый, ги слимак.";

        public override string CutOff(string reason) => $"Закачка ся урвала. {reason}";

        public override string DownloadedElsewhere(string name, string place, string failures) =>
            $"{name} ся стяг з другого міста, {place}, бо сесе не хотіло робити:\n{failures}";

        public override string NoGoodCopy(string name) =>
            $"{name} прийшов из кресленьом, стягнути го не мож, а доброї копії на сьому компутірови неє. Кідь ся "
                + "кресленя змінило, та май ліпше обнови збірку.";

        public override string NotDownloadedOffline(string name, string failures) =>
            $"Йой, {name} ся не стяг, бо неє інтернету. Пудключи ся та спробуй ищи раз. Што пробовано:\n{failures}";

        public override string NotDownloaded(string name, string failures) =>
            $"Йой, {name} ся не стяг ни з єдного міста. Спробуй пузніше вадь попроси помочи у майстра, што робив "
                + $"кресленя. Што пробовано:\n{failures}";

        public override string AlreadyExists(string path) => $"«{path}» уже є.";

        public override string NearbyNotRead(string files) =>
            "Дакотрі файлы на сьому компутірови ся не дали читати, та лунчір може стягати й тото, што вже туй є. "
                + $"Кідь ти тото вадить, запри другі лаунчеры и спробуй ищи раз. Што ся не дало читати:\n{files}";

        // The names of Minecraft's files, for the messages about downloads

        public override string MojangVersionFile => "файл версії вид Mojang";
        public override string MojangJavaList => "список файлув Java вид Mojang";
        public override string MojangAssetList => "список ресурсув вид Mojang";
        public override string MojangVersionList => "список версій вид Mojang";
        public override string MojangNames => "список имен вид Mojang";
        public override string MinecraftAssetList => "список ресурсув Minecraft";
        public override string NeoForgeInstaller => "інсталятор NeoForge";
        public override string LoaderInstaller => "інсталятор завантажувача";

        public override string VersionFileFor(string version) => $"файл версії Minecraft {version} вид Mojang";

        public override string InstallerOf(string loader, string version) => $"інсталятор {loader} {version}";

        public override string LibraryFile(string path) => $"файл бібліотекы {path}";

        public override string AssetFile(string path) => $"файл ресурсув {path}";

        public override string JavaFile(string path) => $"файл Java {path}";

        public override string LoaderFile(string path) => $"файл завантажувача {path}";

        public override string InstallerStep(string step) => $"крок «{step}» інсталятора завантажувача";

        // Minecraft and its loaders

        public override string LoaderUnknown(string type) =>
            $"Збірці треба завантажувач модув «{type}», а ся версія лунчіра го не знає. Возьми май нового лунчіра "
                + "та спробуй ищи раз.";

        public override string LoaderNotInstallable(string type) =>
            $"Ся версія лунчіра не знає закласти завантажувач модув «{type}». Возьми май нового лунчіра та "
                + "спробуй ищи раз.";

        public override string NeoForgeOnlyFor(string supported, string wanted) =>
            $"Ся версія лунчіра знає закласти NeoForge лем для Minecraft {supported}, а збірка хоче {wanted}. "
                + "Возьми май нового лунчіра та спробуй ищи раз.";

        public override string GameFileChanged(string path) =>
            $"Файл, без котрого нияк, ся стратив вадь змінив: «{path}».";

        public override string WrongVersionFile(string wanted, string found) =>
            $"У кресленю стоїть Minecraft {wanted}, а файл версії є для {found}. Попроси майстра кресленя, най "
                + "поправить.";

        public override string WrongInstaller(string version) =>
            $"У кресленю стоїть NeoForge {version}, а інсталятор є для чогось другого. Попроси майстра кресленя, "
                + "най поправить.";

        public override string JavaUnknown(string version, string java) =>
            $"Minecraft {version} хоче Java «{java}», а ся версія лунчіра такої не знає. Возьми май нового "
                + "лунчіра та спробуй ищи раз.";

        public override string ReplacedDamaged(string name) =>
            $"Поломаноє вадь змінено: {name}. Лунчір уже поклав на тото місто добрый файл.";

        public override string GameFileUnusable(string name, string reason) =>
            $"Не йде хосновати: {name}. Попроси майстра кресленя, най позирать версії, вадь возьми май нового "
                + $"лунчіра. Чом так: {reason}";

        public override string InstallerDamaged(string name, string reason) =>
            $"Поломаный {name}. Попроси майстра кресленя, най поправить. Чом так: {reason}";

        public override string LoaderAdvice =>
            "Спробуй ищи раз. Кідь ся й дале не дасть, може, го антивірус не пущать, вадь майстер кресленя "
                + "мусить выбрати другу версію завантажувача.";

        public override string InstallerDidNotMake(string file) =>
            $"Інсталятор завантажувача не зробив «{file}». {LoaderAdvice}";

        public override string MadeWrongFile(string maker, string file) =>
            $"Файл «{file}» выйшов не такый, як треба. Робив го {maker}. {LoaderAdvice}";

        public override string LoaderJavaRefused(string reason) =>
            $"Завантажувач модув ся не заклав, бо Windows не пустив його Java. {LoaderAdvice} Чом так: {reason}";

        public override string LoaderStepFailed(string step, int code, string lastWords) =>
            $"Завантажувач модув ся не заклав, бо крок «{step}» ся не вдав (код {code}). {LoaderAdvice} Послідні "
                + $"слова небіжчика: {lastWords}";

        public override string ToolTooSlow(double minutes) => $"Лунчір го сперв, бо робив довше, ги {minutes} минут.";

        public override string NotAProgram(string file) =>
            $"Інсталятор завантажувача хоче «{file}», а тото не є програма. Попроси майстра кресленя, най выбере "
                + "другу версію завантажувача.";

        public override string MissingInside(string name) => $"усередині неє «{name}».";

        public override string InstallerForOther(string found, string wanted) =>
            $"тото є для Minecraft {found}, а збірка хоче {wanted}.";

        public override string StepDownloads(string step) =>
            $"крок «{step}» дашто стягує так, як ся версія лунчіра не знає.";

        public override string StepUnknown(string step) =>
            $"крок «{step}» такого сорту, што ся версія лунчіра го не знає.";

        public override string NoListOfNames => "туй треба список имен вид Mojang, а сись Minecraft го не має.";

        public override string AsksForUnknown(string name) => $"хоче «{name}», а ся версія лунчіра такого не знає.";

        public override string GameAsksForUnknown(string name) =>
            $"Гра хоче «{name}», а ся версія лунчіра такого не знає. Возьми май нового лунчіра та спробуй ищи раз.";

        public override string NotALibrary(string name) => $"«{name}» не є имня бібліотекы.";

        public override string NotAFileName(string name) => $"«{name}» не годит ся на имня файла.";

        public override string MinecraftTooOld =>
            "сись Minecraft старшый за 1.19, а такого діда лунчір ищи не знає запустити.";

        public override string TwoFilesFor(string path) => $"для «{path}» записано два різні файлы.";

        public override string MinecraftUnknown(string version) =>
            $"Mojang не знає ниякого Minecraft {version}. Поправ версію та спробуй ищи раз.";

        public override string InstallerNotFound(string loader, string version, string minecraft, string address, string reason) =>
            $"Інсталятора {loader} {version} для Minecraft {minecraft} нигде неє. Позирай, ци добра версія, та "
                + $"спробуй ищи раз. Адреса мала бы быти {address}. Чом так: {reason}";

        public override string NoUsableHash(string loader, string version) =>
            $"Сервер {loader} не дав доброго хеша для версії {version}. Спробуй пузніше ищи раз.";

        // Installing

        public override string PacksNotRead(string reason) =>
            "Закладені збіркы ся не дают читати. Позирай, ци лунчірови мож отворити їх папку, и перезапусти "
                + $"лунчір. Чом так: {reason}";

        public override string PackUnusable(string reason) =>
            "Сесю збірку не йде хосновати, бо список її файлув ся стратив вадь поломав. У її папці лунчір нич не "
                + $"міняв, та світы там и дале суть. Чом так: {reason}";

        public override string PackWithoutMinecraft(string folder) =>
            $"У сесю збірку ся не побавиш, бо старый лунчір заклав ї без Minecraft. Перенеси її папку «{folder}» "
                + $"дагде инде, тисни «{LookAgain}» и заклади ї наново. Світы лишат ся у перенесенуй папці, у "
                + "«game\\saves».";

        public override string PackWithoutLoader(string loader, string folder) =>
            $"У сесю збірку ся не побавиш, бо старый лунчір заклав ї без завантажувача модув, {loader}. Перенеси "
                + $"її папку «{folder}» дагде инде, тисни «{LookAgain}» и заклади ї наново. Світы лишат ся у "
                + "перенесенуй папці, у «game\\saves».";

        public override string Installed(string name) => $"Є! Закладено {name}, мож ся бавити.";

        public override string NotInstalled(string name, string reason) => $"{name} ся не заклала. {reason}";

        public override string FilesNotSaved(string reason) =>
            "Файлы ся не дают записати. Позирай, ци диск не повный и ци лунчірови мож хосновати свою папку, та "
                + $"спробуй ищи раз. Чом так: {reason}";

        public override string AlreadyInstalled => "Та она вже закладена.";

        public override string PlaceIsTaken =>
            "На тому місті вже дашто є. Перенеси тото дагде инде та спробуй ищи раз. Кідь тото колись была "
                + "збірка, у нюй ищи можут быти світы.";

        public override string BlueprintFileIsLink =>
            "Єден файл кресленя є лем посиланя, а мож лем прості файлы и папкы. Попроси майстра кресленя, най го "
                + "замінить.";

        public override string FileUsedAsFolder(string file, string path) =>
            $"У кресленю є файл «{file}», а ищи треба й папку з такым самым именьом для «{path}». Попроси майстра "
                + "кресленя, най єдно з них переназве.";

        public override string BlueprintFileNotRead(string reason) =>
            "Єден файл кресленя ся не дає читати. Позирай, ци він ищи є и ци го не тримле друга програма, та "
                + $"спробуй ищи раз. Чом так: {reason}";

        public override string UnfinishedCleanedUp =>
            "Послідный раз дашто ся не доклало вадь не дообновляло, та лунчір за тым попрятав.";

        public override string LeftoversStay(string reason) =>
            "Лунчір не годен быв попрятати по закладаню вадь обнові. Тото лем місто займать, а при другому "
                + $"запускови лунчір спробує ищи раз. Чом так: {reason}";

        // Updating and repairing

        public override string BlueprintGone =>
            "Кресленя там уже неє. Позирай, ци є його папка вадь диск, та спробуй ищи раз.";

        public override string UpdateNotChecked(string name, string reason) =>
            $"Лунчір не годен быв позирати, ци є обнова для {name}, бо файлы кресленя ся не дают читати. Тисни "
                + $"«{LookAgain}», обы спробовати ищи раз. Чом так: {reason}";

        public override string NotUpdatedInUse(string name, string reason) =>
            $"{name} ся не обновила, бо її папку дахто тримле. Позирай, ци ся дахто не бавить и ци другоє вокно "
                + $"лунчіра дашто не міняє, та спробуй ищи раз. Чом так: {reason}";

        public override string NotRepairedInUse(string name, string reason) =>
            $"{name} ся не порихтувала, бо її папку дахто тримле. Позирай, ци ся дахто не бавить и ци другоє "
                + $"вокно лунчіра дашто не міняє, та спробуй ищи раз. Чом так: {reason}";

        public override string NotUpdated(string name, string reason) => $"{name} ся не обновила. {reason}";

        public override string NotRepaired(string name, string reason) => $"{name} ся не порихтувала. {reason}";

        public override string NotUpdatedAndUnchanged(string name, string reason) =>
            $"{name} ся не обновила, айбо вшитко лишило ся так, як было. {reason}";

        public override string NotRepairedAndUnchanged(string name, string reason) =>
            $"{name} ся не порихтувала, айбо вшитко лишило ся так, як было. {reason}";

        public override string VersionChange(string before, string after) => $"з {before} на {after}";

        public override string MinecraftWithout(string version) => $"Minecraft {version} без завантажувача модув";

        public override string MinecraftWith(string version, string loader, string loaderVersion) =>
            $"Minecraft {version} из {loader} {loaderVersion}";

        public override string EditionChange(string version) => $"з єдного выданя {version} на другоє";

        public override string FolderIsLink(string target) =>
            $"Єдна папка збіркы є лем посиланя на «{target}», а лунчір у чужу хыжу не лізе и файлув за збірков не "
                + "міняє. Заміни посиланя на просту папку та спробуй ищи раз.";

        public override string ListOfChangesEmpty => "Список змін пустый.";

        public override string PutBack =>
            "Послідна обнова вадь рихтованя сеї збіркы ся урвала, та лунчір вернув вшитко так, як было. Мож "
                + "спробовати ищи раз.";

        public override string Stuck(string reason) =>
            "Обнова вадь рихтованя сеї збіркы стала на пув дорозі, а лунчір ищи не годен вернути старі файлы. "
                + "Они цілі, лежат у папці «update» у папці збіркы, та ни за што ї не вымітуй. Поправ тото, што "
                + $"пише долі, и тисни «{LookAgain}». Чом так: {reason}";

        public override string Updated(string name) => $"Є! Обновлено {name}.";

        public override string WentTo(string change) => $"Збірка перейшла {change}.";

        public override string UpdatedFiles(int added, int replaced, int removed) =>
            $"Файлы: додано {added}, замінено {replaced}, выметено {removed}.";

        public override string SettingsKept(int count, string files) =>
            $"{(count == 1 ? "Єден файл настройок, што го міняли на сьому компутірови, лишив ся, як быв" : $"Файлы настройок, што їх міняли на сьому компутірови, лишили ся, як были ({count})")}: {files}.";

        public override string WorldsCopied =>
            "Копії світув з-перед обновы суть у папці збіркы «backups». Лунчір їх нигда не выверже, та вымети їх "
                + "сам вадь сама, як уже не треба.";

        public override string YoursKeptAfterRemoval(string path) => $"У кресленю вже неє {path}, айбо твоє лишило ся.";

        public override string ChangedKeptAfterRemoval(string path) =>
            $"У кресленю вже неє {path}, айбо файл лишив ся, бо го міняли на сьому компутірови. Кідь ти не треба, "
                + "вымети го.";

        public override string YoursKeptOverNewer(string path) =>
            $"У кресленю є май нова версія {path}, айбо твоя лишила ся, бо не лунчір ї закладав. Кідь хочеш тоту "
                + "з кресленя, вымети свою перед другов обновов.";

        public override string YoursInTheWay(string path) =>
            $"У кресленю тепирь є {path}, айбо на тому місті вже было дашто твоє. Твоє лишило ся, та збірка може "
                + "робити не так, як у кресленю.";

        public override string FileChangedMeanwhile =>
            "Єден файл збіркы ся змінив посеред обновы. Запри Minecraft, кідь ищи йде, та спробуй ищи раз.";

        public override string PackFileInUse(string reason) =>
            "Єден файл збіркы ся не дає змінити. Запри Minecraft и другі програмы, што тримлют папку збіркы, та "
                + $"спробуй ищи раз. Чом так: {reason}";

        public override string NothingToRepair(string name) => $"{name}: нич рихтувати, вшиткі файлы на місті.";

        public override string Repaired(string name, int count) =>
            $"Є! Порихтовано {name}, версії ті самі, што были. Файлув, што ся стратили вадь поломали: {count}.";

        public override string WorldsNotCopied(string reason) =>
            "Обнова міняє версію Minecraft вадь завантажувача, а лунчір не годен быв наперед скопіювати світы. "
                + "Позирай, ци диск не повный и ци друга програма світы не тримле, та спробуй ищи раз. Чом так: "
                + $"{reason}";

        // Playing

        public override string StillRunning =>
            "Гра ищи йде. Запри ї, вадь тоту програму, што тримле журнал гры, та спробуй ищи раз.";

        public override string PackInUse(string reason) =>
            "Збірка ся не запустила, бо її папку дахто тримле. Позирай, ци ся дахто не бавить и ци другоє вокно "
                + $"лунчіра дашто не міняє, та спробуй ищи раз. Чом так: {reason}";

        public override string NotStarted(string name, string reason) => $"{name} ся не запустила. {reason}";

        public override string NotStartedReinstall(string name, string reason) =>
            $"{name} ся не запустила. {reason} Кідь так буде й дале, перенеси папку збіркы дагде инде, тисни "
                + $"«{LookAgain}» и заклади ї наново. Світы лишат ся у перенесенуй папці, у «game\\saves».";

        public override string Started(string name) => $"Гайда! Запущено {name}.";

        public override string Closed(string name) => $"{name} заперто. Файно ся побавили.";

        public override string JavaRefused(string name, string reason) =>
            $"{name} ся не запустила, бо Windows не пустив її Java. Може, антивірус не пущать. Чом так: {reason}";

        public override string NoProgramStarted => "Нияка нова програма ся не запустило.";

        public override string Crashed(string name, int code) =>
            $"Йой, {name} впала (код {code}). У журналі самої гры є написано, што ся стало. Позирай послідні "
                + "рядкы вадь пошли тому, хто ся розуміє.";

        public override string CrashedEarly(string name, int code) =>
            $"Йой, {name} впала (код {code}), ищи й журнала свого не написала. Перезапусти компутір та спробуй "
                + "ищи раз. Кідь не поможе, та збірка, може, хоче булше памняти, ги є вольної на сьому компутірови.";

        public override string GameFolderMissing(string folder) => $"Папка гры ся стратила: «{folder}».";

        public override string NotStartedGameDamaged(string name, string files) =>
            $"{name} ся не запустила, бо дакотрі файлы ся стратили вадь поломали. Тисни «{Repair}», и лунчір "
                + "верне точно такі самі. Твої світы, настройкы й твої моды лишат ся, як суть. Што ся стратило "
                + $"вадь поломало:\n{files}";

        public override string NotStartedModsDamaged(string name, string files) =>
            $"{name} ся не запустила, бо дакотрі файлы ся стратили вадь поломали. Тисни «{Repair}», и лунчір "
                + "верне точно такі самі. Твої світы, настройкы й твої моды лишат ся, як суть. А кідь їх выметено "
                + $"нароком, тисни «{PlayAnyway}». Што ся стратило вадь поломало:\n{files}";

        // The questions about a new blueprint

        public override string MakeIntro =>
            "Из папкы гры, як збірка з XMCL, робить кресленя. Папка гры лишать ся, як є, и нич нигде ся не "
                + "публікує.";

        public override string ChooseGameFolder => "Выбрати папку гры";
        public override string GameFolder => "Папка гры";
        public override string PickGameFolder => "Выбери папку гры, де суть «mods» и «config»";
        public override string Name => "Имня";
        public override string FolderName => "Имня папкы";
        public override string FolderNameTip => "Не міняй го, як уже цімборы мают збірку, бо дустанут ищи єдну.";
        public override string SuchAsVersion => "Як 1.20.1";
        public override string SuchAsLoader => "Як 47.1.106, вадь пусто, кідь не треба";
        public override string ChooseWhereToSave => "Выбрати, де записати";
        public override string PickWhereToSave => "Выбери, де записати кресленя";
        public override string SaveItIn => "Де записати, як твоя копія репо з кресленями";
        public override string NotMadeSeeNotice => "Не вдало ся. Чом так, пише долі.";
        public override string MakeBlueprint => "Змайструвати";
        public override string ChooseGameFolderFirst => "Найперше выбери папку гры.";
        public override string TypeAName => "Напиш имня.";
        public override string TypeAFolderName => "Напиш имня папкы.";
        public override string TypeAVersion => "Напиш версію Minecraft, як 1.20.1.";
        public override string ChooseWhereToSaveIt => "Выбери, де го записати.";

        public override string Progress(string what, int finished, int total) => $"{what}: {finished} из {total}";

        public override string LookingUpVersions => "Никаву за версіями";
        public override string ReadingMods => "Читаву моды и пакеты";
        public override string AskingModrinth => "Звідуву ся Modrinth, котрі моды має";
        public override string CopyingFiles => "Копіюву другі файлы";

        // Making a blueprint

        public override string NotAGameFolder(string path) =>
            $"«{path}» не дуже ся подає на папку гры. Выбери тоту, де суть «mods» и «config».";

        public override string OtherLoader(string loader, string version) =>
            $"Ся папка гры хоче {loader} {version}, а ся версія лунчіра знає закласти лем NeoForge. Выбери другу "
                + "папку.";

        public override string BlueprintNotMade(string name, string reason) =>
            $"Кресленя {name} ся не змайструвало. {reason}";

        public override string MakingNeedsInternet =>
            "Неє інтернету, а лунчірови го треба, обы найти версії и моды. Пудключи ся та спробуй ищи раз.";

        public override string AddressNotFound(string reason) =>
            $"Офіційна адреса Minecraft вадь NeoForge ся не найшла. Спробуй пузніше ищи раз. Чом так: {reason}";

        public override string FileNotReadOrSaved(string reason) =>
            "Єден файл ся не дає читати вадь записати. Запри гру и другі програмы, што го тримлют, позирай, ци "
                + $"диск не повный, та спробуй ищи раз. Чом так: {reason}";

        public override string FileNotReadOrCopied(string path, string reason) =>
            $"{path} ся не дає читати вадь копіювати. Запри гру и другі програмы, што го тримлют, позирай, ци "
                + $"диск не повный, та спробуй ищи раз. Чом так: {reason}";

        public override string BadFolderName(string name) =>
            $"«{name}» не годит ся на имня папкы. Пиш латинські букви, цифры и дефісы.";

        public override string NotInsideGameFolder =>
            "У папку гры го записати не мож, бо лунчір там нич не чіпать. Выбери другу папку.";

        public override string BlueprintExists(string path) =>
            $"У «{path}» уже дашто є. Лунчір тото не замінить, бо, може, ты там дашто міняв вадь міняла своїма "
                + "руками. Перенеси вадь вымети тото, вадь выбери другоє имня папкы.";

        public override string ModrinthSilent(string reason) =>
            $"Modrinth не хоче повісти, котрі моды має. Спробуй пузніше ищи раз. Чом так: {reason}";

        public override string AnswerNotUnderstood(string reason) =>
            $"Видповіло так, што ся версія лунчіра нич не поняла. {reason}";

        public override string MakingLeftoversStay(string reason) =>
            "Лунчір не годен быв попрятати по майструваню кресленя. Вымети тото из папкы, обы ся случайно не "
                + $"опублікувало. Чом так: {reason}";

        // What ended up where in a new blueprint

        public override string TryItNow =>
            $"Тепирь у списку креслень видко сесю папку, та мож збірку закласти и спробовати. «{UseGitHub}» верне "
                + "назад.";

        public override string CheckBeforePublishing => "Позирай, докі не публікуєш";
        public override string WhatEndedUpWhere => "Што де ся поділо";

        public override string CheckTheseThings(string folder, string name) =>
            $"Позирай на сесе у «{folder}», докі не публікуєш {name}.";

        public override string MadeWithMemory(string name, string folder, string versions, int memory) =>
            $"{name} тепирь є кресленя у «{folder}». Хоче {versions} и {memory} МБ памняти.";

        public override string MadeWithUsualMemory(string name, string folder, string versions, int memory) =>
            $"{name} тепирь є кресленя у «{folder}». Хоче {versions} и {memory} МБ памняти, як лунчір звычайно "
                + "дає. Кідь треба другу кулькість, додай «memoryMb» у його blueprint.json.";

        public override string NotOnModrinth => "Неє на Modrinth";

        public override string NotOnModrinthAdvice =>
            "Може, їх авторы не дозволяют їх роздавати, а публічноє репо роздає вшиткым. Кідь за дакотрый не "
                + "знаєш напевно, вымети го з «files». Тогды допиш го в «downloads» у blueprint.json из його sha1 "
                + "и офіційнов адресов, вадь поклади у гру файл того самого мода з Modrinth и змайструй кресленя "
                + "наново.";

        public override string TooLargeForGitHub => "Булше, ги GitHub дозволяє";

        public override string TooLargeForGitHubAdvice =>
            "GitHub не бере файлы, булші за 100 МБ, та опублікувати ся не дасть. Вымети їх из «files» и допиш у "
                + "«downloads» у blueprint.json из їх sha1 и адресов.";

        public override string MaybePrivate => "Може мати в собі дашто приватноє";

        public override string MaybePrivateAdvice =>
            "Отвори їх и вымети, што чужым видіти не треба. Лунчір не вшитко годен найти, та позирай и другі "
                + "настройкы.";

        public override string LeftOutForName => "Не взято через имня гравця";

        public override string LeftOutForNameAdvice =>
            "Кідь збірці дакотрый треба, скопіюй го у «files» и вымети видти имня.";

        public override string UnusualPlace => "У чудному місті";

        public override string UnusualPlaceAdvice =>
            "Лунчір не знає, на што сесе. Вымети з «files», кідь збірці не треба.";

        public override string FromSharedFolder => "Из спульної папкы";

        public override string FromSharedFolderAdvice =>
            "Сесі папкы суть посиланя, та в них може быти й дашто з другых твоїх збірок. Вымети, што сюй збірці "
                + "не треба, из «files» и з «downloads» у blueprint.json.";

        public override string IsReally(string path, string target) => $"{path} направду є {target}";

        public override string DownloadedFromModrinth => "Стягнуто з Modrinth";
        public override string CopiedIntoFiles => "Скопійовано у «files»";
        public override string LeftOut => "Не взято";
        public override string LeftOutAdvice => "Кідь збірці дашто з сього таки треба, скопіюй тото у «files».";

        public override string FolderWithFiles(string folder, int count) =>
            $"{folder} ({count} {Plural(count, "файл", "файлы", "файлув")})";

        // Why a file was left out, or has to be checked. Each comes after the name of the file and a colon.

        public override string WorldsAndBackups => "світы и їх копії";
        public override string ScreenshotsAndRecordings => "скріншоты и записы";
        public override string Logs => "журналы";
        public override string MinecraftFiles => "файлы самого Minecraft";
        public override string MadeAgain => "гра вадь її моды зроблят наново";
        public override string SaysWhoPlays => "каже, хто ся бавить вадь де";
        public override string OfTheLauncher => "належить лаунчерови";
        public override string OfTheSystem => "зробила система";
        public override string OfGit => "зроблено про git";
        public override string ModSwitchedOff => "выключеный мод";
        public override string LinkToNothing => "посиланя на дашто, чого вже неє";
        public override string LinkInACircle => "посиланя на папку, у котруй само лежить";
        public override string HasPlayerName => "має имня гравця";
        public override string HasPlayerNameInside => "усередині є имня гравця";
        public override string HasMinecraftCode => "має код самого Minecraft";
        public override string TooLargeToLookInside => "завеликый, обы лунчір позирав усередину";
        public override string PasswordOrKey => "пароль вадь ключ";
        public override string ServerAddress => "адреса сервера";
        public override string WindowsUserFolder => "папка хоснователя Windows";

        public override string OnLine(string what, int line) => $"{what} (рядок {line})";

        public override string OnLines(string what, string lines) => $"{what} (рядкы {lines})";
    }
}
