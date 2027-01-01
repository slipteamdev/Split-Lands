using UnityEngine;

public class ToxicDustSkill : Skill
{
    [SerializeField] private float duration;
    [SerializeField] private float movementSpeedMultiplier;
    [SerializeField] private float cooldownSpeedMultiplier;
    [SerializeField] private float stunDurationMultiplier;
    [SerializeField] private ClimateEffectInfo visualEffect;

    private UIManager uiManager;

    private void Start()
    {
        visualEffect.duration = duration;
        uiManager = FindAnyObjectByType<UIManager>();
    }
    public override void Execute()
    {
        this.GetComponent<AnimationManager>().SetTrigger("ulti"); // pa la animacion

        PlayerContext other = playerContext.EnemyPlayer.GetComponent<PlayerContext>();

        other.ApplyMovementSpeedModifier(movementSpeedMultiplier, duration);
        other.ApplyCooldownSpeedModifier(cooldownSpeedMultiplier, duration);
        other.ApplyStunDurationModifier(stunDurationMultiplier, duration);
        other.ApplyInvertedControl(duration);
        if (uiManager != null)
        {
            uiManager.SetClimaticEffect(visualEffect, other.Team);
        }

    }



}
