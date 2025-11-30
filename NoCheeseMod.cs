using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Servers;

namespace DrakiaXYZ.NoCheese;

public record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "xyz.drakia.nocheese";
    public override string Name { get; init; } = "No Cheese";
    public override string Author { get; init; } = "DrakiaXYZ";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("2.0.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; }
    public override string License { get; init; } = "MIT";
}

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader)]
public class EditConfigs(
    ConfigServer configServer
) : IOnLoad
{
    public Task OnLoad()
    {
        // This is built in to SPT now, just toggle it on
        configServer.GetConfig<LostOnDeathConfig>().WipeOnRaidStart = true;
        return Task.CompletedTask;
    }
}
