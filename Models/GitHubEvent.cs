namespace GithubUserActivity.Models;

using System.Text.Json.Serialization;

public class GitHubEvent
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    
    [JsonPropertyName("type")]
    public string? Type { get; set; }
    
    [JsonPropertyName("actor")]
    public GitHubActor? Actor { get; set; }
    
    [JsonPropertyName("repo")]
    public GitHubRepository? Repo { get; set; }
    
    [JsonPropertyName("payload")]
    public GitHubPayload? Payload { get; set; }
    
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
}

public class GitHubActor
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("login")]
    public string? Login { get; set; }
    
    [JsonPropertyName("avatar_url")]
    public string? AvatarUrl { get; set; }
}

public class GitHubRepository
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public class GitHubPayload
{
    [JsonPropertyName("pull_request")]
    public GitHubPullRequest? PullRequest { get; set; }
    
    [JsonPropertyName("action")]
    public string? Action { get; set; }
    
    [JsonPropertyName("size")]
    public int Size { get; set; }
    
    [JsonPropertyName("distinct_size")]
    public int DistinctSize { get; set; }
    
    [JsonPropertyName("ref")]
    public string? Ref { get; set; }
    
    [JsonPropertyName("commits")]
    public List<GitHubCommit>? Commits { get; set; }
}

public class GitHubPullRequest
{
    [JsonPropertyName("number")]
    public int Number { get; set; }
    
    [JsonPropertyName("title")]
    public string? Title { get; set; }
}

public class GitHubCommit
{
    [JsonPropertyName("sha")]
    public string? Sha { get; set; }
    
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
