using McpServer;
using McpServer.Notebook;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();

builder.Services.AddTransient<ApiUnreachableHandler>();
builder.Services.AddHttpClient("FootballManagerApi", c =>
{
    c.BaseAddress = new Uri("http://localhost:5120");
    // A whole tactic written to the game, one write after another, takes up to a minute or two.
    c.Timeout = TimeSpan.FromMinutes(3);
}).AddHttpMessageHandler<ApiUnreachableHandler>();

// The season notebook: an Obsidian vault of the user's, set with Notebook__Path, else Documents\FM Notebook.
var notebookPath = builder.Configuration["Notebook:Path"];
builder.Services.AddSingleton(new SeasonNotebook(string.IsNullOrWhiteSpace(notebookPath)
    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FM Notebook")
    : notebookPath));

// Said once here rather than in every tool's description: each description is sent with every chat.
const string instructions =
    "The game tools read or act on the user's running Football Manager 27 save, live. Unless a tool says " +
    "otherwise: they fail with a 503 when the game isn't running or no save is loaded; names and labels are in " +
    "the game's display language, while keys (roles, settings, statuses) are its English identifiers; positions " +
    "are FM's English codes, with L/R for the side of a central line (DCL, MCR); stars and role ratings run 0-20 " +
    "(20 = five stars). Tools with an apply parameter are dry runs by default: show the user the plan and call " +
    "again with apply=true only once they agree; they're refused while a match is being played. Never set " +
    "includeHidden without the user's explicit agreement. The user plays the game: every change no tool makes " +
    "is theirs to make.";

builder.Services
    .AddMcpServer(options => options.ServerInstructions = instructions)
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
