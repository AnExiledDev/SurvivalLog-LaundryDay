using System;
using ExiledToolkit.Kit;
using UnityEngine;

namespace LaundryDay.Adapters;

/// <summary>
/// Tries the write until the game has loaded its tables, which happens after the mod loads, then turns itself off so
/// Unity stops calling it. A setting change turns it on again.
/// </summary>
public sealed class LaundryTicker : MonoBehaviour
{
    private const double RetrySeconds = 2;

    internal static Func<bool> TryWrite = () => true;
    internal static Action<string> LogError = _ => { };
    private static LaundryTicker? _current;
    private double _nextTryAt;

    public LaundryTicker(IntPtr pointer) : base(pointer)
    {
        _current = this;
    }

    internal static void WriteAgain()
    {
        if (_current is not { } ticker) return;

        ticker._nextTryAt = 0;
        ticker.enabled = true;
    }

    private void Update()
    {
        if (Clock.Now < _nextTryAt) return;

        _nextTryAt = Clock.Now + RetrySeconds;

        try
        {
            if (TryWrite()) enabled = false;
        }
        catch (Exception ex)
        {
            enabled = false;
            LogError($"changing laundry failed: {ex}");
        }
    }
}
