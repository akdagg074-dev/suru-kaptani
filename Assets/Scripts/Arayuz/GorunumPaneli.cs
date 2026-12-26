using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Rütbe atladıkça açılan kaptan görünümleri.
public class GorunumPaneli : MonoBehaviour
{
    [SerializeField] Button[] kartlar;
    [SerializeField] AnaMenu menu;
    [SerializeField] Color secili, normal, kapali;

    void Start()
    {
        for (int i = 0; i < kartlar.Length; i++)
        {
            int no = i;
            kartlar[i].onClick.AddListener(() => Sec(no));
        }
    }

    void OnEnable() => Yenile();

    void Sec(int no)
    {
        Kayit.Veri.gorunum = no;
        Kayit.Kaydet();
        Yenile();
        menu.Yenile();
    }

    void Yenile()
    {
        int rutbe = Kayit.Rutbe(Kayit.Veri.toplamPuan);
        for (int i = 0; i < kartlar.Length; i++)
        {
            bool acik = i <= rutbe;
            var k = kartlar[i];
            k.interactable = acik;
            k.GetComponent<Image>().color = !acik ? kapali : i == Kayit.Veri.gorunum ? secili : normal;
            var balik = k.transform.Find("Balik").GetComponent<Image>();
            balik.sprite = OyunVerisi.I.gorunumler[i];
            balik.color = acik ? Color.white : new Color(0, 0.1f, 0.2f, 0.4f);
            k.transform.Find("Ad").GetComponent<TMP_Text>().text = OyunVerisi.I.rutbeler[i].ad;
            k.transform.Find("Durum").GetComponent<TMP_Text>().text =
                !acik ? Kayit.Bicimle(OyunVerisi.I.rutbeler[i].puan) + " deneyim" : i == Kayit.Veri.gorunum ? "Seçili" : "Seç";
        }
    }
}
