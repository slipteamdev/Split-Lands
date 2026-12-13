using UnityEngine;

public class ToxicDustSkill : Skill
{
    [SerializeField] private float duration;
    [SerializeField] private float movementSpeedMultiplier;
    [SerializeField] private float cooldownSpeedMultiplier;
    [SerializeField] private float stunDurationMultiplier;
    public override void Execute()
    {
        this.GetComponent<AnimationManager>().SetTrigger("ulti"); // pa la animacion

        PlayerContext other = playerContext.EnemyPlayer.GetComponent<PlayerContext>();

        other.ApplyMovementSpeedModifier(movementSpeedMultiplier, duration);
        other.ApplyCooldownSpeedModifier(cooldownSpeedMultiplier, duration);
        other.ApplyStunDurationModifier(stunDurationMultiplier, duration);
        other.ApplyInvertedControl(duration);

    }


}
