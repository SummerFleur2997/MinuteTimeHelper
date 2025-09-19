using JetBrains.Annotations;
using StardewModdingAPI;

namespace MinuteTimeHelper;

[UsedImplicitly]
internal class ModEntry : Mod
{
    private readonly TimeApi _timeApi = new();

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.SaveLoaded += _timeApi.Load;
        helper.Events.GameLoop.UpdateTicking += _timeApi.Update;
        helper.Events.GameLoop.TimeChanged += _timeApi.Sync;
    }

    public override TimeApi GetApi()
    {
        return _timeApi;
    }
}
