using System;
using System.Collections.Generic;

namespace MinuteTimeHelper;

public interface ITimeAPI
{
    public ulong Time { get; }
    public List<Action<ulong>> OnLoad { get; }
    public List<Action<ulong>> OnUpdate { get; }
    public List<Action<ulong, long>> OnSync { get; }
}