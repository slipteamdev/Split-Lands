using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SquirrelParty : Item
{
    private AnimalSpawner spawner;
    [SerializeField] private List<AnimalSpawnPrefab> list;
    [SerializeField] private float spawnSpeed;
    [SerializeField] private float desviacion;
    [SerializeField] private float duration;

    [SerializeField] private float desvanecimiento;
    private Image im;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();

        im = GetComponent<Image>();
    }
    public override void Execute()
    {
        spawner = FindAnyObjectByType<AnimalSpawner>();
        spawner.ChangeSpawnTable(list, spawnSpeed, desviacion, duration);
        ItemsManager.RemoveObject(this.gameObject);

        GameObject canva = GetComponentInParent<Canvas>().gameObject; //busca en el padre y en los padres del padre y asi hasta que lo encuentra
        this.transform.SetParent(canva.transform);

        StartCoroutine(Desvanecimiento());
    }

    IEnumerator Desvanecimiento()
    {
        Color colorInicial = im.color;
        Color colorFinal = colorInicial;
        colorFinal.a = 0f;

        Vector3 escalaInicial = im.transform.localScale;
        Vector3 escalaFinal = escalaInicial * 2.5f;

        float tiempo = 0f;
        while (tiempo < desvanecimiento)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / desvanecimiento;

            im.color = Color.Lerp(colorInicial, colorFinal, t);
            im.transform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, t);

            yield return null;
        }
        im.color = colorFinal;
        im.transform.localScale = escalaFinal;

    }

}
