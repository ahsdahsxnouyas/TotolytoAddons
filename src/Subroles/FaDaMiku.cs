using System.Linq;
using Lotus.API.Odyssey;
using Lotus.API.Player;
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

namespace TotolytoAddons.Subroles;

// Fã da Miku (subrole)
// Enquanto está perto de uma Hatsune Miku viva, o fã não pode ser morto (a Miku protege os fãs).
[Localized($"Roles.{nameof(FaDaMiku)}")]
public class FaDaMiku : Subrole
{
    private float protectionRange;

    public FaDaMiku()
    {
        OverridenRoleName = "Fã da Miku";
    }

    public override string Identifier() => "♪";

    private bool IsNearMiku() => Players.GetAlivePlayers()
        .Where(p => p.PlayerId != MyPlayer.PlayerId && p.PrimaryRole() is HatsuneMiku)
        .Any(p => Vector2.Distance(p.GetTruePosition(), MyPlayer.GetTruePosition()) <= protectionRange);

    [RoleAction(LotusActionType.Interaction)]
    private void MikuProtects(PlayerControl actor, Interaction interaction, ActionHandle handle)
    {
        if (Game.State is not GameState.Roaming) return;
        if (interaction.Intent is not (IHostileIntent or IFatalIntent)) return;
        if (!IsNearMiku()) return;
        handle.Cancel();
        RoleUtils.ShowGuardianShield(MyPlayer);
    }

    // Só faz sentido em quem não é a própria Miku.
    public override bool IsAssignableTo(PlayerControl player)
    {
        if (player.PrimaryRole() is HatsuneMiku) return false;
        return base.IsAssignableTo(player);
    }

    protected override GameOptionBuilder RegisterOptions(GameOptionBuilder optionStream) =>
        base.RegisterOptions(optionStream)
            .SubOption(sub => sub.Name("Protection Range")
                .AddFloatRange(0.5f, 5f, 0.25f, 6)
                .BindFloat(f => protectionRange = f)
                .Build());

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            .RoleColor(new Color(0.22f, 0.77f, 0.73f));
}
