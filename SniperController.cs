using System.Collections.Generic;
using HarmonyLib;
using MiraAPI.Networking;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace SniperMod;

public static class SniperController
{
    private static GameObject? rifle, crosshair, bullet;
    private static Vector2 aimPoint, bulletDirection;
    private static float normalSize, normalSpeed, bulletRange;
    private static int zoomIndex;

    private static readonly List<RemoteBullet> remoteBullets = new();

    private class RemoteBullet
    {
        public GameObject Obj = null!;
        public Vector2 Dir;
        public float Range;
        public Vector2 Pos;
    }

    public static bool IsAiming { get; private set; }
    public static bool CanShoot => IsAiming && bullet == null;

    public static void ToggleAim()
    {
        if (IsAiming) { StopAim(); return; }

        var player = PlayerControl.LocalPlayer;
        var camera = Camera.main;
        if (camera == null || player.inVent) return;

        normalSize = camera.orthographicSize;
        normalSpeed = player.MyPhysics.Speed;
        player.MyPhysics.Speed = 0f;
        player.NetTransform.Halt();
        aimPoint = player.GetTruePosition() + Vector2.right * 2f;
        zoomIndex = 0; // sempre começa na lente 1,5x
        rifle = Spawn("rifle", 1.3f);
        crosshair = Spawn("crosshair", 5.0f);
        IsAiming = true;
    }

    public static void StopAim()
    {
        if (!IsAiming) return;
        IsAiming = false;
        Destroy(ref rifle);
        Destroy(ref crosshair);
        Destroy(ref bullet);

        var camera = Camera.main;
        if (camera != null)
        {
            camera.orthographicSize = normalSize;
            var follower = camera.GetComponent<FollowerCamera>();
            if (follower != null) follower.Offset = Vector2.zero;
        }

        if (HudManager.InstanceExists)
            HudManager.Instance.ShadowQuad.gameObject.SetActive(!PlayerControl.LocalPlayer.Data.IsDead);

        PlayerControl.LocalPlayer.MyPhysics.Speed = normalSpeed;
    }

    public static void NextZoom() => zoomIndex = (zoomIndex + 1) % SniperConfig.ZoomFactors.Length;

    public static void Shoot()
    {
        if (!CanShoot || crosshair == null) return;
        var origin = PlayerControl.LocalPlayer.GetTruePosition();
        var delta = (Vector2)crosshair.transform.position - origin;
        if (delta.magnitude < 0.1f) return;

        bulletDirection = delta.normalized;
        bulletRange = delta.magnitude + SniperConfig.HitRadius;

        bullet = Spawn("bullet", 0.45f);
        bullet.transform.position = new Vector3(origin.x, origin.y, -5f);
        bullet.transform.rotation = Rotation(bulletDirection);

        PlayerControl.LocalPlayer.RpcSniperShot(origin, bulletDirection, bulletRange);
    }

    public static void Tick()
    {
        if (MeetingHud.Instance != null || ExileController.Instance != null)
        {
            if (IsAiming) StopAim();
            ClearRemoteBullets();
            return;
        }

        UpdateRemoteBullets();

        if (!IsAiming) return;

        var player = PlayerControl.LocalPlayer;
        var camera = Camera.main;
        if (camera == null || player == null || player.Data == null || player.Data.IsDead ||
            player.Data.Role is not SniperRole)
        {
            StopAim();
            return;
        }

        ReadAim(camera);

        var t = Time.time * 3f;
        var shake = new Vector2(Mathf.PerlinNoise(t, 0f) - 0.5f, Mathf.PerlinNoise(0f, t) - 0.5f) *
                    (SniperConfig.ShakeAmplitude * 2f);

        // Calcula o zoom dividindo o normal pelo fator e limita para nunca abrir o fora do mapa
        var factor = SniperConfig.ZoomFactors[zoomIndex];
        var targetSize = normalSize / Mathf.Max(factor, 1f);
        camera.orthographicSize = Mathf.Min(targetSize, normalSize);

        var follower = camera.GetComponent<FollowerCamera>();
        if (follower != null) follower.Offset = shake;

        HudManager.Instance.ShadowQuad.gameObject.SetActive(false);

        var origin = player.GetTruePosition();
        var direction = (aimPoint - origin).normalized;

        if (rifle != null)
        {
            var hand = origin + direction * 0.4f + Vector2.up * 0.2f;
            rifle.transform.position = new Vector3(hand.x, hand.y, -5f);
            rifle.transform.rotation = Rotation(direction);
            rifle.GetComponent<SpriteRenderer>().flipY = direction.x < 0f;
        }

        if (crosshair != null)
        {
            var sight = aimPoint + shake * 2f;
            crosshair.transform.position = new Vector3(sight.x, sight.y, -6f);
        }

        if (bullet != null) MoveBullet();
    }

