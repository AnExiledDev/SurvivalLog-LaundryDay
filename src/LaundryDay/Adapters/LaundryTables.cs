using System;
using ExiledToolkit;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using LaundryDay.Core;

namespace LaundryDay.Adapters;

/// <summary>
/// Writes the Morale and the daily limit into the game's laundry rows. The game builds its tables once, when it starts,
/// and reads these rows each time the button is shown and each time the laundry is finished, so no hook is needed.
/// </summary>
internal sealed class LaundryTables
{
    private readonly Action<string> _log;
    private readonly Action<string> _logError;
    private LaundryValues? _game;
    private LaundryValues? _written;

    public LaundryTables(Action<string> log, Action<string> logError)
    {
        _log = log;
        _logError = logError;
    }

    /// <summary>False while the game has not loaded its tables yet, so the caller tries again.</summary>
    public bool TryWrite(int morale, int timesPerDay)
    {
        var config = GameSingleton.Existing<ConfigManager>();
        var buttons = config?._Config_FurnitureFunc_Dict;
        var effects = config?._Config_Effect_Dict;

        if (buttons == null || buttons.Count == 0 || effects == null || effects.Count == 0) return false;

        if (!buttons.TryGetValue(LaundryRows.Button, out var button) || button == null || !effects.TryGetValue(LaundryRows.Effect, out var effect) || effect == null)
        {
            _logError("could not find laundry in the game's tables, so it gives no Morale. The mod may need an update for this game version.");

            return true;
        }

        var game = _game ??= new LaundryValues((int)effect.ItemMoraleEnd, button.DailyMax, button.PreviewAttrDelta ?? "");
        var wanted = LaundryRows.For(game, morale, timesPerDay);

        if (wanted == (_written ?? game)) return true;

        effect.ItemMoraleEnd = wanted.Morale;
        button.DailyMax = wanted.TimesPerDay;
        button.PreviewAttrDelta = wanted.Preview;
        _written = wanted;

        Report(nameof(Config_Effect), LaundryRows.Effect, nameof(Config_Effect.ItemMoraleEnd), wanted.Morale, game.Morale);
        Report(nameof(Config_FurnitureFunc), LaundryRows.Button, nameof(Config_FurnitureFunc.DailyMax), wanted.TimesPerDay, game.TimesPerDay);
        Report(nameof(Config_FurnitureFunc), LaundryRows.Button, nameof(Config_FurnitureFunc.PreviewAttrDelta), wanted.Preview, game.Preview);

        if (wanted.TimesPerDay > 0) CountOnPlacedWashers();

        _log(wanted == game ? "laundry is back to normal" : $"laundry gives {wanted.Morale} Morale, {(wanted.TimesPerDay > 0 ? $"{wanted.TimesPerDay} time(s) a day" : "with no daily limit")}");

        return true;
    }

    /// <summary>
    /// Furniture only checks a daily limit its button had when the furniture was loaded (FurnitureFuncCDComponent.Initialize
    /// makes the entry). A washing machine that was already standing when the limit was turned on gets its entry here.
    /// The number in it does not matter: the game reads today's count from the save.
    /// </summary>
    private static void CountOnPlacedWashers()
    {
        var furnitures = GameSingleton.Existing<BattleLogicWorld>()?._AgentManager?.GetAllFurnitures();

        if (furnitures == null) return;

        var config = GameSingleton.Existing<ConfigManager>();

        for (var i = 0; i < furnitures.Count; i++)
        {
            var furniture = furnitures[i];

            if (furniture == null || furniture.IsDead) continue;
            if (config?.Get_Config_Furniture(furniture.AgentConfigId)?.FurnitureFunc?.Contains(LaundryRows.Button) != true) continue;

            var counts = AgentTools.GetAgentComponent<FurnitureFuncCDComponent>(furniture)?.DailyUsageDict;

            if (counts != null && !counts.ContainsKey(LaundryRows.Button)) counts[LaundryRows.Button] = 0;
        }
    }

    private static void Report<T>(string table, int id, string field, T written, T game) where T : notnull
    {
        if (written.Equals(game)) Claims.PutBack(Plugin.Guid, table, id, field);
        else Claims.Wrote(Plugin.Guid, table, id, field, written);
    }
}
