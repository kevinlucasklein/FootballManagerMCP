using McpServer.Notebook;

namespace FootballManager.Tests;

public sealed class SeasonNotebookTests : IDisposable
{
    private readonly string _vault = Path.Combine(Path.GetTempPath(), "fm-notebook-tests", Guid.NewGuid().ToString("N"));
    private readonly SeasonNotebook _notebook;

    public SeasonNotebookTests()
    {
        _notebook = new SeasonNotebook(_vault);
    }

    public void Dispose()
    {
        if (Directory.Exists(_vault))
        {
            Directory.Delete(_vault, recursive: true);
        }
    }

    [Fact]
    public void A_note_is_written_in_its_folders_and_read_back()
    {
        var written = _notebook.Write("Caersws/2026-27/Season", "# 2026-27\n\nWin the league.", append: false);

        Assert.Equal("Caersws/2026-27/Season.md", written);
        Assert.Equal("# 2026-27\n\nWin the league.\n", _notebook.Read("Caersws/2026-27/Season.md"));
    }

    [Fact]
    public void Appending_adds_a_paragraph_at_the_end()
    {
        _notebook.Write("Caersws/Opponents/Cardiff Draconians.md", "# Cardiff Draconians", append: true);
        _notebook.Write("Caersws/Opponents/Cardiff Draconians.md", "- 2027-01-10: 4-1-2-2-1, pressed hard (PPDA 11).", append: true);

        Assert.Equal("# Cardiff Draconians\n\n- 2027-01-10: 4-1-2-2-1, pressed hard (PPDA 11).\n",
            _notebook.Read("Caersws/Opponents/Cardiff Draconians"));
    }

    [Fact]
    public void The_first_write_leaves_a_home_note_explaining_the_layout()
    {
        _notebook.Write("Caersws/Club.md", "# Caersws", append: false);

        Assert.Contains("Club.md", _notebook.Read(SeasonNotebook.HomeNote));
        Assert.Equal(["Caersws/Club.md", "Home.md"], _notebook.List().Select(note => note.Path).Order());
    }

    [Fact]
    public void A_missing_note_reads_as_none_and_an_empty_vault_lists_nothing()
    {
        Assert.Null(_notebook.Read("Caersws/Club.md"));
        Assert.Empty(_notebook.List());
        Assert.Empty(_notebook.Search("Walby"));
    }

    [Fact]
    public void Search_finds_lines_case_ignored_with_their_note_and_line()
    {
        _notebook.Write("Caersws/2026-27/Season.md", "# Lessons\n\n- Walby tires by 60': sub him early.", append: false);

        var match = Assert.Single(_notebook.Search("walby"));

        Assert.Equal(new NoteMatch("Caersws/2026-27/Season.md", 3, "- Walby tires by 60': sub him early."), match);
    }

    [Theory]
    [InlineData("../outside.md")]
    [InlineData("Caersws/../../outside.md")]
    [InlineData("C:/Windows/win.ini")]
    [InlineData("/etc/passwd")]
    [InlineData(".obsidian/app.json")]
    [InlineData("Caersws/.trash/old.md")]
    [InlineData("Caersws/Who? Them.md")]
    [InlineData("")]
    public void Paths_stay_inside_the_vault_and_out_of_hidden_folders(string path)
    {
        Assert.Throws<ArgumentException>(() => _notebook.Write(path, "x", append: false));
        Assert.False(Directory.Exists(_vault) && Directory.EnumerateFiles(_vault, "*", SearchOption.AllDirectories).Any());
    }

    [Fact]
    public void Obsidians_own_folders_are_left_out_of_lists_and_searches()
    {
        _notebook.Write("Caersws/Club.md", "# Caersws", append: false);
        Directory.CreateDirectory(Path.Combine(_vault, ".trash"));
        File.WriteAllText(Path.Combine(_vault, ".trash", "Old.md"), "Caersws");

        Assert.DoesNotContain(_notebook.List(), note => note.Path.StartsWith('.'));
        Assert.All(_notebook.Search("Caersws"), match => Assert.False(match.Path.StartsWith('.')));
    }
}
