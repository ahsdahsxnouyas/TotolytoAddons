using System.Collections.Generic;
using Lotus.API.Odyssey;
using Lotus.GameModes;
using Lotus.Roles;
using Lotus.Victory;
using TotolytoAddons.Gamemodes.ReceitaFederal.Options;
using TotolytoAddons.Gamemodes.ReceitaFederal.WinCons;
using VentLib.Options.UI.Tabs;
using VentLib.Utilities.Extensions;

namespace TotolytoAddons.Gamemodes.ReceitaFederal;

// Modo Receita Federal kkk
// Fiscais cobram imposto com o botão de kill. Contribuintes fazem tasks pra ganhar dinheiro.
// Quem fica com R$0 vai à falência e morre.
public class ReceitaFederalGamemode : GameMode
{
    public static readonly MainSettingTab ReceitaTab = new("RECEITA FEDERAL", "Configure o modo Receita Federal aqui!");
    private static readonly IEnumerable<GameOptionTab> NoTabs = new List<GameOptionTab>();

    public static ReceitaFederalGamemode Instance = null!;

    public override string Name { get; set; } = "Receita Federal";
    public override string Description { get; set; } =
        "Fiscais: usem o botão de kill pra cobrar imposto. Quem ficar com R$0 vai à falência!\n" +
        "Contribuintes: façam tasks pra ganhar dinheiro e votem pra expulsar os fiscais.";
    public override ReceitaRoleOperations RoleOperations { get; }
    public override ReceitaRoleManager RoleManager { get; }
    public override MatchData MatchData { get; set; }

    public ReceitaFederalGamemode() : base()
    {
        Instance = this;
        MatchData = new();
        RoleOperations = new(this);
        RoleManager = new();
    }

    public override void Setup()
    {
        MatchData = new MatchData();
        ReceitaBank.Reset();
    }

    public override void Activate()
    {
    }

    public override void Deactivate()
    {
    }

    public override IEnumerable<GameOptionTab> EnabledTabs() => NoTabs;

    public override MainSettingTab MainTab() => ReceitaTab;

    public override void Assign(PlayerControl player, CustomRole role, bool addAsMainRole = true, bool sendToClient = false) =>
        RoleOperations.Assign(role, player, addAsMainRole, sendToClient);

    public override void AssignRoles(List<PlayerControl> players)
    {
        ReceitaBank.Reset();
        List<PlayerControl> unassigned = new(players);

        int fiscaisLeft = ReceitaOptionHolder.FiscalCount;
        while (fiscaisLeft > 0 && unassigned.Count > 1) // sempre sobra pelo menos 1 contribuinte
        {
            PlayerControl fiscal = unassigned.PopRandom();
            fiscaisLeft--;
            ReceitaBank.Set(fiscal.PlayerId, 0);
            Assign(fiscal, RoleManager.RoleHolder.Static.Fiscal);
        }

        while (unassigned.Count > 0)
        {
            PlayerControl contribuinte = unassigned.PopRandom();
            ReceitaBank.Set(contribuinte.PlayerId, ReceitaOptionHolder.StartingMoney);
            Assign(contribuinte, RoleManager.RoleHolder.Static.Contribuinte);
        }

        // Precisa chamar o base DEPOIS de distribuir as roles.
        base.AssignRoles(players);
    }

    public override void SetupWinConditions(WinDelegate winDelegate)
    {
        winDelegate.AddWinCondition(new ReceitaWinCondition());
    }
}
