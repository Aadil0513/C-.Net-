using System.Text.Json.Serialization;

namespace seventhDay.Models;

public class GitHubSearchResponse
{
    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }

    [JsonPropertyName("items")]
    public List<GitHubRepoItem> Items { get; set; } = new();
}

public class GitHubRepoItem
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("full_name")]
    public string FullName { get; set; } = string.Empty;

    [JsonPropertyName("html_url")]
    public string HtmlUrl { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("language")]
    public string? Language { get; set; }

    [JsonPropertyName("stargazers_count")]
    public int Stars { get; set; }
}

public class ExportSummaryPayload
{
    public string Query { get; set; } = string.Empty;
    public int MinStarsFilter { get; set; }
    public int TotalMatchingRepos { get; set; }
    public Dictionary<string, int> CountByLanguage { get; set; } = new();
    public List<GitHubRepoItem> Repositories { get; set; } = new();
}