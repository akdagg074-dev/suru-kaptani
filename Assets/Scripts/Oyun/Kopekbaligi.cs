using UnityEngine;

/// Noktalar arasında devriye gezer, sürü yaklaşınca kısa süre kovalar.
public class Kopekbaligi : MonoBehaviour
{
    enum Durum { Devriye, Uyari, Kovala, Dinlen }

    [SerializeField] Vector2[] noktalar;
    [SerializeField] float devriyeHizi = 2f;
    [SerializeField] float kovalamaHizi = 4.6f;
    [SerializeField] float gorus = 6f;
    [SerializeField] float yaricap = 0.75f;
    [SerializeField] float enerjiKaybi = 18;
    [SerializeField] SpriteRenderer gorsel;
    [SerializeField] GameObject unlem;

    Durum durum;
    float sayac;
    int sira;
    Vector2 konum;

    void Awake()
    {
        konum = transform.position;
        unlem.SetActive(false);
    }

    void FixedUpdate()
    {
        var kaptan = BolumYonetici.I.Kaptan;
        sayac -= Time.fixedDeltaTime;
        Vector2 hedef = noktalar[sira];
        float hiz = devriyeHizi;

        switch (durum)
        {
            case Durum.Devriye:
                if (Vector2.Distance(konum, hedef) < 0.2f) sira = (sira + 1) % noktalar.Length;
                if (BolumYonetici.I.Oynaniyor && !kaptan.Dokunulmaz && Vector2.Distance(konum, kaptan.Konum) < gorus)
                {
                    Gec(Durum.Uyari, 0.7f);
                    unlem.SetActive(true);
                    Ses.Cal(Ses.I.uyari, 0.8f);
                }
                break;
            case Durum.Uyari:
                hedef = kaptan.Konum;
                hiz = 0;
                if (sayac <= 0) Gec(Durum.Kovala, 4f);
                break;
            case Durum.Kovala:
                hedef = EnYakin(kaptan);
                hiz = kovalamaHizi;
                if (sayac <= 0 || !BolumYonetici.I.Oynaniyor) Dinlen();
                break;
            case Durum.Dinlen:
                hiz = devriyeHizi * 0.7f;
                if (sayac <= 0) Gec(Durum.Devriye, 0);
                break;
        }

        Vector2 fark = hedef - konum;
        if (Mathf.Abs(fark.x) > 0.1f) gorsel.flipX = fark.x > 0; // görsel sola bakıyor
        konum = Vector2.MoveTowards(konum, hedef, hiz * Time.fixedDeltaTime);
        transform.position = konum + new Vector2(0, Mathf.Sin(Time.time * 3) * 0.08f);

        if (durum != Durum.Dinlen && kaptan.TehlikeTemasi(konum, yaricap, enerjiKaybi)) Dinlen();
    }

    Vector2 EnYakin(KaptanBalik kaptan)
    {
        Vector2 en = kaptan.Konum;
        foreach (var b in kaptan.Suru)
            if (Vector2.Distance(konum, b.transform.position) < Vector2.Distance(konum, en)) en = b.transform.position;
        return en;
    }

    void Dinlen()
    {
        unlem.SetActive(false);
        Gec(Durum.Dinlen, 4f);
    }

    void Gec(Durum yeni, float sure)
    {
        durum = yeni;
        sayac = sure;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        for (int i = 0; i < noktalar.Length; i++)
            Gizmos.DrawLine(noktalar[i], noktalar[(i + 1) % noktalar.Length]);
    }
}
