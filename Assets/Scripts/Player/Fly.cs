using UnityEngine;

public class Fly : MonoBehaviour
{
    [SerializeField] private Collider collider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] rays = GameObject.FindGameObjectsWithTag("Ray");
        foreach (GameObject rayObj in rays)
        {
            Collider[] rayColliders = rayObj.GetComponentsInChildren<Collider>();
            foreach (Collider col in rayColliders)
            {
                Physics.IgnoreCollision(collider, col, true);
            }
        }
    }

}