    private static void ReadAim(Camera camera)
    {
        if (!Input.GetMouseButton(0)) return;
        var touch = Input.mousePosition;
        var x = touch.x / Screen.width;
        var y = touch.y / Screen.height;
        if ((y < 0.4f && (x < 0.3f || x > 0.55f)) || (y > 0.8f && x > 0.75f)) return;
        var world = camera.ScreenToWorldPoint(touch);
        aimPoint = new Vector2(world.x, world.y);
    }

    private static void MoveBullet()
    {
        var from = (Vector2)bullet!.transform.position;
        var step = Mathf.Min(SniperConfig.BulletSpeed * Time.deltaTime, bulletRange);
        var to = from + bulletDirection * step;

        if (PhysicsHelpers.AnythingBetween(from, to, Constants.ShipAndObjectsMask, false))
        {
            StopAim();
            return;
        }

        foreach (var target in PlayerControl.AllPlayerControls)
        {
            if (target == PlayerControl.LocalPlayer || target.Data == null || target.Data.IsDead ||
                target.Data.Disconnected || target.inVent || target.Data.Role.IsImpostor) continue;

            var offset = target.GetTruePosition() - from;
            var along = Mathf.Clamp(Vector2.Dot(offset, bulletDirection), 0f, step);
            if ((offset - bulletDirection * along).magnitude > SniperConfig.HitRadius) continue;

            var shooter = PlayerControl.LocalPlayer;
            var shotFrom = shooter.GetTruePosition();
            StopAim();
            shooter.RpcCustomMurder(target, teleportMurderer: false);
            shooter.RpcSniperAlert(shotFrom);
            return;
        }

        bulletRange -= step;
        bullet.transform.position = new Vector3(to.x, to.y, -5f);
        if (bulletRange <= 0f) StopAim();
    }

    public static void SpawnRemoteBullet(Vector2 origin, Vector2 dir, float range)
    {
        var obj = Spawn("bullet", 0.45f);
        if (obj == null) return;
        obj.transform.position = new Vector3(origin.x, origin.y, -5f);
        obj.transform.rotation = Rotation(dir);
        remoteBullets.Add(new RemoteBullet { Obj = obj, Dir = dir, Range = range, Pos = origin });
    }

    private static void UpdateRemoteBullets()
    {
        for (int i = remoteBullets.Count - 1; i >= 0; i--)
        {
            var rb = remoteBullets[i];
            var step = Mathf.Min(SniperConfig.BulletSpeed * Time.deltaTime, rb.Range);
            var from = rb.Pos;
            var to = from + rb.Dir * step;

            if (PhysicsHelpers.AnythingBetween(from, to, Constants.ShipAndObjectsMask, false))
            {
                Object.Destroy(rb.Obj);
                remoteBullets.RemoveAt(i);
                continue;
            }

            rb.Pos = to;
            rb.Range -= step;
            if (rb.Obj != null) rb.Obj.transform.position = new Vector3(to.x, to.y, -5f);

            if (rb.Range <= 0f)
            {
                Object.Destroy(rb.Obj);
                remoteBullets.RemoveAt(i);
            }
        }
    }

    private static void ClearRemoteBullets()
    {
        foreach (var rb in remoteBullets)
            if (rb.Obj != null) Object.Destroy(rb.Obj);
        remoteBullets.Clear();
    }

    public static void ClearAll()
    {
        StopAim();
        ClearRemoteBullets();
    }

    public static Quaternion Rotation(Vector2 direction) =>
        Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

    public static GameObject Spawn(string name, float targetWidth = 0.6f)
    {
        var obj = new GameObject("Sniper_" + name);
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = new LoadableResourceAsset($"SniperMod.Resources.{name}.png").LoadAsset();

        if (sr.sprite != null && targetWidth > 0f)
        {
            var width = sr.sprite.bounds.size.x;
            if (width > 0.0001f)
                obj.transform.localScale = Vector3.one * (targetWidth / width);
        }

        return obj;
    }

    private static void Destroy(ref GameObject? obj)
    {
        if (obj != null) Object.Destroy(obj);
        obj = null;
    }
}

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class SniperTickPatch
{
    public static void Postfix()
    {
        SniperController.Tick();
        SniperAlert.Tick();
    }
}
