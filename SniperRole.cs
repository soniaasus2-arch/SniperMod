using MiraAPI.Roles;
using UnityEngine;

namespace SniperMod;

public class SniperRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Sniper";
    public string RoleDescription => "Kill from afar.";
    public string RoleLongDescription => "Aim, hold your breath and shoot.";
    public Color RoleColor => Palette.ImpostorRed;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        MaxRoleCount = 1,
        DefaultRoleCount = 1,
        DefaultChance = 100,
    };
}
