using AmongUs.GameOptions;
using Lotus.Chat;
using Lotus.Extensions;
using Lotus.GUI;
using Lotus.GUI.Name;
using Lotus.Roles;
using Lotus.Roles.Interactions;
using Lotus.Roles.Internals;
using Lotus.Roles.Internals.Attributes;
using Lotus.Roles.Internals.Enums;
using Lotus.Roles.RoleGroups.NeutralKilling;
using TotolytoAddons.Gamemodes.ReceitaFederal;
using TotolytoAddons.Gamemodes.ReceitaFederal.Options;
using UnityEngine;
using VentLib.Localization.Attributes;
using VentLib.Utilities;

namespace TotolytoAddons.Roles.ReceitaFederal;

// Fiscal da Receita (modo Receita Federal)
// Usa o botão de kill pra cobrar imposto dos contribuintes. Quem fica com R$0 vai à FALÊNCIA (morre).
// NeutralKillingBase + desync de impostor, igual ao BombTag do addon de exemplo.
[Localized($"Roles.{nameof(Fiscal)}")]
public class Fiscal : NeutralKillingBase
{
    [UIComponent(UI.Counter)]
    private string CollectedCounter() => RoleColor.Colorize($"💰 Arrecadado: R${ReceitaBank.Get(MyPlayer.PlayerId)}");

    protected override void PostSetup()
    {
        KillCooldown = ReceitaOptionHolder.TaxCooldown;
    }

    [RoleAction(LotusActionType.Attack)]
    public override bool TryKill(PlayerControl target)
    {
        if (target.PrimaryRole() is not Contribuinte) return false;

        MyPlayer.RpcMark(target);

        int taken = ReceitaBank.Take(target.PlayerId, ReceitaOptionHolder.TaxAmount);
        ReceitaBank.Add(MyPlayer.PlayerId, taken);
        int left = ReceitaBank.Get(target.PlayerId);

        if (left <= 0)
        {
            ChatHandler.Of("Você foi à FALÊNCIA! 💀 A Receita levou tudo.", RoleColor.Colorize("Receita Federal"))
                .LeftAlign()
                .Send(target);
            MyPlayer.InteractWith(target, new UnblockedInteraction(new FatalIntent(), this));
            return false;
        }

        ChatHandler.Of($"A Receita te cobrou R${taken} de imposto! 💸 Sobrou R${left}.", RoleColor.Colorize("Receita Federal"))
            .LeftAlign()
            .Send(target);
        return false;
    }

    // Fiscal não reporta corpo (quem faliu ficou no chão).
    [RoleAction(LotusActionType.ReportBody)]
    private void NoReport(ActionHandle handle) => handle.Cancel();

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            .DesyncRole(RoleTypes.Impostor)
            .RoleFlags(RoleFlag.DontRegisterOptions | RoleFlag.CannotWinAlone)
            .RoleAbilityFlags(RoleAbilityFlag.CannotSabotage | RoleAbilityFlag.IsAbleToKill)
            .RoleColor(new Color(0.1f, 0.6f, 0.2f))
            .IntroSound(RoleTypes.Shapeshifter)
            .CanVent(ReceitaOptionHolder.FiscaisCanVent);
}
