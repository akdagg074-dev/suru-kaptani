using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BolumSecim : MonoBehaviour
{
    [SerializeField] Button[] duraklar;
    [SerializeField] Sprite doluYildiz, bosYildiz;
    [SerializeField] TMP_Text toplamYildiz, rotaSkoru;

    void Start()
    {
        Ses.MuzikCal(Ses.I.menuMuzigi);
        toplamYildiz.text = Kayit.Veri.ToplamYildiz + " / 9";
        rotaSkoru.text = "Rota skoru: " + Kayit.Bicimle(Kayit.Veri.RotaSkoru);

        for (int i = 0; i < duraklar.Length; i++)
        {
            var bolum = OyunVerisi.I.bolumler[i];
            bool acik = Kayit.BolumAcik(i);
            var d = duraklar[i];
            d.interactable = acik;
            d.onClick.AddListener(() => SahneGecis.Git(bolum.sahne));

            d.transform.Find("Kilit").gameObject.SetActive(!acik);
            d.transform.Find("Simge").GetComponent<Image>().color = acik ? Color.white : new Color(1, 1, 1, 0.25f);
            d.transform.Find("Rekor").GetComponent<TMP_Text>().text =
                !acik ? "Önceki durağı tamamla" : Kayit.Veri.enIyi[i] > 0 ? "Rekor: " + Kayit.Bicimle(Kayit.Veri.enIyi[i]) : "Yeni durak!";
            for (int y = 0; y < 3; y++)
                d.transform.Find("Yildizlar").GetChild(y).GetComponent<Image>().sprite = y < Kayit.Veri.yildiz[i] ? doluYildiz : bosYildiz;
        }
    }

    public void Geri() => SahneGecis.Git("AnaMenu");
}
