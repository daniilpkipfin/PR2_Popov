using System.Net.Http.Json;

using HttpClient client = new HttpClient();
client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");
client.Timeout = TimeSpan.FromSeconds(15);

while (true)
{
    Console.WriteLine("\n1. Показать задачи пользователя");
    Console.WriteLine("2. Найти задачу по ID");
    Console.WriteLine("3. Создать задачу");
    Console.WriteLine("4. Изменить статус задачи");
    Console.WriteLine("5. Удалить задачу");
    Console.WriteLine("0. Выход");
    Console.Write("\nВыберите действие: ");

    string? choice = Console.ReadLine();

    if (choice == "0" || choice == null)
        break;

    try
    {
        switch (choice)
        {
            case "1":
                {
                    int userId = ReadId("Введите ID пользователя: ");

                    List<Todo> todos = await client
                        .GetFromJsonAsync<List<Todo>>($"/todos?userId={userId}")
                        ?? new List<Todo>();

                    if (todos.Count == 0)
                        Console.WriteLine("Задачи не найдены.");

                    foreach (Todo todo in todos)
                        PrintTodo(todo);

                    break;
                }

            case "2":
                {
                    int id = ReadId("Введите ID задачи: ");

                    Todo? todo = await client
                        .GetFromJsonAsync<Todo>($"/todos/{id}");

                    if (todo != null)
                        PrintTodo(todo);

                    break;
                }

            case "3":
                {
                    int userId = ReadId("Введите ID пользователя: ");

                    Console.Write("Введите название задачи: ");
                    string title = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(title))
                    {
                        Console.WriteLine("Введите название.");
                        break;
                    }

                    var newTodo = new
                    {
                        userId = userId,
                        title = title,
                        completed = false
                    };

                    using var response = await client
                        .PostAsJsonAsync("/todos", newTodo);

                    response.EnsureSuccessStatusCode();

                    Todo? todo = await response.Content
                        .ReadFromJsonAsync<Todo>();

                    Console.WriteLine("Задача создана:");

                    if (todo != null)
                        PrintTodo(todo);

                    break;
                }

            case "4":
                {
                    int id = ReadId("Введите ID задачи: ");

                    Console.Write("Статус (1 — выполнена, 0 — не выполнена): ");
                    string? status = Console.ReadLine();

                    if (status != "1" && status != "0")
                    {
                        Console.WriteLine("Неверный статус.");
                        break;
                    }

                    using var response = await client.PatchAsJsonAsync(
                        $"/todos/{id}",
                        new { completed = status == "1" });

                    response.EnsureSuccessStatusCode();

                    Todo? todo = await response.Content
                        .ReadFromJsonAsync<Todo>();

                    Console.WriteLine("Результат изменения:");

                    if (todo != null)
                        PrintTodo(todo);

                    break;
                }

            case "5":
                {
                    int id = ReadId("Введите ID задачи: ");

                    using var response = await client
                        .DeleteAsync($"/todos/{id}");

                    response.EnsureSuccessStatusCode();

                    Console.WriteLine($"Задача с ID {id} удалена.");
                    break;
                }

            default:
                Console.WriteLine("Неверное действие.");
                break;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Ошибка HTTP: {ex.Message}");
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine("Сервер не отвечает.");
    }
    catch (FormatException)
    {
        Console.WriteLine("Некорректный ID.");
    }
    catch (System.Text.Json.JsonException)
    {
        Console.WriteLine("Ошибка обработки JSON.");
    }
}

static int ReadId(string message)
{
    Console.Write(message);

    if (int.TryParse(Console.ReadLine(), out int id) && id > 0)
        return id;

    throw new FormatException();
}

static void PrintTodo(Todo todo)
{
    Console.WriteLine($"ID: {todo.Id}");
    Console.WriteLine($"Название: {todo.Title}");
    Console.WriteLine($"Статус: {(todo.Completed ? "Выполнена" : "Не выполнена")}");
    Console.WriteLine();
}
class Todo
{
    public int UserId { get; set; }
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool Completed { get; set; }
}