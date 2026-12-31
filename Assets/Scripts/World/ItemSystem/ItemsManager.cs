using System.Collections.Generic;
using UnityEngine;

public class ItemsManager : MonoBehaviour
{
    public static List<GameObject> allItems = new List<GameObject>();
    private static ItemRandomizer staticRandomizer;

    public static Material[] itemGlows;
    [SerializeField] private Material[] materials; // me cago en la putaaa

    [SerializeField] private ItemRandomizer itemRandomizer;


    // esto es para probarlo
    [SerializeField] private GameObject[] array;
    public void Start()
    {
        allItems = new List<GameObject>();
        foreach (GameObject item in array)
        {
            AddObject(item);
        }
    }

    private void Awake()
    {
        itemGlows = new Material[3];
        for (int i = 0; i < 3; i++)
        {
            itemGlows[i] = materials[i];
        }
        allItems.Clear();
        staticRandomizer = itemRandomizer;
    }

    public static GameObject SpawnRandomItem(Vector3 position, Quaternion rotation, Transform parent, ItemType[] allowedTypes = null, ItemTier[] allowedTiers = null)
    {
        GameObject itemPrefab = staticRandomizer.GetRandomItemPrefab(allowedTypes, allowedTiers);
        if (itemPrefab == null) return null;

        GameObject obj = Instantiate(itemPrefab, position, rotation, parent);
        AddObject(obj);

        return obj;
    }

    public static GameObject SpawnItem(Vector3 position, Quaternion rotation, Transform parent, GameObject prefab)
    {
        if (prefab.GetComponent<Item>() == null) return null;

        GameObject obj = Instantiate(prefab, position, rotation, parent);
        AddObject(obj);

        return obj;
    }


    public static void AddObject(GameObject obj)
    {
        allItems.Add(obj);
        Item item = obj.GetComponent<Item>();
        if (item != null)
        {
            item.ShowGlow();
        }
    }
    public static bool Contains(GameObject obj)
    {
        return allItems.Contains(obj);
    }
    public static void RemoveObject(GameObject obj)
    {
        allItems.Remove(obj);
        Item item = obj.GetComponent<Item>();
        if (item != null)
        {
            item.HideGlow();
        }
    }

    public static bool ItemNear(Vector2 pos, float minDistance)
    {
        GameObject nearest = null;
        float minDist = float.MaxValue;

        foreach (GameObject item in allItems)
        {
            if (item == null) continue;

            Vector2 posicionObjeto;
            RectTransform rect = item.gameObject.transform.GetComponentInParent<Canvas>().gameObject.GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle( // HAY QUE PONER ESTA MIERDA PORQUE SINO NO COMPARA BIEN LAS POSICIONES
                rect,
                item.transform.position,
                null,
                out posicionObjeto
            );
            float distance = Vector2.Distance(posicionObjeto, pos);

            if (distance < minDist)
            {
                //triangle.SetActive(true);

                // triangle.transform.localPosition = nearest.transform.localPosition;

                //triangle.transform.localPosition = posicionObjeto;
                minDist = distance;
                nearest = item;
            }
        }

        if (nearest != null && minDist < minDistance)
        {

            return true;
        }



        return false;
    }

    public static void SetTriangle(Vector2 pos, float catchRadius, GameObject triangle)
    {
        float minDist = float.MaxValue;

        foreach (GameObject item in allItems)
        {
            if (item == null) continue;

            Vector2 posicionObjeto;
            RectTransform rect = item.gameObject.transform.GetComponentInParent<Canvas>().gameObject.GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle( // HAY QUE PONER ESTA MIERDA PORQUE SINO NO COMPARA BIEN LAS POSICIONES
                rect,
                item.transform.position,
                null,
                out posicionObjeto
            );
            float distance = Vector2.Distance(posicionObjeto, pos);

            if (distance < minDist)
            {
                triangle.SetActive(true);

                // triangle.transform.localPosition = nearest.transform.localPosition;
                triangle.transform.localPosition = posicionObjeto;
                minDist = distance;
            }
        }

        if (minDist > catchRadius)
        {

            triangle.SetActive(false);
        }
    }

    public static GameObject TryGetOne(Vector2 pos, float minDistance)
    {
        GameObject nearest = null;
        float minDist = float.MaxValue;

        foreach (GameObject item in allItems)
        {
            if (item == null) continue;

            Vector2 posicionObjeto;
            RectTransform rect = item.gameObject.transform.GetComponentInParent<Canvas>().gameObject.GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle( // HAY QUE PONER ESTA MIERDA PORQUE SINO NO COMPARA BIEN LAS POSICIONES
                rect,
                item.transform.position,
                null,
                out posicionObjeto
            );
            float distance = Vector2.Distance(posicionObjeto, pos);

            if (distance < minDist)
            {
                minDist = distance;
                nearest = item;
            }
        }

        if (nearest != null && minDist < minDistance)
        {

            allItems.Remove(nearest);

            return nearest;
        }

        return null;
    }

    public static void GetItemsInRadius(Transform canvasTransform, Vector3 centerWorldPos, float radius, List<GameObject> results)
    {
        results.Clear();
        Vector2 centerLocal = canvasTransform.InverseTransformPoint(centerWorldPos);
        float sqrRadius = radius * radius;

        for (int i = 0; i < allItems.Count; i++)
        {
            GameObject item = allItems[i];
            if (item == null) continue;

            Vector2 itemLocal = canvasTransform.InverseTransformPoint(item.transform.position);
            if ((itemLocal - centerLocal).sqrMagnitude <= sqrRadius)
            {
                results.Add(item);
            }
        }
    }


}


