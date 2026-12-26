using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static KurucuPrefab;
using static KurucuVeri;

/// Üç oynanış sahnesini kurar.
public static class KurucuBolum
{
    class Plan
    {
        public int no, en, boy;
        public int[] zemin;
        public string doku;
        public Color su, uzak, yakin;
        public Vector2 istasyon, baslangic;
        public Vector3[] baliklar;     // x, y, tür (tür + 10: lastiğe sıkışmış)
        public Vector2[] copler;
        public Vector2[] kabarciklar;
        public Vector4[] anali;        // x, y, yol x, yol y
        public Vector2[] musilajlar = { };
        public Vector4[] akintilar = { }; // x, y, en, açı
        public Vector2[] girdaplar = { };
        public Vector2[][] kopekbaliklari = { };
    }

    /// "3x4": dört sütun boyunca yükseklik 3
    static int[] Z(string s)
    {
        var l = new List<int>();
        foreach (var parca in s.Split(' '))
        {
            var q = parca.Split('x');
            for (int i = 0; i < (q.Length > 1 ? int.Parse(q[1]) : 1); i++) l.Add(int.Parse(q[0]));
        }
        return l.ToArray();
    }

    static Vector2 V(float x, float y) => new Vector2(x, y);
    static Vector3 B(float x, float y, int t) => new Vector3(x, y, t);
    static Vector4 D(float x, float y, float z, float w) => new Vector4(x, y, z, w);

