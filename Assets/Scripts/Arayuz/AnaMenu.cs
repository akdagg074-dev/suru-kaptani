using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnaMenu : MonoBehaviour
{
    [Header("Oyuncu kartı")]
    [SerializeField] Image avatar;
    [SerializeField] TMP_Text ad, rutbe, deneyim;
    [SerializeField] Image deneyimDolgu;

    [Header("Günlük görev")]
    [SerializeField] TMP_Text gorevMetni, gorevIlerleme, seri;
    [SerializeField] Image gorevDolgu;

    [Header("Paneller")]
    [SerializeField] Panel isimPaneli;
    [SerializeField] TMP_InputField isimGirdisi;
    [SerializeField] GameObject isimKapat;
    [SerializeField] GameObject cikisDugmesi;

    void Start()
    {
        Ses.MuzikCal(Ses.I.menuMuzigi);
#if UNITY_WEBGL
        cikisDugmesi.SetActive(false);
#endif
        Yenile();
        if (!Kayit.OyuncuVar) IsimSor();
    }

    public void Yenile()
    {
        var v = Kayit.Veri;
        var rutbeler = OyunVerisi.I.rutbeler;
        int r = Kayit.Rutbe(v.toplamPuan);
        avatar.sprite = OyunVerisi.I.gorunumler[v.gorunum];
        ad.text = v.ad;
        rutbe.text = rutbeler[r].ad;
        if (r + 1 < rutbeler.Length)
        {
            int bas = rutbeler[r].puan, son = rutbeler[r + 1].puan;
            deneyimDolgu.fillAmount = (float)(v.toplamPuan - bas) / (son - bas);
            deneyim.text = Kayit.Bicimle(v.toplamPuan) + " / " + Kayit.Bicimle(son);
        }
        else
        {
            deneyimDolgu.fillAmount = 1;
            deneyim.text = Kayit.Bicimle(v.toplamPuan);
        }

        var gorev = Kayit.GununGorevi();
        gorevMetni.text = gorev.metin;
        gorevDolgu.fillAmount = (float)v.gorevIlerleme / gorev.hedef;
        gorevIlerleme.text = v.gorevBitti ? "Tamamlandı!" : v.gorevIlerleme + " / " + gorev.hedef;
        seri.text = v.seri + " gün seri";
    }

    public void IsimSor()
    {
        isimKapat.SetActive(Kayit.OyuncuVar);
        isimGirdisi.text = Kayit.OyuncuVar ? Kayit.Veri.ad : "";
        isimPaneli.Ac();
        isimGirdisi.ActivateInputField();
    }

    public void IsimKaydet()
    {
        string isim = isimGirdisi.text.Trim();
        if (isim == "") isim = "Kaptan";
        Kayit.OyuncuSec(isim);
        isimPaneli.Kapat();
        Yenile();
    }

    public void Oyna() => SahneGecis.Git("BolumSecim");
    public void Akvaryum() => SahneGecis.Git("Akvaryum");
    public void Cikis() => Application.Quit();
}
