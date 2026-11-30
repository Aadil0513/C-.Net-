using System.Net.Http.Json;
using System.Text.Json.Serialization;

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

Console.WriteLine("Fetching posts and users in parallel...");

try
{
    // Dono endpoints ko parallel start karna (abhi await nahi kiya)
    Task<List<PostDto>> postsTask = FetchPostsAsync(cts.Token);
    Task<List<UserDto>> usersTask = FetchUsersAsync(cts.Token);

    // Dono ke complete hone ka wait
    await Task.WhenAll(postsTask, usersTask);

    List<PostDto> posts = postsTask.Result;
    List<UserDto> users = usersTask.Result;

    Console.WriteLine($"\nTotal Posts fetched: {posts.Count}");
    Console.WriteLine($"Total Users fetched: {users.Count}");

    Console.WriteLine("\nFirst 3 Posts:");
    foreach (var post in posts.Take(3))
    {
        Console.WriteLine($"  [{post.Id}] (User {post.UserId}) {post.Title}");
    }

    Console.WriteLine("\nFirst 3 Users:");
    foreach (var user in users.Take(3))
    {
        Console.WriteLine($"  [{user.Id}] {user.Name} - {user.Email}");
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("Request cancelled or timed out.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Network/HTTP error: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
finally
{
    Console.WriteLine("\nAsync fetch cycle finished.");
}

static async Task<List<PostDto>> FetchPostsAsync(CancellationToken ct)
{
    using HttpClient client = new HttpClient();
    const string url = "https://jsonplaceholder.typicode.com/posts";

    List<PostDto>? data = await client.GetFromJsonAsync<List<PostDto>>(url, ct);
    return data ?? new List<PostDto>();
}

static async Task<List<UserDto>> FetchUsersAsync(CancellationToken ct)
{
    using HttpClient client = new HttpClient();
    const string url = "https://jsonplaceholder.typicode.com/users";

    List<UserDto>? data = await client.GetFromJsonAsync<List<UserDto>>(url, ct);
    return data ?? new List<UserDto>();
}

record PostDto(
    [property: JsonPropertyName("userId")] int UserId,
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("title")] string Title
);

record UserDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("email")] string Email
);
