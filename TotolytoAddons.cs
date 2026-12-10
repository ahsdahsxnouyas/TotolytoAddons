using System.Collections.Generic;
using Lotus.Addons;
using Lotus.GameModes.Normal.Standard;
using Lotus.Roles;
using TotolytoAddons.Roles;
using TotolytoAddons.Version;

namespace TotolytoAddons;

public class TotolytoAddons : LotusAddon
{
    public override void Initialize()
    {
        List<CustomRole> allRoles = new() { new HatsuneMiku(), new Totolyto(), new Yuri(), new Larper(), new Cobrador() };
        ExportCustomRoles(allRoles, typeof(NormalStandardGameMode));
    }

    public override string Name { get; } = "Totolyto Addons";

    public override VentLib.Version.Version Version { get; } = new TotolytoAddonsVersion();
}
