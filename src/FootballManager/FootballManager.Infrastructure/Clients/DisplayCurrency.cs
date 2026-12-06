using System.Globalization;

namespace FootballManager.Infrastructure.Clients;

// The user's display currency, worked out from an amount the game writes in it beside the same amount in its own
// currency: its symbol, and the rate it converts at. The game reads no currency setting out, but writes every amount
// it shows through that rate.
internal readonly record struct DisplayCurrency(string Symbol, decimal Rate)
{
    // A written amount of at least this many units gives a rate exact to well under 0.1%.
    private const long MinimumPairAmount = 1000;

    /// <summary>
    /// From an amount as the game writes it in full ("$98,527", "98.527 €") and the same amount in its own currency;
    /// null when the text holds no whole amount or the pair is too small to be exact.
    /// </summary>
    public static DisplayCurrency? FromPair(string? written, decimal ownAmount)
    {
        if (string.IsNullOrWhiteSpace(written) || ownAmount < MinimumPairAmount)
        {
            return null;
        }

        // A full amount carries no decimals or "K"/"M": only digits and thousands separators besides the symbol.
        var digits = new string(written.Where(char.IsDigit).ToArray());
        var symbol = new string(written.Where(c => !char.IsDigit(c) && c is not (',' or '.' or ' ' or ' ' or '-')).ToArray());

        // A symbol ("$", "€", "kr", "CHF"), not text around the amount.
        if (digits.Length == 0 || symbol.Length > 4
            || !long.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var amount) || amount < MinimumPairAmount)
        {
            return null;
        }

        return new DisplayCurrency(symbol, decimal.Round(amount / ownAmount, 4));
    }

    public long Convert(long ownAmount) => (long)decimal.Round(ownAmount * Rate, MidpointRounding.AwayFromZero);
}
