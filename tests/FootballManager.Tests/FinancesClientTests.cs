using FootballManager.Infrastructure.Clients;
using FootballManager.Infrastructure.Dtos.Finances;

namespace FootballManager.Tests;

public class FinancesClientTests
{
    private static long? Same(long? amount) => amount;

    private static BridgeGraphPointDto Point(string month, long amount) => new() { GraphPointX = month, GraphPointY = amount };

    [Fact]
    public void The_history_graphs_join_by_month_oldest_first_with_the_net_of_each()
    {
        // Caersws's last two months, in pounds.
        var history = FinancesBridgeClient.MonthlyHistory(
            [Point("2027-08-01", 13512), Point("2027-07-01", 7383)],
            [Point("2027-07-01", 9484), Point("2027-08-01", 15164)],
            [Point("2027-08-01", 2250)],
            Same);

        Assert.Equal(["2027-07-01", "2027-08-01"], history.Select(month => month.Month));
        Assert.Equal(-2101, history[0].Net);
        Assert.Null(history[0].PlayerSalaries);
        Assert.Equal(2250, history[1].PlayerSalaries);
        Assert.Equal(-1652, history[1].Net);
    }

    [Fact]
    public void A_month_only_one_graph_knows_keeps_no_net()
    {
        var history = FinancesBridgeClient.MonthlyHistory(null, [Point("2026-06-01", 414)], null, Same);

        Assert.Equal(414, Assert.Single(history).Expenditure);
        Assert.Null(history[0].Net);
    }

    [Fact]
    public void The_season_forecasts_join_by_season_and_convert()
    {
        static BridgeProjectionsDto Forecast(long thisSeason, long nextSeason) => new()
        {
            ProjectionEndOfSeasonOne = new BridgeProjectionDto { ThisSeason = "2027/28", PropertyValue = thisSeason },
            ProjectionEndOfSeasonTwo = new BridgeProjectionDto { ThisSeason = "2028/29", PropertyValue = nextSeason }
        };

        var forecasts = FinancesBridgeClient.Forecasts(
            Forecast(160559, 168586), Forecast(124638, 131169), Forecast(72185, 72185), Forecast(35921, 37417),
            amount => amount * 2);

        Assert.Equal(["2027/28", "2028/29"], forecasts.Select(season => season.Season));
        Assert.Equal(321118, forecasts[0].Turnover);
        Assert.Equal(71842, forecasts[0].ProfitLoss);
        Assert.Equal(144370, forecasts[1].WageCosts);
    }
}
