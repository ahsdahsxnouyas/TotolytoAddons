using System.Linq;
using AmongUs.GameOptions;
using Lotus.API;
using Lotus.API.Odyssey;
using Lotus.API.Player;
using Lotus.API.Vanilla.Meetings;
using Lotus.Chat;
using Lotus.Extensions;
using Lotus.Factions;
using Lotus.GUI;
using Lotus.GUI.Name;
using Lotus.Options;
using Lotus.Roles;
using Lotus.Roles.Internals;
using Lotus.Roles.Internals.Attributes;
using Lotus.Roles.Internals.Enums;
using Lotus.Utilities;
using Lotus.Victory.Conditions;
using UnityEngine;
using VentLib.Localization.Attributes;
using VentLib.Options.UI;
using VentLib.Utilities;
using VentLib.Utilities.Optionals;

namespace TotolytoAddons.Roles;

// Totolyto (Neutro)
// É burro e trola.
//  - Trolar (pet): pega o jogador mais perto e teleporta ele pra uma vent aleatória do mapa.
//  - Burro: tem uma chance do voto dele ir pra um jogador aleatório porque ele apertou errado.
//  - Vitória: se for expulso na votação, ele ganha (a troll final).
[Localized($"Roles.{nameof(Totolyto)}")]
public class Totolyto : CustomRole
{
    private static readonly string[] DumbMessages =
    {
        "kkkkkkkk quem é o impostor msm?",
        "eu fiz a task de ligar a luz no reator",
        "skip skip skip... ou era pra votar? kkk",
        "gente qual o botão de matar",
        "eu tava no admin vendo as câmeras do vitals",
        "confia, sou crewmate (eu acho)"
    };

    // Opções
    private int totalTrolls;
    private float trollRange;
    private int dumbVoteChance;
    private bool sendsDumbMessages;
    private bool winsWhenExiled;

    private int trollsRemaining;

    [UIComponent(UI.Cooldown)]
    private Cooldown trollCooldown = null!;

    [UIComponent(UI.Counter)]
    private string TrollCounter() => RoleUtils.Counter(trollsRemaining, totalTrolls, RoleColor);

    protected override void PostSetup()
    {
        trollsRemaining = totalTrolls;
    }

    [RoleAction(LotusActionType.RoundStart)]
    private void OnRoundStart() => trollCooldown.Start();

    [RoleAction(LotusActionType.OnPet)]
    private void Troll()
    {
        if (trollsRemaining <= 0 || trollCooldown.NotReady()) return;

        PlayerControl? victim = RoleUtils.GetPlayersWithinDistance(MyPlayer, trollRange, true).FirstOrDefault();
        if (victim == null) return;

        var vents = ShipStatus.Instance.AllVents;
        if (vents.Length == 0) return;
        Vent vent = vents[Random.Range(0, vents.Length)];

        trollsRemaining--;
        trollCooldown.Start();

        if (victim.inVent) victim.MyPhysics.ExitAllVents();
        victim.MyPhysics.ResetMoveState();

        Vector2 destination = (Vector2)vent.transform.position + new Vector2(0f, 0.3636f);
        Utils.Teleport(victim.NetTransform, destination, this);

        victim.moveable = true;
        victim.Collider.enabled = true;
        victim.NetTransform.enabled = true;
    }

    // Burro: às vezes o voto vai pra qualquer um.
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

    [RoleAction(LotusActionType.RoundEnd)]
    private void SayDumbThing()
    {
        if (!sendsDumbMessages || !MyPlayer.IsAlive()) return;
        ChatHandler.Of(DumbMessages[Random.Range(0, DumbMessages.Length)], RoleColor.Colorize(MyPlayer.name))
            .LeftAlign()
            .Send();
    }

    [RoleAction(LotusActionType.Exiled)]
    private void TrollWin()
    {
        if (!winsWhenExiled) return;
        ManualWin.Activate(MyPlayer, ReasonType.SoloWinner, 999);
    }

    protected override GameOptionBuilder RegisterOptions(GameOptionBuilder optionStream) =>
        base.RegisterOptions(optionStream)
            .Tab(DefaultTabs.NeutralTab)
            .SubOption(sub => sub.Name("Number of Trolls")
                .AddIntRange(1, 20, 1, 2)
                .BindInt(i => totalTrolls = i)
                .Build())
            .SubOption(sub => sub.Name("Troll Cooldown")
                .AddFloatRange(5, 120, 2.5f, 8, GeneralOptionTranslations.SecondsSuffix)
                .BindFloat(f => trollCooldown.Duration = f)
                .Build())
            .SubOption(sub => sub.Name("Troll Range")
                .AddFloatRange(0.5f, 5f, 0.25f, 4)
                .BindFloat(f => trollRange = f)
                .Build())
            .SubOption(sub => sub.Name("Chance of Dumb Vote")
                .AddIntRange(0, 100, 5, 6, "%")
                .BindInt(i => dumbVoteChance = i)
                .Build())
            .SubOption(sub => sub.Name("Says Dumb Things In Meetings")
                .AddBoolean()
                .BindBool(b => sendsDumbMessages = b)
                .Build())
            .SubOption(sub => sub.Name("Wins When Exiled")
                .AddBoolean()
                .BindBool(b => winsWhenExiled = b)
                .Build());

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        roleModifier
            .Faction(FactionInstances.Neutral)
            .SpecialType(SpecialType.Neutral)
            .VanillaRole(RoleTypes.Crewmate)
            .RoleFlags(RoleFlag.CannotWinAlone)
            .RoleAbilityFlags(RoleAbilityFlag.UsesPet)
            .RoleColor(new Color(1f, 0.55f, 0f)); // laranja de burro
}
