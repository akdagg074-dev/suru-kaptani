using TMPro;
using UnityEngine;

public class YuzenYazi : MonoBehaviour
{
    [SerializeField] TMP_Text yazi;
    [SerializeField] float sure = 1.1f;
    float gecen;
    float boyut = 1;

    public void Ayarla(string metin, Color renk, float olcek)
    {
        yazi.text = metin;
        yazi.color = renk;
        boyut = olcek;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        gecen += Time.deltaTime;
        float t = gecen / sure;
        transform.position += Vector3.up * (1.6f * (1 - t) * Time.deltaTime);
        transform.localScale = Vector3.one * boyut * Mathf.Min(1, t * 8);
        yazi.alpha = Mathf.Clamp01((1 - t) * 2.5f);
        if (t >= 1) Destroy(gameObject);
    }
}