    static readonly Plan[] Planlar =
    {
        new Plan
        {
            no = 0, en = 42, boy = 15, doku = "sand",
            zemin = Z("2x8 3x2 4 5x2 4 3x2 2x4 3x2 4 6x2 4 3 2x5 3x2 4x3 3 2x4"),
            su = new Color(0.23f, 0.62f, 0.83f), uzak = new Color(0.36f, 0.68f, 0.85f), yakin = new Color(0.24f, 0.56f, 0.76f),
            istasyon = V(4.5f, 5), baslangic = V(8.5f, 6.5f),
            baliklar = new[] { B(12, 8.5f, 0), B(17.5f, 3.6f, 2), B(19.5f, 11.5f, 0), B(23.2f, 8.2f, 1), B(28, 3.8f, 2), B(31.5f, 11.8f, 0), B(35, 6.5f, 1), B(39.5f, 10.5f, 2) },
            copler = new[] { V(10, 4.6f), V(11, 10.5f), V(13.5f, 12.5f), V(14.8f, 5.2f), V(16, 9), V(18.8f, 5.5f), V(20.5f, 8), V(22, 11), V(24.5f, 12.8f), V(25.5f, 8.2f),
                             V(26.6f, 5.2f), V(28.8f, 9.6f), V(30, 5.6f), V(32.5f, 8.2f), V(33.6f, 12.8f), V(36.6f, 9), V(37, 12.2f), V(38.6f, 5), V(40.2f, 7.2f), V(30.4f, 3.6f) },
            kabarciklar = new[] { V(17.5f, 7.2f), V(27.4f, 11.3f), V(38.2f, 8) },
            anali = new[] { D(15, 8, 0, 2.6f), D(21.6f, 9.6f, 0, 1.9f), D(30, 8, 0, 3), D(35.5f, 10.5f, 2.6f, 0) },
        },
        new Plan
        {
            no = 1, en = 56, boy = 18, doku = "dirt",
            zemin = Z("2x9 3x2 4 6 8x2 6 3x2 2x4 3 5 9x2 7 4 2x5 3x2 5 7x2 5 3 2x3 3 6 9 10 7 4 2x7"),
            su = new Color(0.16f, 0.52f, 0.6f), uzak = new Color(0.28f, 0.6f, 0.64f), yakin = new Color(0.17f, 0.46f, 0.53f),
            istasyon = V(4.5f, 5), baslangic = V(8.5f, 7),
            baliklar = new[] { B(11.5f, 12.5f, 3), B(18.4f, 4.6f, 4), B(20.5f, 3.4f, 13), B(21.5f, 12, 3), B(25.7f, 11.2f, 5), B(30.4f, 4, 14), B(32.5f, 14.5f, 4), B(40.6f, 4.2f, 15), B(40.5f, 10.5f, 5), B(51.5f, 4, 13), B(53, 13.5f, 4) },
            copler = new[] { V(10, 5.2f), V(9.8f, 14.5f), V(13.4f, 10.4f), V(15.4f, 14.8f), V(16.6f, 7.8f), V(18.8f, 9.6f), V(19.4f, 15.4f), V(22.8f, 6.4f), V(22.6f, 9.2f), V(26, 14.4f),
                             V(28.4f, 9.2f), V(29, 5.8f), V(29.8f, 12.2f), V(31.6f, 7.6f), V(34.2f, 10), V(35.8f, 13.6f), V(36.8f, 8.8f), V(38.4f, 12.2f), V(40.4f, 6.8f), V(42.2f, 14.8f),
                             V(43.2f, 11.6f), V(47, 13.4f), V(48.4f, 9.2f), V(49.6f, 6.4f), V(50.8f, 11.4f), V(53.8f, 7.6f), V(54.2f, 10.6f), V(48.2f, 15.6f) },
            kabarciklar = new[] { V(17.6f, 12), V(30.8f, 10), V(41, 13), V(51.6f, 8.4f) },
            anali = new[] { D(16.8f, 10.5f, 0, 3), D(27.6f, 11.8f, 0, 2.6f), D(37.5f, 11.2f, 0, 2.6f), D(50, 14, 3, 0), D(40.6f, 8.6f, 0, 2.4f) },
            musilajlar = new[] { V(19.4f, 7), V(24.8f, 13), V(31.4f, 5.6f), V(36, 11.2f), V(45.2f, 13), V(52.4f, 6) },
            akintilar = new[] { D(28, 16, 14, 0), D(40, 16, 8, 0), D(13.5f, 12.6f, 7, 180) },
        },
        new Plan
        {
            no = 2, en = 68, boy = 22, doku = "sand",
            zemin = Z("3x3 2x5 4 7x2 5 3 2x4 3 5 8x2 4 2x3 3x10 2x3 4 9 11x2 6 3 2x4 3x2 5x2 3 2x3 4 8x2 4 2x8"),
            su = new Color(0.12f, 0.32f, 0.6f), uzak = new Color(0.2f, 0.42f, 0.68f), yakin = new Color(0.12f, 0.29f, 0.52f),
            istasyon = V(30, 6), baslangic = V(33.5f, 9),
            baliklar = new[] { B(3.4f, 5.4f, 6), B(4.5f, 15.5f, 7), B(9.6f, 9.4f, 8), B(14.6f, 4, 16), B(18, 18.4f, 7), B(20.2f, 10.4f, 6), B(24, 4, 18), B(35, 18.8f, 7),
                               B(41, 13.4f, 8), B(46.4f, 4.2f, 17), B(51.6f, 11.5f, 6), B(57, 17.5f, 8), B(62.8f, 4.4f, 16), B(65, 12.4f, 7) },
            copler = new[] { V(6, 4), V(7.2f, 9.6f), V(5.2f, 19), V(11, 13.6f), V(12.4f, 6.8f), V(13.8f, 18.6f), V(16, 9.4f), V(17.4f, 6), V(22.6f, 7.4f), V(22.4f, 15.6f),
                             V(25.6f, 11.4f), V(26.8f, 18.4f), V(34.6f, 13.6f), V(36.4f, 5), V(37.4f, 9.4f), V(39, 17.4f), V(43.8f, 8), V(44.8f, 17.8f), V(48.6f, 7.4f), V(49.6f, 19),
                             V(53.4f, 5.4f), V(55, 9.6f), V(59.4f, 10.8f), V(60.6f, 19.2f), V(61.4f, 7.6f), V(64, 8.6f), V(65.4f, 16.8f), V(52.6f, 15.6f) },
            kabarciklar = new[] { V(7, 13), V(16.4f, 14), V(26, 8.4f), V(38.2f, 12), V(50, 13.4f), V(61.6f, 14) },
            anali = new[] { D(13.4f, 10.4f, 0, 3.4f), D(24.4f, 14.4f, 3, 0), D(37, 14.6f, 0, 3), D(47.2f, 10.4f, 0, 3.6f), D(60, 8, 0, 3.4f), D(5.6f, 11, 3, 0) },
            musilajlar = new[] { V(15, 6), V(47, 6), V(63.6f, 6.2f) },
            akintilar = new[] { D(32, 20, 16, 0) },
            girdaplar = new[] { V(18.4f, 13.6f), V(54.6f, 12.8f) },
            kopekbaliklari = new[] { new[] { V(6, 17), V(22, 18.6f), V(12, 15) }, new[] { V(44, 19), V(62, 17), V(58, 13.5f), V(45, 15) } },
        },
    };

