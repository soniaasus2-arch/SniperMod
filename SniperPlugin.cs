using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MiraAPI;
using MiraAPI.PluginLoading;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;

namespace SniperMod;

[BepInAutoPlugin("davi.sniper", "SniperMod")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class SniperPlugin : BasePlugin, IMiraPlugin
{
    public string OptionsTitleText => "Sniper";

    public ConfigFile GetConfigFile() => Config;

    public override void Load()
    {
        new Harmony(Id).PatchAll();
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.StartGame))]
public static class StartGamePatch
{
    public static void Postfix() => SniperController.ClearAll();
}
