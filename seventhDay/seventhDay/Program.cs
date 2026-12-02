using System.Net.Http.Headers;
using System.Text.Json;
using seventhDay.Models;

using HttpClient httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Week1CapstoneCli", "1.0"));
httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));

Console.WriteLine("=== GitHub API CLI Explorer (Day 7 Capstone) ===");

// 1. Keyword input + null/whitespace check
string? keyword = PromptNonEmpty("Enter search keyword or username (e.g., dotnet, aadil, fastify): ");

// 2. Optional minimum stars filter using int.TryParse + pattern matching
Console.Write("Minimum stars filter (optional, press Enter for 0): ");
string? rawMinStars = Console.ReadLine();

int minStars = 0;
if (!string.IsNullOrWhiteSpace(rawMinStars))
{
    if (!int.TryParse(rawMinStars.Trim(), out int parsedStars) || parsedStars < 0)
    {
        Console.WriteLine("Invalid number entered; defaulting minimum stars to 0.");
    }
    else
    {
        minStars = parsedStars;
    }
}

try
{
    // 3. Async API call returning Task<List<GitHubRepoItem>>
    List<GitHubRepoItem> repos = await SearchRepositoriesAsync(httpClient, keyword, cts.Token);

    // Filter by minimum stars
    List<GitHubRepoItem> filteredRepos = repos
        .Where(r => r.Stars >= minStars)
        .OrderByDescending(r => r.Stars)
        .ToList();

    // 4. Dictionary se language-wise count summary
    Dictionary<string, int> languageCounts = new Dictionary<string, int>();
    foreach (var repo in filteredRepos)
    {
        string lang = string.IsNullOrWhiteSpace(repo.Language) ? "Unknown" : repo.Language.Trim();
        languageCounts[lang] = languageCounts.GetValueOrDefault(lang) + 1;
    }

    Console.WriteLine($"\nMatched Repositories (Stars >= {minStars}): {filteredRepos.Count}");
    Console.WriteLine("Language Summary:");
    foreach (var entry in languageCounts.OrderByDescending(kv => kv.Value))
    {
        Console.WriteLine($"  - {entry.Key}: {entry.Value}");
    }

    Console.WriteLine("\nTop Repositories:");
    foreach (var repo in filteredRepos.Take(5))
    {
        string cleanDesc = string.IsNullOrWhiteSpace(repo.Description)
            ? "No description"
            : repo.Description.Trim();

        Console.WriteLine($"  * {repo.FullName} | Stars: {repo.Stars} | Lang: {repo.Language ?? "Unknown"}");
        Console.WriteLine($"    {cleanDesc}");
    }

    // 5. Export result to local JSON file
    string exportDir = Path.Combine(AppContext.BaseDirectory, "Exports");
    Directory.CreateDirectory(exportDir);

    string safeSlug = SanitizeFileName(keyword);
    string outputPath = Path.Combine(exportDir, $"github-{safeSlug}.json");

    ExportSummaryPayload payload = new ExportSummaryPayload
    {
        Query = keyword,
        MinStarsFilter = minStars,
        TotalMatchingRepos = filteredRepos.Count,
        CountByLanguage = languageCounts,
        Repositories = filteredRepos
    };

    JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    string jsonText = JsonSerializer.Serialize(payload, jsonOptions);
    await File.WriteAllTextAsync(outputPath, jsonText, cts.Token);

    Console.WriteLine($"\nExported JSON report to:\n  {outputPath}");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Request timed out or was cancelled.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"GitHub API HTTP error: {ex.Message}");
}
catch (JsonException ex)
{
    Console.WriteLine($"JSON parsing/serialization error: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File export error: {ex.Message}");
}

static string PromptNonEmpty(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (input is not null && !string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.WriteLine("Input cannot be empty. Please try again.");
    }
}

static async Task<List<GitHubRepoItem>> SearchRepositoriesAsync(
    HttpClient client,
    string query,
    CancellationToken ct)
{
    string encodedQuery = Uri.EscapeDataString(query);
    string url = $"https://api.github.com/search/repositories?q={encodedQuery}&per_page=20";

    string rawJson = await client.GetStringAsync(url, ct);
    GitHubSearchResponse? parsed = JsonSerializer.Deserialize<GitHubSearchResponse>(rawJson);

    return parsed?.Items ?? new List<GitHubRepoItem>();
}

static string SanitizeFileName(string input)
{
    char[] invalidChars = Path.GetInvalidFileNameChars();
    char[] safeChars = input
        .ToLowerInvariant()
        .Select(ch => invalidChars.Contains(ch) || char.IsWhiteSpace(ch) ? '-' : ch)
        .ToArray();

    return new string(safeChars);
}