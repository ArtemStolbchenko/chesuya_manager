namespace lunch.Languages
{
    internal class Ukrainian : Texts
    {
        public override string Code => "uk";
        public override string LanguageName => "Українська";
        public override string AppName => "lunch";

        // The window

        public override string LanguageLabel => "Мова";
        public override string Username => "Ім'я гравця";
        public override string UsernameHint => "Введи ім'я гравця, щоб грати";
        public override string MakeABlueprint => "Створити креслення";
        public override string WhatLunchDid => "Що робив lunch";
        public override string Close => "Закрити";

        // The list of blueprints

        public override string Blueprints => "Креслення";
        public override string LookAgain => "Перевірити ще раз";
        public override string UseGitHub => "Узяти з GitHub";
        public override string ChooseFolder => "Вибрати папку";
        public override string ChooseBlueprintFolder => "Вибери папку, у якій лежать твої креслення";
        public override string Install => "Встановити";
        public override string Update => "Оновити";
        public override string Repair => "Полагодити";
        public override string Play => "Грати";
        public override string PlayAnyway => "Усе одно грати";
        public override string Playing => "Гра триває";
        public override string LookingForBlueprints => "Пошук креслень...";
        public override string LookingForChanges => "Пошук змін...";
        public override string Installing => "Встановлення...";
        public override string Updating => "Оновлення...";
        public override string Repairing => "Лагодження...";

        public override string InstallingFiles(int finished, int total) =>
            $"Встановлення, завантажено файлів: {finished} з {total}";

        public override string UpdatingFiles(int finished, int total) =>
            $"Оновлення, завантажено файлів: {finished} з {total}";

        public override string RepairingFiles(int finished, int total) =>
            $"Лагодження, завантажено файлів: {finished} з {total}";

        public override string GettingMinecraft(int finished, int total) =>
            $"Підготовка Minecraft, готово файлів: {finished} з {total}";

        public override string UpdateNote(string change) =>
            $"Оновлення переведе збірку {change}. Перед цим твої світи буде скопійовано в безпечне місце.";

        public override string ModsDamaged =>
            $"Деякі моди або пакети зникли чи пошкоджені. «{Repair}» поверне точно такі самі.";

        public override string GameDamaged =>
            $"Деякі файли гри зникли чи пошкоджені. «{Repair}» поверне ті самі версії.";

        public override string NoBlueprintsInRepo(string repo, string folderName) =>
            $"У {repo} ще немає креслень. Вони з'являться тут, щойно власник додасть папку «{folderName}» з "
                + "окремою папкою для кожного креслення.";

        public override string NoBlueprintsInFolder(string folder, string folderName) =>
            $"У «{folder}» немає креслень. Вибери папку, у якій є папка «{folderName}» з окремою папкою для "
                + "кожного креслення.";

        // Usernames

        public override string UsernameLetters =>
            "Ім'я гравця може містити лише латинські літери A-Z, цифри та підкреслення.";

        public override string UsernameTooShort(int min) =>
            $"Ім'я гравця має містити щонайменше {min} {Plural(min, "символ", "символи", "символів")}.";

        public override string UsernameTooLong(int max) =>
            $"Ім'я гравця може містити щонайбільше {max} {Plural(max, "символ", "символи", "символів")}.";

        // The event log

        public override string LunchStarted => "lunch запущено.";

        public override string LunchCrashed(string details) =>
            "lunch довелося закрити через помилку в самому lunch. "
                + $"Запусти його знову і надішли цей запис тому, хто може допомогти:\n{details}";

        public override string CopyAll => "Скопіювати все";
        public override string Copied => "Скопійовано";
        public override string Details => "Докладніше";
        public override string Dismiss => "Сховати";
        public override string Info => "Інформація";
        public override string Warning => "Увага";
        public override string Problem => "Проблема";

        public override string AndMore(int count) => $"і ще {count}";

        public override string AboutPack(string pack) => $"Збірка: {pack}";

        public override string AboutFile(string file) => $"Файл: {file}";

        public override string AboutPackAndFile(string pack, string file) => $"Збірка: {pack}, файл: {file}";

        public override string EntryDamaged => "Цей запис журналу пошкоджено, його неможливо показати.";

        public override string LogNotRead(string reason) =>
            "Журнал не вдається відкрити або зберегти. Старіші записи не видно, а нові можуть зникнути після "
                + "перезапуску, але lunch працює далі. Перевір, чи не заповнений диск і чи може lunch "
                + $"користуватися цим файлом. Причина: {reason}";

        public override string LogNotSaved(string reason) =>
            "Журнал не вдається відкрити або зберегти. Те, що відбувається зараз, може зникнути після "
                + "перезапуску, але lunch працює далі. Перевір, чи не заповнений диск і чи може lunch "
                + $"користуватися цим файлом. Причина: {reason}";

        public override string LogNotCopied(string reason) =>
            $"Не вдалося скопіювати журнал. Спробуй ще раз. Причина: {reason}";

        public override string NoClipboard => "Буфер обміну недоступний.";

        // The settings

        public override string SettingsNotOpened(string reason) =>
            "Не вдається відкрити налаштування, тому lunch запускається без них. Закрий інші програми, які "
                + $"можуть використовувати цей файл, і перезапусти lunch. Причина: {reason}";

        public override string SettingsDamaged(string keptAs, string reason) =>
            "Налаштування пошкоджено, тому lunch запускається без них. Введи ім'я гравця ще раз. Пошкоджений "
                + $"файл збережено як {keptAs}. Причина: {reason}";

        public override string SettingsDamagedAndNotRenamed(string renaming, string reason) =>
            "Налаштування пошкоджено, тому lunch запускається без них. Введи ім'я гравця ще раз. Пошкоджений "
                + $"файл не вдалося перейменувати: {renaming} Причина: {reason}";

        public override string SettingsNotSaved(string reason) =>
            "Не вдається зберегти налаштування. lunch користуватиметься ними до закриття і спробує ще раз під "
                + "час наступної зміни. Перевір, чи не заповнений диск і чи може lunch користуватися цим файлом. "
                + $"Причина: {reason}";

        // Where blueprints come from

        public override string FolderNotFound(string folder) =>
            $"Папку «{folder}» не знайдено. Якщо вона на іншому диску, під'єднай його і перевір ще раз. Інакше "
                + "вибери папку знову.";

        public override string FolderNotRead(string folder, string reason) =>
            $"Не вдається прочитати папку «{folder}». Перевір, чи може lunch її відкрити, і спробуй ще раз. "
                + $"Причина: {reason}";

        public override string BlueprintsFetched(string address) => $"Найновіші креслення отримано з {address}.";

        public override string BlueprintsNotFetched(string address, string reason) =>
            $"Не вдається отримати креслення з {address}. {reason} Спробуй пізніше або вибери папку, у якій є "
                + "креслення.";

        public override string ChangesNotFound(string reason, string age) =>
            $"lunch не зміг пошукати зміни. {reason} Востаннє ці креслення перевірено {age}.";

        public override string LessThanAnHourAgo => "менш ніж годину тому";
        public override string AnHourAgo => "годину тому";
        public override string ADayAgo => "день тому";

        public override string HoursAgo(int count) => $"{count} {Plural(count, "годину", "години", "годин")} тому";

        public override string DaysAgo(int count) => $"{count} {Plural(count, "день", "дні", "днів")} тому";

        public override string CopyReplaced(string address) =>
            $"Копію {address} на цьому комп'ютері було пошкоджено або змінено, тому lunch замінює її свіжою. "
                + "Встановлених збірок це не стосується.";

        public override string OtherWindowIsLooking(string reason) =>
            $"Можливо, це зараз робить інше вікно lunch. Причина: {reason}";

        // What is wrong with a blueprint, or with another file that has fields

        public override string BlueprintUnusable(string id, string problem) =>
            $"Креслення «{id}» неможливо використати: {problem}";

        public override string FilesNotRead(string reason) => $"не вдається прочитати його файли. {reason}";

        public override string FileMissing(string file) => $"немає {file}.";

        public override string NotJson(string file, long line) => $"{file} не є правильним JSON (рядок {line}).";

        public override string TextDamaged(string file) => $"{file} містить пошкоджений текст.";

        public override string NeedsNewerLunch => "потрібна новіша версія lunch.";

        public override string ItemIsLink(string path) =>
            $"«{path}» є посиланням. Дозволено лише звичайні файли й папки.";

        public override string DownloadAlsoBundled(string field, string path, string folder) =>
            $"«{field}» має значення «{path}», а воно вже є в «{folder}».";

        public override string NotAnObject => "файл має містити об'єкт JSON.";
        public override string FileIsEmpty => "Файл порожній.";
        public override string SettingsAreEmpty => "У файлі немає налаштувань.";

        public override string FieldInvalid(string field, string problem) => $"«{field}» {problem}.";

        public override string MustBeObject => "має бути об'єктом JSON";
        public override string UnknownField => "не є відомим полем";
        public override string WrittenTwice => "вказано двічі";
        public override string IsMissing => "відсутнє";
        public override string CannotBeEmpty => "не може бути порожнім";
        public override string MustBeInsidePack => "має бути місцем усередині збірки, наприклад «mods/my-mod.jar»";
        public override string NotAFolderName => "не може бути назвою папки";
        public override string MustBeHttps => "має бути адресою https";
        public override string MustBeSha1 => "має складатися з 40 символів, лише 0-9 та a-f";
        public override string MustBeText => "має бути текстом";
        public override string MustBeWholeNumber => "має бути цілим числом";
        public override string MustBeList => "має бути списком";
        public override string MustBeTexts => "має бути текстом або списком текстів";
        public override string MustListAPlace => "має містити щонайменше одне місце";
        public override string MustBeExactVersion => "має бути точною версією, а не «latest»";
        public override string MustBeAboveZero => "має бути більше 0";
        public override string MustAllowOrDisallow => "має бути «allow» або «disallow»";
        public override string NewerKindOfInstaller => "має новіший вид, ніж знає ця версія lunch";
        public override string UnknownWindows => "є версією Windows, якої lunch не знає";

        public override string MustBe(int value) => $"має бути {value}";

        public override string PathUsedTwice(string path) =>
            $"має значення «{path}», яке вже використовує інше завантаження";

        public override string NotUsedOnWindows(string value) =>
            $"має значення «{value}», яке не використовується у Windows";

        // Internet

        public override string NoInternet => "Немає інтернету.";
        public override string ServerSilent => "Сервер не відповів вчасно.";
        public override string RepoNotFound => "Репозиторій не існує, або його можуть читати не всі.";
        public override string NoLogin => "lunch ніколи не входить в облікові записи.";

        public override string ServerNotReached(string reason) => $"Не вдається зв'язатися із сервером. {reason}";

        public override string FileGone(string status) => $"Файлу там більше немає. Сервер відповів «{status}».";

        public override string ServerAnswered(string status) => $"Сервер відповів «{status}».";

        public override string RepoNotReached(string reason) =>
            $"Не вдається зв'язатися з репозиторієм. Причина: {reason}.";

        public override string CopyDamaged(string reason) => $"Копію на цьому комп'ютері пошкоджено. {reason}";

        // Downloads

        public override string PlaceUnknown =>
            "Пропущено, бо ця версія lunch не знає такого виду місць. Новіша, можливо, знає.";

        public override string PlaceNotTried => "Не випробувано, бо немає інтернету.";
        public override string WrongFile => "Там інший файл, а не той, з яким створено це креслення.";
        public override string NearbyCopyDamaged => "Цю копію пошкоджено або щойно змінено.";

        public override string CutOffByServer =>
            "Завантаження обірвалося. Сервер перестав надсилати дані або був надто повільним.";

        public override string CutOff(string reason) => $"Завантаження обірвалося. {reason}";

        public override string DownloadedElsewhere(string name, string place, string failures) =>
            $"Завантажено з {place}: {name}. Перед цим не спрацювало:\n{failures}";

        public override string NoGoodCopy(string name) =>
            $"{name} постачається разом із кресленням, завантажити його неможливо, а доброї копії на цьому "
                + "комп'ютері немає. Якщо креслення змінилося, краще онови збірку.";

        public override string NotDownloadedOffline(string name, string failures) =>
            $"Не вдалося завантажити {name}, бо немає інтернету. Під'єднайся і спробуй ще раз. Що "
                + $"випробувано:\n{failures}";

        public override string NotDownloaded(string name, string failures) =>
            $"Не вдалося завантажити {name} з жодного місця. Спробуй пізніше або попроси допомоги в автора "
                + $"креслення. Що випробувано:\n{failures}";

        public override string AlreadyExists(string path) => $"«{path}» уже існує.";

        public override string NearbyNotRead(string files) =>
            "Деякі файли на цьому комп'ютері не вдалося прочитати, тому lunch може завантажувати те, що вже тут "
                + $"є. Якщо це важливо, закрий інші лаунчери і спробуй ще раз. Що не вдалося прочитати:\n{files}";

        // The names of Minecraft's files, for the messages about downloads

        public override string MojangVersionFile => "файл версії від Mojang";
        public override string MojangJavaList => "список файлів Java від Mojang";
        public override string MojangAssetList => "список ресурсів від Mojang";
        public override string MojangVersionList => "список версій від Mojang";
        public override string MojangNames => "список імен від Mojang";
        public override string MinecraftAssetList => "список ресурсів Minecraft";
        public override string NeoForgeInstaller => "інсталятор NeoForge";
        public override string LoaderInstaller => "інсталятор завантажувача";

        public override string VersionFileFor(string version) => $"файл версії Minecraft {version} від Mojang";

        public override string InstallerOf(string loader, string version) => $"інсталятор {loader} {version}";

        public override string LibraryFile(string path) => $"файл бібліотеки {path}";

        public override string AssetFile(string path) => $"файл ресурсів {path}";

        public override string JavaFile(string path) => $"файл Java {path}";

        public override string LoaderFile(string path) => $"файл завантажувача {path}";

        public override string InstallerStep(string step) => $"крок «{step}» інсталятора завантажувача";

        // Minecraft and its loaders

        public override string LoaderUnknown(string type) =>
            $"Збірці потрібен завантажувач модів «{type}», якого ця версія lunch не знає. Візьми новіший lunch і "
                + "спробуй ще раз.";

        public override string LoaderNotInstallable(string type) =>
            $"Ця версія lunch не вміє встановлювати завантажувач модів «{type}». Візьми новіший lunch і спробуй "
                + "ще раз.";

        public override string NeoForgeOnlyFor(string supported, string wanted) =>
            $"Ця версія lunch вміє встановлювати NeoForge лише для Minecraft {supported}, а збірка використовує "
                + $"{wanted}. Візьми новіший lunch і спробуй ще раз.";

        public override string GameFileChanged(string path) => $"Потрібний файл зник або змінився: «{path}».";

        public override string WrongVersionFile(string wanted, string found) =>
            $"У кресленні вказано Minecraft {wanted}, але файл версії для {found}. Попроси автора креслення це "
                + "виправити.";

        public override string WrongInstaller(string version) =>
            $"У кресленні вказано NeoForge {version}, але інсталятор для чогось іншого. Попроси автора креслення "
                + "це виправити.";

        public override string JavaUnknown(string version, string java) =>
            $"Minecraft {version} потребує Java «{java}», якої ця версія lunch не знає. Візьми новіший lunch і "
                + "спробуй ще раз.";

        public override string ReplacedDamaged(string name) =>
            $"Пошкоджено або змінено: {name}. Замінено правильним файлом.";

        public override string GameFileUnusable(string name, string reason) =>
            $"Неможливо використати {name}. Попроси автора креслення перевірити версії або візьми новіший lunch. "
                + $"Причина: {reason}";

        public override string InstallerDamaged(string name, string reason) =>
            $"Пошкоджено {name}. Попроси автора креслення це виправити. Причина: {reason}";

        public override string LoaderAdvice =>
            "Спробуй ще раз. Якщо не вдається й далі, можливо, заважає антивірус, або автор креслення має "
                + "вибрати іншу версію завантажувача.";

        public override string InstallerDidNotMake(string file) =>
            $"Інсталятор завантажувача не створив «{file}». {LoaderAdvice}";

        public override string MadeWrongFile(string maker, string file) =>
            $"Файл «{file}» вийшов неправильним. Його створював {maker}. {LoaderAdvice}";

        public override string LoaderJavaRefused(string reason) =>
            "Не вдалося встановити завантажувач модів, бо Windows не дозволила запустити його Java. "
                + $"{LoaderAdvice} Причина: {reason}";

        public override string LoaderStepFailed(string step, int code, string lastWords) =>
            $"Не вдалося встановити завантажувач модів, бо не виконано його крок «{step}» (код {code}). "
                + $"{LoaderAdvice} Його останні слова: {lastWords}";

        public override string ToolTooSlow(double minutes) => $"Його зупинено, бо він тривав понад {minutes} хв.";

        public override string NotAProgram(string file) =>
            $"Інсталятор завантажувача використовує «{file}», а це не програма. Попроси автора креслення вибрати "
                + "іншу версію завантажувача.";

        public override string MissingInside(string name) => $"усередині немає «{name}».";

        public override string InstallerForOther(string found, string wanted) =>
            $"це для Minecraft {found}, а збірка використовує {wanted}.";

        public override string StepDownloads(string step) =>
            $"крок «{step}» завантажує щось у спосіб, якого ця версія lunch не знає.";

        public override string StepUnknown(string step) => $"крок «{step}» має вид, якого ця версія lunch не знає.";

        public override string NoListOfNames => "потрібен список імен від Mojang, а для цього Minecraft його немає.";

        public override string AsksForUnknown(string name) =>
            $"потрібне значення «{name}», якого ця версія lunch не знає.";

        public override string GameAsksForUnknown(string name) =>
            $"Гра просить «{name}», а ця версія lunch такого не знає. Візьми новіший lunch і спробуй ще раз.";

        public override string NotALibrary(string name) => $"«{name}» не є назвою бібліотеки.";

        public override string NotAFileName(string name) => $"«{name}» не може бути назвою файлу.";

        public override string MinecraftTooOld => "цей Minecraft старіший за 1.19, а такі lunch ще не вміє запускати.";

        public override string TwoFilesFor(string path) => $"для «{path}» вказано два різні файли.";

        public override string MinecraftUnknown(string version) =>
            $"Mojang не знає Minecraft {version}. Виправ версію і спробуй ще раз.";

        public override string InstallerNotFound(string loader, string version, string minecraft, string address, string reason) =>
            $"Інсталятор {loader} {version} для Minecraft {minecraft} не знайдено. Перевір версію і спробуй ще "
                + $"раз. Його адреса мала б бути {address}. Причина: {reason}";

        public override string NoUsableHash(string loader, string version) =>
            $"Сервер {loader} не дав придатного хешу для версії {version}. Спробуй пізніше.";

        // Installing

        public override string PacksNotRead(string reason) =>
            "Не вдається прочитати встановлені збірки. Перевір, чи може lunch відкрити їхню папку, і перезапусти "
                + $"lunch. Причина: {reason}";

        public override string PackUnusable(string reason) =>
            "Цю збірку неможливо використати, бо список її файлів зник або пошкоджений. У її папці нічого не "
                + $"змінено, тож світи досі там. Причина: {reason}";

        public override string PackWithoutMinecraft(string folder) =>
            "У цю збірку неможливо грати, бо старіший lunch встановив її без Minecraft. Перемісти її папку "
                + $"«{folder}» в інше місце, натисни «{LookAgain}» і встанови її знову. Світи залишаться в "
                + "переміщеній папці, у «game\\saves».";

        public override string PackWithoutLoader(string loader, string folder) =>
            $"У цю збірку неможливо грати, бо старіший lunch встановив її без завантажувача модів, {loader}. "
                + $"Перемісти її папку «{folder}» в інше місце, натисни «{LookAgain}» і встанови її знову. Світи "
                + "залишаться в переміщеній папці, у «game\\saves».";

        public override string Installed(string name) => $"{name} встановлено.";

        public override string NotInstalled(string name, string reason) => $"{name} не встановлено. {reason}";

        public override string FilesNotSaved(string reason) =>
            "Не вдається зберегти файли. Перевір, чи не заповнений диск і чи може lunch користуватися власною "
                + $"папкою, і спробуй ще раз. Причина: {reason}";

        public override string AlreadyInstalled => "Збірку вже встановлено.";

        public override string PlaceIsTaken =>
            "На місці, де вона має бути, вже є щось інше. Перемісти це в інше місце і спробуй ще раз. Якщо "
                + "раніше це була збірка, у ній досі можуть бути світи.";

        public override string BlueprintFileIsLink =>
            "Один із файлів креслення є посиланням, а дозволено лише звичайні файли й папки. Попроси автора "
                + "креслення його замінити.";

        public override string FileUsedAsFolder(string file, string path) =>
            $"У кресленні є файл «{file}», а для «{path}» потрібна ще й папка з такою назвою. Попроси автора "
                + "креслення щось із них перейменувати.";

        public override string BlueprintFileNotRead(string reason) =>
            "Не вдається прочитати один із файлів креслення. Перевір, чи він досі існує і чи не відкритий в "
                + $"іншій програмі, і спробуй ще раз. Причина: {reason}";

        public override string UnfinishedCleanedUp =>
            "Прибрано рештки встановлення або оновлення, яке минулого разу не завершилося.";

        public override string LeftoversStay(string reason) =>
            "Не вдалося прибрати рештки встановлення або оновлення. Вони лише займають місце, і lunch спробує ще "
                + $"раз під час наступного запуску. Причина: {reason}";

        // Updating and repairing

        public override string BlueprintGone =>
            "Креслення там уже немає. Перевір, чи під'єднано його папку або диск, і спробуй ще раз.";

        public override string UpdateNotChecked(string name, string reason) =>
            $"lunch не зміг перевірити, чи є оновлення для {name}, бо не вдається прочитати файли креслення. "
                + $"Натисни «{LookAgain}», щоб повторити. Причина: {reason}";

        public override string NotUpdatedInUse(string name, string reason) =>
            $"{name} не оновлено, бо її папка зайнята. Перевір, чи в неї зараз не грають і чи її не змінює інше "
                + $"вікно lunch, і спробуй ще раз. Причина: {reason}";

        public override string NotRepairedInUse(string name, string reason) =>
            $"{name} не полагоджено, бо її папка зайнята. Перевір, чи в неї зараз не грають і чи її не змінює "
                + $"інше вікно lunch, і спробуй ще раз. Причина: {reason}";

        public override string NotUpdated(string name, string reason) => $"{name} не оновлено. {reason}";

        public override string NotRepaired(string name, string reason) => $"{name} не полагоджено. {reason}";

        public override string NotUpdatedAndUnchanged(string name, string reason) =>
            $"{name} не оновлено, усе залишилося так, як було. {reason}";

        public override string NotRepairedAndUnchanged(string name, string reason) =>
            $"{name} не полагоджено, усе залишилося так, як було. {reason}";

        public override string VersionChange(string before, string after) => $"з {before} на {after}";

        public override string MinecraftWithout(string version) => $"Minecraft {version} без завантажувача модів";

        public override string MinecraftWith(string version, string loader, string loaderVersion) =>
            $"Minecraft {version} з {loader} {loaderVersion}";

        public override string EditionChange(string version) => $"з одного видання {version} на інше";

        public override string FolderIsLink(string target) =>
            $"Одна з папок збірки є посиланням на «{target}», а lunch не змінює файлів поза збіркою. Заміни "
                + "посилання звичайною папкою і спробуй ще раз.";

        public override string ListOfChangesEmpty => "Список змін порожній.";

        public override string PutBack =>
            "Останнє оновлення або лагодження цієї збірки обірвалося, тому lunch повернув усе, як було. Можна "
                + "спробувати ще раз.";

        public override string Stuck(string reason) =>
            "Оновлення або лагодження цієї збірки зупинилося на півдорозі, і lunch поки не може повернути старі "
                + "файли. Вони в безпеці, у папці «update» в папці збірки, тож не видаляй її. Усунь причину, "
                + $"вказану нижче, і натисни «{LookAgain}». Причина: {reason}";

        public override string Updated(string name) => $"{name} оновлено.";

        public override string WentTo(string change) => $"Збірка перейшла {change}.";

        public override string UpdatedFiles(int added, int replaced, int removed) =>
            $"Файлів додано: {added}, замінено: {replaced}, видалено: {removed}.";

        public override string SettingsKept(int count, string files) =>
            $"Збережено {count} {Plural(count, "файл", "файли", "файлів")} налаштувань зі змінами, зробленими на "
                + $"цьому комп'ютері: {files}.";

        public override string WorldsCopied =>
            "Копії попередніх світів лежать у папці збірки «backups». lunch ніколи їх не видаляє, тож видали їх, "
                + "коли вони вже не будуть потрібні.";

        public override string YoursKeptAfterRemoval(string path) =>
            $"У кресленні більше немає {path}, але твій файл залишено.";

        public override string ChangedKeptAfterRemoval(string path) =>
            $"У кресленні більше немає {path}, але файл залишено, бо його змінено на цьому комп'ютері. Видали "
                + "його, якщо він не потрібен.";

        public override string YoursKeptOverNewer(string path) =>
            $"У кресленні є нова версія {path}, але твою залишено, бо її встановлював не lunch. Щоб отримати "
                + "версію з креслення, видали свою перед наступним оновленням.";

        public override string YoursInTheWay(string path) =>
            $"У кресленні тепер є {path}, але на цьому місці вже було щось твоє. Твоє залишено, тому збірка може "
                + "працювати не так, як задумано.";

        public override string FileChangedMeanwhile =>
            "Один із файлів збірки змінився під час оновлення. Закрий Minecraft, якщо він запущений, і спробуй "
                + "ще раз.";

        public override string PackFileInUse(string reason) =>
            "Не вдається змінити один із файлів збірки. Закрий Minecraft та інші програми, які використовують "
                + $"папку збірки, і спробуй ще раз. Причина: {reason}";

        public override string NothingToRepair(string name) => $"{name} не потребує лагодження. Усі файли на місці.";

        public override string Repaired(string name, int count) =>
            $"{name} полагоджено, версії ті самі, що й були. Файлів, які зникли або були пошкоджені: {count}.";

        public override string WorldsNotCopied(string reason) =>
            "Оновлення змінює версію Minecraft або завантажувача модів, а lunch не зміг спершу скопіювати світи. "
                + "Перевір, чи не заповнений диск і чи не використовує світи інша програма, і спробуй ще раз. "
                + $"Причина: {reason}";

        // Playing

        public override string StillRunning =>
            "Гра досі запущена. Закрий її або програму, у якій відкрито журнал гри, і спробуй ще раз.";

        public override string PackInUse(string reason) =>
            "Збірку не запущено, бо її папка зайнята. Перевір, чи в неї зараз не грають і чи її не змінює інше "
                + $"вікно lunch, і спробуй ще раз. Причина: {reason}";

        public override string NotStarted(string name, string reason) => $"{name} не запущено. {reason}";

        public override string NotStartedReinstall(string name, string reason) =>
            $"{name} не запущено. {reason} Якщо це повторюється, перемісти папку збірки в інше місце, натисни "
                + $"«{LookAgain}» і встанови її знову. Світи залишаться в переміщеній папці, у «game\\saves».";

        public override string Started(string name) => $"{name} запущено.";

        public override string Closed(string name) => $"{name} закрито.";

        public override string JavaRefused(string name, string reason) =>
            $"{name} не запущено, бо Windows не дозволила запустити її Java. Можливо, заважає антивірус. Причина: "
                + $"{reason}";

        public override string NoProgramStarted => "Нову програму не запущено.";

        public override string Crashed(string name, int code) =>
            $"{name} завершилася з помилкою (код {code}). Що сталося, написано в журналі самої гри. Переглянь "
                + "останні рядки або надішли його тому, хто допоможе.";

        public override string CrashedEarly(string name, int code) =>
            $"{name} завершилася з помилкою (код {code}) ще до того, як гра створила власний журнал. Перезавантаж "
                + "комп'ютер і спробуй ще раз. Якщо не допоможе, збірці, можливо, потрібно більше пам'яті, ніж є "
                + "вільної на цьому комп'ютері.";

        public override string GameFolderMissing(string folder) => $"Папка гри зникла: «{folder}».";

        public override string NotStartedGameDamaged(string name, string files) =>
            $"{name} не запущено, бо деякі її файли зникли або пошкоджені. Натисни «{Repair}», щоб повернути "
                + "точно такі самі. Твої світи, налаштування і власні моди залишаться як є. Що зникло або "
                + $"пошкоджено:\n{files}";

        public override string NotStartedModsDamaged(string name, string files) =>
            $"{name} не запущено, бо деякі її файли зникли або пошкоджені. Натисни «{Repair}», щоб повернути "
                + "точно такі самі. Твої світи, налаштування і власні моди залишаться як є. Якщо їх видалено "
                + $"навмисно, натисни «{PlayAnyway}». Що зникло або пошкоджено:\n{files}";

        // The questions about a new blueprint

        public override string MakeIntro =>
            "Перетворює папку гри, наприклад збірку XMCL, на креслення. Папка гри залишається як є, і нічого не "
                + "публікується.";

        public override string ChooseGameFolder => "Вибрати папку гри";
        public override string GameFolder => "Папка гри";
        public override string PickGameFolder => "Вибери папку гри, у якій є «mods» і «config»";
        public override string Name => "Назва";
        public override string FolderName => "Назва папки";

        public override string FolderNameTip =>
            "Не змінюй її, коли збірка вже є в друзів, інакше вони отримають ще одну.";

        public override string SuchAsVersion => "Наприклад 1.20.1";
        public override string SuchAsLoader => "Наприклад 47.1.106, або порожньо, якщо не потрібно";
        public override string ChooseWhereToSave => "Вибрати, де зберегти";
        public override string PickWhereToSave => "Вибери, де зберегти креслення";
        public override string SaveItIn => "Де зберегти, наприклад твоя копія репозиторію з кресленнями";
        public override string NotMadeSeeNotice => "Не створено. Чому, написано в повідомленні внизу.";
        public override string MakeBlueprint => "Створити креслення";
        public override string ChooseGameFolderFirst => "Спершу вибери папку гри.";
        public override string TypeAName => "Введи назву.";
        public override string TypeAFolderName => "Введи назву папки.";
        public override string TypeAVersion => "Введи версію Minecraft, наприклад 1.20.1.";
        public override string ChooseWhereToSaveIt => "Вибери, де його зберегти.";

        public override string Progress(string what, int finished, int total) => $"{what}: {finished} з {total}";

        public override string LookingUpVersions => "Пошук версій";
        public override string ReadingMods => "Читання модів і пакетів";
        public override string AskingModrinth => "Запит до Modrinth, які моди там є";
        public override string CopyingFiles => "Копіювання інших файлів";

        // Making a blueprint

        public override string NotAGameFolder(string path) =>
            $"«{path}» не схоже на папку гри. Вибери папку, у якій є «mods» і «config».";

        public override string OtherLoader(string loader, string version) =>
            $"Ця папка гри використовує {loader} {version}, а ця версія lunch вміє встановлювати лише NeoForge. "
                + "Вибери іншу папку.";

        public override string BlueprintNotMade(string name, string reason) =>
            $"Креслення {name} не створено. {reason}";

        public override string MakingNeedsInternet =>
            "Немає інтернету, а він потрібен lunch, щоб знайти версії та моди. Під'єднайся і спробуй ще раз.";

        public override string AddressNotFound(string reason) =>
            $"Не вдається знайти офіційну адресу Minecraft або NeoForge. Спробуй пізніше. Причина: {reason}";

        public override string FileNotReadOrSaved(string reason) =>
            "Не вдається прочитати або зберегти файл. Закрий гру та інші програми, які його використовують, "
                + $"перевір, чи не заповнений диск, і спробуй ще раз. Причина: {reason}";

        public override string FileNotReadOrCopied(string path, string reason) =>
            $"Не вдається прочитати або скопіювати {path}. Закрий гру та інші програми, які його використовують, "
                + $"перевір, чи не заповнений диск, і спробуй ще раз. Причина: {reason}";

        public override string BadFolderName(string name) =>
            $"«{name}» не може бути назвою папки. Використовуй латинські літери, цифри та дефіси.";

        public override string NotInsideGameFolder =>
            "Його неможливо зберегти всередині папки гри, бо lunch залишає її як є. Вибери іншу папку для "
                + "збереження.";

        public override string BlueprintExists(string path) =>
            $"У «{path}» вже щось є. lunch цього не замінює, бо там можуть бути зміни, зроблені вручну. Спершу "
                + "перемісти або видали це, або вибери іншу назву папки.";

        public override string ModrinthSilent(string reason) =>
            $"Не вдається запитати Modrinth, які моди там є. Спробуй пізніше. Причина: {reason}";

        public override string AnswerNotUnderstood(string reason) =>
            $"Отримано відповідь, якої ця версія lunch не розуміє. {reason}";

        public override string MakingLeftoversStay(string reason) =>
            "Не вдалося видалити рештки створення креслення. Видали їх, щоб вони випадково не були опубліковані. "
                + $"Причина: {reason}";

        // What ended up where in a new blueprint

        public override string TryItNow =>
            $"Список креслень тепер показує цю папку, тож збірку можна встановити й випробувати. «{UseGitHub}» "
                + "повертає назад.";

        public override string CheckBeforePublishing => "Перевір перед публікацією";
        public override string WhatEndedUpWhere => "Що куди потрапило";

        public override string CheckTheseThings(string folder, string name) =>
            $"Перевір це в «{folder}», перш ніж публікувати {name}.";

        public override string MadeWithMemory(string name, string folder, string versions, int memory) =>
            $"{name} тепер є кресленням у «{folder}». Використовує {versions} і {memory} МБ пам'яті.";

        public override string MadeWithUsualMemory(string name, string folder, string versions, int memory) =>
            $"{name} тепер є кресленням у «{folder}». Використовує {versions} і звичні для lunch {memory} МБ "
                + "пам'яті. Щоб змінити обсяг, додай «memoryMb» до його blueprint.json.";

        public override string NotOnModrinth => "Немає на Modrinth";

        public override string NotOnModrinthAdvice =>
            "Можливо, їхні автори не дозволяють ними ділитися, а публічний репозиторій ділиться з усіма. Якщо "
                + "щодо якогось є сумніви, видали його з «files». Потім додай його до «downloads» у blueprint.json "
                + "разом із його sha1 та офіційною адресою, або поклади у свою гру файл того самого мода з "
                + "Modrinth і створи креслення знову.";

        public override string TooLargeForGitHub => "Більші, ніж дозволяє GitHub";

        public override string TooLargeForGitHubAdvice =>
            "GitHub не приймає файлів понад 100 МБ, тож опублікувати не вдасться. Видали їх із «files» і додай "
                + "до «downloads» у blueprint.json разом з їхніми sha1 та адресою.";

        public override string MaybePrivate => "Можуть містити щось приватне";

        public override string MaybePrivateAdvice =>
            "Відкрий їх і прибери те, чого іншим бачити не варто. lunch не може знайти все, тож переглянь і інші "
                + "налаштування.";

        public override string LeftOutForName => "Пропущено через ім'я гравця";

        public override string LeftOutForNameAdvice =>
            "Якщо збірці потрібен якийсь із них, скопіюй його до «files» і прибери ім'я.";

        public override string UnusualPlace => "У незвичному місці";

        public override string UnusualPlaceAdvice =>
            "lunch не знає, для чого вони. Видали їх із «files», якщо збірці вони не потрібні.";

        public override string FromSharedFolder => "Зі спільної папки";

        public override string FromSharedFolderAdvice =>
            "Ці папки є посиланнями, тож у них може бути й дещо з інших твоїх збірок. Прибери те, що цій збірці "
                + "не потрібне, з «files» і з «downloads» у blueprint.json.";

        public override string IsReally(string path, string target) => $"{path} насправді веде до {target}";

        public override string DownloadedFromModrinth => "Завантажується з Modrinth";
        public override string CopiedIntoFiles => "Скопійовано до «files»";
        public override string LeftOut => "Пропущено";
        public override string LeftOutAdvice => "Якщо збірці все ж потрібне щось із цього, скопіюй це до «files».";

        public override string FolderWithFiles(string folder, int count) =>
            $"{folder} ({count} {Plural(count, "файл", "файли", "файлів")})";

        // Why a file was left out, or has to be checked. Each comes after the name of the file and a colon.

        public override string WorldsAndBackups => "світи та резервні копії";
        public override string ScreenshotsAndRecordings => "знімки екрана та записи";
        public override string Logs => "журнали";
        public override string MinecraftFiles => "власні файли Minecraft";
        public override string MadeAgain => "гра або її моди створять це знову";
        public override string SaysWhoPlays => "видає, хто грає або де";
        public override string OfTheLauncher => "належить лаунчеру";
        public override string OfTheSystem => "створено системою";
        public override string OfGit => "створено для git";
        public override string ModSwitchedOff => "вимкнений мод";
        public override string LinkToNothing => "посилання на щось, чого вже немає";
        public override string LinkInACircle => "посилання на папку, у якій воно саме лежить";
        public override string HasPlayerName => "містить ім'я гравця";
        public override string HasPlayerNameInside => "усередині є ім'я гравця";
        public override string HasMinecraftCode => "містить код самого Minecraft";
        public override string TooLargeToLookInside => "завеликий, щоб lunch заглянув усередину";
        public override string PasswordOrKey => "пароль або ключ";
        public override string ServerAddress => "адреса сервера";
        public override string WindowsUserFolder => "папка користувача Windows";

        public override string OnLine(string what, int line) => $"{what} (рядок {line})";

        public override string OnLines(string what, string lines) => $"{what} (рядки {lines})";

        /// <summary>Such as "1 файл", "2 файли" and "5 файлів". Numbers such as 21 count like 1, but 11 doesn't.</summary>
        protected static string Plural(int count, string one, string few, string many) => (count % 10, count % 100) switch
        {
            (1, not 11) => one,
            (2 or 3 or 4, not (12 or 13 or 14)) => few,
            _ => many,
        };
    }
}
