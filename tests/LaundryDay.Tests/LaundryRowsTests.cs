using LaundryDay.Core;
using Xunit;

namespace LaundryDay.Tests;

public class LaundryRowsTests
{
    private static readonly LaundryValues Game = new(Morale: 0, TimesPerDay: 0, Preview: "Stamina:-5");

    [Fact]
    public void The_defaults_match_what_cleaning_gives()
    {
        Assert.Equal(new LaundryValues(10, 1, "Morale:+10;Stamina:-5"), LaundryRows.For(Game, morale: 10, timesPerDay: 1));
    }

    [Fact]
    public void Zero_Morale_puts_laundry_back_with_no_daily_limit()
    {
        Assert.Equal(Game, LaundryRows.For(Game, morale: 0, timesPerDay: 1));
    }

    [Fact]
    public void Zero_times_a_day_keeps_the_Morale_and_drops_the_limit()
    {
        var values = LaundryRows.For(Game, morale: 5, timesPerDay: 0);

        Assert.Equal(5, values.Morale);
        Assert.Equal(0, values.TimesPerDay);
    }

    [Fact]
    public void A_negative_limit_in_the_file_means_no_limit()
    {
        Assert.Equal(0, LaundryRows.For(Game, morale: 5, timesPerDay: -3).TimesPerDay);
    }

    [Fact]
    public void The_button_shows_Morale_once_if_a_game_update_adds_its_own()
    {
        var updated = new LaundryValues(3, 1, "Morale:+3;Stamina:-5");

        Assert.Equal("Morale:+12;Stamina:-5", LaundryRows.For(updated, morale: 12, timesPerDay: 1).Preview);
    }

    [Fact]
    public void The_button_shows_only_Morale_when_the_game_lists_nothing()
    {
        Assert.Equal("Morale:+10", LaundryRows.For(Game with { Preview = "" }, morale: 10, timesPerDay: 1).Preview);
    }
}
