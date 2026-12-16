using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace PersonalFinance
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 20;
        const double MonthlyIncome = 12000;
        const int DaysInMonth = 30;
        const double MaxExpense = 100000;
        const double MaxStep = 1000;
        const int MaxTableRows = 50;
        const string RecordsFile = "records.txt";
        const string CategoriesFile = "categories.txt";
        const string UsersFile = "users.txt";
        const string CsvSeparator = ";";
        const string CsvFile = "records.csv";

        static void Main()
        {
            ConfigureConsole();

            int[] ids = new int[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            int[] categoryIds = new int[Capacity];
            string[] descriptions = new string[Capacity];
            double[] amounts = new double[Capacity];
            string[] types = new string[Capacity];
            string[] accounts = new string[Capacity];
            int count = 0;
            int nextId = 1;

            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;
            SeedCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);

            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;
            bool hasUnsavedChanges = false;

            PrintDataPaths();
            Console.WriteLine();

            LoadAll(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                catIds, catNames, catActive, ref catCount, ref nextCatId,
                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                ref hasUnsavedChanges);

            EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, ref hasUnsavedChanges);

            string[] months =
            {
                "Січ", "Лют", "Бер", "Кві", "Тра", "Чер",
                "Лип", "Сер", "Вер", "Жов", "Лис", "Гру"
            };

            bool running = true;
            while (running)
            {
                ShowAuthMenu();
                string authChoice = (ReadLineSafe()).Trim();
                if (authChoice.Length == 0 && IsInputEnded())
                {
                    running = false;
                    break;
                }
                Console.WriteLine();

                switch (authChoice)
                {
                    case "1":
                        int loggedIn = Login(logins, passwordHashes, userActive, userCount);
                        if (loggedIn != -1)
                        {
                            Console.WriteLine($"Вітаємо, {fullNames[loggedIn]} ({roles[loggedIn]}).");
                            Pause();
                            RunUserSession(loggedIn,
                                ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                                catIds, catNames, catActive, ref catCount, ref nextCatId,
                                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                                months, ref hasUnsavedChanges);
                        }
                        else
                        {
                            Pause();
                        }
                        break;
                    case "2":
                        RegisterUser(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "0":
                        ConfirmSaveBeforeExit(ids, dates, categoryIds, descriptions, amounts, types, accounts, count,
                            catIds, catNames, catActive, catCount,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                            ref hasUnsavedChanges);
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("До побачення.");
        }

        static void ConfigureConsole()
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("uk-UA");
            Console.OutputEncoding = Encoding.UTF8;
        }

        static void ShowAuthMenu()
        {
            Console.WriteLine("=== Особисті фінанси: вхід ===");
            Console.WriteLine("1 — увійти");
            Console.WriteLine("2 — зареєструватися");
            Console.WriteLine("0 — вихід із програми");
            Console.Write("Ваш вибір: ");
        }

        static void RunUserSession(int userIndex,
            int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count, ref int nextId,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
            string[] months, ref bool hasUnsavedChanges)
        {
            bool loggedIn = true;
            while (loggedIn)
            {
                string role = roles[userIndex];
                ShowMenu(count, catCount, role);
                string choice = ReadLineSafe().Trim();
                if (choice.Length == 0 && IsInputEnded())
                {
                    loggedIn = false;
                    break;
                }
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintOperations(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "2":
                        AddOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts,
                            ref count, ref nextId, Capacity, catIds, catNames, catActive, catCount, role, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "3":
                        FindOperations(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "4":
                        EditOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catActive, catCount, role, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "5":
                        DeleteOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, catIds, catNames, catCount, role, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "6":
                        ShowSummary(ids, amounts, types, count);
                        Pause();
                        break;
                    case "7":
                        ManageCategories(catIds, catNames, catActive, ref catCount, ref nextCatId, role, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "8":
                        ShowCategoryReport(ids, dates, categoryIds, amounts, types, count, catIds, catNames, catCount, months);
                        Pause();
                        break;
                    case "9":
                        SeedDemoData(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId, role, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "10":
                        ShowBalanceTable();
                        Pause();
                        break;
                    case "11":
                        ShowAbout();
                        Pause();
                        break;
                    case "12":
                        ShowCharStudy();
                        Pause();
                        break;
                    case "13":
                        ChangePassword(passwordHashes, userIndex, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "14":
                        if (!RequireAdmin(role)) { Pause(); break; }
                        SaveAll(ids, dates, categoryIds, descriptions, amounts, types, accounts, count,
                            catIds, catNames, catActive, catCount,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                            ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "15":
                        if (!RequireAdmin(role)) { Pause(); break; }
                        LoadAll(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                            catIds, catNames, catActive, ref catCount, ref nextCatId,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                            ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "16":
                        ExportCsv(ids, dates, categoryIds, descriptions, amounts, types, accounts, count);
                        Pause();
                        break;
                    case "17":
                        if (!RequireAdmin(role)) { Pause(); break; }
                        ImportCsv(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "0":
                        loggedIn = false;
                        Console.WriteLine("Вихід з акаунта.");
                        Pause();
                        break;
                    default:
                        RejectChoice();
                        break;
                }
            }
        }

        static void ShowMenu(int count, int catCount, string role)
        {
            Console.WriteLine("=== Особисті фінанси ===");
            Console.WriteLine($"Користувач: роль «{role}». Записів: {count}, категорій у довіднику: {catCount}.");
            Console.WriteLine("1 — показати всі записи");
            if (IsAdmin(role))
                Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти записи");
            if (IsAdmin(role))
                Console.WriteLine("4 — змінити запис");
            if (IsAdmin(role))
                Console.WriteLine("5 — видалити запис");
            Console.WriteLine("6 — підсумки");
            if (IsAdmin(role))
                Console.WriteLine("7 — довідник категорій");
            Console.WriteLine("8 — зведена таблиця (категорії × місяці)");
            if (IsAdmin(role))
                Console.WriteLine("9 — заповнити демонстраційними даними");
            Console.WriteLine("10 — баланс за місяць (табулювання)");
            Console.WriteLine("11 — довідка про тему");
            Console.WriteLine("12 — дослід кодів символів (ASCII/Unicode/UTF-8)");
            Console.WriteLine("13 — змінити пароль");
            if (IsAdmin(role))
                Console.WriteLine("14 — зберегти дані у файл");
            if (IsAdmin(role))
                Console.WriteLine("15 — завантажити дані з файлу");
            Console.WriteLine("16 — експорт записів у CSV");
            if (IsAdmin(role))
                Console.WriteLine("17 — імпорт записів з CSV");
            Console.WriteLine("0 — вийти з акаунта");
            Console.Write("Ваш вибір: ");
        }

        static bool IsInputEnded()
        {
            return Console.IsInputRedirected && Console.In.Peek() == -1;
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            if (Console.IsInputRedirected)
            {
                if (IsInputEnded())
                {
                    Console.WriteLine();
                    Environment.Exit(0);
                }
                Console.ReadLine();
            }
            else
                Console.ReadKey(true);
            if (!Console.IsOutputRedirected)
                Console.Clear();
        }

        static void RejectChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
            Pause();
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Особисті фінанси (варіант 22).");
            Console.WriteLine("Головна сутність: Операція (паралельні масиви).");
            Console.WriteLine("Довідник: Категорія (окрема сутність з кодом, назвою, ознакою активності).");
            Console.WriteLine("Користувач: логін, відбиток пароля, ПІБ, роль, активність.");
            Console.WriteLine("Зв'язок: операція зберігає код категорії з довідника.");
            Console.WriteLine("Зведена таблиця: суми витрат за категоріями (рядки) та місяцями (стовпці).");
            Console.WriteLine($"Місткість: {Capacity} записів, {CatCapacity} категорій, {UserCapacity} користувачів.");
        }

        static bool IsAdmin(string role)
        {
            return string.Equals(role, "адміністратор", StringComparison.OrdinalIgnoreCase);
        }

        static bool RequireAdmin(string role)
        {
            if (IsAdmin(role))
                return true;
            Console.WriteLine("Ця дія доступна лише адміністратору.");
            return false;
        }

        static void EnsureDefaultAdmin(int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, ref bool hasUnsavedChanges)
        {
            if (userCount > 0)
                return;

            userIds[userCount] = nextUserId;
            logins[userCount] = "admin";
            passwordHashes[userCount] = PasswordHash("admin123");
            fullNames[userCount] = "Адміністратор";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;
            hasUnsavedChanges = true;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key;
                if (Console.IsInputRedirected)
                {
                    string line = ReadLineSafe();
                    Console.WriteLine();
                    return line;
                }

                key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (char.IsControl(key.KeyChar))
                    continue;
                password += key.KeyChar;
                Console.Write("*");
            }
        }

        static void RegisterUser(int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, ref bool hasUnsavedChanges)
        {
            Console.WriteLine("--- Реєстрація ---");
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return;
            }

            string login = ReadLogin("Логін (3-20 символів): ");
            if (login.Length < 3 || login.Length > 20)
            {
                Console.WriteLine("Логін має містити від 3 до 20 символів.");
                return;
            }
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return;
                }
            }

            string password = ReadPassword("Пароль (мінімум 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }

            string fullName = ReadName("Прізвище та ім'я: ");

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Користувача {login} створено з роллю «користувач».");
        }

        static int Login(string[] logins, int[] passwordHashes, bool[] userActive, int userCount)
        {
            Console.WriteLine("--- Вхід ---");
            string login = ReadLogin("Логін: ");
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                    && passwordHashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int[] passwordHashes, int userIndex, ref bool hasUnsavedChanges)
        {
            Console.WriteLine("--- Зміна пароля ---");
            string current = ReadPassword("Поточний пароль: ");
            if (PasswordHash(current) != passwordHashes[userIndex])
            {
                Console.WriteLine("Поточний пароль неправильний.");
                return;
            }

            string newPassword = ReadPassword("Новий пароль (мінімум 4 символи): ");
            if (newPassword.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }

            string confirm = ReadPassword("Повторіть новий пароль: ");
            if (newPassword != confirm)
            {
                Console.WriteLine("Паролі не збігаються.");
                return;
            }

            passwordHashes[userIndex] = PasswordHash(newPassword);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль змінено.");
        }

        static string ReadLineSafe()
        {
            string? line = Console.ReadLine();
            if (line == null)
            {
                if (Console.IsInputRedirected)
                    Environment.Exit(0);
                return string.Empty;
            }
            return line;
        }
static string ReadLogin(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string login = Normalize(ReadLineSafe());
                if (login.Length == 0)
                {
                    Console.WriteLine("Помилка: логін не може бути порожнім.");
                    continue;
                }
                if (login.Contains(" "))
                {
                    Console.WriteLine("Помилка: логін не повинен містити пробілів.");
                    continue;
                }
                return login;
            }
        }

        static void ShowCharStudy()
        {
            Console.WriteLine("--- Дослід кодів символів ---");
            Console.Write("Введіть рядок для аналізу: ");
            string text = ReadLineSafe();
            if (text.Length == 0)
            {
                Console.WriteLine("Порожній рядок — немає що аналізувати.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{Fit("Символ", 8)} {Fit("Код (Unicode)", 14)} {Fit("UTF-8, байт", 12)}");
            Console.WriteLine(new string('-', 38));
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                string symbol;
                string codeText;
                int bytes;

                if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    codeText = char.ConvertToUtf32(c, text[i + 1]).ToString();
                    bytes = Encoding.UTF8.GetByteCount(symbol);
                    Console.WriteLine($"{Fit(symbol, 8)} {Fit(codeText, 14)} {Fit(bytes.ToString(), 12)}");
                    i++;
                    continue;
                }

                symbol = char.IsControl(c) ? "?" : c.ToString();
                codeText = ((int)c).ToString();
                bytes = Encoding.UTF8.GetByteCount(symbol);
                Console.WriteLine($"{Fit(symbol, 8)} {Fit(codeText, 14)} {Fit(bytes.ToString(), 12)}");
            }

            Console.WriteLine(new string('-', 38));
            Console.WriteLine($"Символів (Length): {text.Length}");
            Console.WriteLine($"Байтів у UTF-8 (GetByteCount): {Encoding.UTF8.GetByteCount(text)}");
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void PrintDataPaths()
        {
            Console.WriteLine("Файли даних:");
            Console.WriteLine("  " + PathTo(RecordsFile));
            Console.WriteLine("  " + PathTo(CategoriesFile));
            Console.WriteLine("  " + PathTo(UsersFile));
        }

        static void SaveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            string path = PathTo(CategoriesFile);
            string[] lines = new string[catCount];
            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i].ToString() + ";"
                    + catNames[i] + ";"
                    + (catActive[i] ? "1" : "0");
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено категорій: {catCount}.");
        }

        static void LoadCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            string path = PathTo(CategoriesFile);
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл категорій не знайдено: " + path);
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            catCount = 0;
            nextCatId = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (catCount == CatCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                string name = Normalize(parts[1]);
                if (name.Length == 0) continue;
                bool active = parts[2].Trim() == "1";

                catIds[catCount] = id;
                catNames[catCount] = name;
                catActive[catCount] = active;
                if (id >= nextCatId) nextCatId = id + 1;
                catCount++;
            }
            Console.WriteLine($"Завантажено категорій: {catCount}.");
        }

        static void SaveRecordsToFile(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count)
        {
            string path = PathTo(RecordsFile);
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i].ToString() + ";"
                    + dates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
                    + categoryIds[i].ToString() + ";"
                    + descriptions[i] + ";"
                    + amounts[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + types[i] + ";"
                    + accounts[i];
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено записів: {count}.");
        }

        static void LoadRecordsFromFile(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count, ref int nextId)
        {
            string path = PathTo(RecordsFile);
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл записів не знайдено: " + path);
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;
            nextId = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == Capacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 7) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                if (!DateTime.TryParseExact(parts[1], "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date)) continue;
                if (!int.TryParse(parts[2], out int categoryId)) continue;
                string description = Normalize(parts[3]);
                if (description.Length == 0) continue;
                if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)) continue;
                string type = Normalize(parts[5]);
                string account = Normalize(parts[6]);
                if (type.Length == 0 || account.Length == 0) continue;

                ids[count] = id;
                dates[count] = date;
                categoryIds[count] = categoryId;
                descriptions[count] = description;
                amounts[count] = amount;
                types[count] = type;
                accounts[count] = account;
                if (id >= nextId) nextId = id + 1;
                count++;
            }
            Console.WriteLine($"Завантажено записів: {count}.");
        }

        static void SaveUsers(int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            string path = PathTo(UsersFile);
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i].ToString() + ";"
                    + logins[i] + ";"
                    + passwordHashes[i].ToString() + ";"
                    + fullNames[i] + ";"
                    + roles[i] + ";"
                    + (userActive[i] ? "1" : "0");
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено користувачів: {userCount}.");
        }

        static void LoadUsers(int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            string path = PathTo(UsersFile);
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл користувачів не знайдено: " + path);
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0;
            nextUserId = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == UserCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                string login = Normalize(parts[1]);
                if (!int.TryParse(parts[2], out int hash)) continue;
                string fullName = Normalize(parts[3]);
                string role = Normalize(parts[4]);
                if (login.Length == 0 || fullName.Length == 0 || role.Length == 0) continue;
                bool active = parts[5].Trim() == "1";

                userIds[userCount] = id;
                logins[userCount] = login;
                passwordHashes[userCount] = hash;
                fullNames[userCount] = fullName;
                roles[userCount] = role;
                userActive[userCount] = active;
                if (id >= nextUserId) nextUserId = id + 1;
                userCount++;
            }
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }

        static void SaveAll(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount,
            ref bool hasUnsavedChanges)
        {
            try
            {
                SaveCategories(catIds, catNames, catActive, catCount);
                SaveRecordsToFile(ids, dates, categoryIds, descriptions, amounts, types, accounts, count);
                SaveUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
                hasUnsavedChanges = false;
                Console.WriteLine("Усі дані збережено.");
            }
            catch (IOException e)
            {
                Console.WriteLine("Не вдалося зберегти: " + e.Message);
            }
        }

        static void LoadAll(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count, ref int nextId,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
            ref bool hasUnsavedChanges)
        {
            try
            {
                LoadCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);
                LoadRecordsFromFile(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId);
                LoadUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
                hasUnsavedChanges = false;
            }
            catch (IOException e)
            {
                Console.WriteLine("Не вдалося завантажити: " + e.Message);
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine("Немає доступу до файлу: " + e.Message);
            }
        }

        static bool ConfirmSaveBeforeExit(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount,
            ref bool hasUnsavedChanges)
        {
            if (!hasUnsavedChanges)
                return true;

            Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
            string answer = Normalize(ReadLineSafe());
            if (string.Equals(answer, "так", StringComparison.OrdinalIgnoreCase)
                || string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase)
                || string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
            {
                SaveAll(ids, dates, categoryIds, descriptions, amounts, types, accounts, count,
                    catIds, catNames, catActive, catCount,
                    userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                    ref hasUnsavedChanges);
            }
            return true;
        }

        static string EscapeCsv(string value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");
            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static string[] SplitCsvLine(string line)
        {
            string[] result = new string[20];
            int countParts = 0;
            bool inQuotes = false;
            string current = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current += '"';
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current += c;
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c.ToString() == CsvSeparator)
                    {
                        if (countParts < result.Length)
                        {
                            result[countParts] = current;
                            countParts++;
                        }
                        current = "";
                    }
                    else
                    {
                        current += c;
                    }
                }
            }

            if (countParts < result.Length)
            {
                result[countParts] = current;
                countParts++;
            }

            string[] trimmed = new string[countParts];
            for (int i = 0; i < countParts; i++)
            {
                trimmed[i] = result[i];
            }
            return trimmed;
        }

        static void ExportCsv(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count)
        {
            string path = PathTo(CsvFile);
            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator,
                "Номер", "Дата", "КодКатегорії", "Опис", "Сума", "Тип", "Рахунок");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(),
                    dates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    categoryIds[i].ToString(),
                    EscapeCsv(descriptions[i]),
                    amounts[i].ToString("F2", CultureInfo.InvariantCulture),
                    EscapeCsv(types[i]),
                    EscapeCsv(accounts[i]));
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}.");
                Console.WriteLine($"Файл: {path}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Не вдалося записати CSV: немає прав на запис у цю папку.");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Не вдалося записати CSV: папку для файлу не знайдено.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати CSV: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або іншій програмі.");
            }
        }

        static void ImportCsv(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count, ref int nextId,
            ref bool hasUnsavedChanges)
        {
            string path = PathTo(CsvFile);
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл CSV не знайдено: " + path);
                return;
            }

            Console.Write("Режим імпорту: 1 — додати до наявних, 2 — замінити всі записи: ");
            string mode = ReadLineSafe().Trim();
            if (mode != "1" && mode != "2")
            {
                Console.WriteLine("Скасовано: невідомий режим.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл CSV не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папку з файлом CSV не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на читання цього файлу.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в іншій програмі.");
                return;
            }

            int targetCount = (mode == "2") ? 0 : count;
            int targetNextId = nextId;
            int readRows = 0;
            int accepted = 0;
            int rejected = 0;
            int skippedByCapacity = 0;
            string[] rejectReport = new string[200];
            int rejectReportCount = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.Trim().Length == 0) continue;
                readRows++;

                string[] parts = SplitCsvLine(line);

                if (i == 0 && parts.Length > 0 && !int.TryParse(parts[0].Trim(), out _))
                {
                    readRows--;
                    continue;
                }

                int rowNumber = i + 1;
                if (parts.Length != 7)
                {
                    rejected++;
                    if (rejectReportCount < rejectReport.Length)
                    {
                        rejectReport[rejectReportCount] = $"  рядок {rowNumber}: полів {parts.Length} замість 7";
                        rejectReportCount++;
                    }
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id))
                {
                    rejected++;
                    if (rejectReportCount < rejectReport.Length)
                    {
                        rejectReport[rejectReportCount] = $"  рядок {rowNumber}: «{parts[0]}» не є числом (Номер)";
                        rejectReportCount++;
                    }
                    continue;
                }
                if (!DateTime.TryParseExact(parts[1].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
                {
                    rejected++;
                    if (rejectReportCount < rejectReport.Length)
                    {
                        rejectReport[rejectReportCount] = $"  рядок {rowNumber}: дата «{parts[1]}» не розпізнана";
                        rejectReportCount++;
                    }
                    continue;
                }
                if (!int.TryParse(parts[2].Trim(), out int categoryId))
                {
                    rejected++;
                    if (rejectReportCount < rejectReport.Length)
                    {
                        rejectReport[rejectReportCount] = $"  рядок {rowNumber}: «{parts[2]}» не є числом (КодКатегорії)";
                        rejectReportCount++;
                    }
                    continue;
                }
                string description = Normalize(parts[3]);
                if (description.Length == 0)
                {
                    rejected++;
                    if (rejectReportCount < rejectReport.Length)
                    {
                        rejectReport[rejectReportCount] = $"  рядок {rowNumber}: порожній опис";
                        rejectReportCount++;
                    }
                    continue;
                }
                if (!double.TryParse(parts[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double amount))
                {
                    rejected++;
                    if (rejectReportCount < rejectReport.Length)
                    {
                        rejectReport[rejectReportCount] = $"  рядок {rowNumber}: «{parts[4]}» не є числом (Сума)";
                        rejectReportCount++;
                    }
                    continue;
                }
                string type = Normalize(parts[5]);
                string account = Normalize(parts[6]);
                if (type.Length == 0 || account.Length == 0)
                {
                    rejected++;
                    if (rejectReportCount < rejectReport.Length)
                    {
                        rejectReport[rejectReportCount] = $"  рядок {rowNumber}: порожній тип або рахунок";
                        rejectReportCount++;
                    }
                    continue;
                }

                if (targetCount >= Capacity)
                {
                    skippedByCapacity++;
                    continue;
                }

                ids[targetCount] = id;
                dates[targetCount] = date;
                categoryIds[targetCount] = categoryId;
                descriptions[targetCount] = description;
                amounts[targetCount] = amount;
                types[targetCount] = type;
                accounts[targetCount] = account;
                if (id >= targetNextId) targetNextId = id + 1;
                targetCount++;
                accepted++;
            }

            if (mode == "2" || accepted > 0)
            {
                if (mode == "2")
                {
                    count = targetCount;
                    nextId = targetNextId;
                }
                else
                {
                    count = targetCount;
                    nextId = targetNextId;
                }
                hasUnsavedChanges = true;
            }

            Console.WriteLine();
            Console.WriteLine("Звіт про імпорт CSV:");
            Console.WriteLine($"  Прочитано рядків даних: {readRows}");
            Console.WriteLine($"  Прийнято: {accepted}");
            Console.WriteLine($"  Відкинуто: {rejected}");
            if (skippedByCapacity > 0)
            {
                Console.WriteLine($"  Не вмістилося у сховище: {skippedByCapacity} (ліміт {Capacity})");
            }
            for (int i = 0; i < rejectReportCount; i++)
            {
                Console.WriteLine(rejectReport[i]);
            }
            if (rejected == 0 && skippedByCapacity == 0)
            {
                Console.WriteLine("  Помилок не виявлено.");
            }
        }

        static void SeedCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, "Продукти");
            AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, "Транспорт");
            AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, "Житло");
            AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, "Розваги");
            AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, "Здоров'я");
            AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, "Комуналка");
            AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, "Одяг");
            AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, "Інше");
        }

        static bool AddCategoryInternal(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, string name)
        {
            if (catCount == catIds.Length)
            {
                Console.WriteLine("Довідник категорій заповнений.");
                return false;
            }

            string trimmed = Normalize(name);
            if (trimmed.Length == 0)
            {
                Console.WriteLine("Назва категорії не може бути порожньою.");
                return false;
            }

            if (!LooksLikeName(trimmed))
            {
                Console.WriteLine("Назва категорії має містити щонайменше дві літери; цифри й службові символи не дозволені.");
                return false;
            }

            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Така категорія вже є.");
                    return false;
                }
            }

            catIds[catCount] = nextCatId;
            catNames[catCount] = trimmed;
            catActive[catCount] = true;
            catCount++;
            nextCatId++;
            return true;
        }

        static void ManageCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, string role, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(role))
                return;
            Console.WriteLine("--- Довідник категорій ---");
            Console.WriteLine("1 — показати всі категорії");
            Console.WriteLine("2 — додати категорію");
            Console.WriteLine("3 — деактивувати категорію");
            Console.Write("Ваш вибір: ");
            string choice = (ReadLineSafe()).Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    PrintCategories(catIds, catNames, catActive, catCount);
                    break;
                case "2":
                    string name = ReadName("Назва нової категорії: ");
                    if (AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, name))
                    {
                        hasUnsavedChanges = true;
                        Console.WriteLine("Категорію додано: " + name);
                    }
                    break;
                case "3":
                    DeactivateCategory(catIds, catNames, catActive, catCount, ref hasUnsavedChanges);
                    break;
                default:
                    Console.WriteLine("Немає такого пункту.");
                    break;
            }
        }

        static void PrintCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            Console.WriteLine($"{Fit("Код", 4)} {Fit("Назва", 20)} {Fit("Статус", 12)}");
            Console.WriteLine(new string('-', 40));
            for (int i = 0; i < catCount; i++)
            {
                string status = catActive[i] ? "активна" : "неактивна";
                Console.WriteLine($"{Fit(catIds[i].ToString(), 4)} {Fit(catNames[i], 20)} {Fit(status, 12)}");
            }
        }

        static void DeactivateCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount, ref bool hasUnsavedChanges)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            PrintCategories(catIds, catNames, catActive, catCount);
            int id = ReadInt("Код категорії для деактивації: ", 1, 1000000);
            int index = FindCategoryIndexById(catIds, catCount, id);
            if (index == -1)
            {
                Console.WriteLine($"Категорію з кодом {id} не знайдено.");
                return;
            }
            if (!catActive[index])
            {
                Console.WriteLine("Категорія вже неактивна.");
                return;
            }

            catActive[index] = false;
            Console.WriteLine($"Категорію \"{catNames[index]}\" деактивовано. Старі записи залишилися без змін.");
        }

        static int FindCategoryIndexById(int[] catIds, int catCount, int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                    return i;
            }
            return -1;
        }

        static string GetCategoryName(int[] catIds, string[] catNames, int catCount, int categoryId)
        {
            int index = FindCategoryIndexById(catIds, catCount, categoryId);
            if (index != -1)
                return catNames[index];
            return "(невідомо)";
        }

        static bool IsCategoryActive(int[] catIds, bool[] catActive, int catCount, int categoryId)
        {
            int index = FindCategoryIndexById(catIds, catCount, categoryId);
            if (index == -1)
                return false;
            return catActive[index];
        }

        static void ShowActiveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            Console.WriteLine("Активні категорії:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                    Console.WriteLine($"  {catIds[i]} — {catNames[i]}");
            }
        }

        static bool HasActiveCategory(int[] catIds, bool[] catActive, int catCount)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                    return true;
            }
            return false;
        }

        static int ReadActiveCategoryId(string prompt, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            while (true)
            {
                int id = ReadInt(prompt, 1, 1000000);
                int index = FindCategoryIndexById(catIds, catCount, id);
                if (index == -1)
                {
                    Console.WriteLine("Помилка: категорії з таким кодом немає в довіднику.");
                    continue;
                }
                if (!catActive[index])
                {
                    Console.WriteLine("Помилка: ця категорія неактивна, оберіть активну.");
                    continue;
                }
                return id;
            }
        }

        static void AddOperation(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts,
            ref int count, ref int nextId, int capacity,
            int[] catIds, string[] catNames, bool[] catActive, int catCount, string role,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(role))
                return;
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, новий запис додати не можна.");
                return;
            }
            if (!HasActiveCategory(catIds, catActive, catCount))
            {
                Console.WriteLine("Немає активних категорій. Додайте категорію в довіднику (пункт 7).");
                return;
            }

            Console.WriteLine("--- Додавання запису ---");
            DateTime date = ReadDate("Дата операції (дд.мм.рррр): ");
            ShowActiveCategories(catIds, catNames, catActive, catCount);
            int categoryId = ReadActiveCategoryId("Код категорії: ", catIds, catNames, catActive, catCount);
            string description = ReadText("Опис операції: ");
            double amount = ReadDouble("Сума, грн (0,01–100000): ", 0.01, MaxExpense);
            string type = ReadOperationType();
            string account = ReadName("Рахунок: ");

            ids[count] = nextId;
            dates[count] = date;
            categoryIds[count] = categoryId;
            descriptions[count] = description;
            amounts[count] = amount;
            types[count] = type;
            accounts[count] = account;
            count++;
            nextId++;

            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static void PrintOperations(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count,
            int[] catIds, string[] catNames, int catCount)
        {
            Console.WriteLine("--- Усі записи ---");
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
                PrintOperationRow(ids, dates, categoryIds, descriptions, amounts, types, accounts, i, catIds, catNames, catCount);
            PrintTableFooter(count);

            double balance = CalculateBalance(amounts, types, count);
            Console.WriteLine($"Підсумковий баланс: {balance:F2} грн.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4} {"Дата",-12} {"Категорія",-14} {"Опис",-22} {"Сума, грн",12} {"Тип",-9} {"Рахунок",-12}");
            Console.WriteLine(new string('-', 91));
        }

        static void PrintOperationRow(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int i,
            int[] catIds, string[] catNames, int catCount)
        {
            string categoryName = GetCategoryName(catIds, catNames, catCount, categoryIds[i]);
            string description = Fit(descriptions[i], 22);
            string account = Fit(accounts[i], 12);
            Console.WriteLine($"{ids[i],4} {dates[i],-12:dd.MM.yyyy} {Fit(categoryName, 14)} {description} {amounts[i],12:F2} {Fit(types[i], 9)} {account}");
        }

        static void PrintTableFooter(int count)
        {
            Console.WriteLine(new string('-', 91));
            Console.WriteLine($"Записів: {count}.");
        }

        static void FindOperations(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count,
            int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, шукати нічого.");
                return;
            }

            Console.WriteLine("--- Пошук записів ---");
            Console.WriteLine("1 — за частиною опису (без урахування регістру)");
            Console.WriteLine("2 — за діапазоном суми");
            Console.WriteLine("3 — за всіма текстовими полями");
            Console.Write("Ваш вибір: ");
            string choice = (ReadLineSafe()).Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    FindByDescription(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catCount);
                    break;
                case "2":
                    FindByAmountRange(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catCount);
                    break;
                case "3":
                    FindAcrossFields(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catCount);
                    break;
                default:
                    Console.WriteLine("Немає такого режиму пошуку.");
                    break;
            }
        }

        static void FindByDescription(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count,
            int[] catIds, string[] catNames, int catCount)
        {
            string query = ReadSearchQuery("Фрагмент опису: ");
            if (query.Length == 0)
            {
                Console.WriteLine("Порожній запит — нічого шукати.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string description = Normalize(descriptions[i]);
                if (description.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (found == 0)
                        PrintTableHeader();
                    PrintOperationRow(ids, dates, categoryIds, descriptions, amounts, types, accounts, i, catIds, catNames, catCount);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
                return;
            }

            PrintTableFooter(found);
        }

        static void FindAcrossFields(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count,
            int[] catIds, string[] catNames, int catCount)
        {
            Console.WriteLine("--- Пошук за всіма текстовими полями ---");
            Console.WriteLine("1 — шукати будь-де в рядку");
            Console.WriteLine("2 — шукати тільки з початку значення");
            Console.Write("Режим: ");
            string mode = (ReadLineSafe()).Trim();
            Console.WriteLine();
            if (mode != "1" && mode != "2")
            {
                Console.WriteLine("Немає такого режиму пошуку.");
                return;
            }
            bool fromStart = mode == "2";

            string query = ReadSearchQuery("Запит: ");
            if (query.Length == 0)
            {
                Console.WriteLine("Порожній запит — нічого шукати.");
                return;
            }

            Console.WriteLine(fromStart
                ? $"Шукаємо «{query}» тільки з початку значення."
                : $"Шукаємо «{query}» будь-де в рядку.");

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string categoryName = GetCategoryName(catIds, catNames, catCount, categoryIds[i]);
                StringBuilder fields = new StringBuilder();

                if (MatchesText(descriptions[i], query, fromStart))
                    AppendField(fields, "опис");
                if (MatchesText(types[i], query, fromStart))
                    AppendField(fields, "тип");
                if (MatchesText(accounts[i], query, fromStart))
                    AppendField(fields, "рахунок");
                if (MatchesText(categoryName, query, fromStart))
                    AppendField(fields, "категорія");

                if (fields.Length > 0)
                {
                    Console.WriteLine($"{ids[i],4} {dates[i],-12:dd.MM.yyyy} {Fit(descriptions[i], 22)} {amounts[i],12:F2}  [збіг: {fields}]");
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» не знайдено жодного запису.");
                return;
            }

            Console.WriteLine(new string('-', 91));
            Console.WriteLine($"Знайдено записів: {found}.");
        }

        static bool MatchesText(string value, string query, bool fromStart)
        {
            string text = Normalize(value);
            if (text.Length == 0)
                return false;
            if (fromStart)
                return text.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            return text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void AppendField(StringBuilder fields, string fieldName)
        {
            if (fields.Length > 0)
                fields.Append(", ");
            fields.Append(fieldName);
        }

        static void FindByAmountRange(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count,
            int[] catIds, string[] catNames, int catCount)
        {
            double from = ReadDouble("Сума від, грн (0–100000): ", 0, MaxExpense);
            double to = ReadDouble($"Сума до, грн ({from:F2}–100000): ", from, MaxExpense);

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (amounts[i] >= from && amounts[i] <= to)
                {
                    if (found == 0)
                        PrintTableHeader();
                    PrintOperationRow(ids, dates, categoryIds, descriptions, amounts, types, accounts, i, catIds, catNames, catCount);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"Записів із сумою від {from:F2} до {to:F2} грн не знайдено.");
                return;
            }

            PrintTableFooter(found);
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                    return i;
            }
            return -1;
        }

        static void EditOperation(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count,
            int[] catIds, string[] catNames, bool[] catActive, int catCount, string role,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(role))
                return;
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, змінювати нічого.");
                return;
            }

            int id = ReadInt("Код запису для зміни: ", 1, 1000000);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису з кодом {id} немає.");
                return;
            }

            Console.WriteLine("Натисніть Enter, щоб залишити поточне значення.");
            DateTime newDate = ReadDateOptional($"Дата [{dates[index]:dd.MM.yyyy}]: ", dates[index]);

            ShowActiveCategories(catIds, catNames, catActive, catCount);
            string currentCatName = GetCategoryName(catIds, catNames, catCount, categoryIds[index]);
            int newCategoryId = ReadActiveCategoryIdOptional($"Код категорії [{categoryIds[index]} — {currentCatName}]: ",
                catIds, catNames, catActive, catCount, categoryIds[index]);

            string newDescription = ReadTextOptional($"Опис [{descriptions[index]}]: ", descriptions[index]);
            double newAmount = ReadDoubleOptional($"Сума, грн [{amounts[index]:F2}]: ", 0.01, MaxExpense, amounts[index]);
            string newType = ReadOperationTypeOptional($"Тип [{types[index]}] (1 — дохід, 2 — витрата): ", types[index]);
            string newAccount = ReadNameOptional($"Рахунок [{accounts[index]}]: ", accounts[index]);

            dates[index] = newDate;
            categoryIds[index] = newCategoryId;
            descriptions[index] = newDescription;
            amounts[index] = newAmount;
            types[index] = newType;
            accounts[index] = newAccount;

            Console.WriteLine($"Запис №{id} оновлено.");
        }

        static void DeleteOperation(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count,
            int[] catIds, string[] catNames, int catCount, string role,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(role))
                return;
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Код запису для видалення: ", 1, 1000000);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису з кодом {id} немає.");
                return;
            }

            Console.Write($"Видалити запис №{id} ({descriptions[index]}, {amounts[index]:F2} грн)? (так/ні): ");
            string answer = (ReadLineSafe()).Trim();
            if (!string.Equals(answer, "так", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                dates[i] = dates[i + 1];
                categoryIds[i] = categoryIds[i + 1];
                descriptions[i] = descriptions[i + 1];
                amounts[i] = amounts[i + 1];
                types[i] = types[i + 1];
                accounts[i] = accounts[i + 1];
            }

            ids[count - 1] = 0;
            dates[count - 1] = default;
            categoryIds[count - 1] = 0;
            descriptions[count - 1] = string.Empty;
            amounts[count - 1] = 0;
            types[count - 1] = string.Empty;
            accounts[count - 1] = string.Empty;
            count--;

            Console.WriteLine($"Запис №{id} видалено. Лишилося записів: {count}.");
        }

        static void ShowSummary(int[] ids, double[] amounts, string[] types, int count)
        {
            Console.WriteLine("--- Підсумки ---");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, підсумки рахувати ні з чого.");
                return;
            }

            CalculateSummary(ids, amounts, types, count,
                out double balance, out double minAmount, out int minId,
                out double maxAmount, out int maxId, out double average);

            Console.WriteLine($"Кількість записів: {count}.");
            Console.WriteLine($"Підсумковий баланс (доходи мінус витрати): {balance:F2} грн.");
            Console.WriteLine($"Найменша сума: {minAmount:F2} грн (запис №{minId}).");
            Console.WriteLine($"Найбільша сума: {maxAmount:F2} грн (запис №{maxId}).");
            Console.WriteLine($"Середня сума: {average:F2} грн.");
        }

        static void CalculateSummary(int[] ids, double[] amounts, string[] types, int count,
            out double balance, out double minAmount, out int minId,
            out double maxAmount, out int maxId, out double average)
        {
            balance = 0;
            minAmount = amounts[0];
            maxAmount = amounts[0];
            minId = ids[0];
            maxId = ids[0];
            double sumAmount = 0;

            for (int i = 0; i < count; i++)
            {
                if (types[i] == "дохід")
                    balance += amounts[i];
                else
                    balance -= amounts[i];

                sumAmount += amounts[i];

                if (amounts[i] < minAmount)
                {
                    minAmount = amounts[i];
                    minId = ids[i];
                }

                if (amounts[i] > maxAmount)
                {
                    maxAmount = amounts[i];
                    maxId = ids[i];
                }
            }

            average = sumAmount / count;
        }

        static double CalculateBalance(double[] amounts, string[] types, int count)
        {
            double balance = 0;
            for (int i = 0; i < count; i++)
            {
                if (types[i] == "дохід")
                    balance += amounts[i];
                else
                    balance -= amounts[i];
            }
            return balance;
        }

        static double[,] BuildExpenseGrid(int[] categoryIds, DateTime[] dates, double[] amounts, string[] types, int count,
            int[] catIds, int catCount)
        {
            double[,] grid = new double[catCount, 12];

            for (int k = 0; k < count; k++)
            {
                int row = FindCategoryIndexById(catIds, catCount, categoryIds[k]);
                int col = dates[k].Month - 1;
                if (row >= 0 && col >= 0 && col < 12)
                {
                    if (types[k] == "витрата")
                        grid[row, col] += amounts[k];
                }
            }

            return grid;
        }

        static void ShowCategoryReport(int[] ids, DateTime[] dates, int[] categoryIds, double[] amounts, string[] types, int count,
            int[] catIds, string[] catNames, int catCount, string[] months)
        {
            Console.WriteLine("--- Зведена таблиця: витрати за категоріями та місяцями ---");
            if (catCount == 0)
            {
                Console.WriteLine("Довідник категорій порожній.");
                return;
            }

            double[,] grid = BuildExpenseGrid(categoryIds, dates, amounts, types, count, catIds, catCount);

            double[] colTotals = new double[12];
            double grandTotal = 0;

            Console.Write($"{"Категорія",-14}");
            for (int j = 0; j < 12; j++)
                Console.Write($"{months[j],10}");
            Console.WriteLine($"{"Разом",12}");

            for (int i = 0; i < catCount; i++)
            {
                Console.Write($"{Fit(catNames[i], 14)}");
                double rowTotal = 0;
                for (int j = 0; j < 12; j++)
                {
                    double value = grid[i, j];
                    rowTotal += value;
                    colTotals[j] += value;
                    Console.Write($"{value,10:F2}");
                }
                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,12:F2}");
            }

            Console.Write($"{"РАЗОМ",-14}");
            double colSumCheck = 0;
            for (int j = 0; j < 12; j++)
            {
                Console.Write($"{colTotals[j],10:F2}");
                colSumCheck += colTotals[j];
            }
            Console.WriteLine($"{grandTotal,12:F2}");

            Console.WriteLine();
            Console.WriteLine($"Загальна сума витрат: {grandTotal:F2} грн.");
            Console.WriteLine($"Перевірка: сума підсумків рядків = {grandTotal:F2}, сума підсумків стовпців = {colSumCheck:F2}.");
        }

        static void SeedDemoData(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count, ref int nextId, string role,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(role))
                return;
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 1, 10), 1, "Купівля продуктів", 1250.50, "витрата", "Готівка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 2, 12), 2, "Проїзд у маршрутці", 120.00, "витрата", "Картка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 3, 3), 8, "Стипендія", 3200.00, "дохід", "Картка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 3, 5), 6, "Оплата інтернету", 350.00, "витрата", "Картка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 4, 7), 4, "Кіно з друзями", 480.00, "витрата", "Готівка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 5, 10), 1, "Супермаркет", 980.00, "витрата", "Картка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 6, 15), 3, "Оренда житла", 4500.00, "витрата", "Картка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 6, 20), 8, "Підробіток", 2500.00, "дохід", "Картка");

            Console.WriteLine("Демонстраційні дані додано (8 записів).");
        }

        static void AddPreparedOperation(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count, ref int nextId,
            DateTime date, int categoryId, string description, double amount, string type, string account)
        {
            if (count == ids.Length)
                return;

            ids[count] = nextId;
            dates[count] = date;
            categoryIds[count] = categoryId;
            descriptions[count] = description;
            amounts[count] = amount;
            types[count] = type;
            accounts[count] = account;
            count++;
            nextId++;
        }

        static string Normalize(string input)
        {
            if (input == null)
                return string.Empty;
            string result = input.Trim();
            while (result.Contains("  "))
                result = result.Replace("  ", " ");
            return result;
        }

        static string Fit(string value, int width)
        {
            if (width <= 0)
                return string.Empty;
            if (string.IsNullOrEmpty(value))
                return new string(' ', width);
            if (value.Length <= width)
                return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }

        static bool LooksLikeName(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 2)
                return false;

            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letters++;
                    continue;
                }
                if (c != ' ' && c != '-' && c != '\'' && c != '’')
                    return false;
            }

            return letters >= 2;
        }

        static DateTime ReadDate(string prompt)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yy", "d.M.yy" };
            while (true)
            {
                Console.Write(prompt);
                string text = (ReadLineSafe()).Trim();
                if (DateTime.TryParseExact(text, formats, CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime value))
                    return value;
                if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value))
                    return value;
                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр, наприклад 05.03.2026.");
            }
        }

        static DateTime ReadDateOptional(string prompt, DateTime current)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yy", "d.M.yy" };
            while (true)
            {
                Console.Write(prompt);
                string text = (ReadLineSafe()).Trim();
                if (text.Length == 0)
                    return current;
                if (DateTime.TryParseExact(text, formats, CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime value))
                    return value;
                if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value))
                    return value;
                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр або натисніть Enter.");
            }
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(ReadLineSafe());
                if (text.Length > 0)
                    return text;
                Console.WriteLine("Помилка: значення не може бути порожнім.");
            }
        }

        static string ReadTextOptional(string prompt, string current)
        {
            Console.Write(prompt);
            string text = Normalize(ReadLineSafe());
            if (text.Length == 0)
                return current;
            return text;
        }

        static string ReadName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(ReadLineSafe());
                if (text.Length == 0)
                {
                    Console.WriteLine("Помилка: значення не може бути порожнім.");
                    continue;
                }
                if (!LooksLikeName(text))
                {
                    Console.WriteLine("Помилка: потрібно щонайменше дві літери; цифри та службові символи не дозволені.");
                    continue;
                }
                return text;
            }
        }

        static string ReadNameOptional(string prompt, string current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(ReadLineSafe());
                if (text.Length == 0)
                    return current;
                if (!LooksLikeName(text))
                {
                    Console.WriteLine("Помилка: потрібно щонайменше дві літери; цифри та службові символи не дозволені.");
                    continue;
                }
                return text;
            }
        }

        static string ReadSearchQuery(string prompt)
        {
            Console.Write(prompt);
            return Normalize(ReadLineSafe());
        }

        static string ReadOperationType()
        {
            while (true)
            {
                Console.Write("Тип операції (1 — дохід, 2 — витрата): ");
                string text = (ReadLineSafe()).Trim();
                if (text == "1") return "дохід";
                if (text == "2") return "витрата";
                Console.WriteLine("Помилка: введіть 1 для доходу або 2 для витрати.");
            }
        }

        static string ReadOperationTypeOptional(string prompt, string current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (ReadLineSafe()).Trim();
                if (text.Length == 0) return current;
                if (text == "1") return "дохід";
                if (text == "2") return "витрата";
                Console.WriteLine("Помилка: введіть 1, 2 або натисніть Enter.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (ReadLineSafe()).Trim();
                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: потрібне ціле число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static int ReadIntOptional(string prompt, int min, int max, int current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (ReadLineSafe()).Trim();
                if (text.Length == 0)
                    return current;
                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: потрібне ціле число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static int ReadActiveCategoryIdOptional(string prompt, int[] catIds, string[] catNames, bool[] catActive, int catCount, int current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (ReadLineSafe()).Trim();
                if (text.Length == 0)
                    return current;
                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: потрібне ціле число. Спробуйте ще раз.");
                    continue;
                }
                int index = FindCategoryIndexById(catIds, catCount, value);
                if (index == -1)
                {
                    Console.WriteLine("Помилка: категорії з таким кодом немає в довіднику.");
                    continue;
                }
                if (!catActive[index])
                {
                    Console.WriteLine("Помилка: ця категорія неактивна, оберіть активну.");
                    continue;
                }
                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (ReadLineSafe()).Trim();
                double value;
                bool parsed = double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
                if (!parsed)
                {
                    string normalized = text.Replace(',', '.');
                    parsed = double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
                }
                if (!parsed)
                {
                    Console.WriteLine("Помилка: це не число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min:F2} до {max:F2}.");
                    continue;
                }
                return value;
            }
        }

        static double ReadDoubleOptional(string prompt, double min, double max, double current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (ReadLineSafe()).Trim();
                if (text.Length == 0)
                    return current;
                double value;
                bool parsed = double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
                if (!parsed)
                {
                    string normalized = text.Replace(',', '.');
                    parsed = double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
                }
                if (!parsed)
                {
                    Console.WriteLine("Помилка: це не число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min:F2} до {max:F2}.");
                    continue;
                }
                return value;
            }
        }

        static void ShowBalanceTable()
        {
            Console.WriteLine("--- Баланс за місяць ---");
            Console.WriteLine($"Дохід: {MonthlyIncome:F2} грн, днів у місяці: {DaysInMonth}.");
            double from = ReadDouble($"Початок проміжку, грн (0–{MaxExpense:F0}): ", 0, MaxExpense);
            double to = ReadDouble($"Кінець проміжку, грн ({from:F2}–{MaxExpense:F0}): ", from, MaxExpense);
            double step = ReadDouble("Крок табулювання, грн (0,01–1000): ", 0.01, MaxStep);

            int rowCount = (int)Math.Floor((to - from) / step + 1e-9) + 1;
            if (rowCount > MaxTableRows)
            {
                Console.WriteLine($"Помилка: вийде {rowCount} рядків, а максимум — {MaxTableRows}.");
                Console.WriteLine("Зменште проміжок або збільште крок.");
                return;
            }

            PrintBalanceTable(from, to, step);
        }

        static void PrintBalanceTable(double from, double to, double step)
        {
            Console.WriteLine($"{"Витрата на день, грн",24}{"Баланс за місяць, грн",24}");
            for (double expense = from; expense <= to + 1e-9; expense += step)
            {
                double balance = CalculateMonthlyBalance(MonthlyIncome, DaysInMonth, expense);
                Console.WriteLine($"{expense,24:F2}{balance,24:F2}");
            }
        }

        static double CalculateMonthlyBalance(double income, int days, double dailyExpense)
        {
            return income - dailyExpense * days;
        }
    }
}
