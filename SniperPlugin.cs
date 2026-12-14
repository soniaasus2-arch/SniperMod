using BepInEx;
using HarmonyLib;
using MiraAPI.Plugin;
using Reactor;
using Reactor.Networking.Attributes;
using UnityEngine;

namespace SniperMod;

[BepInPlugin("com.soniaasus2.snipermod", "SniperMod", "1.0.0")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public class SniperPlugin : BasePlugin, IMiraPlugin
{
    public Harmony Harmony { get; } = new("SniperMod");

    public override void Load()
    {
        Harmony.PatchAll();
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.StartGame))]
public static class StartGamePatch
{
    public static void Postfix() => SniperController.ClearAll();
}
