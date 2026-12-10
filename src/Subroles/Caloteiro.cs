using Lotus.Chat;
using Lotus.Extensions;
using Lotus.Roles;
using Lotus.Roles.Interactions.Interfaces;
using Lotus.Roles.Internals;
using Lotus.Roles.Internals.Attributes;
using Lotus.Roles.Internals.Enums;
using Lotus.Roles.Subroles;
using TotolytoAddons.Roles;
using UnityEngine;
using VentLib.Localization.Attributes;
using VentLib.Options.UI;
using VentLib.Utilities;

namespace TotolytoAddons.Subroles;

// Caloteiro (subrole)
// Não paga imposto: a cobrança do IMPOSTOr falha nele. (Se o IMPOSTOr comprou a faca, aí é kill de verdade e não adianta.)
[Localized($"Roles.{nameof(Caloteiro)}")]
public class Caloteiro : Subrole
{
    public override string Identifier() => "$";

    [RoleAction(LotusActionType.Interaction)]
    private void DodgeTaxes(PlayerControl actor, Interaction interaction, ActionHandle handle)
    {
        if (actor.PrimaryRole() is not Cobrador) return;
        if (interaction.Intent is IFatalIntent) return;
        handle.Cancel();
        ChatHandler.Of($"{MyPlayer.name} é CALOTEIRO e não pagou o imposto! 🤑", RoleColor.Colorize(RoleName))
            .LeftAlign()
            .Send(actor);
    }

    protected override GameOptionBuilder RegisterOptions(GameOptionBuilder optionStream) =>
        base.RegisterOptions(optionStream);

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            .RoleColor(new Color(0.95f, 0.8f, 0.1f));
}
