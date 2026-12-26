using System.Collections.Generic;
using UnityEngine;

/// Kurtarılacak balık: bekler, kaptanı takip eder, ürkünce kaçar, istasyonda teslim edilir.
public class SuruBaligi : MonoBehaviour
{
    enum Durum { Bekliyor, Takip, Kaciyor, Teslim }

    [SerializeField] int tur;
    [SerializeField] SpriteRenderer gorsel;
    [SerializeField] GameObject baloncuk;
    [Tooltip("Dolu ise balık bu çöpe sıkışmıştır, atılımla kurtarılır.")]
    [SerializeField] GameObject tuzak;

    public static readonly List<SuruBaligi> Bekleyenler = new List<SuruBaligi>();
    static readonly Color HastaRengi = new Color(0.66f, 0.74f, 0.82f);

    public bool Sikismis => tuzak != null && tuzak.activeSelf;
    public int Tur => tur;
    public Vector2 TakipNoktasi { get; set; }

    Durum durum;
    bool dahaOnceKatildi;
    float katilmaGecikmesi;
    float faz;
    Vector3 evi;
    Vector3 hizi;
    Vector3 teslimYeri;
    bool solaBakiyor;

    void Awake()
    {
        var bilgi = OyunVerisi.I.turler[tur];
        gorsel.sprite = bilgi.gorsel;
        solaBakiyor = bilgi.solaBakiyor;
        gorsel.color = HastaRengi;
        evi = transform.position;
        faz = Random.value * 10;
        YoneBak(Random.value < 0.5f ? -1 : 1);
    }

    void OnEnable() => Bekleyenler.Add(this);
    void OnDisable() => Bekleyenler.Remove(this);

    void Update()
    {
        katilmaGecikmesi -= Time.deltaTime;
        Vector3 once = transform.position;

        switch (durum)
        {
            case Durum.Bekliyor:
                transform.position = evi + new Vector3(0, Mathf.Sin(Time.time * 1.5f + faz) * 0.15f);
                break;
            case Durum.Takip:
                Vector3 salinim = new Vector3(0, Mathf.Sin(Time.time * 4 + faz) * 0.12f);
                transform.position = Vector3.SmoothDamp(transform.position, (Vector3)TakipNoktasi + salinim, ref hizi, 0.12f);
                break;
            case Durum.Kaciyor:
                transform.position = Vector3.MoveTowards(transform.position, evi, 7 * Time.deltaTime);
                if (transform.position == evi)
                {
                    durum = Durum.Bekliyor;
                    faz = -Time.time * 1.5f;
                    baloncuk.SetActive(true);
                }
                break;
            case Durum.Teslim:
                transform.position = Vector3.SmoothDamp(transform.position, teslimYeri, ref hizi, 0.15f);
                gorsel.transform.localScale = Vector3.MoveTowards(gorsel.transform.localScale, Vector3.zero, Time.deltaTime * 1.6f);
                if (gorsel.transform.localScale == Vector3.zero) Destroy(gameObject);
                break;
        }

        float dx = transform.position.x - once.x;
        if (durum != Durum.Bekliyor && Mathf.Abs(dx) > 0.01f) YoneBak(dx);
    }

    void YoneBak(float yon) => gorsel.flipX = (yon < 0) != solaBakiyor;

    void OnTriggerStay2D(Collider2D diger)
    {
        if (durum != Durum.Bekliyor || katilmaGecikmesi > 0) return;
        if (!diger.TryGetComponent(out KaptanBalik kaptan) || !BolumYonetici.I.Oynaniyor) return;

        if (Sikismis)
        {
            if (!kaptan.Atiliyor) return;
            tuzak.SetActive(false);
            Efekt.Duman(transform.position);
            BolumYonetici.I.CopToplandi(transform.position);
        }

        durum = Durum.Takip;
        Bekleyenler.Remove(this);
        baloncuk.SetActive(false);
        gorsel.color = Color.white;
        TakipNoktasi = transform.position;
        Efekt.Kabarcik(transform.position);
        kaptan.SuruyeKat(this);
        BolumYonetici.I.BalikKatildi(transform.position, !dahaOnceKatildi);
        dahaOnceKatildi = true;
    }

    /// Sürü dağılınca yakında boş bir yere kaçar, yeniden toplanabilir.
    public void Kac()
    {
        durum = Durum.Kaciyor;
        Bekleyenler.Add(this);
        katilmaGecikmesi = 1f;
        gorsel.color = HastaRengi;

        Rect alan = BolumYonetici.I.Alan;
        for (int i = 0; i < 20; i++)
        {
            Vector2 aday = (Vector2)transform.position + Random.insideUnitCircle.normalized * Random.Range(2.5f, 5f);
            aday.x = Mathf.Clamp(aday.x, alan.xMin + 1, alan.xMax - 1);
            aday.y = Mathf.Clamp(aday.y, alan.yMin + 1, alan.yMax - 1);
            evi = aday;
            if (!Physics2D.OverlapCircle(aday, 0.7f, LayerMask.GetMask("Zemin"))) break;
        }
    }

    public void TeslimEt(Vector3 yer)
    {
        durum = Durum.Teslim;
        teslimYeri = yer;
        Efekt.Parilti(yer);
    }
}
