using System;
using System.Collections.Generic;
using System.Linq;
using Lotus.GameModes;
using Lotus.Roles;
using TotolytoAddons.Roles.ReceitaFederal;

namespace TotolytoAddons.Gamemodes.ReceitaFederal;

// Guarda as instâncias das roles do modo (mesmo esquema do BombTag do addon de exemplo).
public class ReceitaRoles : RoleHolder
{
    public override List<Action> FinishedCallbacks() => Callbacks;
    public static List<Action> Callbacks { get; set; } = new();

    public readonly StaticRoles Static;

    public static ReceitaRoles Instance = null!;

    public ReceitaRoles()
    {
        Instance = this;
        Static = new StaticRoles();

        MainRoles = Static.GetType()
            .GetFields()
            .Select(f => (CustomRole)f.GetValue(Static)!)
            .ToList();

        AllRoles = MainRoles;
        AllRoles.ForEach(r => r.Solidify());
    }

    public class StaticRoles
    {
        public readonly Fiscal Fiscal = new();
        public readonly Contribuinte Contribuinte = new();
    }
}
