using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;

namespace MinuteTimeHelper;

internal class TimeApi : ITimeAPI
{
    public ulong Time { get; private set; }
    public List<Action<ulong>> OnLoad { get; } = new();
    public List<Action<ulong>> OnUpdate { get; } = new();
    public List<Action<ulong, long>> OnSync { get; } = new();

    public void Load(object sender, SaveLoadedEventArgs e)
    {
        Time = Parse(Game1.timeOfDay);
        OnLoad.ForEach(action => action(Time));
    }

    public void Update(object sender, UpdateTickingEventArgs e)
    {
        if (!Context.IsWorldReady || !Game1.shouldTimePass() || !Game1.game1.IsActive) return;

        var interval = Game1.gameTimeInterval;
        var currentMs = interval / GetMsPerGameMinute();
        if ((long)Time % 10 >= currentMs) return;

        Time++;
        OnUpdate.ForEach(action => action(Time));
    }

    public void Sync(object sender, TimeChangedEventArgs e)
    {
        var syncTicks = Parse(Game1.timeOfDay);
        var delta = (long)syncTicks - (long)Time;

        Time = syncTicks;
        OnUpdate.ForEach(action => action(Time));
        OnSync.ForEach(action => action(syncTicks, delta));
    }

    private static ulong Parse(int time)
    {
        // 十分钟数
        var timescale = time % 100 / 10;
        // 小时数 -> 十分钟数
        var hours = time / 100 % 24;
        var hoursTimescale = hours * 6;
        // 已经进行的游戏天数累加得到的十分钟数
        var days = SDate.Now().DaysSinceStart - 1 + (hours < 6 ? 1 : 0);
        var daysTimescale = days * 24 * 6;

        // 乘 10 得到分钟数
        return (ulong)(timescale + hoursTimescale + daysTimescale) * 10L;
    }

    private static int GetMsPerGameMinute()
    {
        return Game1.realMilliSecondsPerGameMinute + (Game1.MasterPlayer.currentLocation == null 
            ? 0 : Game1.MasterPlayer.currentLocation.ExtraMillisecondsPerInGameMinute);
    }
}
