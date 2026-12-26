using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LiderlikPaneli : MonoBehaviour
{
    const int SatirSayisi = 8;

    [SerializeField] Transform liste;
    [SerializeField] GameObject sablon;
    [SerializeField] TMP_Text altBilgi;
    [SerializeField] Sprite[] madalyalar;
    [SerializeField] Color normal, benim;

    void OnEnable()
    {
        foreach (Transform c in liste) if (c.gameObject != sablon) Destroy(c.gameObject);

        var skorlar = Kayit.Skorlar();
        string ad = Kayit.Veri.ad;
        for (int i = 0; i < skorlar.Count && i < SatirSayisi; i++)
        {
            var satir = Instantiate(sablon, liste).transform;
            satir.gameObject.SetActive(true);
            satir.GetComponent<Image>().color = skorlar[i].ad == ad ? benim : normal;
            satir.Find("Sira").GetComponent<TMP_Text>().text = i < madalyalar.Length ? "" : (i + 1).ToString();
            var madalya = satir.Find("Madalya").GetComponent<Image>();
            madalya.enabled = i < madalyalar.Length;
            if (madalya.enabled) madalya.sprite = madalyalar[i];
            satir.Find("Ad").GetComponent<TMP_Text>().text = skorlar[i].ad;
            satir.Find("Puan").GetComponent<TMP_Text>().text = Kayit.Bicimle(skorlar[i].puan);
        }

        int yer = skorlar.FindIndex(s => s.ad == ad);
        if (yer < 0) altBilgi.text = "Tabloya girmek için bir bölüm bitir.";
        else if (yer == 0) altBilgi.text = "Zirvedesin! Denizlerin en iyi kaptanı sensin.";
        else altBilgi.text = (yer + 1) + ". sıradasın. Üstündeki " + skorlar[yer - 1].ad + " ile aranda "
            + Kayit.Bicimle(skorlar[yer - 1].puan - skorlar[yer].puan + 1) + " puan var.";
    }
}
