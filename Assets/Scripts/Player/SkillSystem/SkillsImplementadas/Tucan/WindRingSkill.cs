using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindRingSkill : Skill
{
    [SerializeField] private float pullRadius = 350f; // En unidades del Canvas
    [SerializeField] private float pullSpeed = 450f;  // Unidades del Canvas por segundo
    [SerializeField] private float duration = 2f;

    [SerializeField] private bool canStealFromPlayers = false; // No implementado aun

    [SerializeField] private GameObject areaIndicatorPref;

    private GameObject areaIndicator;

    private readonly List<GameObject> itemsInRange = new List<GameObject>();
    private Coroutine pullCoroutine;
    public override void Execute()
    {
        this.GetComponent<AnimationManager>().SetBool("especial", true);

        if (pullCoroutine != null)
        {
            StopCoroutine(pullCoroutine);
        }

        // Busca los objetos actualmente en el radio 
        ItemsManager.GetItemsInRadius(playerContext.canvas.transform, playerContext.transform.position, pullRadius, itemsInRange);

        pullCoroutine = StartCoroutine(PullItemsRoutine(playerContext.transform.position, playerContext.canvas.transform));

    }

    private IEnumerator PullItemsRoutine(Vector3 objectivePosition, Transform canvasTransform)
    {
        float elapsed = 0f;

        if (areaIndicatorPref != null)
        {
            areaIndicator = Instantiate(areaIndicatorPref, canvasTransform);

            if (areaIndicator.TryGetComponent<RectTransform>(out RectTransform rect))
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.position = objectivePosition;
                rect.localRotation = Quaternion.identity;
                rect.localScale = Vector3.one;

                float diameter = pullRadius * 2f;
                rect.sizeDelta = new Vector2(diameter, diameter);
            }
        }

        while (elapsed < duration)
        {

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


        if (areaIndicator != null)
        {
            Destroy(areaIndicator);
            areaIndicator = null;
        }
        this.GetComponent<AnimationManager>().SetBool("especial", false);

    }
}
