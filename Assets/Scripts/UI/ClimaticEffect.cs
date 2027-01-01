using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct ClimateEffectInfo
{
    public Sprite[] sprites;
    public float duration;
    public int fps;
}
public class ClimaticEffect : MonoBehaviour
{
    private Image image;
    private Sprite[] sprites;
    private int spriteIndex = 0;

    private float lifeTime = 0;
    private float time = 0;

    private int fps = 0;

    private bool destroy = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Init(ClimateEffectInfo info, bool destroy)
    {
        image = GetComponent<Image>();
        sprites = info.sprites;
        lifeTime = info.duration;
        this.fps = info.fps;
        this.destroy = destroy;

        StartCoroutine(animation());

    }

    private IEnumerator animation()
    {
        float frameDuration = 1f / Mathf.Max(0.01f, fps);
        WaitForSeconds wait = new WaitForSeconds(frameDuration);
        if (!destroy)
        {
            while (true)
            {
                image.sprite = sprites[spriteIndex];
                spriteIndex = (spriteIndex + 1) % sprites.Length;
                yield return wait;
            }
        }
        else
        {
            float endTime = Time.time + lifeTime;
            while (Time.time < endTime)
            {
                time += Time.deltaTime;
                image.sprite = sprites[spriteIndex];
                spriteIndex = (spriteIndex + 1) % sprites.Length;
                yield return wait;
            }
            Destroy(gameObject);
        }
    }
}
