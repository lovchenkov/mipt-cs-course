using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

enum Priority
{
    Low = 1,
    Medium,
    High
}

enum TodoStatus
{
    New = 1,
    InProgress,
    Done
}

class Todo
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; }
    public DateTime Deadline { get; set; }
    public TodoStatus Status { get; set; }

    public bool IsOverdue => Deadline < DateTime.Now && Status != TodoStatus.Done;

    public override string ToString()
    {
        var overdue = IsOverdue ? " ПРОСРОЧЕНО" : "";

        return $"""
        Id: {Id}
        Название: {Title}
        Описание: {Description}
        Приоритет: {Priority}
        Дедлайн: {Deadline:g}
        Статус: {Status}{overdue}
        """;
    }
}

delegate bool TodoFilter(Todo todo);

class Repository<T>
{
    protected readonly List<T> items = new();

    public void Add(T item) => items.Add(item);

    public void Remove(T item) => items.Remove(item);

    public List<T> GetAll() => items;

    public void SetAll(List<T> newItems)
    {
        items.Clear();
        items.AddRange(newItems);
    }
}

class TodoRepository : Repository<Todo>
{
    public Todo? GetById(int id)
    {
        return items.FirstOrDefault(x => x.Id == id);
    }

    public List<Todo> Filter(TodoFilter filter)
    {
        return items.Where(x => filter(x)).ToList();
    }
}

static class Storage
{
    public static async Task SaveAsync<T>(string path, List<T> data)
    {
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(path, json);
    }

    public static async Task<List<T>> LoadAsync<T>(string path)
    {
        if (!File.Exists(path))
            return new List<T>();

        var json = await File.ReadAllTextAsync(path);

        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();

        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }
}

class DeadlineWatcher : IDisposable
{
    private readonly TodoRepository repository;
    private readonly CancellationTokenSource cts = new();
    private readonly Task task;

    public DeadlineWatcher(TodoRepository repository)
    {
        this.repository = repository;
        task = Task.Run(CheckLoop);
    }

    private async Task CheckLoop()
    {
        while (!cts.IsCancellationRequested)
        {
            await Task.Delay(7000);

            var overdue = repository
                .GetAll()
                .Where(x => x.IsOverdue)
                .ToList();

            if (overdue.Count > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Есть просроченные задачи:");

                foreach (var item in overdue)
                    Console.WriteLine($"{item.Id}. {item.Title}");

                Console.Write("> ");
            }
        }
    }

    public void Dispose()
    {
        cts.Cancel();
        cts.Dispose();
    }
}

class Program
{
    static readonly TodoRepository repository = new();
    static readonly string filePath = "tasks.json";
    static int nextId = 1;

    static async Task Main()
    {
        await Load();

        using var watcher = new DeadlineWatcher(repository);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("TaskHub");
            Console.WriteLine("1. Создать задачу");
            Console.WriteLine("2. Посмотреть задачи");
            Console.WriteLine("3. Редактировать задачу");
            Console.WriteLine("4. Удалить задачу");
            Console.WriteLine("5. Поиск");
            Console.WriteLine("6. Статистика");
            Console.WriteLine("7. Сохранить");
            Console.WriteLine("8. Загрузить");
            Console.WriteLine("0. Выход");
            Console.Write("> ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateTodo();
                        break;
                    case "2":
                        ShowMenu();
                        break;
                    case "3":
                        EditTodo();
                        break;
                    case "4":
                        DeleteTodo();
                        break;
                    case "5":
                        SearchMenu();
                        break;
                    case "6":
                        ShowStats();
                        break;
                    case "7":
                        await Save();
                        break;
                    case "8":
                        await Load();
                        break;
                    case "0":
                        await Save();
                        return;
                    default:
                        Console.WriteLine("Нет такого пункта.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    static void CreateTodo()
    {
        var todo = new Todo();

        todo.Id = nextId++;
        todo.Title = ReadText("Название: ");
        todo.Description = ReadText("Описание: ");
        todo.Priority = ReadPriority();
        todo.Deadline = ReadDate("Дедлайн, например 25.12.2026 18:30: ");
        todo.Status = ReadStatus();

        repository.Add(todo);

        Console.WriteLine("Задача создана.");
    }

    static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Все");
        Console.WriteLine("2. Выполненные");
        Console.WriteLine("3. Невыполненные");
        Console.WriteLine("4. Высокий приоритет");
        Console.Write("> ");

        var choice = Console.ReadLine();

        List<Todo> result = choice switch
        {
            "1" => repository.GetAll(),
            "2" => repository.Filter(x => x.Status == TodoStatus.Done),
            "3" => repository.Filter(x => x.Status != TodoStatus.Done),
            "4" => repository.Filter(x => x.Priority == Priority.High),
            _ => new List<Todo>()
        };

        ShowList(result);
    }

    static void EditTodo()
    {
        var todo = FindTodo();

        if (todo == null)
            return;

        Console.WriteLine("Оставь поле пустым, если не хочешь менять значение.");

        Console.Write($"Название ({todo.Title}): ");
        var title = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(title))
            todo.Title = title;

        Console.Write($"Описание ({todo.Description}): ");
        var description = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(description))
            todo.Description = description;

        Console.WriteLine($"Текущий приоритет: {todo.Priority}");
        Console.WriteLine("Изменить приоритет? y/n");
        if (Console.ReadLine()?.ToLower() == "y")
            todo.Priority = ReadPriority();

        Console.WriteLine($"Текущий статус: {todo.Status}");
        Console.WriteLine("Изменить статус? y/n");
        if (Console.ReadLine()?.ToLower() == "y")
            todo.Status = ReadStatus();

        Console.WriteLine("Задача изменена.");
    }

