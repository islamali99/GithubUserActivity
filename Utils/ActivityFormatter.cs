namespace GithubUserActivity.Utils;

using GithubUserActivity.Models;

public class ActivityFormatter
{
    public static void DisplayEvents(List<GitHubEvent> events)
    {
        if (events.Count == 0)
        {
            Console.WriteLine("No recent activity found for this user.");
            return;
        }

        Console.WriteLine($"\n📋 Recent Activity ({events.Count} events)\n");
        Console.WriteLine(new string('-', 80));

        foreach (var eventItem in events)
        {
            var timestamp = eventItem.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
            var repoName = eventItem.Repo?.Name ?? "Unknown Repository";
            var eventType = FormatEventType(eventItem.Type);
            var description = FormatEventDescription(eventItem);

            Console.WriteLine($"📅 {timestamp}");
            Console.WriteLine($"📦 Repository: {repoName}");
            Console.WriteLine($"🔔 Event: {eventType}");
            Console.WriteLine($"   {description}");
            Console.WriteLine(new string('-', 80));
        }
    }

    private static string FormatEventType(string? eventType)
    {
        return eventType switch
        {
            "PushEvent" => "🔄 Push",
            "PullRequestEvent" => "📝 Pull Request",
            "IssuesEvent" => "⚠️  Issue",
            "IssueCommentEvent" => "💬 Issue Comment",
            "PullRequestReviewEvent" => "👀 Pull Request Review",
            "WatchEvent" => "⭐ Starred",
            "ForkEvent" => "🍴 Forked",
            "CreateEvent" => "✨ Created",
            "DeleteEvent" => "🗑️  Deleted",
            "PublicEvent" => "🌐 Made Public",
            "ReleaseEvent" => "🚀 Released",
            _ => eventType ?? "Unknown Event"
        };
    }

    private static string FormatEventDescription(GitHubEvent eventItem)
    {
        return eventItem.Type switch
        {
            "PushEvent" => FormatPushEvent(eventItem),
            "PullRequestEvent" => FormatPullRequestEvent(eventItem),
            "IssuesEvent" => FormatIssuesEvent(eventItem),
            "IssueCommentEvent" => "Commented on an issue",
            "WatchEvent" => "Started watching the repository",
            "ForkEvent" => "Forked the repository",
            "CreateEvent" => $"Created: {eventItem.Payload?.Ref ?? "a resource"}",
            "DeleteEvent" => $"Deleted: {eventItem.Payload?.Ref ?? "a resource"}",
            _ => "Unknown activity"
        };
    }

    private static string FormatPushEvent(GitHubEvent eventItem)
    {
        var payload = eventItem.Payload;
        if (payload?.Commits == null || payload.Commits.Count == 0)
            return "Pushed commits";

        var commitCount = payload.DistinctSize;
        var commits = payload.Commits.Take(2);
        var commitMessages = string.Join(", ", commits.Select(c => $"'{c.Message}'"));

        return $"Pushed {commitCount} commit(s): {commitMessages}";
    }

    private static string FormatPullRequestEvent(GitHubEvent eventItem)
    {
        var payload = eventItem.Payload;
        var action = payload?.Action ?? "Unknown action";
        var prNumber = payload?.PullRequest?.Number ?? 0;

        return $"{char.ToUpper(action[0])}{action.Substring(1)} Pull Request #{prNumber}";
    }

    private static string FormatIssuesEvent(GitHubEvent eventItem)
    {
        var payload = eventItem.Payload;
        var action = payload?.Action ?? "Unknown action";

        return $"{char.ToUpper(action[0])}{action.Substring(1)} an issue";
    }
}
