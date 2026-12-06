using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class ScoutingTools
{
    [McpServerTool(Name = "get_scouting")]
    [Description("The user's recruitment set-up: the scouting centre's counts, the shortlists " +
                 "(get_scouted_players reads the one the shortlist screen shows), the scouting budget (in " +
                 "pounds) spent and left, the scouts with their judging ability and potential, and every " +
                 "recruitment focus with its id (for get_scouted_players), criteria, players and the scouts' " +
                 "comment. A focus marked showsRemovedFocus still shows a removed focus's details until the game " +
                 "refreshes its list.")]
    public static async Task<string> GetScouting(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/scouting");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_scouted_players")]
    [Description("Players from one of the user's scouting lists as the club's scouting knows them (ranges where " +
                 "knowledge is partial), best graded first: the recommendations by default, the shortlist, a " +
                 "focus's players, or the game's player search results (set with run_player_search or in the " +
                 "game; then also the search's filters and total found). Each with FM id, age, club, positions, " +
                 "the scouts' best role keys, grade (0-12) and verdict, ability and potential stars, knowledge " +
                 "level, value, wage, and the game's status icons (FutureTransfer, TransferListed, Wanted...).")]
    public static async Task<string> GetScoutedPlayers(
        IHttpClientFactory httpFactory,
        [Description("Which list: 'recommendations' (the scouting centre's, across every focus), 'shortlist' (the " +
                     "user's shortlist), 'focus' (one recruitment focus's players; needs focusId) or 'search' (the game's " +
                     "player search results, in the search screen's order; often hundreds of players, mostly unscouted).")]
        string source = "recommendations",
        [Description("The recruitment focus's id, from get_scouting. Only with source 'focus'.")]
        int? focusId = null,
        [Description("For a focus: 'recommended' (the players its scouts recommend), 'current' (players its scouts " +
                     "have found and are still assessing) or 'nearMiss' (players that narrowly missed its criteria).")]
        string pool = "recommended",
        [Description("Each player's visible attributes (1-20; a range means scouting is incomplete). About 1.5 " +
                     "KB more per player.")]
        bool includeAttributes = false,
        [Description("Hidden data (personality attributes, current/potential ability). FM hides these on " +
                     "purpose: you MUST get the user's explicit agreement before setting this. Without FM's " +
                     "In-Game Editor they come back null with hiddenDataMasked.")]
        bool includeHidden = false,
        [Description("Each player's latest scout report: the scout's view, pros and cons, likely fee and wage, " +
                     "interest in a transfer or loan.")]
        bool includeReport = false,
        [Description("At most this many players (1-200). The search reads 50 by default (about a second per 30); " +
                     "other lists come whole.")]
        int? limit = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"source={Uri.EscapeDataString(source)}" +
                    (focusId is { } id ? $"&focusId={id}" : string.Empty) +
                    $"&pool={Uri.EscapeDataString(pool)}" +
                    $"&includeAttributes={includeAttributes.ToString().ToLowerInvariant()}" +
                    $"&includeHidden={includeHidden.ToString().ToLowerInvariant()}" +
                    $"&includeReport={includeReport.ToString().ToLowerInvariant()}" +
                    (limit is { } max ? $"&limit={max}" : string.Empty);

        var response = await http.GetAsync($"/api/v1/scouting/players?{query}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "run_player_search")]
    [Description("Set and run the game's player search (the whole database). It replaces the rules and quick " +
                 "filters on the user's search screen: anything not given is switched off, conditions added in " +
                 "the game's filter editor included; interest only changes when given. The dry run returns what " +
                 "the search holds now (before) and the plan: tell the user what it held. Applied, it returns " +
                 "the search as the game holds it and total found (at most 10000). Read the players with " +
                 "get_scouted_players, source 'search'.")]
    public static async Task<string> RunPlayerSearch(
        IHttpClientFactory httpFactory,
        [Description("One-click filters to switch on: TransferListed, ListedForLoan, OutOfContract (free agents), " +
                     "ContractExpiring (at a club, contract running out), HomeGrown, Unhappy, TwoFooted, Goalkeepers, " +
                     "Defenders, Midfielders, Attackers, HighKnowledge (players the club's scouting knows well), " +
                     "NoWorkPermitNeeded.")]
        List<string>? quickFilters = null,
        [Description("The youngest age, 15 to 45.")]
        int? minAge = null,
        [Description("The oldest age, 15 to 45.")]
        int? maxAge = null,
        [Description("Positions he must play, any of them: GK, DR, DC, DL, WBR, WBL, DM, MR, MC, ML, AMR, AMC, AML, ST. " +
                     "Leave out for any position.")]
        List<string>? positions = null,
        [Description("How well he must play them: Natural (the default) or Accomplished, Competent, each with the " +
                     "levels above it; Able (can play there at all) or Unable.")]
        string? positionFamiliarity = null,
        [Description("The scouts' grade he needs at least: A+, A, A-, B+, B, B-, C+, C, C-, D, E or F. Only players " +
                     "the club's scouts have graded pass.")]
        string? minScoutingGrade = null,
        [Description("Which move his interest is judged for: TransferOrLoan, TransferOnly, LoanOnly, or NotConsidered " +
                     "(interest left out). Unchanged when left out.")]
        string? interestType = null,
        [Description("How interested he must at least be in it: Interested, SlightInterest (can be persuaded) or " +
                     "Doubtful. Unchanged when left out.")]
        string? interestLevel = null,
        [Description("True runs the search, replacing the user's filters: only once they agree.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/scouting/search?apply={apply.ToString().ToLowerInvariant()}",
            new { quickFilters, minAge, maxAge, positions, positionFamiliarity, minScoutingGrade, interestType, interestLevel });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "create_recruitment_focus")]
    [Description("Create a recruitment focus (a standing brief the club's scouts work to; the game assigns the " +
                 "scouts), as the game's focus wizard does. The dry run checks every value against the game; " +
                 "unknown or ambiguous areas come back with the matching ones. get_scouting lists the existing " +
                 "focuses.")]
    public static async Task<string> CreateRecruitmentFocus(
        IHttpClientFactory httpFactory,
        [Description("The focus's name, as the user will see it in the game; it must differ from the club's other focuses.")]
        string name,
        [Description("Where to scout: competitions, nations, regions or continents by name (e.g. 'Spain', " +
                     "'Central Europe'). Where names repeat across kinds, prefix the kind ('nation:Spain', " +
                     "'region:Central Europe', 'continent:Europe', 'competition:Ligue 1') or add the group in " +
                     "brackets ('Premiership (Scotland)').")]
        List<string>? areas = null,
        [Description("Position codes to look for: GK, DR, DCR, DC, DCL, DL, WBR, DMR, DM, DML, WBL, MR, MCR, MC, MCL, " +
                     "ML, AMR, AMCR, AMC, AMCL, AML, STR, ST, STL. Leave out for any position.")]
        List<string>? positions = null,
        [Description("The youngest age to look at (15 or more); the game's default otherwise.")]
        int? minAge = null,
        [Description("The oldest age to look at; the game's default otherwise.")]
        int? maxAge = null,
        [Description("The current ability stars a player needs, from 1 (half a star) to 20 (five stars), relative to " +
                     "the user's squad; the game's default otherwise. Can't be above minPotentialStars.")]
        int? minAbilityStars = null,
        [Description("The potential ability stars a player needs, on the same scale; the game's default otherwise.")]
        int? minPotentialStars = null,
        [Description("True creates the focus: only once the user agrees.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/focuses?apply={apply.ToString().ToLowerInvariant()}",
            new { name, areas, positions, minAge, maxAge, minAbilityStars, minPotentialStars });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "remove_recruitment_focus")]
    [Description("Remove one of the club's recruitment focuses: its scouts stop working on it. The dry run names " +
                 "the focus.")]
    public static async Task<string> RemoveRecruitmentFocus(
        IHttpClientFactory httpFactory,
        [Description("The focus's id, from get_scouting.")]
        int focusId,
        [Description("True removes the focus: only once the user agrees.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.DeleteAsync($"/api/v1/scouting/focuses/{focusId}?apply={apply.ToString().ToLowerInvariant()}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "scout_player")]
    [Description("Send a scout (or another staff member the game offers) to watch a player, through his menu in " +
                 "the game. He must be in one of the user's scouting lists (get_scouted_players) or found with " +
                 "search_database. The dry run gives the menu entry, the scouting budget and the game's " +
                 "confirmation message (scouting costs travel and expenses as the scout works): show the user " +
                 "both. Applying is refused when the message is a warning (confirmationIsWarning). An unknown " +
                 "scout name returns everyone offered.")]
    public static async Task<string> ScoutPlayer(
        IHttpClientFactory httpFactory,
        [Description("The player's FM id, from get_scouted_players or search_database.")]
        int playerId,
        [Description("Who should watch him: a scout's name as get_scouting lists it (the start of it is enough). The " +
                     "game also offers the director of football and some coaches. Leave out for " +
                     "any scout.")]
        string? scout = null,
        [Description("How long: UntilFullKnowledge (the default), OneWeek, TwoWeeks, OneMonth, TwoMonths, ThreeMonths, " +
                     "OneMatch, TwoMatches, ThreeMatches or FourMatches.")]
        string duration = "UntilFullKnowledge",
        [Description("True sends the scout: only once the user agrees.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/players/{playerId}/scout?apply={apply.ToString().ToLowerInvariant()}",
            new { scout, duration });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "scout_team")]
    [Description("Send scouts to watch every player of a team, one assignment each as scout_player does (team id " +
                 "from get_team, get_matches or search_database). Players already being scouted, or that the " +
                 "game won't offer or warns against, are skipped with the reason. The dry run lists the players, " +
                 "the menu entry, the budget and the game's cost message: show the user the count, budget and " +
                 "message. Apply with expectedPlayers set to the dry run's count (nothing is sent if the plan " +
                 "changed); it stops at the first refusal, keeping those sent. About a second per player. Not " +
                 "the game's pre-match team report.")]
    public static async Task<string> ScoutTeam(
        IHttpClientFactory httpFactory,
        [Description("The team's FM id: from get_team, get_matches or search_database.")]
        int teamId,
        [Description("Who should watch them: a scout's name as get_scouting lists it (the start of it is enough). " +
                     "Leave out for any scout.")]
        string? scout = null,
        [Description("How long: UntilFullKnowledge (the default), OneWeek, TwoWeeks, OneMonth, TwoMonths, ThreeMonths, " +
                     "OneMatch, TwoMatches, ThreeMatches or FourMatches.")]
        string duration = "UntilFullKnowledge",
        [Description("True sends the scouts: only once the user agrees.")]
        bool apply = false,
        [Description("Needed with apply=true: the number of players the dry run listed (its count), as the user agreed to it.")]
        int? expectedPlayers = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/teams/{teamId}/scout?apply={apply.ToString().ToLowerInvariant()}",
            new { scout, duration, expectedPlayers });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "shortlist_player")]
    [Description("Add a player to one of the user's shortlists, or take him off, through his menu in the game. " +
                 "He must be in a scouting list (get_scouted_players) or found by search_database or " +
                 "get_competition_stats. Name the shortlist once the user has several (get_scouting lists them).")]
    public static async Task<string> ShortlistPlayer(
        IHttpClientFactory httpFactory,
        [Description("The player's FM id, from get_scouted_players, search_database or get_competition_stats.")]
        int playerId,
        [Description("When adding, the shortlist's name as get_scouting lists it (the default one's is the game's label " +
                     "for it, e.g. '(Par défaut)'). Needed once the user has several.")]
        string? shortlist = null,
        [Description("True to take him off the shortlist instead of adding him.")]
        bool remove = false,
        [Description("When adding, how long he stays: Indefinitely (the default), OneMonth, ThreeMonths, SixMonths or OneYear.")]
        string duration = "Indefinitely",
        [Description("True changes the shortlist: only once the user agrees.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var path = $"/api/v1/scouting/players/{playerId}/shortlist?apply={apply.ToString().ToLowerInvariant()}";

        var response = remove
            ? await http.DeleteAsync(path)
            : await http.PostAsJsonAsync(path, new { shortlist, duration });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "create_shortlist")]
    [Description("Make a new shortlist by name, as the game's 'new shortlist' dialog does, for shortlist_player " +
                 "to add to. The game only makes it while its shortlist screen is open: ask the user to open it " +
                 "first. Renaming, deleting and switching lists aren't covered.")]
    public static async Task<string> CreateShortlist(
        IHttpClientFactory httpFactory,
        [Description("The new shortlist's name.")]
        string name,
        [Description("True makes the shortlist: only once the user agrees.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/shortlists?apply={apply.ToString().ToLowerInvariant()}",
            new { name });

        return await response.ReadContentOrError();
    }
}
