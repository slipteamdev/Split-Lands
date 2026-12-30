using UnityEngine;

public class Sandia : MonoBehaviour
{
    Vector2 direction;
    float speed;
    private Rigidbody rb;

    private float stunTime;
    private float speedMultiplier;
    private float speedMultiplierDuration;
    private PlayerContext playerContext;

    [SerializeField] private Collider solidCollider;
    [SerializeField] private Collider triggerCollider;


    bool moving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Init(Vector2 direction, float speed, float stunTime, float speedMultiplier, float speedMultiplierDuration, PlayerContext playerContext)
    {
        this.direction = direction;
        this.speed = speed;
        this.stunTime = stunTime;
        this.speedMultiplier = speedMultiplier;
        this.speedMultiplierDuration = speedMultiplierDuration;
        this.playerContext = playerContext;

        rb = GetComponent<Rigidbody>();
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //transform.rotation = Quaternion.Euler(0f, 0f, angle);

        rb = this.gameObject.AddComponent<Rigidbody>();
        rb.constraints =
            RigidbodyConstraints.FreezePositionZ |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationY |
            RigidbodyConstraints.FreezeRotationZ;
        rb.useGravity = false;

        solidCollider.enabled = true;
        triggerCollider.enabled = true;
        IgnoreSpecificCollisions();

        rb.linearVelocity = direction * speed;

        moving = true;


    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Asegura que tras cada rebote mantenga la velocidad constante sin perder energia por rebotes o amortiguamiento
        if (moving && rb != null && rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            rb.linearVelocity = direction * speed;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!moving) return;
        //if (collision.gameObject.CompareTag("MapEdge"))
        //{
        Destroy(gameObject);
        //}
    }

    private void OnTriggerEnter(Collider other) // Esto solo se activa con el segundo collider de la concha, y se usa para interactuar con jugadores sin moverlos por fisicas
    {
        if (!moving) return;

        if (other.CompareTag("Player"))
        {
            PlayerContext otherContext = other.GetComponent<PlayerContext>();
            if (otherContext == playerContext) return;
            Debug.Log($"Impacto contra: {other.gameObject.name}");
            otherContext.Stun(stunTime);
            otherContext.ApplyMovementSpeedModifier(speedMultiplier, speedMultiplierDuration);
            Destroy(gameObject);
        }
    }

    private void IgnoreSpecificCollisions() // Ignora colisiones con ciertos tipos de objeto para no tocarlos o moverlos
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject p in players)
        {
            Collider[] playerCols = p.GetComponentsInChildren<Collider>();
            foreach (Collider col in playerCols)
            {
                Physics.IgnoreCollision(solidCollider, col, true);
            }
        }

        GameObject[] rays = GameObject.FindGameObjectsWithTag("Ray");
        foreach (GameObject rayObj in rays)
        {
            Collider[] rayColliders = rayObj.GetComponentsInChildren<Collider>();
            foreach (Collider col in rayColliders)
            {
                Physics.IgnoreCollision(solidCollider, col, true);
            }
        }

        GameObject[] items = GameObject.FindGameObjectsWithTag("Item");
        foreach (GameObject i in items)
        {

            Collider[] itemCols = i.GetComponents<Collider>();
            foreach (Collider col in itemCols)
            {
                Physics.IgnoreCollision(solidCollider, col, true);
            }


        }
    }

}
