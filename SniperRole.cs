using MiraAPI.Roles;
using UnityEngine;

namespace SniperMod;

public class SniperRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Sniper";
    public string RoleDescription => "Elimine de longe.";
    public string RoleLongDescription => "Mire e atire de longe.";
    public Color RoleColor => Palette.ImpostorRed;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        MaxRoleCount = 1,
        DefaultRoleCount = 1,
        DefaultChance = 100,
    };
}
