using System;
using System.Globalization;
using System.Text;

namespace PersonalFinance
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const double MonthlyIncome = 12000;
        const int DaysInMonth = 30;
        const double MaxExpense = 100000;
        const double MaxStep = 1000;
        const int MaxTableRows = 50;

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

            string[] months =
            {
                "Січ", "Лют", "Бер", "Кві", "Тра", "Чер",
                "Лип", "Сер", "Вер", "Жов", "Лис", "Гру"
            };

            bool running = true;
            while (running)
            {
                ShowMenu(count, catCount);
                string choice = (Console.ReadLine() ?? string.Empty).Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintOperations(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "2":
                        AddOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts,
                            ref count, ref nextId, Capacity, catIds, catNames, catActive, catCount);
                        Pause();
                        break;
                    case "3":
                        FindOperations(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "4":
                        EditOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, catIds, catNames, catActive, catCount);
                        Pause();
                        break;
                    case "5":
                        DeleteOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "6":
                        ShowSummary(ids, amounts, types, count);
                        Pause();
                        break;
                    case "7":
                        ManageCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);
                        Pause();
                        break;
                    case "8":
                        ShowCategoryReport(ids, dates, categoryIds, amounts, types, count, catIds, catNames, catCount, months);
                        Pause();
                        break;
                    case "9":
                        SeedDemoData(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId);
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
                    case "0":
                        running = false;
                        break;
                    default:
                        RejectChoice();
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

        static void ShowMenu(int count, int catCount)
        {
            Console.WriteLine("=== Особисті фінанси ===");
            Console.WriteLine($"Записів: {count}, категорій у довіднику: {catCount}.");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти записи");
            Console.WriteLine("4 — змінити запис");
            Console.WriteLine("5 — видалити запис");
            Console.WriteLine("6 — підсумки");
            Console.WriteLine("7 — довідник категорій");
            Console.WriteLine("8 — зведена таблиця (категорії × місяці)");
            Console.WriteLine("9 — заповнити демонстраційними даними");
            Console.WriteLine("10 — баланс за місяць (табулювання)");
            Console.WriteLine("11 — довідка про тему");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            if (Console.IsInputRedirected)
                Console.ReadLine();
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
            Console.WriteLine("Зв'язок: операція зберігає код категорії з довідника.");
            Console.WriteLine("Зведена таблиця: суми витрат за категоріями (рядки) та місяцями (стовпці).");
            Console.WriteLine($"Місткість сховища: {Capacity} записів, {CatCapacity} категорій.");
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

        static void ManageCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            Console.WriteLine("--- Довідник категорій ---");
            Console.WriteLine("1 — показати всі категорії");
            Console.WriteLine("2 — додати категорію");
            Console.WriteLine("3 — деактивувати категорію");
            Console.Write("Ваш вибір: ");
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    PrintCategories(catIds, catNames, catActive, catCount);
                    break;
                case "2":
                    string name = ReadName("Назва нової категорії: ");
                    if (AddCategoryInternal(catIds, catNames, catActive, ref catCount, ref nextCatId, name))
                        Console.WriteLine($"Категорію \"{name}\" додано.");
                    break;
                case "3":
                    DeactivateCategory(catIds, catNames, catActive, catCount);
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

        static void DeactivateCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount)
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
            int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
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
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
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
            string mode = (Console.ReadLine() ?? string.Empty).Trim();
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
            int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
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
            int[] catIds, string[] catNames, int catCount)
        {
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
            string answer = (Console.ReadLine() ?? string.Empty).Trim();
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
            double[] amounts, string[] types, string[] accounts, ref int count, ref int nextId)
        {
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string text = Normalize(Console.ReadLine() ?? string.Empty);
                if (text.Length > 0)
                    return text;
                Console.WriteLine("Помилка: значення не може бути порожнім.");
            }
        }

        static string ReadTextOptional(string prompt, string current)
        {
            Console.Write(prompt);
            string text = Normalize(Console.ReadLine() ?? string.Empty);
            if (text.Length == 0)
                return current;
            return text;
        }

        static string ReadName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine() ?? string.Empty);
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
                string text = Normalize(Console.ReadLine() ?? string.Empty);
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
            return Normalize(Console.ReadLine() ?? string.Empty);
        }

        static string ReadOperationType()
        {
            while (true)
            {
                Console.Write("Тип операції (1 — дохід, 2 — витрата): ");
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
