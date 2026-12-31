using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LluviaZumo : Item
{
    [SerializeField] private float duration;

    [SerializeField] private float desvanecimiento = 2f;
    private Image im;

    private Coroutine coroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();
        im = GetComponent<Image>();

    }

    // Update is called once per frame
    public override void Execute()
    {
        if (PlayerOwner == null) return;
        playerContext = this.PlayerOwner.GetComponent<PlayerContext>(); // Nota de Lucas: Esta asignacion intentaria mirar si se puede hacer en el script base, para no tener que ponerla en todos los objetos

        GameObject canva = GetComponentInParent<Canvas>().gameObject; //busca en el padre y en los padres del padre y asi hasta que lo encuentra

        this.transform.SetParent(canva.transform);
        ItemsManager.RemoveObject(this.gameObject);
        StartCoroutine(Desvanecimiento());

        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        coroutine = StartCoroutine(Effect());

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

    IEnumerator Effect()
    {
        Map.ToggleProtection(playerContext.Team, true);
        // meter aquí efecto visual
        yield return new WaitForSeconds(duration);
        Map.ToggleProtection(playerContext.Team, false);
    }

}
