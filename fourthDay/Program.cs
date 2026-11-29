List<string> tasks = new List<string>
{
    "Review C# switch expressions",
    "Push Day 3 code to GitHub"
};

Console.WriteLine("Commands: add <title> | list | filter <minChars> | exit");

while (true)
{
    Console.Write("\n> ");
    string? rawInput = Console.ReadLine();

    // Pattern matching: null ya sirf whitespace check
    if (rawInput is null || string.IsNullOrWhiteSpace(rawInput))
    {
        Console.WriteLine("Please enter a valid command.");
        continue;
    }

    string trimmed = rawInput.Trim();
    string[] parts = trimmed.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    string command = parts[0].ToLowerInvariant();
    string? argument = parts.Length > 1 ? parts[1].Trim() : null;

    // Switch expression se command process karna
    string response = command switch
    {
        "add" => HandleAdd(tasks, argument),
        "list" => HandleList(tasks),
        "filter" => HandleFilter(tasks, argument),
        "exit" => "Exiting CLI. Goodbye!",
        _ => $"Unknown command '{command}'. Try: add, list, filter, exit"
    };

    Console.WriteLine(response);

    if (command == "exit")
    {
        break;
    }
}

// Expression-bodied helper method + pattern matching
static string HandleAdd(List<string> list, string? title) =>
    title is not { Length: > 0 }
        ? "Error: 'add' requires a task title. Example: add Practice TryParse"
        : AddTaskInternal(list, title);

static string AddTaskInternal(List<string> list, string title)
{
    list.Add(title);
    return FormatStatus(list.Count, $"Added: \"{title}\"");
}

// Optional & named parameters ke saath expression-bodied method
static string FormatStatus(int count, string message, string prefix = "INFO") =>
    $"[{prefix}] {message} (Total tasks: {count})";

static string HandleList(List<string> list)
{
    if (list.Count == 0)
    {
        return "No tasks found.";
    }

    for (int i = 0; i < list.Count; i++)
    {
        Console.WriteLine($"  {i + 1}. {list[i]}");
    }

    return FormatStatus(count: list.Count, message: "Listed tasks", prefix: "OK");
}

static string HandleFilter(List<string> list, string? rawMinLength)
{
    // Safe parsing with out parameter + relational pattern matching
    if (!int.TryParse(rawMinLength, out int minChars) || minChars is <= 0 or > 200)
    {
        return "Error: Provide a valid positive number (1-200). Example: filter 20";
    }

    int matchCount = 0;
    foreach (var item in list)
    {
        if (item.Length >= minChars)
        {
            matchCount++;
            Console.WriteLine($"  * {item} ({item.Length} chars)");
        }
    }

    return $"Filter >= {minChars} chars matched {matchCount} task(s).";
}
