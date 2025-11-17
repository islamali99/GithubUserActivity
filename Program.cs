using GithubUserActivity.Services;
using GithubUserActivity.Utils;

// Check if username argument is provided
if (args.Length == 0)
{
    Console.WriteLine("❌ Error: GitHub username not provided.");
    Console.WriteLine("Usage: dotnet run <username>");
    Console.WriteLine("Example: dotnet run kamranahmedse");
    Environment.Exit(1);
}

var username = args[0];

try
{
    Console.WriteLine($"🔍 Fetching activity for GitHub user: {username}...\n");
    
    var service = new GitHubService();
    var events = await service.GetUserEventsAsync(username);
    
    ActivityFormatter.DisplayEvents(events);
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
    Environment.Exit(1);
}
