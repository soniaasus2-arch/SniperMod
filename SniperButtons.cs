using MiraAPI.Hud;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace SniperMod;

public abstract class SniperButtonBase : CustomActionButton
{
    public override ButtonLocation Location => ButtonLocation.BottomRight;
    public override LoadableAsset<Sprite> Sprite { get; } =
        new LoadableResourceAsset("SniperMod.Resources.sniper.png");
    public override bool Enabled(RoleBehaviour? role) => role is SniperRole;
}

public class AimButton : SniperButtonBase
{
    public override string Name => "Mirar";
    public override float Cooldown => 0.5f;
    public override float InitialCooldown => 0f;
    protected override void OnClick() => SniperController.ToggleAim();
}

public class ShootButton : SniperButtonBase
{
    public override string Name => "Atirar";
    public override float Cooldown => SniperConfig.Cooldown;
    public override bool CanUse() => base.CanUse() && SniperController.CanShoot;
    protected override void OnClick() => SniperController.Shoot();
}

public class BreathButton : SniperButtonBase
{
    public override string Name => "Respirar";
    public override float Cooldown => SniperConfig.BreathCooldown;
    public override float InitialCooldown => 0f;
    public override float EffectDuration => SniperConfig.BreathDuration;
    public override bool CanUse() => base.CanUse() && SniperController.IsAiming;
    protected override void OnClick() => SniperController.HoldBreath();
}

public class ZoomButton : SniperButtonBase
{
    public override string Name => "Zoom";
    public override float Cooldown => 0.3f;
    public override float InitialCooldown => 0f;
    public override bool CanUse() => base.CanUse() && SniperController.IsAiming;
    protected override void OnClick() => SniperController.NextZoom();
}
