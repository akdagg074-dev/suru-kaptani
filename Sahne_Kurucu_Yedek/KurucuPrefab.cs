using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using static KurucuVeri;

/// Oyun içi prefablar ve parçacık efektleri.
public static class KurucuPrefab
{
    public const string P = "Assets/Prefablar/";

    public static void Ata(Object hedef, string alan, object deger)
    {
        var so = new SerializedObject(hedef);
        var p = so.FindProperty(alan);
        if (p == null) { Debug.LogError(hedef.GetType().Name + "." + alan + " yok"); return; }
        Yaz(p, deger);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Yaz(SerializedProperty p, object d)
    {
        if (d is System.Array dizi)
        {
            p.arraySize = dizi.Length;
            for (int i = 0; i < dizi.Length; i++) Yaz(p.GetArrayElementAtIndex(i), dizi.GetValue(i));
            return;
        }
        switch (d)
        {
            case int i: p.intValue = i; break;
            case float f: p.floatValue = f; break;
            case bool b: p.boolValue = b; break;
            case string s: p.stringValue = s; break;
            case Vector2 v: p.vector2Value = v; break;
            case Rect r: p.rectValue = r; break;
            case Color c: p.colorValue = c; break;
            case Gradient g: p.gradientValue = g; break;
            default: p.objectReferenceValue = (Object)d; break;
        }
    }

    static void Katman()
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        tm.FindProperty("layers").GetArrayElementAtIndex(8).stringValue = "Zemin";
        tm.ApplyModifiedPropertiesWithoutUndo();
    }

    public static SpriteRenderer Gorsel(Transform ebeveyn, string ad, Sprite s, int sira, Vector3 yer, float olcek = 1, Color? renk = null)
    {
        var go = new GameObject(ad);
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = yer;
        go.transform.localScale = Vector3.one * olcek;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = sira;
        sr.color = renk ?? Color.white;
        return sr;
    }

    public static GameObject Kaydet(GameObject go, string yol)
    {
        var p = PrefabUtility.SaveAsPrefabAsset(go, yol);
        Object.DestroyImmediate(go);
        return p;
    }

    static Material Mat(string ad, Sprite s)
    {
        string yol = "Assets/Gorseller/Efekt/" + ad + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (!m) { m = new Material(Shader.Find("Sprites/Default")); AssetDatabase.CreateAsset(m, yol); }
        m.mainTexture = s.texture;
        EditorUtility.SetDirty(m);
        return m;
    }

