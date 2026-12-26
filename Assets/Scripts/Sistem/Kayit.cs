using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[Serializable]
public class OyuncuVerisi
{
    public string ad;
    public int toplamPuan;
    public int[] enIyi = new int[3];
    public int[] yildiz = new int[3];
    public int[] turler = new int[9];
    public List<string> rozetler = new List<string>();
    public int toplamCop;
    public int toplamBalik;
    public int dogruCevap;
    public int gorunum;
    public bool egitimGoruldu;

    public string gorevGunu;
    public int gorevIlerleme;
    public bool gorevBitti;
    public int seri;
    public string sonGorevBitis;

    public int RotaSkoru => enIyi[0] + enIyi[1] + enIyi[2];
    public int ToplamYildiz => yildiz[0] + yildiz[1] + yildiz[2];
}

[Serializable]
public class SkorSatiri
{
    public string ad;
    public int puan;
}

/// Oyuncu ilerlemesi ve liderlik tablosu (PlayerPrefs içinde JSON).
public static class Kayit
{
    const string SonOyuncu = "sk_son_oyuncu";
    const string OyuncuOn = "sk_oyuncu_";
    const string SkorTablosu = "sk_skorlar";
    const string TarihBicimi = "yyyy-MM-dd";
    public const int GorevOdulu = 300;

    [Serializable] class SkorListesi { public List<SkorSatiri> satirlar = new List<SkorSatiri>(); }

    static OyuncuVerisi veri;

    public static bool OyuncuVar => PlayerPrefs.HasKey(SonOyuncu);

    public static OyuncuVerisi Veri
    {
        get
        {
            if (veri == null) OyuncuSec(PlayerPrefs.GetString(SonOyuncu, "Kaptan"), false);
            return veri;
        }
    }

    public static void OyuncuSec(string ad, bool hatirla = true)
    {
        string json = PlayerPrefs.GetString(OyuncuOn + Anahtar(ad), "");
        veri = json == "" ? new OyuncuVerisi { ad = ad } : JsonUtility.FromJson<OyuncuVerisi>(json);
        if (!hatirla) return;
        PlayerPrefs.SetString(SonOyuncu, ad);
        Kaydet();
    }

    static string Anahtar(string ad) => ad.Trim().ToLowerInvariant();

    public static void Kaydet()
    {
        PlayerPrefs.SetString(OyuncuOn + Anahtar(Veri.ad), JsonUtility.ToJson(Veri));
        PlayerPrefs.Save();
    }

    // ---------- Bölüm ----------

    public static bool BolumAcik(int no) => no == 0 || Veri.yildiz[no - 1] > 0;

    /// Bölüm sonucunu işler. Rütbe atlandıysa true döner.
    public static bool BolumBitir(int no, int puan, int yildiz)
    {
        int eskiRutbe = Rutbe(Veri.toplamPuan);
        Veri.enIyi[no] = Mathf.Max(Veri.enIyi[no], puan);
        Veri.yildiz[no] = Mathf.Max(Veri.yildiz[no], yildiz);
        Veri.toplamPuan += puan;
        SkorGonder();
        Kaydet();
        return Rutbe(Veri.toplamPuan) > eskiRutbe;
    }

    // ---------- Rütbe ----------

    public static int Rutbe(int puan)
    {
        var liste = OyunVerisi.I.rutbeler;
        int r = 0;
        for (int i = 0; i < liste.Length; i++)
            if (puan >= liste[i].puan) r = i;
        return r;
    }

    // ---------- Rozet ----------

    public static void RozetVer(string id)
    {
        if (Veri.rozetler.Contains(id)) return;
        Veri.rozetler.Add(id);
        Kaydet();
        var rozet = Array.Find(OyunVerisi.I.rozetler, r => r.id == id);
        Bildirim.Goster(rozet.ikon, "Yeni rozet: " + rozet.ad, rozet.aciklama, Ses.I.rozet);
    }

    // ---------- Günlük görev ----------

    static string Bugun => DateTime.Now.ToString(TarihBicimi, CultureInfo.InvariantCulture);
    static string Dun => DateTime.Now.AddDays(-1).ToString(TarihBicimi, CultureInfo.InvariantCulture);

    public static GorevBilgisi GununGorevi()
    {
        if (Veri.gorevGunu != Bugun)
        {
            Veri.gorevGunu = Bugun;
            Veri.gorevIlerleme = 0;
            Veri.gorevBitti = false;
            if (Veri.sonGorevBitis != Dun) Veri.seri = 0;
        }
        var gorevler = OyunVerisi.I.gorevler;
        return gorevler[DateTime.Now.DayOfYear % gorevler.Length];
    }

    public static void GorevIlerlet(GorevTuru tur, int miktar)
    {
        var gorev = GununGorevi();
        if (Veri.gorevBitti || gorev.tur != tur) return;
        Veri.gorevIlerleme = tur == GorevTuru.TopluTeslim
            ? Mathf.Max(Veri.gorevIlerleme, miktar)
            : Veri.gorevIlerleme + miktar;

        if (Veri.gorevIlerleme >= gorev.hedef)
        {
            Veri.gorevIlerleme = gorev.hedef;
            Veri.gorevBitti = true;
            Veri.sonGorevBitis = Bugun;
            Veri.seri++;
            Veri.toplamPuan += GorevOdulu;
            Bildirim.Goster(Bildirim.GorevIkonu, "Günlük görev tamam!", "+" + GorevOdulu + " deneyim  •  Seri: " + Veri.seri + " gün", Ses.I.seviye);
            if (Veri.seri >= 3) RozetVer("seri");
        }
        Kaydet();
    }

    // ---------- Liderlik ----------

    static SkorListesi TabloYukle()
    {
        string json = PlayerPrefs.GetString(SkorTablosu, "");
        if (json != "") return JsonUtility.FromJson<SkorListesi>(json);
        var liste = new SkorListesi();
        foreach (var r in OyunVerisi.I.baslangicSkorlari)
            liste.satirlar.Add(new SkorSatiri { ad = r.ad, puan = r.puan });
        return liste;
    }

    /// Yüksekten düşüğe sıralı. Eşitlikte skoru önce yapan üstte kalır.
    public static List<SkorSatiri> Skorlar() => TabloYukle().satirlar;

    static void SkorGonder()
    {
        var tablo = TabloYukle();
        int puan = Veri.RotaSkoru;
        var eski = tablo.satirlar.Find(s => Anahtar(s.ad) == Anahtar(Veri.ad));
        if (eski != null)
        {
            if (eski.puan >= puan) return;
            tablo.satirlar.Remove(eski);
        }
        int yer = tablo.satirlar.FindIndex(s => s.puan < puan);
        var yeni = new SkorSatiri { ad = Veri.ad, puan = puan };
        if (yer < 0) tablo.satirlar.Add(yeni); else tablo.satirlar.Insert(yer, yeni);
        PlayerPrefs.SetString(SkorTablosu, JsonUtility.ToJson(tablo));
    }

    public static string Bicimle(int sayi) => sayi.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', '.');
}
