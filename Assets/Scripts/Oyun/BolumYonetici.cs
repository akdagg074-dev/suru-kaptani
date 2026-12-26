using System.Collections;
using UnityEngine;

/// Bir bölümün akışını yönetir: hikâye, enerji, puan, hedef ve bitiş.
public class BolumYonetici : MonoBehaviour
{
    public static BolumYonetici I { get; private set; }

    const int CopPuani = 10;
    const int KatilmaPuani = 20;
    const int TeslimPuani = 50;
    const int HasarsizPuani = 300;
    const int YildizPuani = 200;
    const int SoruPuani = 250;

    [SerializeField] int bolumNo;
    [SerializeField] KaptanBalik kaptan;
    [SerializeField] OyunArayuz arayuz;
    [SerializeField] Rect alan = new Rect(0, 0, 40, 16);
    [Range(0.5f, 1f)] [SerializeField] float temizlikYildizi = 0.8f;

    public BolumBilgisi Bilgi => OyunVerisi.I.bolumler[bolumNo];
    public int BolumNo => bolumNo;
    public KaptanBalik Kaptan => kaptan;
    public Rect Alan => alan;

    public bool Oynaniyor { get; private set; }
    public bool Duraklatildi { get; private set; }
    public float Enerji { get; private set; } = 100;
    public int Puan { get; private set; }
    public int Teslim { get; private set; }
    public int ToplamBalik { get; private set; }
    public int Cop { get; private set; }
    public int ToplamCop { get; private set; }
    public bool HedefTamam => Teslim >= Bilgi.hedefBalik;
    public float Temizlik => ToplamCop == 0 ? 1 : (float)Cop / ToplamCop;
    public float TemizlikYildizi => temizlikYildizi;

    int vurulma;
    int copSerisi;
    float sonCopZamani;
    bool enerjiUyarisi;
    bool ilkBalik;

    void Awake()
    {
        I = this;
    }

    void Start()
    {
        foreach (var b in FindObjectsByType<SuruBaligi>(FindObjectsSortMode.None))
        {
            ToplamBalik++;
            if (b.Sikismis) ToplamCop++;
        }
        ToplamCop += FindObjectsByType<Cop>(FindObjectsSortMode.None).Length;

        Ses.MuzikCal(Bilgi.muzik, Bilgi.muzikHizi);
        arayuz.HikayeGoster(Bilgi.ad, Bilgi.hikaye, Basla);
    }

    void Basla()
    {
        Oynaniyor = true;
        arayuz.OyunBasladi();
        if (bolumNo == 0 && !Kayit.Veri.egitimGoruldu)
        {
            Kayit.Veri.egitimGoruldu = true;
            Kayit.Kaydet();
            StartCoroutine(Egitim());
        }
        else arayuz.Konus("Hedef: en az " + Bilgi.hedefBalik + " balığı tedavi istasyonuna ulaştır. " + Bilgi.yeniOge);
    }

    IEnumerator Egitim()
    {
        arayuz.Konus("<b>WASD</b> ya da <b>ok tuşlarıyla</b> yüz. İstersen fareyi basılı tutarak da yön verebilirsin.", 6);
        yield return new WaitForSeconds(6.5f);
        if (!ilkBalik) arayuz.Konus("Baloncuktaki balıklara dokun, peşine takılsınlar. Çöpleri de topla!", 6);
        yield return new WaitForSeconds(7f);
        arayuz.Konus("<b>Boşluk</b> ya da <b>sağ tık</b> ile atılırsın. Enerjin azalınca hava kabarcıklarını yakala.", 6);
    }

    void Update()
    {
        if (!Oynaniyor) return;
        if (Giris.Duraklat) Duraklat(!Duraklatildi);
        if (Duraklatildi) return;

        EnerjiDegis(-Bilgi.enerjiAzalmasi * Time.deltaTime);
        if (HedefTamam && Giris.Bitir) BolumuTamamla();
    }

    public void Duraklat(bool durum)
    {
        if (!Oynaniyor) return;
        Duraklatildi = durum;
        Time.timeScale = durum ? 0 : 1;
        arayuz.DuraklatmaGoster(durum);
    }

    // ---------- Olaylar ----------

    public void EnerjiDegis(float miktar)
    {
        if (!Oynaniyor) return;
        Enerji = Mathf.Clamp(Enerji + miktar, 0, 100);

        if (Enerji > 35) enerjiUyarisi = false;
        else if (Enerji < 25 && !enerjiUyarisi)
        {
            enerjiUyarisi = true;
            Ses.Cal(Ses.I.uyari);
            arayuz.Konus("Enerjin azalıyor! Hemen bir hava kabarcığı bul ya da istasyona balık götür.");
        }

        if (Enerji > 0) return;
        if (HedefTamam) BolumuTamamla(); else Kaybet();
    }

    void PuanEkle(int miktar, Vector3 yer, Color renk, float boyut = 1)
    {
        Puan += miktar;
        Efekt.Yazi(yer + Vector3.up * 0.5f, "+" + miktar, renk, boyut);
    }

