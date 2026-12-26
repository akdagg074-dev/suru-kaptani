using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Rozet, görev ve rütbe bildirimlerini sırayla ekranın üstünden indirir.
public class Bildirim : MonoBehaviour
{
    static Bildirim I;

    [SerializeField] RectTransform kart;
    [SerializeField] Image ikon;
    [SerializeField] TMP_Text baslik;
    [SerializeField] TMP_Text aciklama;
    [SerializeField] Sprite gorevIkonu;
    [SerializeField] float gizliY = 220, acikY = -30;

    struct Oge { public Sprite ikon; public string baslik, aciklama; public AudioClip ses; }
    readonly Queue<Oge> sira = new Queue<Oge>();
    bool gosteriyor;

    public static Sprite GorevIkonu => I.gorevIkonu;

    void Awake()
    {
        I = this;
        kart.gameObject.SetActive(false);
    }

    public static void Goster(Sprite ikon, string baslik, string aciklama, AudioClip ses)
    {
        I.sira.Enqueue(new Oge { ikon = ikon, baslik = baslik, aciklama = aciklama, ses = ses });
        if (!I.gosteriyor) I.StartCoroutine(I.Akis());
    }

    IEnumerator Akis()
    {
        gosteriyor = true;
        while (sira.Count > 0)
        {
            var o = sira.Dequeue();
            ikon.sprite = o.ikon;
            baslik.text = o.baslik;
            aciklama.text = o.aciklama;
            kart.gameObject.SetActive(true);
            Ses.Cal(o.ses);
            yield return Kaydir(gizliY, acikY);
            yield return new WaitForSecondsRealtime(2.4f);
            yield return Kaydir(acikY, gizliY);
            kart.gameObject.SetActive(false);
        }
        gosteriyor = false;
    }

    IEnumerator Kaydir(float bas, float son)
    {
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime * 3.5f)
        {
            kart.anchoredPosition = new Vector2(0, Mathf.Lerp(bas, son, Mathf.SmoothStep(0, 1, t)));
            yield return null;
        }
        kart.anchoredPosition = new Vector2(0, son);
    }
}
