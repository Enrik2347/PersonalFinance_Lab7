using System;
using System.Globalization;
using System.Text;

namespace PersonalFinance
{
    internal class Program
    {
        const int Capacity = 100;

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

            string[] categories =
            {
                "Продукти", "Транспорт", "Житло", "Розваги",
                "Здоров'я", "Комуналка", "Одяг", "Інше"
            };

            string[] months =
            {
                "Січ", "Лют", "Бер", "Кві", "Тра", "Чер",
                "Лип", "Сер", "Вер", "Жов", "Лис", "Гру"
            };

            bool running = true;

            while (running)
            {
                ShowMenu(count);

                string choice = (Console.ReadLine() ?? string.Empty).Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintOperations(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, categories);
                        Pause();
                        break;
                    case "2":
                        AddOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts,
                            ref count, ref nextId, Capacity, categories);
                        Pause();
                        break;
                    case "3":
                        FindOperations(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, categories);
                        Pause();
                        break;
                    case "4":
                        EditOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, categories);
                        Pause();
                        break;
                    case "5":
                        DeleteOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, categories);
                        Pause();
                        break;
                    case "6":
                        ShowSummary(ids, amounts, types, count);
                        Pause();
                        break;
                    case "7":
                        SeedDemoData(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId);
                        Pause();
                        break;
                    case "8":
                        ShowBalanceTable();
                        Pause();
                        break;
                    case "9":
                        ShowCategoryTable(categories, months);
                        Pause();
                        break;
                    case "10":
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

        static void ShowMenu(int count)
        {
            Console.WriteLine("=== Особисті фінанси ===");
            Console.WriteLine($"Записів у сховищі: {count}.");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти записи");
            Console.WriteLine("4 — змінити запис");
            Console.WriteLine("5 — видалити запис");
            Console.WriteLine("6 — підсумки");
            Console.WriteLine("7 — заповнити демонстраційними даними");
            Console.WriteLine("8 — баланс за місяць (табулювання)");
            Console.WriteLine("9 — витрати за категоріями та місяцями");
            Console.WriteLine("10 — довідка про тему");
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
            Console.WriteLine("Головна сутність: Операція.");
            Console.WriteLine();
            Console.WriteLine("Поля сутності «Операція»:");
            Console.WriteLine("  int      код операції (призначає програма)");
            Console.WriteLine("  DateTime дата операції");
            Console.WriteLine("  int      код категорії (посилання на довідник «Категорія»)");
            Console.WriteLine("  string   опис операції");
            Console.WriteLine("  double   сума, грн");
            Console.WriteLine("  string   тип: дохід або витрата");
            Console.WriteLine("  string   рахунок");
            Console.WriteLine();
            Console.WriteLine("Довідник «Категорія»: int код, string назва, bool чи активна.");
            Console.WriteLine("Підсумкова величина: баланс (доходи мінус витрати) та витрати за категоріями.");
            Console.WriteLine($"Місткість сховища: {Capacity} записів.");
        }

        static void AddOperation(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts,
            ref int count, ref int nextId, int capacity, string[] categories)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, новий запис додати не можна.");
                return;
            }

            Console.WriteLine("--- Додавання запису ---");
            DateTime date = ReadDate("Дата операції (дд.мм.рррр): ");
            ShowCategoryList(categories);
            int categoryId = ReadInt($"Код категорії (1–{categories.Length}): ", 1, categories.Length);
            string description = ReadText("Опис операції: ");
            double amount = ReadDouble("Сума, грн (0,01–100000): ", 0.01, MaxExpense);
            string type = ReadOperationType();
            string account = ReadText("Рахунок: ");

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
            double[] amounts, string[] types, string[] accounts, int count, string[] categories)
        {
            Console.WriteLine("--- Усі записи ---");

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
                PrintOperationRow(ids, dates, categoryIds, descriptions, amounts, types, accounts, i, categories);
            PrintTableFooter(count);

            double balance = CalculateBalance(amounts, types, count);
            Console.WriteLine($"Підсумковий баланс: {balance:F2} грн.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4} {"Дата",-12} {"Категорія",-12} {"Опис",-22} {"Сума, грн",12} {"Тип",-9} {"Рахунок",-12}");
            Console.WriteLine(new string('-', 89));
        }

        static void PrintOperationRow(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int i, string[] categories)
        {
            string categoryName = GetCategoryName(categories, categoryIds[i]);
            string description = TrimToLength(descriptions[i], 22);
            string account = TrimToLength(accounts[i], 12);

            Console.WriteLine($"{ids[i],4} {dates[i],-12:dd.MM.yyyy} {categoryName,-12} {description,-22} {amounts[i],12:F2} {types[i],-9} {account,-12}");
        }

        static void PrintTableFooter(int count)
        {
            Console.WriteLine(new string('-', 89));
            Console.WriteLine($"Записів: {count}.");
        }

        static void FindOperations(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count, string[] categories)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, шукати нічого.");
                return;
            }

            Console.WriteLine("--- Пошук записів ---");
            Console.WriteLine("1 — за частиною опису");
            Console.WriteLine("2 — за діапазоном суми");
            Console.Write("Ваш вибір: ");
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    FindByDescription(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, categories);
                    break;
                case "2":
                    FindByAmountRange(ids, dates, categoryIds, descriptions, amounts, types, accounts, count, categories);
                    break;
                default:
                    Console.WriteLine("Немає такого режиму пошуку.");
                    break;
            }
        }

        static void FindByDescription(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count, string[] categories)
        {
            string query = ReadText("Фрагмент опису: ");
            string queryLower = query.ToLower();

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string description = descriptions[i] ?? string.Empty;
                if (description.ToLower().Contains(queryLower))
                {
                    if (found == 0)
                        PrintTableHeader();
                    PrintOperationRow(ids, dates, categoryIds, descriptions, amounts, types, accounts, i, categories);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"Нічого не знайдено за запитом \"{query}\".");
                return;
            }

            PrintTableFooter(found);
        }

        static void FindByAmountRange(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, int count, string[] categories)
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
                    PrintOperationRow(ids, dates, categoryIds, descriptions, amounts, types, accounts, i, categories);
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
            double[] amounts, string[] types, string[] accounts, int count, string[] categories)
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

            ShowCategoryList(categories);
            string categoryPrompt = $"Код категорії [{categoryIds[index]} — {GetCategoryName(categories, categoryIds[index])}]: ";
            int newCategoryId = ReadIntOptional(categoryPrompt, 1, categories.Length, categoryIds[index]);

            string newDescription = ReadTextOptional($"Опис [{descriptions[index]}]: ", descriptions[index]);
            double newAmount = ReadDoubleOptional($"Сума, грн [{amounts[index]:F2}]: ", 0.01, MaxExpense, amounts[index]);
            string newType = ReadOperationTypeOptional($"Тип [{types[index]}] (1 — дохід, 2 — витрата): ", types[index]);
            string newAccount = ReadTextOptional($"Рахунок [{accounts[index]}]: ", accounts[index]);

            dates[index] = newDate;
            categoryIds[index] = newCategoryId;
            descriptions[index] = newDescription;
            amounts[index] = newAmount;
            types[index] = newType;
            accounts[index] = newAccount;

            Console.WriteLine($"Запис №{id} оновлено.");
        }

        static void DeleteOperation(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count, string[] categories)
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
            string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            if (answer != "так")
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

        static void SeedDemoData(int[] ids, DateTime[] dates, int[] categoryIds, string[] descriptions,
            double[] amounts, string[] types, string[] accounts, ref int count, ref int nextId)
        {
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 3, 1), 1, "Купівля продуктів", 1250.50, "витрата", "Готівка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 3, 2), 2, "Проїзд у маршрутці", 120.00, "витрата", "Картка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 3, 3), 8, "Стипендія", 3200.00, "дохід", "Картка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 3, 5), 6, "Оплата інтернету", 350.00, "витрата", "Картка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 3, 7), 4, "Кіно з друзями", 480.00, "витрата", "Готівка");
            AddPreparedOperation(ids, dates, categoryIds, descriptions, amounts, types, accounts, ref count, ref nextId,
                new DateTime(2026, 3, 10), 8, "Підробіток", 2500.00, "дохід", "Картка");

            Console.WriteLine("Демонстраційні дані додано (6 записів).");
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

        static void ShowCategoryList(string[] categories)
        {
            Console.WriteLine("Категорії:");
            for (int i = 0; i < categories.Length; i++)
                Console.WriteLine($"  {i + 1} — {categories[i]}");
        }

        static string GetCategoryName(string[] categories, int categoryId)
        {
            int index = categoryId - 1;
            if (index >= 0 && index < categories.Length)
                return categories[index];

            return $"Код {categoryId}";
        }

        static string TrimToLength(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Length <= maxLength)
                return value;

            if (maxLength <= 3)
                return value.Substring(0, maxLength);

            return value.Substring(0, maxLength - 3) + "...";
        }

        static DateTime ReadDate(string prompt)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yy", "d.M.yy" };

            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? string.Empty).Trim();

                if (DateTime.TryParseExact(text, formats, CultureInfo.GetCultureInfo("uk-UA"),
                    DateTimeStyles.None, out DateTime value))
                {
                    return value;
                }

                if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value))
                {
                    return value;
                }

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

                if (DateTime.TryParseExact(text, formats, CultureInfo.GetCultureInfo("uk-UA"),
                    DateTimeStyles.None, out DateTime value))
                {
                    return value;
                }

                if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value))
                {
                    return value;
                }

                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр або натисніть Enter.");
            }
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? string.Empty).Trim();

                if (text.Length > 0)
                    return text;

                Console.WriteLine("Помилка: значення не може бути порожнім.");
            }
        }

        static string ReadTextOptional(string prompt, string current)
        {
            Console.Write(prompt);
            string text = (Console.ReadLine() ?? string.Empty).Trim();

            if (text.Length == 0)
                return current;

            return text;
        }

        static string ReadOperationType()
        {
            while (true)
            {
                Console.Write("Тип операції (1 — дохід, 2 — витрата): ");
                string text = (Console.ReadLine() ?? string.Empty).Trim();

                if (text == "1")
                    return "дохід";
                if (text == "2")
                    return "витрата";

                Console.WriteLine("Помилка: введіть 1 для доходу або 2 для витрати.");
            }
        }

        static string ReadOperationTypeOptional(string prompt, string current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? string.Empty).Trim();

                if (text.Length == 0)
                    return current;
                if (text == "1")
                    return "дохід";
                if (text == "2")
                    return "витрата";

                Console.WriteLine("Помилка: введіть 1, 2 або натисніть Enter.");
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

        static void ShowCategoryTable(string[] categories, string[] months)
        {
            Console.WriteLine("--- Витрати за категоріями та місяцями ---");
            Console.WriteLine($"Доступно категорій: {categories.Length}, місяців: {months.Length}.");

            int rows = ReadInt($"Скільки рядків (категорій), 1–{categories.Length}: ", 1, categories.Length);
            int cols = ReadInt($"Скільки стовпців (місяців), 1–{months.Length}: ", 1, months.Length);

            double[] columnTotals = new double[cols];
            double grandTotal = 0;

            Console.WriteLine();

            Console.Write($"{"Категорія",-14}");
            for (int col = 0; col < cols; col++)
                Console.Write($"{months[col],10}");
            Console.WriteLine($"{"Разом",12}");

            for (int row = 0; row < rows; row++)
            {
                Console.Write($"{categories[row],-14}");
                double rowTotal = 0;

                for (int col = 0; col < cols; col++)
                {
                    double amount = CalculateCellAmount(row, col);
                    rowTotal += amount;
                    columnTotals[col] += amount;
                    Console.Write($"{amount,10:F2}");
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,12:F2}");
            }

            Console.Write($"{"РАЗОМ",-14}");
            for (int col = 0; col < cols; col++)
                Console.Write($"{columnTotals[col],10:F2}");
            Console.WriteLine($"{grandTotal,12:F2}");

            Console.WriteLine();
            Console.WriteLine($"Загальна сума витрат: {grandTotal:F2} грн.");
        }

        static double CalculateCellAmount(int row, int col)
        {
            double season = Math.Sin((col + 1) * Math.PI / 6) * 120;
            double variation = (row * 37 + col * 19) % 60;
            return 300 + row * 150 + season + variation;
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
    }
}
