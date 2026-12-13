using System.Collections;
using UnityEngine;

public class Splash : Skill
{
    [SerializeField] private Sprite destruction;

    [SerializeField] private GameObject area;
    private float showAreaTime = 0.25f;

    private void Start()
    {
        area.SetActive(false);
    }
    public override void Execute()
    {
        this.GetComponent<AnimationManager>().SetTrigger("basico"); // pa la animacion

        Map.Draw(this.transform.localPosition, destruction, playerContext.Team, playerContext.Orientation);
        area.SetActive(true);
        StartCoroutine(hideArea());


        // Mensaje identificador
        Debug.Log($"{gameObject.name} ha usado la habilidad " +
                  $"{SkillName} (Tipo: {Type}).");
    }

    IEnumerator hideArea()
    {
        yield return new WaitForSeconds(showAreaTime);
        area.SetActive(false);
    }
}
