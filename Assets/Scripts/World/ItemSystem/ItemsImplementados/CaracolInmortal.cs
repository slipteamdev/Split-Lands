using UnityEngine;

public class CaracolInmortal : Item
{

    [SerializeField] private float lifetime = 30f;
    [SerializeField] private float stunTime = 7f;
    private float currentTime = 0f;


    private bool moving = false;
    private AnimalMovement am;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();
    }

    public override void Execute()
    {
        if (PlayerOwner == null) return;
        playerContext = this.PlayerOwner.GetComponent<PlayerContext>(); // Nota de Lucas: Esta asignacion intentaria mirar si se puede hacer en el script base, para no tener que ponerla en todos los objetos

        GameObject canva = GetComponentInParent<Canvas>().gameObject; //busca en el padre y en los padres del padre y asi hasta que lo encuentra

        this.transform.SetParent(canva.transform);

        ItemsManager.RemoveObject(this.gameObject);

        Vector2 direction = playerContext.Orientation;
        transform.position = playerContext.transform.position + new Vector3(direction.x, direction.y, 0);

        am = this.gameObject.GetComponent<AnimalMovement>();
        if (am != null)
        {
            am.enabled = true;
            am.AssignObjetive(playerContext.EnemyPlayer.transform.position);
        }

        moving = true;
    }

    Vector2 obj;
    private void Update()
    {

        if (!moving) return;

        currentTime += Time.deltaTime;

        if (currentTime > lifetime)
        {
            moving = false;
            am.enabled = false;


            // meter animacion de muerte del caracol


            Die();
        }



        am.AssignObjetive(playerContext.EnemyPlayer.transform.position);

    }

    private void Die()
    {

        AnimalSpawner.RemoveAnimal(this.gameObject);
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!moving) return;
        if (other.gameObject == PlayerOwner) return; // Si se descomenta esta linea, solo reaccionara al chocar contra el otro jugador

        if (other.CompareTag("Player"))
        {
            Debug.Log($"Impacto contra: {other.gameObject.name}");
            other.GetComponent<PlayerContext>().Stun(stunTime);
            Die();
        }
    }
}
