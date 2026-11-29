using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Vacuum : Item
{
    [SerializeField] private float pullRadius = 500f; // En unidades del Canvas
    [SerializeField] private float coneAngle = 45f;
    [SerializeField] private float pullSpeed = 450f;  // Unidades del Canvas por segundo
    [SerializeField] private float duration = 7f;

    [SerializeField] private Image windImage;

    [SerializeField] private bool canStealFromPlayers = false; // No implementado aun

    private readonly List<GameObject> itemsInRange = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Execute()
    {
        playerContext = PlayerOwner.GetComponent<PlayerContext>();
        Image image = this.GetComponent<Image>();
        image.enabled = false;
        windImage.rectTransform.position = playerContext.RectTransform.position;
        windImage.fillAmount = coneAngle / 360;
        windImage.rectTransform.sizeDelta = new Vector2(pullRadius * 2f, pullRadius * 2f);

        StartCoroutine(PullItemsRoutine(playerContext.transform, playerContext.canvas.transform));

    }
    private void FilterByCone(Transform canvasTransform, Vector3 centerWorldPos, Vector2 forwardDirection, float coneAngle, List<GameObject> items)
    {
        if (forwardDirection.sqrMagnitude < 0.0001f)
        {
            items.Clear();
            return;
        }

        float charAngleDeg = Mathf.Atan2(forwardDirection.y, forwardDirection.x) * Mathf.Rad2Deg;
        windImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, charAngleDeg - (coneAngle * 0.5f));

        Vector2 dirNormalized = forwardDirection.normalized;
        Vector2 centerLocal = canvasTransform.InverseTransformPoint(centerWorldPos);
        float halfAngle = coneAngle * 0.5f;

        // Recorremos hacia atras para poder usar RemoveAt sin saltar elementos
        for (int i = items.Count - 1; i >= 0; i--)
        {
            Vector2 itemLocal = canvasTransform.InverseTransformPoint(items[i].transform.position);
            Vector2 toItem = itemLocal - centerLocal;

            if (toItem.sqrMagnitude >= 0.0001f && Vector2.Angle(dirNormalized, toItem) > halfAngle)
            {
                items.RemoveAt(i);
            }
        }
    }


    private IEnumerator PullItemsRoutine(Transform objectiveTransform, Transform canvasTransform)
    {
        float elapsed = 0f;
        Vector2 direction = playerContext.orientation;

        while (elapsed < duration)
        {
            if (playerContext.MoveInputAllowed) { direction = playerContext.orientation; }
            Vector3 objectivePosition = objectiveTransform.position;
            // Busca los objetos actualmente en el radio 
            ItemsManager.GetItemsInRadius(playerContext.canvas.transform, playerContext.transform.position, pullRadius, itemsInRange);
            // Filtramos a los que esten dentro del alcance del cono
            FilterByCone(playerContext.canvas.transform, playerContext.transform.position, direction, coneAngle, itemsInRange);

            Vector3 objectiveLocalPos = canvasTransform.InverseTransformPoint(objectivePosition);

            for (int i = 0; i < itemsInRange.Count; i++)
            {
                GameObject item = itemsInRange[i];


                if (item == null || !ItemsManager.Contains(item) || item.IsDestroying()) continue;

                // Si el objeto tiene un padre que no es el Canvas:
                if (item.transform.parent != null && item.transform.parent != canvasTransform)
                {
                    // Si lo lleva un jugador
                    if (item.transform.parent.TryGetComponent<PlayerItemsManager>(out _))
                    {
                        continue;

                    }


                    // Si lo lleva un animal
                    if (item.transform.parent.TryGetComponent<AnimalMovement>(out _))
                    {
                        item.transform.SetParent(canvasTransform, true);
                        item.transform.rotation = Quaternion.identity;
                    }
                }

                Vector3 itemLocalPos = canvasTransform.InverseTransformPoint(item.transform.position);
                Vector3 targetLocalPos = new Vector3(objectiveLocalPos.x, objectiveLocalPos.y, itemLocalPos.z);

                Vector3 nextLocalPos = Vector3.MoveTowards(itemLocalPos, targetLocalPos, pullSpeed * Time.deltaTime);
                item.transform.position = canvasTransform.TransformPoint(nextLocalPos);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}