    public static Transform Grup(string ad, Transform e = null)
    {
        var t = new GameObject(ad).transform;
        t.SetParent(e, false);
        return t;
    }

    public static GameObject Koy(string prefab, Transform e, Vector3 yer)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(P + prefab + ".prefab"), e);
        go.transform.position = yer;
        return go;
    }

    /// Su, ışık ve iki katmanlı uzak dip silüeti.
    public static void ArkaPlan(Transform kok, float en, float boy, Color uzak, Color yakin, System.Random r)
    {
        var isik = Grup("Isik", kok);
        Gorsel(isik, "YuzeyIsigi", S("Efekt/circle_05"), -90, new Vector3(en / 2, boy + 1), 1, new Color(0.8f, 1, 1, 0.55f)).transform.localScale = new Vector3(en * 1.5f, 13, 1);
        Gorsel(isik, "DipKaranligi", S("Efekt/circle_05"), -89, new Vector3(en / 2, -2), 1, new Color(0, 0.08f, 0.2f, 0.45f)).transform.localScale = new Vector3(en * 1.7f, 16, 1);
        for (int i = 0; i < en / 7; i++)
        {
            var s = Gorsel(isik, "Huzme", S("Efekt/trace_06"), -88, new Vector3(i * 7 + 3 + (float)r.NextDouble() * 3, boy - 2), 1, new Color(0.9f, 1, 1, 0.1f + (float)r.NextDouble() * 0.08f));
            s.transform.localScale = new Vector3(14 + r.Next(10), boy * 1.3f, 1);
            s.transform.localRotation = Quaternion.Euler(0, 0, -16);
        }
        Siluet("Uzak", kok, en, uzak, -70, 0.55f, 4, 1.5f, r);
        Siluet("Yakin", kok, en, yakin, -50, 0.3f, 2, 1.25f, r);
    }

    static void Siluet(string ad, Transform kok, float en, Color renk, int sira, float oran, int taban, float olcek, System.Random r)
    {
        var g = Grup(ad, kok);
        int adet = Mathf.CeilToInt(en / olcek) + 14;
        int h = taban;
        for (int i = 0; i < adet; i++)
        {
            float x = (i - 7) * olcek;
            if (i % 2 == 0) h = Mathf.Clamp(h + r.Next(-1, 2), taban - 1, taban + 2);
            for (int y = 0; y <= h; y++)
                Gorsel(g, "T", S(y == h ? "Cevre/background_terrain_top" : "Cevre/background_terrain"), sira, new Vector3(x, (y - 1) * olcek), olcek * 1.01f, renk);
            float ust = (h - 0.5f) * olcek - 0.12f;
            if (r.NextDouble() < 0.45)
                Gorsel(g, "Yosun", S("Cevre/background_seaweed_" + "abcdefgh"[r.Next(8)]), sira - 1, new Vector3(x, ust), olcek * 1.4f, renk);
            else if (r.NextDouble() < 0.3)
                Gorsel(g, "Kaya", S("Cevre/background_rock_" + "ab"[r.Next(2)]), sira - 1, new Vector3(x, ust), olcek * 1.5f, renk);
        }
        var p = g.gameObject.AddComponent<Paralaks>();
        Ata(p, "oranX", oran);
        Ata(p, "oranY", oran * 0.4f);
    }

    public static void Zemin(Transform kok, int[] h, string doku, System.Random r, bool fizik = true)
    {
        var g = Grup("Zemin", kok);
        var sus = Grup("Bitkiler", kok);
        string[] bitki = { "green_a", "green_b", "green_c", "green_d", "grass_a", "grass_b", "orange_a", "orange_b", "pink_a", "pink_b", "pink_c", "pink_d" };
        int n = h.Length;
        for (int x = -2; x < n + 2; x++)
        {
            int y = h[Mathf.Clamp(x, 0, n - 1)];
            for (int i = -1; i < y; i++)
            {
                string ad = i == y - 1 ? "top_" + "abcdefgh"[r.Next(8)] : (r.NextDouble() < 0.9 ? "ab" : "cd")[r.Next(2)].ToString();
                Gorsel(g, "T", S("Cevre/terrain_" + doku + "_" + ad), 0, new Vector3(x + 0.5f, i + 0.5f), 1.005f);
            }
            double z = r.NextDouble();
            var yer = new Vector3(x + 0.3f + (float)r.NextDouble() * 0.4f, y - 0.14f);
            if (z < 0.5)
                Gorsel(sus, "Yosun", S("Cevre/seaweed_" + bitki[r.Next(bitki.Length)]), -2, yer, 1 + (float)r.NextDouble() * 0.6f).gameObject.AddComponent<Salinim>();
            else if (z < 0.62) Gorsel(sus, "Kaya", S("Cevre/rock_" + "ab"[r.Next(2)]), -3, yer, 1 + (float)r.NextDouble() * 0.5f);
            else if (z < 0.7) Gorsel(sus, "Mercan", S("Canlilar/mercan"), -3, yer, 0.9f + (float)r.NextDouble() * 0.4f);
        }
        if (!fizik) return;

        // Aynı yükseklikteki sütunlar tek çarpıştırıcıda birleşir
        var c = new GameObject("Carpistiricilar") { layer = 8 };
        c.transform.SetParent(kok, false);
        for (int x = 0; x < n;)
        {
            int son = x;
            while (son < n && h[son] == h[x]) son++;
            var bc = c.AddComponent<BoxCollider2D>();
            bc.offset = new Vector2((x + son) / 2f, (h[x] - 0.12f) / 2f - 1);
            bc.size = new Vector2(son - x, h[x] - 0.12f + 2);
            x = son;
        }
    }

    static void Duvar(Transform kok, float en, float boy)
    {
        var c = new GameObject("Sinirlar") { layer = 8 };
        c.transform.SetParent(kok, false);
        void Kutu(float x, float y, float w, float hh) { var b = c.AddComponent<BoxCollider2D>(); b.offset = new Vector2(x, y); b.size = new Vector2(w, hh); }
        Kutu(-0.5f, boy / 2, 1, boy + 4);
        Kutu(en + 0.5f, boy / 2, 1, boy + 4);
        Kutu(en / 2, boy + 0.5f, en + 4, 1);
    }

    public static Camera Kamera(Color renk, float boyut)
    {
        var go = new GameObject("Main Camera") { tag = "MainCamera" };
        var k = go.AddComponent<Camera>();
        k.orthographic = true; k.orthographicSize = boyut; k.backgroundColor = renk; k.clearFlags = CameraClearFlags.SolidColor;
        go.transform.position = new Vector3(0, 0, -10);
        go.AddComponent<AudioListener>();
        return k;
    }

    public static void Hepsi()
    {
        foreach (var p in Planlar) Kur(p);
    }

    static void Kur(Plan p)
    {
        if (p.zemin.Length != p.en) Debug.LogError("Bolum" + (p.no + 1) + " zemin uzunluğu " + p.zemin.Length + " != " + p.en);
        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var r = new System.Random(100 + p.no);
        var veri = AssetDatabase.LoadAssetAtPath<OyunVerisi>("Assets/Resources/OyunVerisi.asset");

        var kamera = Kamera(p.su, 5.6f);
        var cevre = Grup("Cevre");
        ArkaPlan(Grup("ArkaPlan", cevre), p.en, p.boy, p.uzak, p.yakin, r);
        Zemin(cevre, p.zemin, p.doku, r);
        Duvar(cevre, p.en, p.boy);
        OrtamKabarcigi(cevre, new Vector3(p.en / 2f, p.boy / 2f - 2), new Vector3(p.en, p.boy, 0.1f), p.en / 8f);

        var ist = Koy("Istasyon", null, p.istasyon);
        var kaptan = Koy("Kaptan", null, p.baslangic).GetComponent<KaptanBalik>();

        var g = Grup("Baliklar");
        foreach (var b in p.baliklar)
        {
            Kontrol(p, b, "balık");
            var go = Koy("SuruBaligi", g, new Vector3(b.x, b.y));
            int tur = (int)b.z % 10;
            Ata(go.GetComponent<SuruBaligi>(), "tur", tur);
            go.transform.Find("Gorsel").GetComponent<SpriteRenderer>().sprite = veri.turler[tur].gorsel;
            go.transform.Find("Tuzak").gameObject.SetActive(b.z >= 10);
        }

        g = Grup("Copler");
        string[] cesit = { "plastik_sise", "bardak", "teneke", "poset", "kutu", "yemek_kabi", "ayakkabi", "bot", "varil" };
        for (int i = 0; i < p.copler.Length; i++)
        {
            Kontrol(p, p.copler[i], "çöp");
            Koy("Cop", g, p.copler[i]).GetComponent<SpriteRenderer>().sprite = S("Cop/" + cesit[(i * 5 + p.no) % cesit.Length]);
        }

        g = Grup("HavaKabarciklari");
        foreach (var k in p.kabarciklar) { Kontrol(p, k, "kabarcık"); Koy("HavaKabarcigi", g, k); }

        g = Grup("Tehlikeler");
        foreach (var d in p.anali)
        {
            Kontrol(p, new Vector2(d.x, d.y), "denizanası");
            Ata(Koy("Denizanasi", g, new Vector3(d.x, d.y)).GetComponent<Denizanasi>(), "yol", new Vector2(d.z, d.w));
        }
        foreach (var m in p.musilajlar) Koy("Musilaj", g, m);
        foreach (var a in p.akintilar)
        {
            var go = Koy("Akinti", g, new Vector3(a.x, a.y));
            go.transform.rotation = Quaternion.Euler(0, 0, a.w);
            go.GetComponent<BoxCollider2D>().size = new Vector2(a.z, 3);
            var ps = go.transform.Find("Cizgiler").GetComponent<ParticleSystem>();
            ps.transform.localPosition = new Vector3(-a.z / 2, 0);
            var ana = ps.main; ana.startLifetime = a.z / 8f;
        }
        foreach (var d in p.girdaplar) Koy("Girdap", g, d);
        foreach (var yol in p.kopekbaliklari) Ata(Koy("Kopekbaligi", g, yol[0]).GetComponent<Kopekbaligi>(), "noktalar", yol);

        var alan = new Rect(0, 0, p.en, p.boy);
        var kt = kamera.gameObject.AddComponent<KameraTakip>();
        Ata(kt, "hedef", kaptan.transform);
        Ata(kt, "sinir", alan);

        var arayuz = KurucuArayuz.OyunArayuzuKur(ist.transform);
        var by = new GameObject("BolumYonetici").AddComponent<BolumYonetici>();
        Ata(by, "bolumNo", p.no);
        Ata(by, "kaptan", kaptan);
        Ata(by, "arayuz", arayuz);
        Ata(by, "alan", alan);

        EditorSceneManager.SaveScene(sahne, "Assets/Scenes/Bolum" + (p.no + 1) + ".unity");
    }

    static void Kontrol(Plan p, Vector2 v, string ne)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            int x = Mathf.Clamp((int)(v.x + dx * 0.5f), 0, p.en - 1);
            if (v.y < p.zemin[x] + 0.4f) { Debug.LogWarning("Bolum" + (p.no + 1) + " " + ne + " zemine gömülü: " + v + " zemin " + p.zemin[x]); return; }
        }
        if (v.x < 0.8f || v.x > p.en - 0.8f || v.y > p.boy - 0.8f) Debug.LogWarning("Bolum" + (p.no + 1) + " " + ne + " sınır dışında: " + v);
    }
}
