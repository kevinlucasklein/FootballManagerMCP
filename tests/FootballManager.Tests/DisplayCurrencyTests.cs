using FootballManager.Infrastructure.Clients;

namespace FootballManager.Tests;

public class DisplayCurrencyTests
{
    [Fact]
    public void The_rate_comes_from_an_amount_the_game_writes_beside_its_own()
    {
        // Caersws's payroll budget: 1,406 a week in pounds, "$98,527" a year on screen.
        var currency = DisplayCurrency.FromPair("$98,527", 1406m * 52);

        Assert.Equal("$", currency?.Symbol);
        Assert.Equal(1.3476m, currency?.Rate);
        Assert.Equal(-52077, currency?.Convert(-38644));
    }

    [Fact]
    public void A_symbol_after_the_amount_and_other_separators_are_read_too()
    {
        var currency = DisplayCurrency.FromPair("98.527 €", 73112m);

        Assert.Equal("€", currency?.Symbol);
        Assert.Equal(1.3476m, currency?.Rate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("$0")]
    [InlineData("$45K p/a")]
    public void No_rate_from_an_amount_that_isnt_written_in_full(string? written)
    {
        Assert.Null(DisplayCurrency.FromPair(written, 33540m));
    }

    [Fact]
    public void No_rate_from_a_pair_too_small_to_be_exact()
    {
        Assert.Null(DisplayCurrency.FromPair("$13", 10m));
    }
}
