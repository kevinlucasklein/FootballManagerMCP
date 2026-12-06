using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class InboxTools
{
    [McpServerTool(Name = "get_inbox")]
    [Description("The user's inbox, newest first: staff reports, the board, players asking to talk, press " +
                 "conferences, forwarded articles; each with its id, date, sender, title, body, whether it's " +
                 "read and the game's flags (isImportant, canReply...), plus the total and unread counts. " +
                 "Doesn't mark anything as read.")]
    public static async Task<string> GetInbox(
        IHttpClientFactory httpFactory,
        [Description("Only the unread messages.")]
        bool unreadOnly = false,
        [Description("At most this many messages (1-100), 20 by default. A message is about 300 bytes, more with articles.")]
        int? limit = null,
        [Description("Skip this many of the newest, to page back through older messages.")]
        int skip = 0,
        [Description("Include the text of the press articles staff forward (about 1 KB each).")]
        bool includeArticles = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"unreadOnly={unreadOnly.ToString().ToLowerInvariant()}" +
                    (limit is { } max ? $"&limit={max}" : string.Empty) +
                    $"&skip={skip}" +
                    $"&includeArticles={includeArticles.ToString().ToLowerInvariant()}";

        var response = await http.GetAsync($"/api/v1/inbox?{query}");
        return await response.ReadContentOrError();
    }
}
