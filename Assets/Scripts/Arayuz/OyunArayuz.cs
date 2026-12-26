using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Oynanış ekranı: göstergeler, konuşma balonu, hikâye, soru, duraklatma ve sonuç pencereleri.
public class OyunArayuz : MonoBehaviour
{
    [Header("Göstergeler")]
    [SerializeField] CanvasGroup gostergeler;
    [SerializeField] Image enerjiDolgu;
    [SerializeField] Gradient enerjiRengi;
    [SerializeField] TMP_Text puan, balik, temizlik, suru;
    [SerializeField] GameObject bitirDugmesi;
    [SerializeField] Image vurulmaParlamasi;

    [Header("Yön okları")]
    [SerializeField] RectTransform istasyonOku;
    [SerializeField] RectTransform balikOku;
    [SerializeField] Transform istasyon;

    [Header("Konuşma")]
    [SerializeField] RectTransform konusma;
    [SerializeField] TMP_Text konusmaMetni;

    [Header("Hikâye")]
    [SerializeField] Panel hikayePaneli;
    [SerializeField] TMP_Text hikayeBaslik, hikayeMetni, hikayeSayfa;

    [Header("Soru")]
    [SerializeField] Panel soruPaneli;
    [SerializeField] TMP_Text soruMetni, soruAciklama;
    [SerializeField] Button[] secenekler;
    [SerializeField] GameObject soruDevam;
    [SerializeField] Color secenekNormal, secenekDogru, secenekYanlis;

    [Header("Pencereler")]
    [SerializeField] Panel duraklatPaneli;
    [SerializeField] Panel kaybetmePaneli;
    [SerializeField] TMP_Text kaybetmeMetni;

    [Header("Sonuç")]
    [SerializeField] Panel sonucPaneli;
    [SerializeField] TMP_Text sonucBaslik, dokum, dokumPuan, toplam, rekor;
    [SerializeField] Image[] yildizlar;
    [SerializeField] TMP_Text[] yildizKosullari;
    [SerializeField] Sprite doluYildiz, bosYildiz;
    [SerializeField] Button sonrakiDugme;
    [SerializeField] TMP_Text sonrakiYazi;

    string[] sayfalar;
    int sayfa;
    bool yaziliyor;
    Action hikayeBitti;
    Action<bool> soruBitti;
    Soru soru;
    bool soruDogru;
    Coroutine konusmaAkisi;
    float gosterilenPuan;
    Camera kamera;

    BolumYonetici Bolum => BolumYonetici.I;

    void Start() => kamera = Camera.main;

    void Update()
    {
        if (hikayePaneli.Acik && Giris.Onay) HikayeIlerlet();

        enerjiDolgu.fillAmount = Mathf.Lerp(enerjiDolgu.fillAmount, Bolum.Enerji / 100, Time.deltaTime * 8);
        enerjiDolgu.color = enerjiRengi.Evaluate(Bolum.Enerji / 100);
        gosterilenPuan = Mathf.MoveTowards(gosterilenPuan, Bolum.Puan, Mathf.Max(60, (Bolum.Puan - gosterilenPuan) * 6) * Time.deltaTime);
        puan.text = Kayit.Bicimle(Mathf.RoundToInt(gosterilenPuan));
        balik.text = Bolum.Teslim + " / " + Bolum.Bilgi.hedefBalik + (Bolum.HedefTamam ? "  <color=#7CFFB2>+</color>" : "");
        temizlik.text = "%" + Mathf.FloorToInt(Bolum.Temizlik * 100);

        int n = Bolum.Kaptan.Suru.Count;
        suru.text = n == 0 ? "" : "Sürü " + n + "  <color=#FFE27A>+" + Kayit.Bicimle(25 * n * (n + 1)) + "</color>";

        var renk = vurulmaParlamasi.color;
        renk.a = Mathf.MoveTowards(renk.a, 0, Time.deltaTime * 1.2f);
        vurulmaParlamasi.color = renk;
    }

    void LateUpdate()
    {
        bool oynar = Bolum.Oynaniyor;
        OkuYerlestir(istasyonOku, oynar ? istasyon : null);
        OkuYerlestir(balikOku, oynar ? EnYakinBalik() : null);
    }

    Transform EnYakinBalik()
    {
        Transform en = null;
        float mesafe = float.MaxValue;
        foreach (var b in SuruBaligi.Bekleyenler)
        {
            float m = Vector2.Distance(b.transform.position, Bolum.Kaptan.Konum);
            if (m < mesafe) { mesafe = m; en = b.transform; }
        }
        return en;
    }

