using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using ExiledToolkit;
using LaundryDay.Adapters;

namespace LaundryDay;

[BepInPlugin(Guid, "Laundry Day", Version)]
[BepInDependency(ToolkitGuid, ">=0.25.0")]
public sealed class Plugin : BasePlugin
{
    internal const string Guid = "com.dev.survivallog.laundryday";
    private const string Version = "0.1.0";
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";

    public override void Load()
    {
        var morale = Config.Bind("Laundry", "Morale", 10,
            new ConfigDescription("How much Morale you get when you finish the laundry. The default is the same as cleaning gives. Set it to 0 to make laundry work like it does without the mod, with no daily limit.\n" +
            "洗完衣服后恢复多少心态。默认值和打扫卫生一样。设为 0 时，洗衣服和没装模组时一样，也没有每日次数限制。", new AcceptableValueRange<int>(0, 100)));
        var timesPerDay = Config.Bind("Laundry", "TimesPerDay", 1,
            new ConfigDescription("How many times a day you can do laundry. All your washing machines share the count, and it resets at midnight. Set it to 0 for no limit. You always have to wait 2 hours between loads.\n" +
            "每天可以洗几次衣服。所有洗衣机共用次数，午夜重置。设为 0 则不限次数。两次洗衣之间始终需要间隔 2 小时。", new AcceptableValueRange<int>(0, 12)));

        Log.LogInfo($"===== Laundry Day {Version} started");

        var tables = new LaundryTables(Log.LogInfo, Log.LogError);

        LaundryTicker.LogError = Log.LogError;
        LaundryTicker.TryWrite = () => tables.TryWrite(morale.Value, timesPerDay.Value);
        AddComponent<LaundryTicker>();
        LiveSettings.Watch(LaundryTicker.WriteAgain, morale, timesPerDay);
    }
}