    static ParticleSystem Parcacik(GameObject go, Material m, int sira, bool dongu, float omurA, float omurB, float hizA, float hizB, float boyA, float boyB, Color renk)
    {
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop();
        var ana = ps.main;
        ana.loop = dongu; ana.playOnAwake = true; ana.duration = 1;
        ana.startLifetime = new ParticleSystem.MinMaxCurve(omurA, omurB);
        ana.startSpeed = new ParticleSystem.MinMaxCurve(hizA, hizB);
        ana.startSize = new ParticleSystem.MinMaxCurve(boyA, boyB);
        ana.startColor = renk;
        ana.simulationSpace = ParticleSystemSimulationSpace.World;
        if (!dongu) ana.stopAction = ParticleSystemStopAction.Destroy;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = m; r.sortingOrder = sira;
        var renkOmur = ps.colorOverLifetime;
        renkOmur.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.1f), new GradientAlphaKey(0.8f, 0.6f), new GradientAlphaKey(0, 1) });
        renkOmur.color = g;
        return ps;
    }

    static void Patlama(ParticleSystem ps, int adet, float yaricap, float yercekimi)
    {
        var e = ps.emission; e.rateOverTime = 0; e.SetBursts(new[] { new ParticleSystem.Burst(0, (short)adet) });
        var s = ps.shape; s.shapeType = ParticleSystemShapeType.Circle; s.radius = yaricap;
        var a = ps.main; a.gravityModifier = yercekimi;
        var l = ps.limitVelocityOverLifetime; l.enabled = true; l.dampen = 0.1f; l.limit = 1;
    }

    public static ParticleSystem OrtamKabarcigi(Transform ebeveyn, Vector3 yer, Vector3 boyut, float oran)
    {
        var go = new GameObject("OrtamKabarciklari");
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = yer;
        var ps = Parcacik(go, Mat("Kabarcik", S("Cevre/bubble_a")), -5, true, 6, 11, 0, 0, 0.25f, 0.8f, new Color(1, 1, 1, 0.4f));
        var ana = ps.main; ana.duration = 10; ana.prewarm = true; ana.maxParticles = 200;
        var e = ps.emission; e.rateOverTime = oran;
        var s = ps.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = boyut;
        var v = ps.velocityOverLifetime; v.enabled = true;
        v.x = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f); v.y = new ParticleSystem.MinMaxCurve(0.5f, 1.2f); v.z = new ParticleSystem.MinMaxCurve(0, 0);
        return ps;
    }

    public static void Hepsi()
    {
        Directory.CreateDirectory("Assets/Prefablar/Efektler");
        Katman();
        Efektler();
        Balik();
        Toplanabilir();
        Tehlikeler();
        IstasyonYap();
        AssetDatabase.SaveAssets();
    }

    static void Efektler()
    {
        var go = new GameObject("KabarcikPatlamasi");
        Patlama(Parcacik(go, Mat("Kabarcik", S("Cevre/bubble_a")), 40, false, 0.5f, 1.1f, 1.5f, 4, 0.3f, 0.9f, Color.white), 14, 0.2f, -0.12f);
        var kabarcik = Kaydet(go, P + "Efektler/KabarcikPatlamasi.prefab");
        go = new GameObject("Parilti");
        Patlama(Parcacik(go, Mat("Parilti", S("Efekt/star_04")), 41, false, 0.4f, 0.8f, 1, 3.5f, 0.4f, 1.1f, new Color(1, 0.95f, 0.6f)), 10, 0.15f, 0);
        var parilti = Kaydet(go, P + "Efektler/Parilti.prefab");
        go = new GameObject("Duman");
        Patlama(Parcacik(go, Mat("Duman", S("Efekt/smoke_07")), 39, false, 0.5f, 1f, 1, 3, 0.8f, 1.8f, new Color(0.95f, 0.95f, 0.88f, 0.7f)), 12, 0.4f, 0);
        var duman = Kaydet(go, P + "Efektler/Duman.prefab");

        go = new GameObject("YuzenYazi");
        var tmp = go.AddComponent<TextMeshPro>();
        tmp.font = Kalin; tmp.fontSharedMaterial = KurucuUI.Konturlu; tmp.fontSize = 6; tmp.alignment = TextAlignmentOptions.Center;
        tmp.rectTransform.sizeDelta = new Vector2(8, 2); tmp.sortingOrder = 60; tmp.textWrappingMode = TextWrappingModes.NoWrap;
        Ata(go.AddComponent<YuzenYazi>(), "yazi", tmp);
        var yazi = Kaydet(go, P + "Efektler/YuzenYazi.prefab");

        var v = AssetDatabase.LoadAssetAtPath<OyunVerisi>("Assets/Resources/OyunVerisi.asset");
        v.kabarcikPatlamasi = kabarcik.GetComponent<ParticleSystem>();
        v.parilti = parilti.GetComponent<ParticleSystem>();
        v.duman = duman.GetComponent<ParticleSystem>();
        v.yuzenYazi = yazi.GetComponent<YuzenYazi>();
        EditorUtility.SetDirty(v);
    }

    static void Balik()
    {
        var go = new GameObject("Kaptan");
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0; rb.freezeRotation = true; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep; rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var kaygan = new PhysicsMaterial2D("Kaygan") { friction = 0, bounciness = 0 };
        AssetDatabase.CreateAsset(kaygan, P + "Kaygan.physicsMaterial2D");
        var cc = go.AddComponent<CircleCollider2D>(); cc.radius = 0.38f; cc.sharedMaterial = kaygan;
        var sr = Gorsel(go.transform, "Gorsel", S("Baliklar/fish_orange_outline"), 25, Vector3.zero, 1.25f);
        var iz = new GameObject("AtilimIzi"); iz.transform.SetParent(go.transform, false);
        var ps = Parcacik(iz, Mat("Kabarcik", S("Cevre/bubble_a")), 24, false, 0.3f, 0.7f, 0.2f, 0.8f, 0.3f, 0.8f, new Color(1, 1, 1, 0.9f));
        var a = ps.main; a.playOnAwake = false; a.duration = 0.25f; a.stopAction = ParticleSystemStopAction.None;
        var em = ps.emission; em.rateOverTime = 70;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Circle; sh.radius = 0.25f;
        var k = go.AddComponent<KaptanBalik>(); Ata(k, "gorsel", sr); Ata(k, "atilimIzi", ps);
        Kaydet(go, P + "Kaptan.prefab");

        go = new GameObject("SuruBaligi");
        cc = go.AddComponent<CircleCollider2D>(); cc.radius = 0.65f; cc.isTrigger = true;
        sr = Gorsel(go.transform, "Gorsel", S("Baliklar/fish_blue_outline"), 20, Vector3.zero, 0.95f);
        var tuzak = Gorsel(go.transform, "Tuzak", S("Cop/lastik"), 19, Vector3.zero, 1.5f);
        tuzak.gameObject.SetActive(false);
        var bal = Gorsel(go.transform, "Baloncuk", S("Cevre/bubble_c"), 22, Vector3.zero, 3.6f, new Color(1, 1, 1, 0.75f));
        var sb = go.AddComponent<SuruBaligi>(); Ata(sb, "gorsel", sr); Ata(sb, "baloncuk", bal.gameObject); Ata(sb, "tuzak", tuzak.gameObject);
        Kaydet(go, P + "SuruBaligi.prefab");

        go = new GameObject("VitrinBaligi");
        sr = Gorsel(go.transform, "Gorsel", S("Baliklar/fish_blue_outline"), 5, Vector3.zero, 1.1f);
        Ata(go.AddComponent<VitrinBaligi>(), "gorsel", sr);
        Kaydet(go, P + "VitrinBaligi.prefab");
    }

    static void Toplanabilir()
    {
        var go = new GameObject("Cop");
        var cc = go.AddComponent<CircleCollider2D>(); cc.radius = 0.75f; cc.isTrigger = true;
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = S("Cop/plastik_sise"); sr.sortingOrder = 10;
        go.transform.localScale = Vector3.one * 0.62f;
        go.AddComponent<Cop>();
        Kaydet(go, P + "Cop.prefab");

        go = new GameObject("HavaKabarcigi");
        cc = go.AddComponent<CircleCollider2D>(); cc.radius = 0.8f; cc.isTrigger = true;
        sr = Gorsel(go.transform, "Gorsel", S("Efekt/kabarciklar"), 12, Vector3.zero, 1);
        Gorsel(sr.transform, "Isilti", S("Efekt/circle_05"), 11, Vector3.zero, 2.6f, new Color(0.7f, 1, 1, 0.3f));
        Ata(go.AddComponent<HavaKabarcigi>(), "gorsel", sr.transform);
        Kaydet(go, P + "HavaKabarcigi.prefab");
    }

    static void Tehlikeler()
    {
        // Denizanası
        var go = new GameObject("Denizanasi");
        var sr = Gorsel(go.transform, "Gorsel", S("Canlilar/denizanasi"), 15, Vector3.zero, 1);
        Gorsel(go.transform, "Isilti", S("Efekt/circle_05"), 14, Vector3.zero, 2.8f, new Color(1, 0.45f, 0.7f, 0.4f));
        Gorsel(sr.transform, "Renk", S("Canlilar/denizanasi"), 16, Vector3.zero, 1, new Color(1, 0.35f, 0.75f, 0.55f));
        go.transform.localScale = Vector3.one * 1.35f;
        Ata(go.AddComponent<Denizanasi>(), "gorsel", sr.transform);
        Kaydet(go, P + "Denizanasi.prefab");

        // Müsilaj
        go = new GameObject("Musilaj");
        var bulutlar = new Object[4];
        Vector3[] yer = { new Vector3(-0.7f, 0.2f), new Vector3(0.7f, -0.15f), new Vector3(0.1f, 0.6f), new Vector3(-0.1f, -0.5f) };
        for (int i = 0; i < 4; i++)
            bulutlar[i] = Gorsel(go.transform, "Bulut" + i, S(i % 2 == 0 ? "Efekt/smoke_04" : "Efekt/smoke_07"), 30, yer[i], 3f, new Color(0.96f, 0.93f, 0.8f, 0.62f));
        Ata(go.AddComponent<Musilaj>(), "bulutlar", bulutlar);
        Kaydet(go, P + "Musilaj.prefab");

        // Akıntı
        go = new GameObject("Akinti");
        var bc = go.AddComponent<BoxCollider2D>(); bc.isTrigger = true; bc.size = new Vector2(12, 3);
        go.AddComponent<Akinti>();
        var cizgi = new GameObject("Cizgiler"); cizgi.transform.SetParent(go.transform, false);
        cizgi.transform.localPosition = new Vector3(-6, 0); cizgi.transform.localRotation = Quaternion.Euler(0, 0, -90);
        var ps = Parcacik(cizgi, Mat("Isik", S("Efekt/circle_05")), 8, true, 1.5f, 1.5f, 8, 8, 0.12f, 0.2f, new Color(0.85f, 1, 1, 0.65f));
        var a = ps.main; a.prewarm = true; a.simulationSpace = ParticleSystemSimulationSpace.Local;
        var em = ps.emission; em.rateOverTime = 14;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.SingleSidedEdge; sh.radius = 1.4f;
        var pr = cizgi.GetComponent<ParticleSystemRenderer>(); pr.renderMode = ParticleSystemRenderMode.Stretch; pr.lengthScale = 9; pr.velocityScale = 0;
        Kaydet(go, P + "Akinti.prefab");

        // Köpekbalığı
        go = new GameObject("Kopekbaligi");
        sr = Gorsel(go.transform, "Gorsel", S("Canlilar/kopekbaligi"), 17, Vector3.zero, 2.1f);
        var un = Gorsel(go.transform, "Unlem", S("Ikonlar/b_warning"), 45, new Vector3(0, 1.5f), 1.1f, new Color(1, 0.85f, 0.2f));
        var kb = go.AddComponent<Kopekbaligi>(); Ata(kb, "gorsel", sr); Ata(kb, "unlem", un.gameObject);
        Kaydet(go, P + "Kopekbaligi.prefab");

        // Girdap
        go = new GameObject("Girdap");
        var don = new GameObject("Gorsel").transform; don.SetParent(go.transform, false);
        Gorsel(don, "Dis", S("Efekt/twirl_02"), 6, Vector3.zero, 8.5f, new Color(0.75f, 0.95f, 1, 0.35f));
        Gorsel(don, "Dis2", S("Efekt/twirl_02"), 6, Vector3.zero, 6f, new Color(0.75f, 0.95f, 1, 0.45f)).transform.localRotation = Quaternion.Euler(0, 0, 180);
        Gorsel(don, "Ic", S("Efekt/girdap"), 7, Vector3.zero, 2.2f, new Color(0.55f, 0.75f, 0.95f));
        var copler = new GameObject("Copler").transform; copler.SetParent(go.transform, false);
        var copP = AssetDatabase.LoadAssetAtPath<GameObject>(P + "Cop.prefab");
        string[] cesit = { "varil", "teneke", "poset", "plastik_sise", "lastik" };
        for (int i = 0; i < 5; i++)
        {
            var c = (GameObject)PrefabUtility.InstantiatePrefab(copP, copler);
            float aci = i * Mathf.PI * 2 / 5;
            c.transform.localPosition = new Vector3(Mathf.Cos(aci), Mathf.Sin(aci)) * (i % 2 == 0 ? 2.3f : 2.9f);
            c.GetComponent<SpriteRenderer>().sprite = S("Cop/" + cesit[i]);
        }
        var gd = go.AddComponent<Girdap>(); Ata(gd, "gorsel", don); Ata(gd, "copler", copler);
        Kaydet(go, P + "Girdap.prefab");
    }

    static void IstasyonYap()
    {
        var go = new GameObject("Istasyon");
        var cc = go.AddComponent<CircleCollider2D>(); cc.radius = 1.7f; cc.isTrigger = true;
        var halka = new GameObject("Halka").transform; halka.SetParent(go.transform, false);
        Gorsel(halka, "Isik", S("Efekt/circle_05"), 1, Vector3.zero, 7, new Color(0.5f, 1, 0.85f, 0.45f));
        Gorsel(halka, "Cember", S("Efekt/circle_02"), 3, Vector3.zero, 5.8f, new Color(0.85f, 1, 0.97f));
        Gorsel(halka, "Simit", S("Ikonlar/can_simidi"), 4, Vector3.zero, 0.55f);
        var tabela = new GameObject("Tabela").transform; tabela.SetParent(go.transform, false); tabela.localPosition = new Vector3(0, 3.05f);
        var pano = Gorsel(tabela, "Pano", S("Arayuz/panel"), 4, Vector3.zero, 1); pano.drawMode = SpriteDrawMode.Sliced; pano.size = new Vector2(3.1f, 1.75f);
        Gorsel(tabela, "Logo", S("Logo/istanbul_akvaryum_dikey"), 5, new Vector3(0, 0.02f), 0.43f);
        var ist = go.AddComponent<Istasyon>(); Ata(ist, "halka", halka); Ata(ist, "teslimNoktasi", halka);
        Kaydet(go, P + "Istasyon.prefab");
    }
}
