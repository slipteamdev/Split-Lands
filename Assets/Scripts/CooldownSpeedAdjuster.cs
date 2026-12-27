using UnityEngine;

public class CooldownSpeedAdjuster : MonoBehaviour
{
    [SerializeField] private float losingThreshold = 0.5f;
    [SerializeField] private float winningThreshold = 0.7f;

    [SerializeField] private float losingMultiplier = 1f;
    [SerializeField] private float winningMultiplier = 2f;

    [SerializeField] private bool enable = true;

    public void Init(GameSettingsData settings)
    {
        CooldownRubberBandConfig config = settings.cooldownRubberBand;
        losingThreshold = config.losingThreshold;
        winningThreshold = config.winningThreshold;

        losingMultiplier = config.losingMultiplier;
        winningMultiplier = config.winningMultiplier;

        enable = config.enabled;
    }

    public void ApplyMapCooldownModifier(PlayerContext playerContext, float progress)
    {
        if (!enable) { return; }
        float multiplier = 1f;
        if (progress < losingThreshold)
        {
            multiplier = (losingMultiplier * (losingThreshold - progress)) + 1;
        }

        if (progress > winningThreshold)
        {
            multiplier = 1 - (winningMultiplier * (progress - winningThreshold));
        }
        playerContext.MapCooldownMultiplier = multiplier;
    }
}
