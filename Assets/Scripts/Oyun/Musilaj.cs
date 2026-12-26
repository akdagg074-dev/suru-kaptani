using UnityEngine;

/// Deniz salyası: içinden geçeni yavaşlatır ve yorar. Atılımla dağıtılır.
public class Musilaj : MonoBehaviour
{
    [SerializeField] float yaricap = 1.7f;
    [SerializeField] float ekEnerjiKaybi = 5;
    [SerializeField] SpriteRenderer[] bulutlar;

    bool dagildi;

    void FixedUpdate()
    {
        for (int i = 0; i < bulutlar.Length; i++)
            bulutlar[i].transform.Rotate(0, 0, (i % 2 == 0 ? 6 : -8) * Time.fixedDeltaTime);

        if (dagildi)
        {
            Dagil();
            return;
        }

        var kaptan = BolumYonetici.I.Kaptan;
        if (Vector2.Distance(kaptan.Konum, transform.position) > yaricap) return;
        if (kaptan.Atiliyor)
        {
            dagildi = true;
            Efekt.Duman(transform.position);
            return;
        }
        kaptan.MusilajIcinde = true;
        BolumYonetici.I.EnerjiDegis(-ekEnerjiKaybi * Time.fixedDeltaTime);
    }

    void Dagil()
    {
        foreach (var b in bulutlar)
        {
            var r = b.color;
            r.a -= Time.fixedDeltaTime * 1.5f;
            b.color = r;
            b.transform.localScale *= 1.015f;
        }
        if (bulutlar[0].color.a <= 0) Destroy(gameObject);
    }
}
