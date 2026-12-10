using Lotus;
using UnityEngine;
using VentLib.Options.UI;

namespace TotolytoAddons.Gamemodes.ReceitaFederal.Options;

// Opções do modo Receita Federal (aparecem no lugar dos presets quando o modo está selecionado).
public class ReceitaOptionHolder
{
    public static int FiscalCount = 1;
    public static int StartingMoney = 5;
    public static int TaxAmount = 1;
    public static int MoneyPerTask = 1;
    public static float TaxCooldown = 15f;
    public static bool FiscaisCanVent = true;

    public ReceitaOptionHolder()
    {
        var tab = ReceitaFederalGamemode.ReceitaTab;

        tab.AddOption(new GameOptionTitleBuilder()
            .Title("Receita Federal")
            .Color(new Color(0.1f, 0.6f, 0.2f))
            .Build());

        tab.AddOption(new GameOptionBuilder()
            .KeyName("Fiscal Count", "Quantidade de Fiscais")
            .AddIntRange(1, ModConstants.MaxPlayers - 1, 1, 0)
            .BindInt(v => FiscalCount = v)
            .Build());

        tab.AddOption(new GameOptionBuilder()
            .KeyName("Starting Money", "Dinheiro Inicial")
            .AddIntRange(1, 20, 1, 4)
            .BindInt(v => StartingMoney = v)
            .Build());

        tab.AddOption(new GameOptionBuilder()
            .KeyName("Tax Amount", "Valor do Imposto")
            .AddIntRange(1, 10, 1, 0)
            .BindInt(v => TaxAmount = v)
            .Build());

        tab.AddOption(new GameOptionBuilder()
            .KeyName("Money Per Task", "Dinheiro por Task")
            .AddIntRange(0, 5, 1, 1)
            .BindInt(v => MoneyPerTask = v)
            .Build());

        tab.AddOption(new GameOptionBuilder()
            .KeyName("Tax Cooldown", "Cooldown da Cobrança")
            .AddFloatRange(2.5f, 60f, 2.5f, 5, "s")
            .BindFloat(v => TaxCooldown = v)
            .Build());

        tab.AddOption(new GameOptionBuilder()
            .KeyName("Fiscais Can Vent", "Fiscais Podem Usar Vent")
            .AddBoolean()
            .BindBool(v => FiscaisCanVent = v)
            .Build());
    }
}
