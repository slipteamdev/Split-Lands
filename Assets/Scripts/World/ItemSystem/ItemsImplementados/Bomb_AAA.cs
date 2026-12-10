using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Bomb_AAA : Item
{
    [SerializeField] private Sprite destruction;
    [SerializeField] private float speed;
    [SerializeField] private Collider collider;

    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private int numberOfBombs;


    private Rigidbody rb;
    private GameObject area;
    private float showAreaTime = 0.25f;

    private bool moving = false;


    public override void Start()
    {
        base.Start();

        area = this.gameObject.transform.GetChild(0).gameObject;
        area.SetActive(false);
    }
    public override void Execute()
    {
        if (PlayerOwner == null) return;

        playerContext = this.PlayerOwner.GetComponent<PlayerContext>(); // Nota de Lucas: Esta asignacion intentaria mirar si se puede hacer en el script base, para no tener que ponerla en todos los objetos

        GameObject canva = GetComponentInParent<Canvas>().gameObject; //busca en el padre y en los padres del padre y asi hasta que lo encuentra

        this.transform.SetParent(canva.transform);

        ItemsManager.RemoveObject(this.gameObject);

        Init(playerContext.Orientation, playerContext.transform.position + new Vector3(playerContext.Orientation.x, playerContext.Orientation.y, 0), playerContext);

        // Mensaje identificador
        Debug.Log($" ha usado el objeto " + $"{ItemName} .");

    }

    public void Init(Vector2 direction, Vector3 initPosition, PlayerContext player)
    {
        collider = GetComponent<Collider>();
        IgnoreSpecificCollisions();

        transform.position = initPosition;

        // LE VAMOS A CREAR ELL PUTO RIGIDBODY CUANDO YA NO TIENE DE PADRE AL JUGADOR XQ SINO PETA, ASI QUE AQUI LE PONGO TOS LOS VALORES DE MIERDA PARA QUE NO EXPLOTE
        rb = this.gameObject.AddComponent<Rigidbody>();
        rb.constraints =
            RigidbodyConstraints.FreezePositionZ |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationY |
            RigidbodyConstraints.FreezeRotationZ;
        rb.useGravity = false;

        this.GetComponent<Collider>().enabled = true;
        rb.linearVelocity = direction * speed;

        //StartCoroutine(ThrowBomb());



        moving = true;
        if (Map.ReadPixelAt(transform.localPosition.x, transform.localPosition.y) != player.Team)
        {
            Explode();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //if (collision.gameObject.CompareTag("MapEdge") || collision.gameObject.CompareTag("Ray") || collision.gameObject.CompareTag("Player")) //si choca con un mesh colider que deberia ser el rayito
        //{
        Explode();
        //}
    }
    private void Update()
    {

        if (moving)
        {
            // Debug.Log(transform.localPosition);
            if (Map.ReadPixelAt(transform.localPosition.x, transform.localPosition.y) != playerContext.Team)
            {
                Explode();
                moving = false;
            }
        }
    }

    private void Explode()
    {
        moving = false;
        rb.linearVelocity = Vector2.zero;
        collider.enabled = false;
        this.gameObject.GetComponent<Image>().enabled = false;

        // SFX
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayBombSFX();
        }

        StartCoroutine(ShowArea());

        float angleStep = 360f / Mathf.Max(1, numberOfBombs);

        for (int i = 0; i < numberOfBombs; i++)
        {
            float startingAngle = i * angleStep * Mathf.Deg2Rad;
            GameObject bombaInit = Instantiate(bombPrefab, this.transform.position, Quaternion.identity, playerContext.canvas.transform);
            Bomb_a bomb_ = bombaInit.GetComponent<Bomb_a>();
            Vector2 throwDirection = new Vector2(Mathf.Cos(startingAngle), Mathf.Sin(startingAngle));
            bomb_.Init(throwDirection, this.transform.position, playerContext, PlayerOwner);
        }
    }

    IEnumerator ShowArea()
    {
        area.SetActive(true);


        float angle = Random.Range(0f, 360f);
        Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        this.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        Map.Draw(this.transform.localPosition, destruction, playerContext.Team, direction);

        yield return new WaitForSeconds(showAreaTime);
        area.SetActive(false);

        Destroy(this.gameObject);
    }

    private void IgnoreSpecificCollisions() // Ignora colisiones con ciertos tipos de objeto para no tocarlos o moverlos
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject p in players)
        {
            if (p == PlayerOwner)
            {
                Collider[] playerCols = p.GetComponentsInChildren<Collider>();
                foreach (Collider col in playerCols)
                {
                    Physics.IgnoreCollision(collider, col, true);
                }
                break;
            }
        }

        GameObject[] items = GameObject.FindGameObjectsWithTag("Item");
        foreach (GameObject i in items)
        {

            Collider[] itemCols = i.GetComponents<Collider>();
            foreach (Collider col in itemCols)
            {
                Physics.IgnoreCollision(collider, col, true);
            }


        }
    }
}
