using Reactor.Networking.Attributes;
using UnityEngine;

namespace SniperMod;

public static class SniperAlert
{
    private const uint AlertRpcId = 0;
    private const uint ShotRpcId = 1;

    private static GameObject? arrow;
    private static Vector2 shotPosition;
    private static float arrowUntil;

    [MethodRpc(AlertRpcId)]
    public static void RpcSniperAlert(this PlayerControl shooter, Vector2 position)
    {
        if (shooter.Data?.Role is not SniperRole || ShipStatus.Instance == null) return;

        var roomName = "a hallway";
        foreach (var room in ShipStatus.Instance.AllRooms)
        {
            if (room.roomArea != null && room.roomArea.OverlapPoint(position))
            {
                roomName = TranslationController.Instance.GetString(room.RoomId);
                break;
            }
        }

        HudManager.Instance.Notifier.AddDisconnectMessage($"Sniper shot! It came from: {roomName}");
        if (shooter.AmOwner) return;

        shotPosition = position;
        arrowUntil = Time.time + SniperConfig.ArrowDuration;
        if (arrow == null) arrow = SniperController.Spawn("arrow");
    }

    [MethodRpc(ShotRpcId)]
    public static void RpcSniperShot(this PlayerControl shooter, Vector2 origin, Vector2 direction, float range)
    {
        if (shooter.AmOwner) return;
        SniperController.SpawnRemoteBullet(origin, direction, range);
    }

    public static void Tick()
    {
        if (arrow == null) return;
        if (Time.time >= arrowUntil || MeetingHud.Instance != null || PlayerControl.LocalPlayer == null)
        {
            Object.Destroy(arrow);
            arrow = null;
            return;
        }

        var origin = PlayerControl.LocalPlayer.GetTruePosition();
        var direction = (shotPosition - origin).normalized;
        var position = origin + direction * 1.5f;
        arrow.transform.position = new Vector3(position.x, position.y, -7f);
        arrow.transform.rotation = SniperController.Rotation(direction);
    }
}
