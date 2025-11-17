namespace GithubUserActivity.Services;

using GithubUserActivity.Models;
using System.Net.Http.Json;
using System.Text.Json;

public class GitHubService
{
    private readonly HttpClient _httpClient;
    private const string GitHubApiBaseUrl = "https://api.github.com";

    public GitHubService()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "GithubUserActivity");
    }

    public async Task<List<GitHubEvent>> GetUserEventsAsync(string username)
    {
        try
        {
            var url = $"{GitHubApiBaseUrl}/users/{username}/events";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception($"User '{username}' not found on GitHub.");
                }
                throw new Exception($"Failed to fetch events: {response.StatusCode}");
            }

            var events = await response.Content.ReadFromJsonAsync<List<GitHubEvent>>();
            return events ?? new List<GitHubEvent>();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Network error while fetching GitHub events: {ex.Message}", ex);
        }
    }
}

