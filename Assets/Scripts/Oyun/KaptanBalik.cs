using System.Collections.Generic;
using UnityEngine;

/// Oyuncu. Yüzer, atılır ve arkasında sürüyü taşır.
[RequireComponent(typeof(Rigidbody2D))]
public class KaptanBalik : MonoBehaviour
{
    [SerializeField] float hiz = 5.4f;
    [SerializeField] float ivme = 16f;
    [SerializeField] float atilimHizi = 13f;
    [SerializeField] float atilimSuresi = 0.24f;
    [SerializeField] float atilimBekleme = 0.8f;
    [SerializeField] float atilimEnerjisi = 2f;
    [SerializeField] float suruAraligi = 0.8f;
    [SerializeField] SpriteRenderer gorsel;
    [SerializeField] ParticleSystem atilimIzi;

    public readonly List<SuruBaligi> Suru = new List<SuruBaligi>();
    public bool Atiliyor => atilimKalan > 0;
    public bool Dokunulmaz => dokunulmaz > 0;
    public Vector2 Konum => rb.position;

    /// Akıntı ve girdap her fizik adımında buraya ekler.
    [System.NonSerialized] public Vector2 DisKuvvet;
    [System.NonSerialized] public bool MusilajIcinde;

    Rigidbody2D rb;
    Camera kamera;
    readonly List<Vector2> iz = new List<Vector2>();
    Vector2 yuzme;
    Vector2 girdi;
    Vector2 atilimYonu = Vector2.right;
    float atilimKalan, bekleme, dokunulmaz;
    Vector3 temelOlcek;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        kamera = Camera.main;
        temelOlcek = gorsel.transform.localScale;
        gorsel.sprite = OyunVerisi.I.gorunumler[Kayit.Veri.gorunum];
        iz.Add(transform.position);
    }

    void Update()
    {
        var b = BolumYonetici.I;
        bool oynar = b.Oynaniyor && !b.Duraklatildi;
        girdi = oynar ? Giris.Yon(rb.position, kamera) : Vector2.zero;

        bekleme -= Time.deltaTime;
        dokunulmaz -= Time.deltaTime;
        if (oynar && bekleme <= 0 && Giris.Atilim) Atil();

        GorseliGuncelle();
    }

    void Atil()
    {
        atilimYonu = girdi.sqrMagnitude > 0.01f ? girdi.normalized : new Vector2(gorsel.flipX ? -1 : 1, 0);
        atilimKalan = atilimSuresi;
        bekleme = atilimBekleme;
        atilimIzi.Play();
        Ses.Cal(Ses.I.atilim, Random.Range(0.95f, 1.1f));
        BolumYonetici.I.EnerjiDegis(-atilimEnerjisi);
    }

    void FixedUpdate()
    {
        float yavaslik = MusilajIcinde && !Atiliyor ? 0.45f : 1f;
        if (Atiliyor)
        {
            atilimKalan -= Time.fixedDeltaTime;
            yuzme = atilimYonu * atilimHizi;
        }
        else
        {
            float fren = yuzme.magnitude > hiz ? ivme * 3 : ivme;
            yuzme = Vector2.MoveTowards(yuzme, girdi * (hiz * yavaslik), fren * Time.fixedDeltaTime);
        }
        rb.linearVelocity = yuzme + DisKuvvet;
        DisKuvvet = Vector2.zero;
        MusilajIcinde = false;

        IziGuncelle();
    }

    void GorseliGuncelle()
    {
        if (Mathf.Abs(yuzme.x) > 0.2f) gorsel.flipX = yuzme.x < 0;
        float egim = Mathf.Clamp(yuzme.y * 5f, -35, 35) * (gorsel.flipX ? -1 : 1);
        gorsel.transform.localRotation = Quaternion.Lerp(gorsel.transform.localRotation, Quaternion.Euler(0, 0, egim), Time.deltaTime * 10);

        // Yüzerken hafif esneme, atılırken uzama
        float cirpma = Mathf.Sin(Time.time * 9) * 0.04f;
        Vector3 olcek = Atiliyor ? new Vector3(1.25f, 0.8f, 1) : new Vector3(1 + cirpma, 1 - cirpma, 1);
        gorsel.transform.localScale = Vector3.Lerp(gorsel.transform.localScale, Vector3.Scale(temelOlcek, olcek), Time.deltaTime * 18);

        var renk = gorsel.color;
        renk.a = Dokunulmaz && Mathf.Repeat(Time.time * 8, 1) > 0.5f ? 0.35f : 1;
        gorsel.color = renk;
    }

    // ---------- Sürü ----------

    void IziGuncelle()
    {
        if ((iz[iz.Count - 1] - rb.position).sqrMagnitude > 0.01f) iz.Add(rb.position);

        // Kaptandan geriye doğru yürüyüp her balığa izdeki yerini ver
        int sira = 0;
        float yol = 0, hedefYol = suruAraligi;
        Vector2 onceki = rb.position;
        for (int i = iz.Count - 1; i >= 0 && sira < Suru.Count; i--)
        {
            float parca = Vector2.Distance(onceki, iz[i]);
            while (sira < Suru.Count && yol + parca >= hedefYol)
            {
                Suru[sira++].TakipNoktasi = Vector2.Lerp(onceki, iz[i], (hedefYol - yol) / parca);
                hedefYol += suruAraligi;
            }
            yol += parca;
            onceki = iz[i];
        }
        for (; sira < Suru.Count; sira++) Suru[sira].TakipNoktasi = onceki;

        if (iz.Count > 600) iz.RemoveRange(0, 200);
    }

    public void SuruyeKat(SuruBaligi balik) => Suru.Add(balik);

    void SuruyuDagit(int bastan)
    {
        for (int i = Suru.Count - 1; i >= bastan; i--)
        {
            Suru[i].Kac();
            Suru.RemoveAt(i);
        }
    }

    // ---------- Tehlikeler ----------

    /// Kaptan ya da sürüden biri daireye değiyorsa çarpmayı uygular.
    public bool TehlikeTemasi(Vector2 merkez, float yaricap, float enerjiKaybi)
    {
        if (Dokunulmaz || !BolumYonetici.I.Oynaniyor) return false;

        if (Vector2.Distance(rb.position, merkez) < yaricap + 0.3f)
        {
            SuruyuDagit(Mathf.Max(0, Suru.Count - 1));
            yuzme = (rb.position - merkez).normalized * 9;
            atilimKalan = 0;
            Carpildi(enerjiKaybi, rb.position);
            return true;
        }
        for (int i = 0; i < Suru.Count; i++)
        {
            Vector2 yer = Suru[i].transform.position;
            if (Vector2.Distance(yer, merkez) > yaricap + 0.25f) continue;
            SuruyuDagit(i);
            Carpildi(enerjiKaybi * 0.4f, yer);
            return true;
        }
        return false;
    }

    void Carpildi(float enerjiKaybi, Vector3 yer)
    {
        dokunulmaz = 1.5f;
        Efekt.Kabarcik(yer);
        BolumYonetici.I.Vuruldu(enerjiKaybi);
    }

    public void Dur()
    {
        yuzme = Vector2.zero;
        girdi = Vector2.zero;
    }
}
