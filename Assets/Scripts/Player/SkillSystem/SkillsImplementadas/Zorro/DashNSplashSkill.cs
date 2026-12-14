using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DashNSplashSkill : Skill
{
    [Header("Atributos Base")]
    [SerializeField] private Sprite BaseDestructionSplash;
    [SerializeField] private Sprite BaseDestructionDash;
    [SerializeField] private float BaseDashDistance = 70f;   // Distancia total a recorrer
    [SerializeField] private float BaseDashSpeed = 500f;
    [SerializeField] private float BaseEndLag = 1f; // Tiempo que el jugador se queda sin poder actuar tras el ataque (balanceo)
    [SerializeField] private float BaseDamageRadius = 2.5f;
    [SerializeField] private float BaseStunTime = 2f;

    [Header("Atributos Berserk")]
    [SerializeField] private Sprite BerserkDestructionSplash;
    [SerializeField] private Sprite BerserkDestructionDash;
    [SerializeField] private float BerserkDashDistance = 100f;   // Distancia total a recorrer
    [SerializeField] private float BerserkDashSpeed = 700f;
    [SerializeField] private float BerserkEndLag = 0.4f; // Tiempo que el jugador se queda sin poder actuar tras el ataque (balanceo)
    [SerializeField] private float BerserkCooldownSpeedMultiplier = 1f;
    [SerializeField] private float BerserkDamageRadius = 5f;
    [SerializeField] private float BerserkStunTime = 3.5f;

    // Variables reales que se usan en ejecucion
    private Sprite destructionSplash;
    private Sprite destructionDash;
    private float dashDistance;   // Distancia total a recorrer
    private float dashSpeed;
    private float endLag; // Tiempo que el jugador se queda sin poder actuar tras el ataque (balanceo)
    private float damageRadius;
    private float stunTime;

    private Rigidbody rb;
    private GameObject area;
    private float showAreaTime = 0.25f;

    private void Start()
    {
        area = this.gameObject.transform.GetChild(0).GetChild(1).gameObject;
        area.SetActive(false);
        rb = playerContext.Rb;
        NormalMode();
    }
    public override void Execute()
    {

        StartCoroutine(Dash());


        // Mensaje identificador
        Debug.Log($"{gameObject.name} ha usado la habilidad " +
                  $"{SkillName} (Tipo: {Type}).");
    }

    IEnumerator Dash()
    {
        //float angle = Random.Range(0f, 360f);
        //Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

        playerContext.BlockMoveInput();
        playerContext.BlockItem();
        playerContext.BlockSkill();

        this.GetComponent<AnimationManager>().SetTrigger("Dash"); // pa la animacion

        float dashDuration = dashDistance / dashSpeed;
        float tiempo = 0f;

        Vector2 dashOrientation = playerContext.Orientation;
        while (tiempo < dashDuration)
        {

            if (destructionDash != null)
            {
                Draw(destructionDash);
            }
            rb.linearVelocity = dashOrientation * dashSpeed;
            tiempo += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate(); ;
        }

        rb.linearVelocity = Vector2.zero;
        this.transform.localRotation = Quaternion.identity;

        this.GetComponent<Movement>().UpdateSpritePos(); //pa que no se vuelva loco


        GameObject rival = playerContext.EnemyPlayer;
        Transform canvasTransform = playerContext.canvas.transform;
        Vector2 selfLocalPos = canvasTransform.InverseTransformPoint(transform.position);
        Vector2 rivalLocalPos = canvasTransform.InverseTransformPoint(rival.transform.position);

        float sqrDistance = (rivalLocalPos - selfLocalPos).sqrMagnitude;
        float sqrRange = damageRadius * damageRadius;

        if (sqrDistance < sqrRange)
        {
            rival.GetComponent<PlayerContext>().Stun(stunTime);
        }

        StartCoroutine(ShowArea());
        //area.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        Draw(destructionSplash);

        this.transform.localRotation = Quaternion.identity;



        yield return new WaitForSeconds(endLag);
        playerContext.AllowMoveInput();
        playerContext.AllowItem();
        playerContext.AllowSkill();
    }

    IEnumerator ShowArea()
    {
        area.SetActive(true);
        yield return new WaitForSeconds(showAreaTime);
        area.SetActive(false);
    }

    public void NormalMode()
    {
        destructionSplash = BaseDestructionSplash;
        destructionDash = BaseDestructionDash;
        dashDistance = BaseDashDistance;
        dashSpeed = BaseDashSpeed;
        endLag = BaseEndLag;
        SelfCooldownMultiplier = 1f;
        area.GetComponent<Image>().sprite = destructionSplash;
        area.transform.localScale = Vector3.one * 2.5f;
        damageRadius = BaseDamageRadius;
        stunTime = BaseStunTime;
    }

    public void BerserkMode()
    {
        destructionSplash = BerserkDestructionSplash;
        destructionDash = BerserkDestructionDash;
        dashDistance = BerserkDashDistance;
        dashSpeed = BerserkDashSpeed;
        endLag = BerserkEndLag;
        SelfCooldownMultiplier = BerserkCooldownSpeedMultiplier;
        area.GetComponent<Image>().sprite = BerserkDestructionSplash;
        area.transform.localScale = Vector3.one * 5f;
        damageRadius = BerserkDamageRadius;
        stunTime = BerserkStunTime;
    }


}
