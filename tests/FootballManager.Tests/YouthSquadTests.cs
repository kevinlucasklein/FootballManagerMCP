using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Players;
using FootballManager.Domain.Tactics;
using FootballManager.Infrastructure.Clients;
using FootballManager.Infrastructure.Dtos;
using NSubstitute;

namespace FootballManager.Tests;

public class YouthSquadTests
{
    private static PlayerRoleRating Rated(string name, int stars, bool youth = false) =>
        new() { Name = name, Rating = new Rating(stars, stars), IsYouth = youth };

    [Fact]
    public async Task The_youth_teams_best_stay_beside_the_first_teams_however_they_compare()
    {
        // Caersws's centre forwards: the first team rates 13-17, the U19s' best 4.
        var game = Substitute.For<ITacticsGameClient>();
        game.GetRoleFitAsync(PitchPosition.ST, true, true, Arg.Any<CancellationToken>()).Returns(new RoleFit
        {
            Position = PitchPosition.ST,
            InPossession = true,
            Roles =
            [
                new RoleCandidates
                {
                    Role = "Centre Forward",
                    Players =
                    [
                        Rated("Daniel Freilich", 17), Rated("Joe Teall", 15), Rated("Tommy Rowlands", 14),
                        Rated("Jack Ward", 4, youth: true), Rated("Nicky Hicks-Humphreys", 3, youth: true), Rated("Tom Davies", 1, youth: true)
                    ]
                }
            ]
        });

        var fit = await new TacticsService(game).GetRoleFitAsync("ST", true, top: 2, includeYouth: true);

        Assert.Equal(["Daniel Freilich", "Joe Teall", "Jack Ward", "Nicky Hicks-Humphreys"],
            fit.Value.Roles[0].Players.Select(player => player.Name));
        Assert.Equal([false, false, true, true], fit.Value.Roles[0].Players.Select(player => player.IsYouth));
    }

    [Fact]
    public async Task A_club_without_a_youth_team_says_so()
    {
        var game = Substitute.For<ISquadGameClient>();
        game.GetSquadAsync(default!, default, default, default, SquadTeam.Youth, default, default).ReturnsForAnyArgs((Squad?)null);

        var result = await new SquadService(game).GetSquadAsync(team: SquadTeam.Youth);

        Assert.True(result.IsFailed);
        var error = Assert.IsType<ValidationError>(result.Errors[0]);
        Assert.Equal(["The club has no youth team."], error.ErrorMessages);
    }

    private static readonly BridgeClubTeamDto[] BigClub =
    [
        new() { Id = 1, Name = "Wrexham" }, new() { Id = 2, Name = "Wrexham U21s" },
        new() { Id = 3, Name = "Wrexham U18s" }, new() { Id = 4, Name = "Wrexham B" }, new() { Id = null, Name = "Broken" }
    ];

    [Fact]
    public void Every_team_but_the_one_managed_is_a_source_of_call_ups()
    {
        Assert.Equal(["Wrexham U21s", "Wrexham U18s", "Wrexham B"], ClubTeams.Others(BigClub, managedId: 1, null).Select(team => team.Name));
    }

    [Fact]
    public void A_name_picks_the_teams_that_contain_it()
    {
        Assert.Equal([(2, "Wrexham U21s")], ClubTeams.Others(BigClub, 1, " u21 "));
    }

    [Fact]
    public void A_club_with_only_its_first_team_has_none()
    {
        Assert.Empty(ClubTeams.Others([new BridgeClubTeamDto { Id = 1931, Name = "Caersws" }], 1931, null));
    }

    [Fact]
    public async Task A_youth_team_asked_for_by_name_that_isnt_there_says_so()
    {
        var game = Substitute.For<ISquadGameClient>();
        game.GetSquadAsync(default!, default, default, default, default, default, default).ReturnsForAnyArgs((Squad?)null);

        var result = await new SquadService(game).GetSquadAsync(team: SquadTeam.Youth, youthTeam: "U23");

        var error = Assert.IsType<ValidationError>(result.Errors[0]);
        Assert.Equal("youthTeam", error.PropertyName);
        Assert.Equal(["The club has no youth team called 'U23'."], error.ErrorMessages);
    }
}
