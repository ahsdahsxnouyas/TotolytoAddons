using System.Collections.Generic;

namespace TotolytoAddons.Gamemodes.ReceitaFederal;

// Guarda o dinheiro de cada jogador durante a partida do modo Receita Federal.
public static class ReceitaBank
{
    private static readonly Dictionary<byte, int> Balances = new();

    public static void Reset() => Balances.Clear();

    public static int Get(byte playerId) => Balances.TryGetValue(playerId, out int money) ? money : 0;

    public static void Set(byte playerId, int amount) => Balances[playerId] = amount < 0 ? 0 : amount;

    public static void Add(byte playerId, int amount) => Set(playerId, Get(playerId) + amount);

    /// <summary>Tira até <paramref name="amount"/> do jogador e devolve quanto foi tirado de fato.</summary>
    public static int Take(byte playerId, int amount)
    {
        int current = Get(playerId);
        int taken = amount > current ? current : amount;
        Set(playerId, current - taken);
        return taken;
    }
}
