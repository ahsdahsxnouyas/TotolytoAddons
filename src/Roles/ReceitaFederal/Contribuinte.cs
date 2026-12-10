using Lotus.GUI;
using Lotus.GUI.Name;
using Lotus.Roles;
using Lotus.Roles.Internals.Attributes;
using Lotus.Roles.Internals.Enums;
using Lotus.Roles.RoleGroups.Vanilla;
using TotolytoAddons.Gamemodes.ReceitaFederal;
using TotolytoAddons.Gamemodes.ReceitaFederal.Options;
using UnityEngine;
using VentLib.Localization.Attributes;
using VentLib.Utilities;
using VentLib.Utilities.Optionals;

namespace TotolytoAddons.Roles.ReceitaFederal;

// Contribuinte (modo Receita Federal)
// Trabalha (faz tasks) pra ganhar dinheiro e fugir dos fiscais. Se ficar com R$0, vai à falência.
// Os contribuintes ganham terminando todas as tasks ou expulsando todos os fiscais na votação.
[Localized($"Roles.{nameof(Contribuinte)}")]
public class Contribuinte : Crewmate
{
    [UIComponent(UI.Counter)]
    private string MoneyCounter() => RoleColor.Colorize($"💰 R${ReceitaBank.Get(MyPlayer.PlayerId)}");

    [RoleAction(LotusActionType.TaskComplete, ActionFlag.WorksAfterDeath)]
    private void EarnMoney(Optional<NormalPlayerTask> task)
    {
        ReceitaBank.Add(MyPlayer.PlayerId, ReceitaOptionHolder.MoneyPerTask);
    }

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            .RoleFlags(RoleFlag.DontRegisterOptions)
            .RoleColor(new Color(0.55f, 0.75f, 1f));
}
