using System.Collections.Generic;
using System.Linq;
using Lotus.API.Player;
using Lotus.API.Vanilla.Meetings;
using Lotus.Chat;
using Lotus.Extensions;
using Lotus.GUI;
using Lotus.GUI.Name;
using Lotus.Roles;
using Lotus.Roles.Interactions;
using Lotus.Roles.Internals;
using Lotus.Roles.Internals.Attributes;
using Lotus.Roles.Internals.Enums;
using Lotus.Roles.RoleGroups.Vanilla;
using UnityEngine;
using VentLib.Localization.Attributes;
using VentLib.Options.UI;
using VentLib.Utilities;
using VentLib.Utilities.Optionals;

namespace TotolytoAddons.Roles;

// IMPOSTOr (Impostor)
// Ao invés de matar, ele cobra IMPOSTO.
//  - Botão de kill: cobra imposto do alvo (só animação, ninguém morre) e ganha R$.
//  - Imposto de voto: na próxima reunião, quem foi taxado perde o voto, e o IMPOSTOr ganha +1 voto por cada um.
//  - Com dinheiro suficiente ele "compra uma faca": o próximo kill é de verdade (gasta o dinheiro).
// A classe se chama Cobrador pra não confundir com a classe Impostor do Lotus; o nome que aparece no jogo é "IMPOSTOr".
[Localized($"Roles.{nameof(Cobrador)}")]
public class Cobrador : Impostor
{
    private const string DisplayName = "IMPOSTOr";

    // Opções
    private int realKillCost;
    private bool confiscatesVotes;

    private int money;

    // Quem pagou imposto desde a última reunião.
    [NewOnSetup] private HashSet<byte> taxedPlayers = null!;

    public Cobrador()
    {
        OverridenRoleName = DisplayName;
    }

    private bool CanBuyKill => realKillCost > 0 && money >= realKillCost;

    [UIComponent(UI.Counter)]
    private string MoneyCounter() => realKillCost > 0
        ? RoleUtils.Counter($"💰 R${money}", $"R${realKillCost}", RoleColor)
        : RoleColor.Colorize($"💰 R${money}");

    [UIComponent(UI.Text)]
    private string KnifeText() => CanBuyKill ? RoleColor.Colorize("🔪 Faca comprada! Próximo kill é de verdade") : "";

    [RoleAction(LotusActionType.Attack)]
    public override bool TryKill(PlayerControl target)
    {
        if (CanBuyKill)
        {
            bool killed = base.TryKill(target);
            if (killed) money -= realKillCost;
            return killed;
        }

        if (taxedPlayers.Contains(target.PlayerId)) return false; // já pagou essa rodada

        // Interação hostil: proteções (Medic, Miku cantando etc.) bloqueiam a cobrança.
        if (MyPlayer.InteractWith(target, LotusInteraction.HostileInteraction.Create(this)) is InteractionResult.Halt)
            return false;

        MyPlayer.RpcMark(target);
        taxedPlayers.Add(target.PlayerId);
        money++;

        ChatHandler.Of("Você pagou IMPOSTO! 💸 Seu voto na próxima reunião vai pro governo.", RoleColor.Colorize(DisplayName))
            .LeftAlign()
            .Send(target);
        return false;
    }

    // Quem foi taxado não vota.
    [RoleAction(LotusActionType.Vote, ActionFlag.GlobalDetector | ActionFlag.WorksAfterDeath)]
    private void ConfiscateVote(PlayerControl voter, Optional<PlayerControl> voted, MeetingDelegate meetingDelegate, ActionHandle handle)
    {
        if (!confiscatesVotes || voter.PlayerId == MyPlayer.PlayerId) return;
        if (!taxedPlayers.Contains(voter.PlayerId)) return;
        handle.Cancel();
        ChatHandler.Of("Seu voto foi confiscado pelo imposto! 💸", RoleColor.Colorize(DisplayName)).Send(voter);
    }

    // O IMPOSTOr ganha os votos confiscados.
    [RoleAction(LotusActionType.Vote)]
    private void ExtraVotes(Optional<PlayerControl> voted, MeetingDelegate meetingDelegate, ActionHandle handle)
    {
        if (!confiscatesVotes || !voted.Exists()) return;
        int extra = taxedPlayers.Count(id => Players.FindPlayerById(id)?.IsAlive() ?? false);
        for (int i = 0; i < extra; i++) meetingDelegate.CastVote(MyPlayer, voted);
    }

    [RoleAction(LotusActionType.RoundStart)]
    private void NewTaxYear() => taxedPlayers.Clear();

    protected override GameOptionBuilder RegisterOptions(GameOptionBuilder optionStream) =>
        base.RegisterOptions(optionStream)
            .SubOption(sub => sub.Name("Taxes Needed For A Real Kill (0 = never)")
                .AddIntRange(0, 10, 1, 3)
                .BindInt(i => realKillCost = i)
                .Build())
            .SubOption(sub => sub.Name("Taxed Players Lose Their Vote")
                .AddBoolean()
                .BindBool(b => confiscatesVotes = b)
                .Build());

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            .RoleColor(new Color(0.1f, 0.6f, 0.2f)); // verde dinheiro
}
