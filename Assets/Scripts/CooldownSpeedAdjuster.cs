using UnityEngine;

public class CooldownSpeedAdjuster : MonoBehaviour
{
    [SerializeField] private float loosingThreshold = 0.5f;
    [SerializeField] private float winningThreshold = 0.7f;

    [SerializeField] private float loosingMultiplier = 1f;
    [SerializeField] private float winningMultiplier = 2f;

    public void ApplyMapCooldownModifier(PlayerContext playerContext, float progress)
    {
        float multiplier = 1f;
        if (progress < loosingThreshold)
        {
            multiplier = (loosingMultiplier * (loosingThreshold - progress)) + 1;
        }

        if (progress > winningThreshold)
        {
            multiplier = 1 - (winningMultiplier * (progress - winningThreshold));
        }
        playerContext.MapCooldownMultiplier = multiplier;
    }
}
