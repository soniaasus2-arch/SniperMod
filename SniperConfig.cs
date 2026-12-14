namespace SniperMod;

public static class SniperConfig
{
    public const float Cooldown = 20f;

    // Fatores de zoom: 1.0 = normal, 1.5 = LUNETA 1,5X (igual ao vídeo), 2.0 = mais perto
    public static readonly float[] ZoomFactors = { 1.5f, 2.0f, 1.0f };

    public const float ShakeAmplitude = 0.22f;
    public const float BulletSpeed = 14f;
    public const float HitRadius = 0.35f;
    public const float ArrowDuration = 4f;
}
