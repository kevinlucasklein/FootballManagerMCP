using System.Globalization;
using System.Text;

namespace McpServer.Notebook;

/// <summary>
/// The season notebook: an Obsidian vault of Markdown notes on the user's computer, where what's learned about the
/// club, its matches, opponents and players is kept between chats. Every path is relative to the vault and stays in it:
/// notes only (.md), never Obsidian's own settings or other hidden folders.
/// </summary>
public sealed class SeasonNotebook(string root)
{
    public const string HomeNote = "Home.md";
    private const int MaxReadChars = 100_000;
    private const int MaxListed = 500;
    private const int MaxMatches = 60;
    private const int MaxLineChars = 240;

    private static readonly string HomeText =
        """
        # FM Notebook

        The season notebook of my Football Manager saves, kept by Claude through the football-manager MCP tools and
        read at the start of each chat. Edit anything: Claude reads it as it is.

        - `Career.md`: my career as a manager, in snapshots: reputation, the job market, how it grows.
        - `<Club>/Manager.md`: how we work together: the tone I like, what I care about, running jokes.
        - `<Club>/Club.md`: the standing picture of the club: the board's expectations, what works, key players.
        - `<Club>/<Season>/Season.md`: the story so far, the season's aims, the plan and its lessons, newest last.
        - `<Club>/<Season>/Matches/`: one note per match: the plan, touchline notes, key moments, heroes and the review.
        - `<Club>/<Season>/Recruitment.md`: targets scouted, shortlisted, signed or turned down, and why.
        - `<Club>/Opponents/`: one note per opponent: how they play and what worked against them.
        - `<Club>/Players/`: notes on players worth following.
        """;

    public string Root { get; } = Path.GetFullPath(root);

    /// <summary>The notes under a folder of the vault (all of it by default), newest first.</summary>
    public IReadOnlyList<NoteInfo> List(string? folder = null)
    {
        var directory = string.IsNullOrWhiteSpace(folder) ? Root : ResolveFolder(folder);

        if (!Directory.Exists(directory))
        {
            return [];
        }

        return Notes(directory)
            .Select(path => new FileInfo(path))
            .OrderByDescending(file => file.LastWriteTimeUtc)
            .Take(MaxListed)
            .Select(file => new NoteInfo(Relative(file.FullName),
                file.LastWriteTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), file.Length))
            .ToList();
    }

    /// <summary>A note's text, or null when there's no such note. Very long notes are cut, and say so.</summary>
    public string? Read(string path)
    {
        var file = ResolveNote(path);

        if (!File.Exists(file))
        {
            return null;
        }

        var text = File.ReadAllText(file, Encoding.UTF8);
        return text.Length <= MaxReadChars
            ? text
            : text[..MaxReadChars] + $"\n\n[Cut at {MaxReadChars} characters of {text.Length}.]";
    }

    /// <summary>The lines of the notes (under a folder, all by default) that contain the text, case ignored.</summary>
    public IReadOnlyList<NoteMatch> Search(string text, string? folder = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Give the text to look for.");
        }

        var directory = string.IsNullOrWhiteSpace(folder) ? Root : ResolveFolder(folder);
        var matches = new List<NoteMatch>();

        if (!Directory.Exists(directory))
        {
            return matches;
        }

        foreach (var file in Notes(directory).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            var lines = File.ReadAllLines(file, Encoding.UTF8);

            for (var index = 0; index < lines.Length && matches.Count < MaxMatches; index++)
            {
                if (lines[index].Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    var line = lines[index].Trim();
                    matches.Add(new NoteMatch(Relative(file), index + 1, line.Length <= MaxLineChars ? line : line[..MaxLineChars] + "…"));
                }
            }

            if (matches.Count >= MaxMatches)
            {
                break;
            }
        }

        return matches;
    }

    /// <summary>
    /// Writes a note, making its folders: replaces it, or appends to its end (a new note either way when there's none).
    /// The vault gets its Home note the first time anything is written. Returns the note's path in the vault.
    /// </summary>
    public string Write(string path, string content, bool append)
    {
        if (content is null)
        {
            throw new ArgumentException("Give the note's text.");
        }

        var file = ResolveNote(path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);

        var home = Path.Combine(Root, HomeNote);
        if (!File.Exists(home) && !string.Equals(file, home, StringComparison.OrdinalIgnoreCase))
        {
            File.WriteAllText(home, HomeText.ReplaceLineEndings("\n") + "\n", new UTF8Encoding(false));
        }

        var text = content.ReplaceLineEndings("\n");

        if (append && File.Exists(file))
        {
            var existing = File.ReadAllText(file, Encoding.UTF8);
            var separator = existing.Length == 0 ? "" : existing.EndsWith("\n\n", StringComparison.Ordinal) ? ""
                : existing.EndsWith('\n') ? "\n" : "\n\n";
            File.AppendAllText(file, separator + text.TrimEnd('\n') + "\n", new UTF8Encoding(false));
        }
        else
        {
            File.WriteAllText(file, text.TrimEnd('\n') + "\n", new UTF8Encoding(false));
        }

        return Relative(file);
    }

    /// <summary>A note's full path in the vault: relative, inside it, .md (added when left out), no hidden folders.</summary>
    public string ResolveNote(string path)
    {
        var relative = Clean(path);

        if (!relative.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
        {
            relative += ".md";
        }

        return Inside(relative);
    }

    private string ResolveFolder(string folder)
    {
        return Inside(Clean(folder));
    }

    private static string Clean(string? path)
    {
        var given = (path ?? string.Empty).Trim().Replace('\\', '/');
        var relative = given.TrimEnd('/');

        if (relative.Length == 0)
        {
            throw new ArgumentException("Give a path in the notebook, e.g. \"Caersws/Club.md\".");
        }

        if (given.StartsWith('/') || Path.IsPathRooted(relative) || relative.Contains(':'))
        {
            throw new ArgumentException($"'{path}' isn't a path in the notebook: give it relative to the vault, e.g. \"Caersws/Club.md\".");
        }

        var segments = relative.Split('/');

        foreach (var segment in segments)
        {
            if (segment.Length == 0 || segment == "." || segment == ".." || segment.StartsWith('.'))
            {
                throw new ArgumentException($"'{path}' can't be used: no empty, '..' or hidden (.name) parts.");
            }

            if (segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || segment.IndexOfAny(['*', '?', '"', '<', '>', '|', '#', '^', '[', ']']) >= 0)
            {
                throw new ArgumentException($"'{segment}' has characters a note's name can't have (\\ / : * ? \" < > | # ^ [ ]).");
            }
        }

        return string.Join(Path.DirectorySeparatorChar, segments);
    }

    private string Inside(string relative)
    {
        var full = Path.GetFullPath(Path.Combine(Root, relative));
        var root = Root.EndsWith(Path.DirectorySeparatorChar) ? Root : Root + Path.DirectorySeparatorChar;

        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"'{relative}' is outside the notebook.");
        }

        return full;
    }

    // Notes only, leaving out hidden folders such as Obsidian's .obsidian and .trash.
    private IEnumerable<string> Notes(string directory)
    {
        return Directory.EnumerateFiles(directory, "*.md", SearchOption.AllDirectories)
            .Where(path => !Relative(path).Split('/').Any(segment => segment.StartsWith('.')));
    }

    private string Relative(string full)
    {
        return Path.GetRelativePath(Root, full).Replace('\\', '/');
    }
}

public sealed record NoteInfo(string Path, string Modified, long Bytes);

public sealed record NoteMatch(string Path, int Line, string Text);
