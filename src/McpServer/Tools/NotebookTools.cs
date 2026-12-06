using System.ComponentModel;
using System.Text.Json;
using McpServer.Notebook;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

// The season notebook: an Obsidian vault on the user's computer (Documents\FM Notebook unless configured), so what's
// learned in one chat is there in the next. These tools touch only the vault's notes, never the game.
[McpServerToolType]
public static class NotebookTools
{
    private const string Layout =
        "The notebook's layout: 'Career.md' (the manager's career snapshots, across clubs), '<Club>/Manager.md' (how the user likes to work: tone, what they care about, running " +
        "jokes; kept current), '<Club>/Club.md' (the standing picture: board, style, key players, lasting lessons; kept " +
        "current), '<Club>/<Season>/Season.md' (season e.g. '2026-27': '## Story so far' rewritten after each match, " +
        "aims, plan, a dated '## Log' of lessons), '<Club>/<Season>/Matches/<yyyy-MM-dd> <Home> v <Away>.md' (plan, " +
        "touchline, key moments, heroes and struggles, what worked, what didn't, lesson), " +
        "'<Club>/<Season>/Recruitment.md' (targets and decisions, one dated line each), '<Club>/Opponents/<Team>.md', " +
        "'<Club>/Players/<Name>.md'. Obsidian Markdown: link teams and players as [[Team]] and [[Name]].";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = false };

    [McpServerTool(Name = "list_notes")]
    [Description("List the notes in the user's Football Manager season notebook (an Obsidian vault on their computer " +
                 "that keeps what's learned between chats), newest first, with when each was last changed. Read the " +
                 "club's notes at the start of any review, match preparation or match day: the plan, what worked, " +
                 "what didn't. write_note gives the layout. An empty list means nothing has been written yet.")]
    public static string ListNotes(
        SeasonNotebook notebook,
        [Description("A folder of the vault, e.g. 'Caersws' or 'Caersws/2026-27/Matches'; left out, the whole vault.")]
        string? folder = null)
    {
        return Run(() => new { vault = notebook.Root, notes = notebook.List(folder) });
    }

    [McpServerTool(Name = "read_notes")]
    [Description("Read notes of the user's Football Manager season notebook by their paths in the vault (as list_notes " +
                 "gives them). A note that isn't there comes back as not found.")]
    public static string ReadNotes(
        SeasonNotebook notebook,
        [Description("Up to 10 paths in the vault, e.g. ['Caersws/Club.md', 'Caersws/2026-27/Season.md'].")]
        List<string> paths)
    {
        return Run(() => (paths ?? []).Take(10).Select(path =>
        {
            var text = notebook.Read(path);
            return text is null ? (object)new { path, found = false } : new { path, found = true, text };
        }).ToList());
    }

    [McpServerTool(Name = "search_notes")]
    [Description("Search the user's Football Manager season notebook for a word or phrase (case ignored): each matching " +
                 "line with its note and line number, at most 60. Use it to find what was noted about an opponent, a " +
                 "player or a plan, e.g. 'Cardiff Draconians', 'Walby', 'counter'.")]
    public static string SearchNotes(
        SeasonNotebook notebook,
        [Description("The text to look for.")] string text,
        [Description("A folder of the vault to search in; left out, the whole vault.")] string? folder = null)
    {
        return Run(() => notebook.Search(text, folder));
    }

    [McpServerTool(Name = "write_note")]
    [Description("Write a note in the user's Football Manager season notebook (an Obsidian vault on their computer), " +
                 "making its folders. 'append' (the default) adds the text at the note's end, the right way to add to " +
                 "a log, a match note or an opponent's record; 'replace' rewrites the whole note, only for one that is " +
                 "kept current (Club.md, a plan), and only after reading it, keeping what the user wrote. Write facts " +
                 "and lessons with their evidence and date, briefly; not whole reports. Tell the user what was written " +
                 "and where. " + Layout)]
    public static string WriteNote(
        SeasonNotebook notebook,
        [Description("The note's path in the vault, e.g. 'Caersws/2026-27/Season.md' (.md is added when left out).")]
        string path,
        [Description("The Markdown text to write.")] string content,
        [Description("'append' (default) or 'replace'.")] string mode = "append")
    {
        return Run(() =>
        {
            var append = mode?.Trim().ToLowerInvariant() switch
            {
                null or "" or "append" => true,
                "replace" => false,
                _ => throw new ArgumentException($"Unknown mode '{mode}': use 'append' or 'replace'.")
            };

            return new { written = notebook.Write(path, content, append), mode = append ? "append" : "replace" };
        });
    }

    private static string Run<T>(Func<T> read)
    {
        try
        {
            return JsonSerializer.Serialize(read(), Json);
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or UnauthorizedAccessException)
        {
            return JsonSerializer.Serialize(new { error = exception.Message }, Json);
        }
    }
}
