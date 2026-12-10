using System.Linq;
using AmongUs.GameOptions;
using Lotus.API.Odyssey;
using Lotus.Chat;
using Lotus.Extensions;
using Lotus.GUI;
using Lotus.GUI.Name;
using Lotus.Options;
using Lotus.Roles;
using Lotus.Roles.Interactions.Interfaces;
using Lotus.Roles.Internals;
using Lotus.Roles.Internals.Attributes;
using Lotus.Roles.Internals.Enums;
using Lotus.Roles.RoleGroups.Vanilla;
using Lotus.Utilities;
using UnityEngine;
using VentLib.Localization.Attributes;
using VentLib.Options.UI;
using VentLib.Utilities;

namespace TotolytoAddons.Roles;

// Hatsune Miku (Tripulante)
// Ela canta! Ao usar o botão de pet, a Miku começa um show. Enquanto ela canta,
// ninguém perto dela pode ser morto: todo mundo fica hipnotizado pela música.
// Nas reuniões ela também manda uma musiquinha no chat.
[Localized($"Roles.{nameof(HatsuneMiku)}")]
public class HatsuneMiku : Crewmate
{
    private static readonly string[] Songs =
    {
        "♪ Mi-ku Mi-ku~ uuu~ ♪",
        "♪ La la la~ o impostor tá na elétrica~ ♪",
        "♪ Cebolinha na mão, tarefa no coração~ ♪",
        "♪ Trinta e nove, trinta e nove~ obrigada a todos~ ♪",
        "♪ Eu canto, você vota, o sus vai embora~ ♪",
        "♪ Ieee~ ninguém morre no meu show~ ♪"
    };

    // Opções
    private int totalSongs;
    private float songRadius;
    private bool sendSongInMeetings;
    private bool protectSelf;

    private int songsRemaining;

    [UIComponent(UI.Cooldown)]
    private Cooldown songCooldown = null!;
    private Cooldown songDuration = null!;

    [UIComponent(UI.Counter)]
    private string SongCounter() => RoleUtils.Counter(songsRemaining, totalSongs, RoleColor);

    [UIComponent(UI.Indicator)]
    private string SingingIndicator() => songDuration.IsReady() ? "" : RoleColor.Colorize("♪");

    private bool IsSinging => songDuration.NotReady();

    protected override void PostSetup()
    {
        songsRemaining = totalSongs;
    }

    [RoleAction(LotusActionType.OnPet)]
    private void Sing()
    {
        if (songsRemaining <= 0 || songCooldown.NotReady() || IsSinging) return;
        songsRemaining--;
        songDuration.StartThenRun(() => songCooldown.Start());
    }

    // Enquanto a Miku canta, ataques em quem está perto dela são cancelados.
    [RoleAction(LotusActionType.Interaction, ActionFlag.GlobalDetector)]
    private void ProtectAudience(PlayerControl target, PlayerControl actor, Interaction interaction, ActionHandle handle)
    {
        if (!IsSinging || Game.State is not GameState.Roaming) return;
        if (interaction.Intent is not (IHostileIntent or IFatalIntent)) return;

        bool isMiku = target.PlayerId == MyPlayer.PlayerId;
        if (isMiku && !protectSelf) return;
        if (!isMiku && RoleUtils.GetPlayersWithinDistance(MyPlayer, songRadius).All(p => p.PlayerId != target.PlayerId)) return;

        handle.Cancel();
        RoleUtils.ShowGuardianShield(target);
    }

    [RoleAction(LotusActionType.RoundEnd)]
    private void SingInMeeting()
    {
        songDuration.Finish(true);
        if (!sendSongInMeetings || !MyPlayer.IsAlive()) return;
        ChatHandler.Of(Songs[Random.Range(0, Songs.Length)], RoleColor.Colorize(RoleName)).LeftAlign().Send();
    }

    [RoleAction(LotusActionType.RoundStart)]
    private void OnRoundStart() => songCooldown.Start();

    protected override GameOptionBuilder RegisterOptions(GameOptionBuilder optionStream) =>
        base.RegisterOptions(optionStream)
            .SubOption(sub => sub.Name("Number of Songs")
                .AddIntRange(1, 20, 1, 2)
                .BindInt(i => totalSongs = i)
                .Build())
            .SubOption(sub => sub.Name("Song Cooldown")
                .AddFloatRange(5, 120, 2.5f, 8, GeneralOptionTranslations.SecondsSuffix)
                .BindFloat(f => songCooldown.Duration = f)
                .Build())
            .SubOption(sub => sub.Name("Song Duration")
                .AddFloatRange(2.5f, 30, 2.5f, 3, GeneralOptionTranslations.SecondsSuffix)
                .BindFloat(f => songDuration.Duration = f)
                .Build())
            .SubOption(sub => sub.Name("Song Radius")
                .AddFloatRange(0.5f, 5f, 0.25f, 6)
                .BindFloat(f => songRadius = f)
                .Build())
            .SubOption(sub => sub.Name("Miku Is Protected While Singing")
                .AddBoolean()
                .BindBool(b => protectSelf = b)
                .Build())
            .SubOption(sub => sub.Name("Sings In Meetings")
                .AddBoolean()
                .BindBool(b => sendSongInMeetings = b)
                .Build());

    protected override RoleModifier Modify(RoleModifier roleModifier) =>
        base.Modify(roleModifier)
            .VanillaRole(RoleTypes.Crewmate)
            .RoleAbilityFlags(RoleAbilityFlag.UsesPet)
            .RoleColor(new Color(0.22f, 0.77f, 0.73f)); // turquesa da Miku (#39C5BB)
}
