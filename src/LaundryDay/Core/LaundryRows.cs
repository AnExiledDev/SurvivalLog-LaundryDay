using System;
using System.Linq;

namespace LaundryDay.Core;

/// <summary>What the game's tables say about doing laundry: the Morale it gives, how often a day it can be done, and
/// the changes the button lists ("Morale:+10;Stamina:-5").</summary>
public readonly record struct LaundryValues(int Morale, int TimesPerDay, string Preview);

/// <summary>The table rows behind the Do Laundry button, and the values the settings put in them.</summary>
public static class LaundryRows
{
    /// <summary>The Do Laundry button (Config_FurnitureFunc). Every washing machine uses it, so one row covers them all.</summary>
    public const int Button = 80015;

    /// <summary>What finishing the laundry does (Config_Effect). Only the laundry action uses it.</summary>
    public const int Effect = 9072;

    private const string MoraleName = "Morale:";

    /// <summary>
    /// The values for the settings. With no Morale to give, laundry goes back to <paramref name="game"/>, limit
    /// included: a daily limit on laundry that gives nothing would only take something away.
    /// </summary>
    public static LaundryValues For(LaundryValues game, int morale, int timesPerDay)
    {
        if (morale <= 0) return game;

        return new LaundryValues(morale, Math.Max(0, timesPerDay), PreviewWith(game.Preview, morale));
    }

    private static string PreviewWith(string preview, int morale)
    {
        var others = preview.Split(';', StringSplitOptions.RemoveEmptyEntries).Where(change => !change.StartsWith(MoraleName, StringComparison.Ordinal));

        return string.Join(";", others.Prepend($"{MoraleName}+{morale}"));
    }
}
