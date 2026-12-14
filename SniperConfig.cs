namespace SniperMod;

// Gameplay tuning, not yet calibrated in game. Distances are world units, times are seconds.
public static class SniperConfig
{
    public const float Cooldown = 30f;
    public static readonly float[] ZoomSizes = { 4.5f, 6f, 8f }; // camera size; normal is about 3
    public const float ShakeAmplitude = 0.22f;
    public const float BreathDuration = 3f;
    public const float BreathCooldown = 6f;
    public const float BulletSpeed = 14f;
    public const float HitRadius = 0.35f;
    public const float ArrowDuration = 4f;
}
