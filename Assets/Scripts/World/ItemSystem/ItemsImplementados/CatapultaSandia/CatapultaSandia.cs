using UnityEngine;

public class CatapultaSandia : Item
{
    [SerializeField] private int numeroProyectiles = 3;
    [SerializeField] private float anguloDispersion = 45f;

    [SerializeField] private GameObject sandia;

    [SerializeField] private float speed;
    [SerializeField] private float stunTime;
    [SerializeField] private float speedMultiplier;
    [SerializeField] private float speedMultiplierDuration;

    public override void Start()
    {
        base.Start();
    }

    public override void Execute()
    {
        if (PlayerOwner == null) return;
        playerContext = PlayerOwner.GetComponent<PlayerContext>();
        int count = Mathf.Max(1, numeroProyectiles);

        Vector2 baseDirection = playerContext.orientation.normalized;

        float baseAngleRad = Mathf.Atan2(baseDirection.y, baseDirection.x);
        float startAngle = (count > 1) ? -anguloDispersion * 0.5f : 0f;
        float angleStep = (count > 1) ? anguloDispersion / (count - 1) : 0f;

        for (int i = 0; i < count; i++)
        {
            float angleOffset = startAngle + (angleStep * i);
            float finalAngleRad = baseAngleRad + (angleOffset * Mathf.Deg2Rad);
            Vector2 direction = new Vector2(Mathf.Cos(finalAngleRad), Mathf.Sin(finalAngleRad));

            GameObject sandiaInit = Instantiate(sandia, playerContext.transform.position, Quaternion.identity, playerContext.canvas.transform);

            sandiaInit.GetComponent<Sandia>().Init(direction, speed, stunTime, speedMultiplier, speedMultiplierDuration, playerContext);
        }

        ItemsManager.RemoveObject(this.gameObject);
        Destroy(gameObject);
    }


}

