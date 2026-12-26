using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Kurtarılan türlerin yüzdüğü kişisel akvaryum ve bilgi kartları.
public class AkvaryumEkrani : MonoBehaviour
{
    const int TurBasinaEnCok = 4;

    [SerializeField] Button[] kartlar;
    [SerializeField] TMP_Text baslik, deniz, bilgi, sayi, ilerleme;
    [SerializeField] Image buyukGorsel;
    [SerializeField] VitrinBaligi balikPrefab;
    [SerializeField] Rect havuz;
    [SerializeField] string siteAdresi = "https://www.istanbulakvaryum.com";

    void Start()
    {
        Ses.MuzikCal(Ses.I.menuMuzigi);
        var turler = OyunVerisi.I.turler;
        int acik = 0;
        int ilk = -1;
        for (int i = 0; i < turler.Length; i++)
        {
            int no = i;
            int adet = Kayit.Veri.turler[i];
            var gorsel = kartlar[i].transform.Find("Gorsel").GetComponent<Image>();
            gorsel.sprite = turler[i].gorsel;
            gorsel.color = adet > 0 ? Color.white : new Color(0.05f, 0.2f, 0.3f, 0.5f);
            kartlar[i].onClick.AddListener(() => Goster(no));
            if (adet == 0) continue;
            acik++;
            if (ilk < 0) ilk = i;
            for (int k = 0; k < Mathf.Min(adet, TurBasinaEnCok); k++)
                Instantiate(balikPrefab).Kur(turler[i], havuz);
        }
        ilerleme.text = acik + " / " + turler.Length + " tür";
        Goster(Mathf.Max(ilk, 0));
    }

    void Goster(int no)
    {
        var t = OyunVerisi.I.turler[no];
        int adet = Kayit.Veri.turler[no];
        bool acik = adet > 0;
        baslik.text = acik ? t.ad : "???";
        deniz.text = t.deniz;
        bilgi.text = acik ? t.bilgi : "Bu dostu henüz kurtarmadın. " + t.deniz + " durağında seni bekliyor!";
        sayi.text = acik ? "Kurtarılan: " + adet : "";
        buyukGorsel.sprite = t.gorsel;
        buyukGorsel.color = acik ? Color.white : new Color(0.05f, 0.2f, 0.3f, 0.5f);
    }

    public void Geri() => SahneGecis.Git("AnaMenu");
    public void SiteyiAc() => Application.OpenURL(siteAdresi);
}
