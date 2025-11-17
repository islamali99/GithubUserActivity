# GitHub User Activity CLI

A simple command-line interface (CLI) application built in C# (.NET 9) that fetches and displays the recent activity of a GitHub user.

## Features

- ✅ Fetch recent GitHub activity for any user
- ✅ Display activity in a formatted, easy-to-read manner
- ✅ Support for various GitHub event types:
  - 🔄 Push events (with commit messages)
  - 📝 Pull Request events (open, close, review)
  - ⚠️ Issue events (open, close)
  - 💬 Comments
  - ⭐ Stars
  - 🍴 Forks
  - ✨ Create/Delete events
  - And more...
- ✅ Error handling for invalid usernames and network issues
- ✅ Beautiful emoji-enhanced output

## Requirements

- .NET 9.0 or later
- Internet connection to access GitHub API

## Installation

1. Clone or download the project
2. Navigate to the project directory
3. Build the project:

```bash
dotnet build
```

## Usage

Run the application with a GitHub username as an argument:

```bash
dotnet run <username>
```

### Examples

```bash
# Fetch activity for Kamran Ahmed
dotnet run kamranahmedse

# Fetch activity for Torvalds
dotnet run torvalds

# Fetch activity for octocat (GitHub's mascot)
dotnet run octocat
```

## Output Example

```
🔍 Fetching activity for GitHub user: kamranahmedse...

📋 Recent Activity (30 events)

-------------------------------------------------------------------------
📅 2025-11-15 11:32:38
📦 Repository: arikchakma/stylecast
🔔 Event: ⭐ Starred
   Started watching the repository
-------------------------------------------------------------------------
📅 2025-11-14 06:28:48
📦 Repository: kamranahmedse/developer-roadmap
🔔 Event: 🔄 Push
   Pushed commits
-------------------------------------------------------------------------
```

## Project Structure

```
GithubUserActivity/
├── Models/
│   └── GitHubEvent.cs          # Data models for GitHub API responses
├── Services/
│   └── GitHubService.cs        # GitHub API client service
├── Utils/
│   └── ActivityFormatter.cs    # Output formatting and display logic
├── Program.cs                  # Main entry point
├── GithubUserActivity.csproj   # Project configuration
└── README.md                   # This file
```

## How It Works

1. **Argument Validation**: The program checks if a GitHub username was provided as a command-line argument
2. **API Fetch**: Uses the GitHub API endpoint `https://api.github.com/users/{username}/events` to retrieve recent activity
3. **Data Parsing**: Deserializes the JSON response into C# objects using `System.Net.Http.Json`
4. **Formatting**: Transforms event data into a human-readable format with emojis and formatting
5. **Display**: Prints the activity to the console

## GitHub API Details

- **Endpoint**: `https://api.github.com/users/{username}/events`
- **Authentication**: Public API (no authentication required for public events)
- **Rate Limit**: 60 requests per hour for unauthenticated requests
- **Response**: Returns up to 30 recent events

## Error Handling

The application handles various error scenarios:

- **No username provided**: Displays usage instructions
- **Invalid username**: Reports user not found
- **Network errors**: Reports network connectivity issues
- **API errors**: Reports HTTP status errors

## Dependencies

- `System.Net.Http.Json` (v5.0.0) - For JSON serialization/deserialization
- Built on `.NET 9.0`

## Building for Release

To create a release build:

```bash
dotnet publish -c Release
```

The published executable will be in `bin/Release/net9.0/publish/`

## Future Enhancements

Potential improvements for this project:

- Filter events by type
- Display events with additional details (commit messages, pull request descriptions)
- Support for filtering by date range
- Export activity to JSON or CSV
- Support for authenticated requests (personal access token) for higher rate limits
- Caching of recent requests
- Multiple user comparison

## License

This project is provided as-is for educational purposes.

## Notes

- The application fetches publicly available GitHub event data
- GitHub API has rate limiting (60 requests/hour without authentication)
- Event data typically includes the last 30 events
- Some event types may have limited payload information available through the public API
# GithubUserActivity

https://roadmap.sh/projects/github-user-activity