    static void DeleteTodo()
    {
        var todo = FindTodo();

        if (todo == null)
            return;

        repository.Remove(todo);

        Console.WriteLine("Задача удалена.");
    }

    static void SearchMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. По названию");
        Console.WriteLine("2. По статусу");
        Console.WriteLine("3. По приоритету");
        Console.Write("> ");

        var choice = Console.ReadLine();

        List<Todo> result = choice switch
        {
            "1" => SearchByTitle(),
            "2" => repository.Filter(x => x.Status == ReadStatus()),
            "3" => repository.Filter(x => x.Priority == ReadPriority()),
            _ => new List<Todo>()
        };

        ShowList(result);
    }

    static List<Todo> SearchByTitle()
    {
        var text = ReadText("Введите название: ");

        return repository.Filter(x =>
            x.Title.Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    static void ShowStats()
    {
        var todos = repository.GetAll();

        var priorityStats = new Dictionary<Priority, int>();

        foreach (Priority priority in Enum.GetValues(typeof(Priority)))
            priorityStats[priority] = todos.Count(x => x.Priority == priority);

        Console.WriteLine();
        Console.WriteLine($"Всего задач: {todos.Count}");
        Console.WriteLine($"Выполнено: {todos.Count(x => x.Status == TodoStatus.Done)}");
        Console.WriteLine($"Просрочено: {todos.Count(x => x.IsOverdue)}");

        Console.WriteLine("По приоритетам:");

        foreach (var item in priorityStats)
            Console.WriteLine($"{item.Key}: {item.Value}");
    }

    static async Task Save()
    {
        await Storage.SaveAsync(filePath, repository.GetAll());
        Console.WriteLine("Сохранено.");
    }

    static async Task Load()
    {
        var todos = await Storage.LoadAsync<Todo>(filePath);
        repository.SetAll(todos);

        nextId = todos.Count == 0 ? 1 : todos.Max(x => x.Id) + 1;

        Console.WriteLine("Загружено.");
    }

    static Todo? FindTodo()
    {
        var id = ReadInt("Id задачи: ");
        var todo = repository.GetById(id);

        if (todo == null)
            Console.WriteLine("Задача не найдена.");

        return todo;
    }

    static void ShowList(List<Todo> todos)
    {
        if (todos.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        foreach (var todo in todos)
        {
            Console.WriteLine();
            Console.WriteLine(todo);
        }
    }

    static string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);
            var text = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(text))
                return text;

            Console.WriteLine("Поле не должно быть пустым.");
        }
    }

    static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            var text = Console.ReadLine();

            if (int.TryParse(text, out var number))
                return number;

            Console.WriteLine("Введите число.");
        }
    }

    static Priority ReadPriority()
    {
        Console.WriteLine("Приоритет:");
        Console.WriteLine("1. Low");
        Console.WriteLine("2. Medium");
        Console.WriteLine("3. High");

        return (Priority)ReadNumberFromRange(1, 3);
    }

    static TodoStatus ReadStatus()
    {
        Console.WriteLine("Статус:");
        Console.WriteLine("1. New");
        Console.WriteLine("2. InProgress");
        Console.WriteLine("3. Done");

        return (TodoStatus)ReadNumberFromRange(1, 3);
    }

    static DateTime ReadDate(string message)
    {
        while (true)
        {
            Console.Write(message);
            var text = Console.ReadLine();

            if (DateTime.TryParse(text, out var date))
                return date;

            Console.WriteLine("Неверная дата.");
        }
    }

    static int ReadNumberFromRange(int min, int max)
    {
        while (true)
        {
            Console.Write("> ");
            var text = Console.ReadLine();

            if (int.TryParse(text, out var number) && number >= min && number <= max)
                return number;

            Console.WriteLine($"Введите число от {min} до {max}.");
        }
    }
}

