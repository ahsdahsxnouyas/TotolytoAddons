using System.Collections.Generic;
using System.Linq;
using Lotus.API.Player;
using Lotus.Extensions;
using Lotus.Victory.Conditions;
using TotolytoAddons.Roles.ReceitaFederal;

namespace TotolytoAddons.Gamemodes.ReceitaFederal.WinCons;

public class ReceitaWinCondition : IWinCondition
{
    private readonly WinReason fiscaisWin = new(ReasonType.GameModeSpecificWin, "A Receita Federal levou tudo. Todos os contribuintes faliram!");
    private readonly WinReason votedOutWin = new(ReasonType.GameModeSpecificWin, "Os contribuintes expulsaram a Receita Federal!");
    private readonly WinReason tasksWin = new(ReasonType.TasksComplete, "Os contribuintes trabalharam e pagaram as contas!");

    private WinReason currentReason = null!;

    public bool IsConditionMet(out List<PlayerControl> winners)
    {
        List<PlayerControl> fiscais = Players.GetPlayers().Where(p => p.PrimaryRole() is Fiscal).ToList();
        List<PlayerControl> contribuintes = Players.GetPlayers().Where(p => p.PrimaryRole() is Contribuinte).ToList();
        List<PlayerControl> aliveContribuintes = contribuintes.Where(p => p.IsAlive()).ToList();

        // Fiscais: ninguém sobrou pra pagar imposto.
        if (aliveContribuintes.Count == 0 && fiscais.Count > 0)
        {
            winners = fiscais;
            currentReason = fiscaisWin;
            return true;
        }

        // Contribuintes: expulsaram todos os fiscais.
        if (fiscais.Count > 0 && fiscais.All(p => !p.IsAlive()))
        {
            winners = contribuintes;
            currentReason = votedOutWin;
            return true;
        }

        // Contribuintes: todo mundo vivo terminou as tasks.
        if (aliveContribuintes.Count > 0 && aliveContribuintes.All(p => p.PrimaryRole() is Contribuinte c && c.HasAllTasksComplete))
        {
            winners = contribuintes;
            currentReason = tasksWin;
            return true;
        }

        winners = null!;
        return false;
    }

    public WinReason GetWinReason() => currentReason;
}
