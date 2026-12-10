using System.Collections.Generic;
using Lotus.Addons;
using Lotus.GameModes;
using Lotus.GameModes.Normal.Standard;
using Lotus.Roles;
using TotolytoAddons.Gamemodes.ReceitaFederal;
using TotolytoAddons.Gamemodes.ReceitaFederal.Options;
using TotolytoAddons.Roles;
using TotolytoAddons.Subroles;
using TotolytoAddons.Version;

namespace TotolytoAddons;

public class TotolytoAddons : LotusAddon
{
    public override void Initialize()
    {
        List<CustomRole> allRoles = new()
        {
            new HatsuneMiku(), new Totolyto(), new Yuri(), new Larper(), new Cobrador(),
            // Subroles
            new Burro(), new FaDaMiku(), new Caloteiro()
        };
        ExportCustomRoles(allRoles, typeof(NormalStandardGameMode));

        // Modo Receita Federal
        ExportGameModes(new List<IGameMode> { new ReceitaFederalGamemode() });
        _ = new ReceitaOptionHolder();
    }

    public override string Name { get; } = "Totolyto Addons";

    public override VentLib.Version.Version Version { get; } = new TotolytoAddonsVersion();
}
