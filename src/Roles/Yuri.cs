using System.Collections.Generic;
using System.Linq;
using Lotus.API;
using System;
using Lotus.API.Odyssey;
using Lotus.API.Player;
using Lotus.API.Vanilla.Meetings;
using Lotus.Chat;
using Lotus.Extensions;
using Lotus.GUI;
using Lotus.GUI.Name;
using Lotus.GUI.Name.Components;
using Lotus.GUI.Name.Holders;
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
using VentLib.Utilities.Collections;
using VentLib.Utilities.Optionals;

namespace TotolytoAddons.Roles;

// Yuri (Impostor)
// O Yuri não mata: ele bota as pessoas de RECUPERAÇÃO.
//  - Botão de matar: em vez de matar, bota o alvo de recuperação.
//  - Quem está de recuperação passa a próxima reunião estudando e não pode votar.
//  - Se a pessoa pegar recuperação vezes demais (configurável), ela REPROVA e morre.
[Localized($"Roles.{nameof(Yuri)}")]
public class Yuri : Impostor
{
    // Opções
    private int recoveriesUntilFail;
    private bool blocksVote;
    private bool showRecoveryToAll;

    // Quantas recuperações cada jogador já pegou na partida.
    [NewOnSetup] private Dictionary<byte, int> recoveryCount = null!;
    // Quem está de recuperação agora (até a próxima reunião acabar).
    [NewOnSetup] private Dictionary<byte, Remote<TextComponent>> inRecovery = null!;

    [RoleAction(LotusActionType.Attack)]
    public override bool TryKill(PlayerControl target)
    {
        if (inRecovery.ContainsKey(target.PlayerId)) return false;

        // Interação hostil: proteções (Medic, Miku cantando etc.) conseguem bloquear.
        if (MyPlayer.InteractWith(target, LotusInteraction.HostileInteraction.Create(this)) is InteractionResult.Halt)
            return false;

        MyPlayer.RpcMark(target);

        int count = recoveryCount.TryGetValue(target.PlayerId, out int c) ? c + 1 : 1;
        recoveryCount[target.PlayerId] = count;

        if (recoveriesUntilFail > 0 && count >= recoveriesUntilFail)
        {
            // Reprovou de ano.
            MyPlayer.InteractWith(target, new UnblockedInteraction(new FatalIntent(), this));
            return false;
        }

        LiveString label = new(() => $"📚 RECUPERAÇÃO ({count}/{(recoveriesUntilFail > 0 ? recoveriesUntilFail.ToString() : "∞")})", RoleColor);
        TextComponent text = showRecoveryToAll
            ? new TextComponent(label, new[] { GameState.Roaming, GameState.InMeeting }, ViewMode.Additive, (Func<List<PlayerControl>>)(() => Players.GetPlayers().ToList()))
            : new TextComponent(label, new[] { GameState.Roaming, GameState.InMeeting }, ViewMode.Additive, MyPlayer, target);
        inRecovery[target.PlayerId] = target.NameModel().GetComponentHolder<TextHolder>().Add(text);
        return false;
    }

    [RoleAction(LotusActionType.RoundEnd)]
    private void AnnounceRecovery()
    {
        foreach (byte id in inRecovery.Keys)
        {
            PlayerControl? player = Players.FindPlayerById(id);
            if (player == null || !player.IsAlive()) continue;
            string message = blocksVote
                ? "Você está de RECUPERAÇÃO! Vai ficar estudando e não pode votar nessa reunião. 📚"
                : "Você está de RECUPERAÇÃO! Estude mais. 📚";
            if (recoveriesUntilFail > 0 && recoveryCount[id] == recoveriesUntilFail - 1)
                message += " Mais uma e você REPROVA!";
            ChatHandler.Of(message, RoleColor.Colorize(RoleName)).LeftAlign().Send(player);
        }
    }

    // Quem está de recuperação não vota.
    [RoleAction(LotusActionType.Vote, ActionFlag.GlobalDetector | ActionFlag.WorksAfterDeath)]
    private void BlockRecoveryVotes(PlayerControl voter, Optional<PlayerControl> voted, MeetingDelegate meetingDelegate, ActionHandle handle)
    {
        if (!blocksVote || !inRecovery.ContainsKey(voter.PlayerId)) return;
        handle.Cancel();
        ChatHandler.Of("Você está estudando pra recuperação, não pode votar! 📚", RoleColor.Colorize(RoleName)).Send(voter);
    }

    // Depois da reunião a recuperação acaba (mas a contagem continua).
    [RoleAction(LotusActionType.RoundStart)]
    private void ClearRecovery()
    {
        foreach (Remote<TextComponent> remote in inRecovery.Values) remote.Delete();
        inRecovery.Clear();
    }

    protected override GameOptionBuilder RegisterOptions(GameOptionBuilder optionStream) =>
        base.RegisterOptions(optionStream)
            .SubOption(sub => sub.Name("Recoveries Until Fail (0 = never)")
                .AddIntRange(0, 10, 1, 3)
                .BindInt(i => recoveriesUntilFail = i)
                .Build())
            .SubOption(sub => sub.Name("Players In Recovery Can't Vote")
                .AddBoolean()
                .BindBool(b => blocksVote = b)
                .Build())
            .SubOption(sub => sub.Name("Show Recovery To Everyone")
                .AddBoolean(false)
                .BindBool(b => showRecoveryToAll = b)
                .Build());

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            .RoleColor(new Color(0.85f, 0.15f, 0.15f));
}
