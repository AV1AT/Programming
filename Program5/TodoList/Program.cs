using System;
using System.Text;

class Program
{
    // Сттруктура для хранениея задач
    struct Task
    {
        public string Text;
        public bool IsCompleted;
        public DateTime LastUpdate;
    }

    static Task[] tasks = new Task[0];

    static void Main()
    {
        Console.WriteLine("- TodoList -");
        Console.WriteLine("Введите 'help' для списка команд\n");

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            string command = ParseCommand(input, out string[] flags, out string[] args);

            switch (command.ToLower())
            {
                case "help":
                    ShowHelp();
                    break;
                case "add":
                    AddTask(flags);
                    break;
                case "view":
                    ViewTasks(flags);
                    break;
                case "read":
                    ReadTask(args);
                    break;
                case "done":
                    MarkTaskDone(args);
                    break;
                case "delete":
                    DeleteTask(args);
                    break;
                case "exit":
                    return;
                default:
                    Console.WriteLine("Анкноун комманд. Введите 'help' для ознакомления.");
                    break;
            }

            Console.WriteLine();
        }
    }

    // Парсинг команды и извлечение флагов и аргументов
    static string ParseCommand(string input, out string[] flags, out string[] args)
    {
        string[] parts = input.Split(' ');
        string command = parts[0];

        var flagsList = new string[0];
        var argsList = new string[0];

        for (int i = 1; i < parts.Length; i++)
        {
            if (parts[i].StartsWith("--"))
            {
                Array.Resize(ref flagsList, flagsList.Length + 1);
                flagsList[flagsList.Length - 1] = parts[i].Substring(2);
            }
            else if (parts[i].StartsWith("-") && parts[i].Length > 1)
            {
                // Короткие флаги, можно комбинировать: -is
                for (int j = 1; j < parts[i].Length; j++)
                {
                    Array.Resize(ref flagsList, flagsList.Length + 1);
                    flagsList[flagsList.Length - 1] = parts[i][j].ToString();
                }
            }
            else
            {
                Array.Resize(ref argsList, argsList.Length + 1);
                argsList[argsList.Length - 1] = parts[i];
            }
        }

        flags = flagsList;
        args = argsList;
        return command;
    }

    static void ShowHelp()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("  help                    - показать список команд");
        Console.WriteLine("  add                     - добавить (однострочный режим)");
        Console.WriteLine("  add --multiline (-m)    - добавить (многострочный режим)");
        Console.WriteLine("  view [флаги]            - показать список");
        Console.WriteLine("    -i, --index           - показать индексы");
        Console.WriteLine("    -s, --status          - показать статусы");
        Console.WriteLine("    -d, --update-date     - показать дату изменения");
        Console.WriteLine("    -a, --all             - показать все данные");
        Console.WriteLine("  read <idx>              - показать полный текст");
        Console.WriteLine("  done <idx>              - отметить выполненной");
        Console.WriteLine("  delete <idx>            - удалить");
        Console.WriteLine("  exit                    - выйти");
    }

    static void AddTask(string[] flags)
    {
        bool isMultiline = HasFlag(flags, "multiline", "m");

        string? taskText;

        if (isMultiline)
        {
            Console.WriteLine("Многострочный режим. Введите '!end' для завершения:");
            var sb = new StringBuilder();
            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line == "!end")
                    break;
                if (sb.Length > 0)
                    sb.Append('\n');
                sb.Append(line ?? "");
            }
            taskText = sb.ToString();
        }
        else
        {
            Console.Write("Введите текст задачи: ");
            string? input = Console.ReadLine();
            taskText = input ?? "";
        }

        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine("Ошибка: текст задачи не может быть пустым.");
            return;
        }

        Task newTask = new Task
        {
            Text = taskText,
            IsCompleted = false,
            LastUpdate = DateTime.Now
        };

        Array.Resize(ref tasks, tasks.Length + 1);
        tasks[tasks.Length - 1] = newTask;

        Console.WriteLine($"Задача #{tasks.Length - 1} добавлена.");
    }

    static void ViewTasks(string[] flags)
    {
        if (tasks.Length == 0)
        {
            Console.WriteLine("Список задач пустой.");
            return;
        }

        bool showIndex = HasFlag(flags, "index", "i") || HasFlag(flags, "all", "a");
        bool showStatus = HasFlag(flags, "status", "s") || HasFlag(flags, "all", "a");
        bool showDate = HasFlag(flags, "update-date", "d") || HasFlag(flags, "all", "a");

        // Формируем таблицу
        string header = "";
        if (showIndex) header += "| Индекс | ";
        header += "| Текст задачи                   | ";
        if (showStatus) header += "| Статус       | ";
        if (showDate) header += "| Дата изменения      | ";

        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        for (int i = 0; i < tasks.Length; i++)
        {
            string row = "";
            
            if (showIndex)
                row += $"| {i,-6} | ";

            string displayText = TruncateText(tasks[i].Text, 30);
            row += $"| {displayText,-30} | ";

            if (showStatus)
            {
                string status = tasks[i].IsCompleted ? "выполнена" : "не выполнена";
                row += $"| {status,-12} | ";
            }

            if (showDate)
                row += $"| {tasks[i].LastUpdate:dd.MM.yyyy HH:mm} | ";

            Console.WriteLine(row);
        }
    }

    static void ReadTask(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Ошибка: укажите индекс задачи.");
            return;
        }

        if (!int.TryParse(args[0], out int idx))
        {
            Console.WriteLine("Ошибка: индекс должен быть числом.");
            return;
        }

        if (idx < 0 || idx >= tasks.Length)
        {
            Console.WriteLine($"Ошибка: задачи с индексом {idx} не существует.");
            return;
        }

        Console.WriteLine($"\n=== Задача #{idx} ===");
        Console.WriteLine($"Текст:\n{tasks[idx].Text}");
        Console.WriteLine($"\nСтатус: {(tasks[idx].IsCompleted ? "выполнена" : "не выполнена")}");
        Console.WriteLine($"Дата последнего изменения: {tasks[idx].LastUpdate:dd.MM.yyyy HH:mm:ss}");
    }

    static void MarkTaskDone(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Ошибка: укажите индекс задачи.");
            return;
        }

        if (!int.TryParse(args[0], out int idx))
        {
            Console.WriteLine("Ошибка: индекс должен быть числом.");
            return;
        }

        if (idx < 0 || idx >= tasks.Length)
        {
            Console.WriteLine($"Ошибка: задачи с индексом {idx} не существует.");
            return;
        }

        tasks[idx].IsCompleted = true;
        tasks[idx].LastUpdate = DateTime.Now;
        Console.WriteLine($"Задача #{idx} отмечена как выполненная.");
    }

    static void DeleteTask(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Ошибка: укажите индекс задачи.");
            return;
        }

        if (!int.TryParse(args[0], out int idx))
        {
            Console.WriteLine("Ошибка: индекс должен быть числом.");
            return;
        }

        if (idx < 0 || idx >= tasks.Length)
        {
            Console.WriteLine($"Ошибка: задачи с индексом {idx} не существует.");
            return;
        }

        Task[] newTasks = new Task[tasks.Length - 1];
        for (int i = 0, j = 0; i < tasks.Length; i++)
        {
            if (i != idx)
            {
                newTasks[j] = tasks[i];
                j++;
            }
        }
        tasks = newTasks;

        Console.WriteLine($"Задача #{idx} удалена.");
    }

    // Проверка наличия флага
    static bool HasFlag(string[] flags, string longName, string shortName)
    {
        if (flags == null)
            return false;

        for (int i = 0; i < flags.Length; i++)
        {
            if (flags[i] == longName || flags[i] == shortName)
                return true;
        }
        return false;
    }

    // Обрезка текста до нужной длины
    static string TruncateText(string text, int maxLength)
    {
        if (text == null)
            return "";

        // Заменяем переводы строк на пробелы для отображения
        text = text.Replace('\n', ' ').Replace('\r', ' ');

        if (text.Length <= maxLength)
            return text;

        return text.Substring(0, maxLength - 3) + "...";
    }
}