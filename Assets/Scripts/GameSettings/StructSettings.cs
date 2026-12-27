using System;

public enum AnimalSpawnBoostTiming
{
    Never,
    HalfTime,
    LastThird
}

[Serializable]
public struct TierWeights
{
    public float common;
    public float uncommon;
    public float rare;

    public static TierWeights Standard => new() { common = 50f, uncommon = 35f, rare = 15f };
    public static TierWeights Chaotic => new() { common = 40f, uncommon = 40f, rare = 20f };
    public static TierWeights Random => new() { common = 33f, uncommon = 33f, rare = 33f };
}

[Serializable]
public struct TypeWeights
{
    public float draw;
    public float damage;
    public float buff;
    public float debuff;
    public float other;

    public static TypeWeights Default => new()
    {
        draw = 30f,
        damage = 28f,
        buff = 20f,
        debuff = 17f,
        other = 15f
    };
}

[Serializable]
public struct CooldownRubberBandConfig
{
    public bool enabled;
    public float losingThreshold;
    public float winningThreshold;
    public float losingMultiplier;
    public float winningMultiplier;

    public static CooldownRubberBandConfig Disabled => new()
    {
        enabled = false,
        losingThreshold = 0f,
        winningThreshold = 0f,
        losingMultiplier = 0f,
        winningMultiplier = 0f
    };
    public static CooldownRubberBandConfig Low => new()
    {
        enabled = true,
        losingThreshold = 0.4f,
        winningThreshold = 0.8f,
        losingMultiplier = 1f,
        winningMultiplier = 1.75f
    };
    public static CooldownRubberBandConfig Standard => new()
    {
        enabled = true,
        losingThreshold = 0.5f,
        winningThreshold = 0.7f,
        losingMultiplier = 1f,
        winningMultiplier = 2f
    };
    public static CooldownRubberBandConfig High => new()
    {
        enabled = true,
        losingThreshold = 0.5f,
        winningThreshold = 0.65f,
        losingMultiplier = 1.25f,
        winningMultiplier = 2f
    };
}