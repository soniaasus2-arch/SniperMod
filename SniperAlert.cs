using MiraAPI.Networking;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using UnityEngine;

namespace SniperMod;

public static class SniperAlert
{
    // RPC que avisa todos os clientes com o mod que um tiro foi disparado.
    // O MiraAPI/Reactor serializa Vector2 e float automaticamente.
    [MethodRpc((uint)SniperModRpc.SniperShot)]
    public static void RpcSniperShot(PlayerControl sender, Vector2 origin, Vector2 direction, float range)
    {
        if (sender == PlayerControl.LocalPlayer) return; // quem atirou já tem a bala local
        SniperController.SpawnRemoteBullet(origin, direction, range);
    }

    // Mantém a sua RPC de alerta original (se já existir, não precisa duplicar)
    [MethodRpc((uint)SniperModRpc.SniperAlert)]
    public static void RpcSniperAlert(PlayerControl shooter, Vector2 shotFrom)
    {
        // Aqui você pode tocar um som, mostrar um aviso, etc.
        // Exemplo simples: nada visual por enquanto
    }

    public static void Tick()
    {
        // Se você tinha lógica de tick aqui, mantenha
    }
}

public enum SniperModRpc : uint
{
    SniperShot = 1,
    SniperAlert = 2
}
