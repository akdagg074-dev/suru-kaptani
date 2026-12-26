using System;
using UnityEngine;

/// Hikâye, soru, rozet ve tür bilgileri. Inspector'dan düzenlenir: Assets/Resources/OyunVerisi
[CreateAssetMenu(menuName = "Suru Kaptani/Oyun Verisi")]
public class OyunVerisi : ScriptableObject
{
    static OyunVerisi ornek;
    public static OyunVerisi I => ornek ? ornek : ornek = Resources.Load<OyunVerisi>("OyunVerisi");

    public BolumBilgisi[] bolumler;
    public TurBilgisi[] turler;
    public RozetBilgisi[] rozetler;
    public RutbeBilgisi[] rutbeler;
    public GorevBilgisi[] gorevler;
    public Sprite[] gorunumler;
    [TextArea] public string[] bitisHikayesi;
    public string[] yuklemeIpuclari;
    public RakipSkor[] baslangicSkorlari;

    [Header("Efektler")]
    public ParticleSystem kabarcikPatlamasi;
    public ParticleSystem parilti;
    public ParticleSystem duman;
    public YuzenYazi yuzenYazi;
}

[Serializable]
public class BolumBilgisi
{
    public string ad;
    public string altBaslik;
    public string sahne;
    public Sprite simge;
    public Color renk = Color.white;
    public AudioClip muzik;
    [Range(0.3f, 1.5f)] public float muzikHizi = 1f;

    [Header("Zorluk")]
    public int hedefBalik = 5;
    public float enerjiAzalmasi = 1f;
    [Range(1, 5)] public int zorluk = 1;
    public string yeniOge;

    [Header("Hikâye")]
    [TextArea] public string[] hikaye;
    [TextArea] public string ilkBalikSozu;
    [TextArea] public string hedefSozu;
    public Soru[] sorular;
}

[Serializable]
public class Soru
{
    [TextArea] public string metin;
    public string[] secenekler = new string[3];
    public int dogru;
    [TextArea] public string aciklama;
}

[Serializable]
public class TurBilgisi
{
    public string ad;
    public string deniz;
    [TextArea] public string bilgi;
    public Sprite gorsel;
    public bool solaBakiyor;
}

[Serializable]
public class RozetBilgisi
{
    public string id;
    public string ad;
    public string aciklama;
    public Sprite ikon;
}

[Serializable]
public class RutbeBilgisi
{
    public string ad;
    public int puan;
}

public enum GorevTuru { CopTopla, BalikTeslim, TopluTeslim, UcYildiz, DogruCevap }

[Serializable]
public class GorevBilgisi
{
    public GorevTuru tur;
    public string metin;
    public int hedef;
}

[Serializable]
public class RakipSkor
{
    public string ad;
    public int puan;
}
