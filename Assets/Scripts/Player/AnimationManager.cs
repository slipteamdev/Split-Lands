using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [SerializeField] private PlayerContext playerContext;

    [SerializeField] private Animator animator;
    [SerializeField] private RectTransform rectTransform;

    [SerializeField] private AnimatorOverrideController altColorController;

    private float originalScale;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalScale = rectTransform.localScale.x;
        if (playerContext.altColor) UseAlternateColor();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMovementAnimation();
        UpdateVisualDirection();
    }

    public void UseAlternateColor()
    {
        animator.runtimeAnimatorController = altColorController;
    }
    private void UpdateMovementAnimation()
    {
        float currentSpeed = playerContext.Rb.linearVelocity.magnitude;
        animator.SetBool("AndarDerecha", currentSpeed > 0.001f);
    }

    public void SetTrigger(string name)
    {
        animator.SetTrigger(name);
    }
    public void SetBool(string name, bool b)
    {
        animator.SetBool(name, b);
    }

    private void UpdateVisualDirection()
    {
        if (playerContext.MoveInputAllowed && Time.timeScale != 0)
        {
            if (playerContext.orientation.x >= 0.01)
            {
                rectTransform.localScale = new Vector3(originalScale, rectTransform.localScale.y, rectTransform.localScale.z);
            }
            if (playerContext.orientation.x <= -0.01)
            {
                rectTransform.localScale = new Vector3(-originalScale, rectTransform.localScale.y, rectTransform.localScale.z);
            }
        }
    }
}
