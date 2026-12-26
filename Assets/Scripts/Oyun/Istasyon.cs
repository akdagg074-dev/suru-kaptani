using System.Collections;
using UnityEngine;

/// Tedavi istasyonu: sürüdeki balıkları sırayla teslim alır.
public class Istasyon : MonoBehaviour
{
    [SerializeField] Transform halka;
    [SerializeField] Transform teslimNoktasi;
    [SerializeField] float teslimAraligi = 0.16f;

    bool mesgul;
    float nabiz;

    void Update()
    {
        nabiz = Mathf.MoveTowards(nabiz, 0, Time.deltaTime * 2);
        halka.localScale = Vector3.one * (1 + Mathf.Sin(Time.time * 2) * 0.02f + nabiz * 0.12f);
    }

    void OnTriggerStay2D(Collider2D diger)
    {
        if (mesgul || !diger.TryGetComponent(out KaptanBalik kaptan)) return;
        if (kaptan.Suru.Count > 0 && BolumYonetici.I.Oynaniyor) StartCoroutine(TeslimAl(kaptan));
    }

    IEnumerator TeslimAl(KaptanBalik kaptan)
    {
        mesgul = true;
        int sira = 0;
        while (kaptan.Suru.Count > 0 && BolumYonetici.I.Oynaniyor)
        {
            var balik = kaptan.Suru[0];
            kaptan.Suru.RemoveAt(0);
            sira++;
            nabiz = 1;
            balik.TeslimEt(teslimNoktasi.position);
            BolumYonetici.I.BalikTeslimEdildi(balik.Tur, sira, teslimNoktasi.position);
            yield return new WaitForSeconds(teslimAraligi);
        }
        BolumYonetici.I.TeslimatBitti();
        mesgul = false;
    }
}
