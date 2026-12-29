using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DebuffRing : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private SphereCollider triggerCol;


    private List<PlayerContext> targets;

    private PlayerContext playerContext;
    private float lifeTime;

    private float currentTime = 0f;

    public void Init(PlayerContext playerContext, float duration, float radius, Sprite sprite)
    {
        this.playerContext = playerContext;
        this.lifeTime = duration;
        image.sprite = sprite;

        triggerCol.radius = radius;
        image.rectTransform.sizeDelta = new Vector2(2 * radius, 2 * radius);

        targets = new List<PlayerContext>();
    }

    // Update is called once per frame
    void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime >= lifeTime)
        {
            playerContext.gameObject.GetComponent<AnimationManager>().SetBool("especial", false);
            ReleaseAll();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerContext otherContext = other.gameObject.GetComponent<PlayerContext>();
        if (otherContext == null || otherContext == playerContext) return;
        AddTarget(otherContext);
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerContext otherContext = other.gameObject.GetComponent<PlayerContext>();
        if (otherContext == null || otherContext == playerContext) return;
        RemoveTarget(otherContext);
    }

    private void AddTarget(PlayerContext otherPlayerContext)
    {
        if (targets.Contains(otherPlayerContext)) return;
        targets.Add(otherPlayerContext);
        otherPlayerContext.BlockItem();
        otherPlayerContext.BlockSkill();
    }

    private void RemoveTarget(PlayerContext otherPlayerContext)
    {
        if (!targets.Remove(otherPlayerContext)) return;
        targets.Remove(otherPlayerContext);
        otherPlayerContext.AllowItem();
        otherPlayerContext.AllowSkill();
    }

    private void ReleaseAll()
    {
        for (int i = targets.Count - 1; i >= 0; i--)
        {
            RemoveTarget(targets[i]);
        }
        targets.Clear();
    }

    private void OnDestroy()
    {
        ReleaseAll();
    }
}
