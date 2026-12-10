using System.Linq;
using Lotus.API.Player;
using Lotus.API.Vanilla.Meetings;
using Lotus.Chat;
using Lotus.Roles;
using Lotus.Roles.Internals;
using Lotus.Roles.Internals.Attributes;
using Lotus.Roles.Internals.Enums;
using Lotus.Roles.Subroles;
using UnityEngine;
using VentLib.Localization.Attributes;
using VentLib.Options.UI;
using VentLib.Utilities;
using VentLib.Utilities.Optionals;

namespace TotolytoAddons.Subroles;

// Burro (subrole)
// A versão "doença" do Totolyto: qualquer role pode ser burra e às vezes votar na pessoa errada.
[Localized($"Roles.{nameof(Burro)}")]
public class Burro : Subrole
{
    private int dumbVoteChance;

    public override string Identifier() => "?";

    [RoleAction(LotusActionType.Vote)]
    private void DumbVote(Optional<PlayerControl> voted, MeetingDelegate meetingDelegate, ActionHandle handle)
    {
        if (!voted.Exists() || Random.Range(0, 100) >= dumbVoteChance) return;

        var candidates = Players.GetAlivePlayers().Where(p => p.PlayerId != voted.Get().PlayerId).ToList();
        if (candidates.Count == 0) return;

        handle.Cancel();
        PlayerControl oops = candidates[Random.Range(0, candidates.Count)];
        meetingDelegate.CastVote(MyPlayer, Optional<PlayerControl>.NonNull(oops));
        ChatHandler.Of($"Ops... você votou em {oops.name} sem querer. Burro demais kkk", RoleColor.Colorize(RoleName))
            .LeftAlign()
            .Send(MyPlayer);
    }

    protected override GameOptionBuilder RegisterOptions(GameOptionBuilder optionStream) =>
        base.RegisterOptions(optionStream)
            .SubOption(sub => sub.Name("Chance of Dumb Vote")
                .AddIntRange(0, 100, 5, 6, "%")
                .BindInt(i => dumbVoteChance = i)
                .Build());

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            .RoleColor(new Color(0.6f, 0.45f, 0.3f));
}