    public void CopToplandi(Vector3 yer)
    {
        Cop++;
        copSerisi = Time.time - sonCopZamani < 2.5f ? Mathf.Min(copSerisi + 1, 5) : 1;
        sonCopZamani = Time.time;
        PuanEkle(CopPuani * copSerisi, yer, new Color(1, 0.95f, 0.55f), 0.8f + copSerisi * 0.08f);
        EnerjiDegis(2);
        Ses.Cal(Ses.I.cop, 0.9f + copSerisi * 0.12f);

        Kayit.Veri.toplamCop++;
        Kayit.GorevIlerlet(GorevTuru.CopTopla, 1);
        if (Kayit.Veri.toplamCop >= 100) Kayit.RozetVer("cop_avcisi");
        if (Cop == ToplamCop) Kayit.RozetVer("temiz_deniz");
        HepsiBittiMi();
    }

    public void GirdapSokuldu(Vector3 yer)
    {
        PuanEkle(250, yer, new Color(0.6f, 1, 0.9f), 1.5f);
        Ses.Cal(Ses.I.dogru);
        arayuz.Konus("Girdabı besleyen çöpler bitti, girdap dağıldı! Harika iş, Kaptan.");
    }

    public void BalikKatildi(Vector3 yer, bool ilkKez)
    {
        if (ilkKez) PuanEkle(KatilmaPuani, yer, Color.white);
        Ses.Cal(Ses.I.katil, Mathf.Min(0.9f + kaptan.Suru.Count * 0.06f, 1.7f));
        if (ilkBalik) return;
        ilkBalik = true;
        arayuz.Konus(Bilgi.ilkBalikSozu, 6);
    }

    /// Aynı seferde kaçıncı balıksa o kadar çok puan getirir.
    public void BalikTeslimEdildi(int tur, int siradaki, Vector3 yer)
    {
        Teslim++;
        PuanEkle(TeslimPuani * siradaki, yer, new Color(0.55f, 1, 0.7f), 1 + siradaki * 0.06f);
        EnerjiDegis(6);
        Ses.Cal(Ses.I.teslim, Mathf.Min(0.85f + siradaki * 0.07f, 1.8f), 0.8f);

        Kayit.Veri.toplamBalik++;
        Kayit.Veri.turler[tur]++;
        Kayit.GorevIlerlet(GorevTuru.BalikTeslim, 1);
        Kayit.GorevIlerlet(GorevTuru.TopluTeslim, siradaki);
        Kayit.RozetVer("ilk_kurtaris");
        if (siradaki >= 6) Kayit.RozetVer("kalabalik_suru");

        if (Teslim == Bilgi.hedefBalik)
        {
            arayuz.HedefTamamlandi();
            arayuz.Konus(Bilgi.hedefSozu, 7);
            Ses.Cal(Ses.I.seviye);
        }
    }

    public void TeslimatBitti()
    {
        Kayit.Kaydet();
        HepsiBittiMi();
    }

    public void Vuruldu(float enerjiKaybi)
    {
        vurulma++;
        Ses.Cal(Ses.I.carpma);
        KameraTakip.I.Salla(0.25f);
        arayuz.VurulmaParla();
        EnerjiDegis(-enerjiKaybi);
    }

    void HepsiBittiMi()
    {
        if (Oynaniyor && Teslim == ToplamBalik && Cop >= ToplamCop) BolumuTamamla();
    }

    // ---------- Bitiş ----------

    public void BolumuTamamla()
    {
        if (!Oynaniyor) return;
        Oynaniyor = false;
        kaptan.Dur();
        Kayit.Kaydet();
        Ses.Cal(Ses.I.kazan);
        StartCoroutine(Bitis());
    }

    IEnumerator Bitis()
    {
        yield return new WaitForSeconds(1f);
        var sorular = Bilgi.sorular;
        arayuz.SoruSor(sorular[Random.Range(0, sorular.Length)], SonucHesapla);
    }

    void SonucHesapla(bool dogru)
    {
        int yildiz = 1;
        if (Teslim == ToplamBalik) yildiz++;
        if (Temizlik >= temizlikYildizi) yildiz++;

        var s = new BolumSonucu
        {
            yildiz = yildiz,
            oynanis = Puan,
            enerji = Mathf.RoundToInt(Enerji) * 5,
            hasarsiz = vurulma == 0 ? HasarsizPuani : 0,
            soru = dogru ? SoruPuani : 0,
            yildizBonusu = yildiz * YildizPuani,
        };
        s.eskiRekor = Kayit.Veri.enIyi[bolumNo];
        s.rutbeAtladi = Kayit.BolumBitir(bolumNo, s.Toplam, yildiz);

        if (dogru)
        {
            Kayit.Veri.dogruCevap++;
            Kayit.GorevIlerlet(GorevTuru.DogruCevap, 1);
            if (Kayit.Veri.dogruCevap >= 5) Kayit.RozetVer("su_bilgesi");
        }
        if (vurulma == 0) Kayit.RozetVer("dokunulmaz");
        if (yildiz == 3) Kayit.GorevIlerlet(GorevTuru.UcYildiz, 1);
        if (bolumNo == 2) Kayit.RozetVer("mavi_rota");
        Kayit.Kaydet();

        arayuz.SonucGoster(s);
    }

    void Kaybet()
    {
        Oynaniyor = false;
        kaptan.Dur();
        Kayit.Kaydet();
        Ses.Cal(Ses.I.kaybet);
        arayuz.KaybetmeGoster();
    }
}

public struct BolumSonucu
{
    public int yildiz, oynanis, enerji, hasarsiz, soru, yildizBonusu, eskiRekor;
    public bool rutbeAtladi;
    public int Toplam => oynanis + enerji + hasarsiz + soru + yildizBonusu;
}
