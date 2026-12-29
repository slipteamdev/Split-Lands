using UnityEngine;

public class DebuffRingSkill : Skill
{
    [SerializeField] private GameObject debuffRingPrefab;
    [SerializeField] private Sprite debuffRingSprite;
    [SerializeField] private float duration;
    [SerializeField] private float radius;
    public override void Execute()
    {
        this.GetComponent<AnimationManager>().SetBool("especial", true); // pa la animacion
        GameObject debuffRing = Instantiate(debuffRingPrefab, transform);
        debuffRing.GetComponent<DebuffRing>().Init(playerContext, duration, radius, debuffRingSprite);
    }
}
