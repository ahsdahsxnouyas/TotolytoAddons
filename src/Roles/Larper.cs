using AmongUs.GameOptions;
using Lotus.API;
using Lotus.Chat;
using Lotus.Extensions;
using Lotus.GUI;
using Lotus.Options;
using Lotus.Roles;
using Lotus.Roles.Internals;
using Lotus.Roles.Internals.Attributes;
using Lotus.Roles.Internals.Enums;
using Lotus.Roles.Overrides;
using Lotus.Roles.RoleGroups.Vanilla;
using UnityEngine;
using VentLib.Localization.Attributes;
using VentLib.Options.UI;
using VentLib.Utilities;

namespace TotolytoAddons.Roles;

// Larper (Tripulante)
// Tem botão de kill... mas só faz a animação. Não mata ninguém. Super inútil kkk.
// Continua sendo tripulante normal (faz tasks, vota, ganha com a crew).
[Localized($"Roles.{nameof(Larper)}")]
public class Larper : Crewmate
{
    // Opções
    private float fakeKillCooldown;
    private bool targetGetsNotified;

    private int fakeKills;

    [UIComponent(UI.Counter)]
    private string FakeKillCounter() => fakeKills == 0 ? "" : RoleColor.Colorize($"🔪 {fakeKills} (de mentira)");

    [RoleAction(LotusActionType.Attack)]
    private void FakeKill(PlayerControl target, ActionHandle handle)
    {
        handle.Cancel();

        // Só a animação (o alvo "toma escudo") e o cooldown reseta. Ninguém morre.
        MyPlayer.RpcMark(target);
        fakeKills++;

        ChatHandler.Of($"Você \"matou\" {target.name}! ...só que não. Ninguém acredita em você kkk", RoleColor.Colorize(RoleName))
            .LeftAlign()
            .Send(MyPlayer);

        if (targetGetsNotified)
            ChatHandler.Of($"{MyPlayer.name} tentou te matar, mas é só um larper. Ignora. 🙄", RoleColor.Colorize(RoleName))
                .LeftAlign()
                .Send(target);
    }

    protected override GameOptionBuilder RegisterOptions(GameOptionBuilder optionStream) =>
        base.RegisterOptions(optionStream)
            .SubOption(sub => sub.Name("Fake Kill Cooldown")
                .AddFloatRange(2.5f, 60, 2.5f, 3, GeneralOptionTranslations.SecondsSuffix)
                .BindFloat(f => fakeKillCooldown = f)
                .Build())
            .SubOption(sub => sub.Name("Target Gets Notified")
                .AddBoolean()
                .BindBool(b => targetGetsNotified = b)
                .Build());

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            // Desync de impostor só pra ganhar o botão de kill. Pros outros ele continua tripulante.
            .DesyncRole(RoleTypes.Impostor)
            .OptionOverride(Override.ImpostorLightMod, () => AUSettings.CrewLightMod())
            .OptionOverride(Override.KillCooldown, () => fakeKillCooldown)
            .RoleAbilityFlags(RoleAbilityFlag.CannotVent | RoleAbilityFlag.CannotSabotage)
            .RoleColor(new Color(0.6f, 0.4f, 0.8f));
}
