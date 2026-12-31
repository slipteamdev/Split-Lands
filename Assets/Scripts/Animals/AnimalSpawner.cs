
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct AnimalSpawnPrefab
{
    public GameObject prefab;
    [Range(0f, 100f)] public float weight;
}
public class AnimalSpawner : MonoBehaviour
{



    public static List<GameObject> allAnimals = new List<GameObject>();
    public static List<GameObject> liras;
    public static List<GameObject> pestes;

    public List<AnimalSpawnPrefab> defaultAnimalList = new List<AnimalSpawnPrefab>();
    private List<AnimalSpawnPrefab> AnimalList = new List<AnimalSpawnPrefab>();

    public List<Transform> puntosSpawn = new List<Transform>();

    private static GameObject animalsParent;

    public float defaultTiempoEntreSpawns = 4f;
    public float defaultMargenDeDesviacion = 0.75f;

    private float tiempoEntreSpawns = 4f;
    private float margenDeDesviacion = 0.75f;

    [SerializeField] GameObject fallBackItem;

    private float tiempoReal;

    private Coroutine revertCoroutine;

    public void Init(float baseTime)
    {
        defaultTiempoEntreSpawns = baseTime;

        RevertToDefault();
    }

    public static void AddPeste(GameObject obj)
    {
        pestes.Add(obj);
    }
    public static void RemovePeste(GameObject obj)
    {
        pestes.Remove(obj);
    }
    public static void AddLira(GameObject obj)
    {
        liras.Add(obj);
    }
    public static void RemoveLira(GameObject obj)
    {
        liras.Remove(obj);
    }
    public static void AddAnimal(GameObject obj)
    {
        allAnimals.Add(obj);
    }
    public static void RemoveAnimal(GameObject obj)
    {
        allAnimals.Remove(obj);
    }
    public void IncreaseSpawnSpeed(float t)
    {
        defaultTiempoEntreSpawns /= 1f + (t / 100);
    }

    public void ChangeSpawnTable(List<AnimalSpawnPrefab> list, float spawnSpeed, float desviacion, float duration)
    {
        AnimalList = list;
        tiempoEntreSpawns = spawnSpeed;
        margenDeDesviacion = desviacion;
        if (revertCoroutine != null) StopCoroutine(revertCoroutine);
        revertCoroutine = StartCoroutine(RevertRoutine(duration));
    }

    private IEnumerator RevertRoutine(float t)
    {
        yield return new WaitForSeconds(t);
        RevertToDefault();
        revertCoroutine = null;
    }

    private void RevertToDefault()
    {
        AnimalList = defaultAnimalList;
        tiempoEntreSpawns = defaultTiempoEntreSpawns;
        margenDeDesviacion = defaultMargenDeDesviacion;
    }
    private void Start()
    {
        animalsParent = this.gameObject;
        allAnimals = new List<GameObject>();
        liras = new List<GameObject>();
        pestes = new List<GameObject>();
        AnimalList = defaultAnimalList;
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            tiempoReal = tiempoEntreSpawns + Random.Range(-margenDeDesviacion, margenDeDesviacion);
            yield return new WaitForSeconds(tiempoReal);

            SpawnAnimal();
        }
    }

    public void SpawnAnimal()
    {
        if (AnimalList.Count == 0 || puntosSpawn.Count == 0)
            return;


        GameObject animalPrefab = GetRandomAnimalPrefab(); //elige un animal aleatorio

        int numPunto;
        int numObjetive;

        if (Random.value < Map.normalicedProgress) // Probabilidad en funcion del resultado de la partida
        {
            numPunto = Random.Range(4, 8);
            numObjetive = Random.Range(0, 4);
        }
        else
        {
            numPunto = Random.Range(0, 4);
            numObjetive = Random.Range(4, 8);
        }
        Transform punto = puntosSpawn[numPunto];

        Vector2 direccion; //aqui les marco la direccion que deben seguir, luego esto se cambiara segun la dificultad de su comportamiento xq seguramente es mejor que vayan a un destino a que sigan una direccion
        if (numPunto < 4) direccion = Vector2.right;
        else direccion = Vector2.left;


        GameObject animal = SpawnSingleAnimal(animalPrefab, punto);
        animal.GetComponent<AnimalMovement>().AssignObjetive(puntosSpawn[numObjetive].position);

        punto = animal.transform.GetChild(0).transform;
        AnimalItemSpawnInfo itemInfo = animal.GetComponent<AnimalItemSpawnInfo>();
        if (itemInfo != null && itemInfo.spawnItem)
        {
            ItemsManager.SpawnRandomItem(punto.position, punto.rotation, animal.transform, allowedTiers: itemInfo.tiers);
        }

        /*if (ItemsManager.SpawnRandomItem(punto.position, punto.rotation, animal.transform) == false)
        {
            ItemsManager.SpawnItem(punto.position, punto.rotation, animal.transform, fallBackItem);
        }
        */
        // queda fijar su rumbo y que lleve un objeto aleatorio de la lista
        // y tambien que vaya actualizando la lista de objetos y mierdas de esas

    }


    public static GameObject SpawnSingleAnimal(GameObject animalPrefab, Transform punto)
    {
        GameObject animal = Instantiate(animalPrefab, punto.position, punto.rotation, animalsParent.transform);
        AddAnimal(animal);
        return animal;
    }

    private GameObject GetRandomAnimalPrefab()
    {
        float totalWeight = 0f;

        for (int i = 0; i < AnimalList.Count; i++)
        {
            totalWeight += AnimalList[i].weight;
        }

        float roll = Random.Range(0f, totalWeight);
        float sum = 0f;

        for (int i = 0; i < AnimalList.Count; i++)
        {
            AnimalSpawnPrefab entry = AnimalList[i];
            if (entry.prefab == null || entry.weight <= 0f) continue;

            sum += entry.weight;
            if (roll < sum)
            {
                return entry.prefab;
            }
        }
        return null;
    }


}
