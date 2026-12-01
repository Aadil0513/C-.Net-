using System.Text.Json;
using sixthDay.Models;

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
using HttpClient httpClient = new HttpClient();

JsonSerializerOptions writeOptions = new JsonSerializerOptions
{
    WriteIndented = true
};

try
{
    Console.WriteLine("Fetching posts and users in parallel...");

    Task<List<PostItem>> postsTask = FetchAndDeserializeAsync<PostItem>(
        httpClient,
        "https://jsonplaceholder.typicode.com/posts",
        cts.Token);

    Task<List<UserItem>> usersTask = FetchAndDeserializeAsync<UserItem>(
        httpClient,
        "https://jsonplaceholder.typicode.com/users",
        cts.Token);

    await Task.WhenAll(postsTask, usersTask);

    List<PostItem> allPosts = postsTask.Result;
    List<UserItem> users = usersTask.Result;

    // Example filter: UserId == 1 ke posts nikalna
    const int targetUserId = 1;
    List<PostItem> filteredPosts = allPosts
        .Where(p => p.UserId == targetUserId)
        .ToList();

    UserItem? targetUser = users.FirstOrDefault(u => u.Id == targetUserId);
    string authorLabel = targetUser is not null
        ? $"{targetUser.Name} ({targetUser.Email})"
        : $"User #{targetUserId}";

    Console.WriteLine($"Total posts: {allPosts.Count} | Filtered posts for {authorLabel}: {filteredPosts.Count}");

    // Path.Combine se cross-platform path banana
    string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
    Directory.CreateDirectory(dataDir);
    string filePath = Path.Combine(dataDir, $"user-{targetUserId}-posts.json");

    // 1. Serialize & Write to JSON file
    string jsonToSave = JsonSerializer.Serialize(filteredPosts, writeOptions);
    await File.WriteAllTextAsync(filePath, jsonToSave, cts.Token);
    Console.WriteLine($"Saved filtered JSON to: {filePath}");

    // 2. Read back from JSON file & Deserialize
    string readJson = await File.ReadAllTextAsync(filePath, cts.Token);
    List<PostItem>? reloadedPosts = JsonSerializer.Deserialize<List<PostItem>>(readJson);

    Console.WriteLine($"Reloaded count from disk: {reloadedPosts?.Count ?? 0}");
    if (reloadedPosts is not null)
    {
        foreach (var post in reloadedPosts.Take(3))
        {
            Console.WriteLine($"  [{post.Id}] {post.Title}");
        }
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation timed out or was cancelled.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"HTTP error while fetching API data: {ex.Message}");
}
catch (JsonException ex)
{
    Console.WriteLine($"JSON serialization/deserialization error: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File read/write error: {ex.Message}");
}

static async Task<List<T>> FetchAndDeserializeAsync<T>(
    HttpClient client,
    string url,
    CancellationToken ct)
{
    using HttpResponseMessage response = await client.GetAsync(url, ct);
    response.EnsureSuccessStatusCode();

    string rawJson = await response.Content.ReadAsStringAsync(ct);
    List<T>? items = JsonSerializer.Deserialize<List<T>>(rawJson);

    return items ?? new List<T>();
}