    /// Hedef ekran dışındaysa oku ekran kenarında ona doğru çevirir.
    void OkuYerlestir(RectTransform ok, Transform hedef)
    {
        bool goster = false;
        if (hedef != null)
        {
            Vector3 v = kamera.WorldToViewportPoint(hedef.position);
            goster = v.x < 0 || v.x > 1 || v.y < 0 || v.y > 1;
            if (goster)
            {
                Vector2 yon = new Vector2((v.x - 0.5f) * kamera.aspect, v.y - 0.5f);
                var alan = ((RectTransform)ok.parent).rect;
                float ex = alan.width / 2 - 90, ey = alan.height / 2 - 150;
                float olcek = Mathf.Min(ex / Mathf.Max(Mathf.Abs(yon.x), 0.001f), ey / Mathf.Max(Mathf.Abs(yon.y), 0.001f));
                ok.anchoredPosition = yon * olcek;
                ok.GetChild(0).localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg);
            }
        }
        if (ok.gameObject.activeSelf != goster) ok.gameObject.SetActive(goster);
    }

    public void OyunBasladi()
    {
        gostergeler.alpha = 1;
        gostergeler.interactable = gostergeler.blocksRaycasts = true;
    }

    public void HedefTamamlandi() => bitirDugmesi.SetActive(true);

    public void VurulmaParla()
    {
        var renk = vurulmaParlamasi.color;
        renk.a = 0.45f;
        vurulmaParlamasi.color = renk;
    }

    // ---------- Konuşma balonu ----------

    public void Konus(string metin, float sure = 5)
    {
        if (string.IsNullOrEmpty(metin)) return;
        if (konusmaAkisi != null) StopCoroutine(konusmaAkisi);
        konusmaAkisi = StartCoroutine(KonusmaAkisi(metin, sure));
    }

    IEnumerator KonusmaAkisi(string metin, float sure)
    {
        konusmaMetni.text = metin;
        konusma.gameObject.SetActive(true);
        for (float t = 0; t < 1; t += Time.deltaTime * 4)
        {
            konusma.anchoredPosition = new Vector2(0, Mathf.Lerp(-200, 30, Mathf.Sin(t * Mathf.PI / 2)));
            yield return null;
        }
        konusma.anchoredPosition = new Vector2(0, 30);
        yield return new WaitForSeconds(sure);
        for (float t = 0; t < 1; t += Time.deltaTime * 4)
        {
            konusma.anchoredPosition = new Vector2(0, Mathf.Lerp(30, -200, t));
            yield return null;
        }
        konusma.gameObject.SetActive(false);
    }

    // ---------- Hikâye ----------

    public void HikayeGoster(string baslik, string[] metinler, Action bitince)
    {
        hikayeBaslik.text = baslik;
        sayfalar = metinler;
        sayfa = 0;
        hikayeBitti = bitince;
        hikayePaneli.Ac();
        StartCoroutine(Yazdir());
    }

    IEnumerator Yazdir()
    {
        yaziliyor = true;
        hikayeMetni.text = sayfalar[sayfa];
        hikayeSayfa.text = (sayfa + 1) + " / " + sayfalar.Length;
        hikayeMetni.ForceMeshUpdate();
        int uzunluk = hikayeMetni.textInfo.characterCount;
        for (float n = 0; n < uzunluk && yaziliyor; n += Time.unscaledDeltaTime * 45)
        {
            hikayeMetni.maxVisibleCharacters = (int)n;
            yield return null;
        }
        hikayeMetni.maxVisibleCharacters = 99999;
        yaziliyor = false;
    }

    public void HikayeIlerlet()
    {
        if (yaziliyor) { yaziliyor = false; return; }
        if (hikayeBitti == null) return;
        Ses.Cal(Ses.I.yazi);
        sayfa++;
        if (sayfa < sayfalar.Length) StartCoroutine(Yazdir());
        else HikayeyiGec();
    }

    public void HikayeyiGec()
    {
        yaziliyor = false;
        hikayePaneli.Kapat();
        var bitti = hikayeBitti;
        hikayeBitti = null;
        bitti?.Invoke();
    }

    // ---------- Soru ----------

    public void SoruSor(Soru s, Action<bool> bitince)
    {
        soru = s;
        soruBitti = bitince;
        soruMetni.text = s.metin;
        soruAciklama.text = "Doğru cevap +250 puan kazandırır.";
        soruDevam.SetActive(false);
        for (int i = 0; i < secenekler.Length; i++)
        {
            int no = i;
            secenekler[i].GetComponentInChildren<TMP_Text>().text = s.secenekler[i];
            secenekler[i].image.color = secenekNormal;
            secenekler[i].interactable = true;
            secenekler[i].onClick.RemoveAllListeners();
            secenekler[i].onClick.AddListener(() => Cevapla(no));
        }
        soruPaneli.Ac();
    }

    void Cevapla(int no)
    {
        soruDogru = no == soru.dogru;
        foreach (var b in secenekler) b.interactable = false;
        secenekler[soru.dogru].image.color = secenekDogru;
        if (!soruDogru) secenekler[no].image.color = secenekYanlis;
        Ses.Cal(soruDogru ? Ses.I.dogru : Ses.I.yanlis);
        soruAciklama.text = (soruDogru ? "<b>Doğru!</b> " : "<b>Olmadı.</b> ") + soru.aciklama;
        soruDevam.SetActive(true);
    }

    public void SoruDevam()
    {
        soruPaneli.Kapat();
        soruBitti(soruDogru);
    }

    // ---------- Sonuç ----------

    public void SonucGoster(BolumSonucu s)
    {
        gostergeler.alpha = 0;
        gostergeler.interactable = gostergeler.blocksRaycasts = false;
        StartCoroutine(SonucAkisi(s));
    }

    IEnumerator SonucAkisi(BolumSonucu s)
    {
        bool sonBolum = Bolum.BolumNo == OyunVerisi.I.bolumler.Length - 1;
        sonucBaslik.text = Bolum.Bilgi.ad + " kurtarıldı!";
        dokum.text = "Oynanış\nKalan enerji\nHasarsız yüzüş\nBilgi sorusu\nYıldız bonusu";
        dokumPuan.text = string.Join("\n", Kayit.Bicimle(s.oynanis), Kayit.Bicimle(s.enerji), Kayit.Bicimle(s.hasarsiz),
            Kayit.Bicimle(s.soru), Kayit.Bicimle(s.yildizBonusu));
        yildizKosullari[0].text = "Hedefe ulaş";
        yildizKosullari[1].text = "Bütün balıklar\n" + Bolum.Teslim + " / " + Bolum.ToplamBalik;
        yildizKosullari[2].text = "%" + Mathf.RoundToInt(Bolum.TemizlikYildizi * 100) + " temizlik\nSen: %" + Mathf.FloorToInt(Bolum.Temizlik * 100);
        bool[] kazanilan = { true, Bolum.Teslim == Bolum.ToplamBalik, Bolum.Temizlik >= Bolum.TemizlikYildizi };
        foreach (var y in yildizlar) y.sprite = bosYildiz;
        toplam.text = "0";
        rekor.text = "";
        sonrakiYazi.text = sonBolum ? "Final" : "Sonraki Durak";
        sonucPaneli.Ac();
        yield return new WaitForSeconds(0.4f);

        for (int i = 0; i < 3; i++)
        {
            if (!kazanilan[i]) continue;
            yildizlar[i].sprite = doluYildiz;
            Ses.Cal(Ses.I.teslim, 1 + i * 0.2f);
            yield return Zipla(yildizlar[i].transform);
        }
        for (float t = 0; t < 1; t += Time.deltaTime * 1.4f)
        {
            toplam.text = Kayit.Bicimle(Mathf.RoundToInt(s.Toplam * t));
            yield return null;
        }
        toplam.text = Kayit.Bicimle(s.Toplam);
        yield return Zipla(toplam.transform);

        rekor.text = s.Toplam > s.eskiRekor ? "Yeni rekor!" : "Rekorun: " + Kayit.Bicimle(s.eskiRekor);
        if (s.rutbeAtladi)
        {
            int r = Kayit.Rutbe(Kayit.Veri.toplamPuan);
            Bildirim.Goster(OyunVerisi.I.gorunumler[r], "Rütbe atladın: " + OyunVerisi.I.rutbeler[r].ad,
                "Yeni kaptan görünümü açıldı!", Ses.I.seviye);
        }
    }

    IEnumerator Zipla(Transform t)
    {
        for (float s = 0; s < 1; s += Time.deltaTime * 5)
        {
            t.localScale = Vector3.one * (1 + Mathf.Sin(s * Mathf.PI) * 0.35f);
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    public void KaybetmeGoster()
    {
        int eksik = Bolum.Bilgi.hedefBalik - Bolum.Teslim;
        kaybetmeMetni.text = "Enerjin bitti ama vazgeçmek yok! Hedefe " + eksik + " balık kalmıştı. Hava kabarcıklarını takip et ve tekrar dene.";
        kaybetmePaneli.Ac();
    }

    public void DuraklatmaGoster(bool durum)
    {
        if (durum) duraklatPaneli.Ac(); else duraklatPaneli.Kapat();
    }

    // ---------- Butonlar ----------

    public void Duraklat() => Bolum.Duraklat(true);
    public void DevamEt() => Bolum.Duraklat(false);
    public void Bitir() => Bolum.BolumuTamamla();
    public void Tekrar() => SahneGecis.Yenile();
    public void BolumSec() => SahneGecis.Git("BolumSecim");
    public void Menu() => SahneGecis.Git("AnaMenu");

    public void Sonraki()
    {
        int no = Bolum.BolumNo + 1;
        if (no < OyunVerisi.I.bolumler.Length)
        {
            SahneGecis.Git(OyunVerisi.I.bolumler[no].sahne);
            return;
        }
        sonucPaneli.Kapat();
        HikayeGoster("Mavi Rota Tamamlandı", OyunVerisi.I.bitisHikayesi, () => SahneGecis.Git("Akvaryum"));
    }
}
