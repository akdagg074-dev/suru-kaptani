using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static KurucuPrefab;
using static KurucuUI;
using static KurucuVeri;

/// Menü, bölüm seçimi, akvaryum, oyun içi arayüz ve kalıcı Sistem prefabı.
public static class KurucuArayuz
{
    static OyunVerisi Veri => AssetDatabase.LoadAssetAtPath<OyunVerisi>("Assets/Resources/OyunVerisi.asset");
    static Sprite Ik(string ad) => S("Ikonlar/" + ad);

    // =============== Sistem prefabı (ses, yükleme ekranı, bildirim) ===============

    public static void SistemPrefabi()
    {
        var kok = new GameObject("Sistem");

        var sesGo = new GameObject("Ses"); sesGo.transform.SetParent(kok.transform);
        var ses = sesGo.AddComponent<Ses>();
        var m = sesGo.AddComponent<AudioSource>(); m.loop = true; m.playOnAwake = false;
        var ef = sesGo.AddComponent<AudioSource>(); ef.playOnAwake = false;
        Ata(ses, "muzikKaynagi", m); Ata(ses, "efektKaynagi", ef);
        Ata(ses, "menuMuzigi", Klip("Muzik/underwater_theme_2.mp3"));
        foreach (var ad in new[] { "tik", "cop", "katil", "teslim", "kabarcik", "atilim", "carpma", "dogru", "yanlis", "kazan", "kaybet", "rozet", "seviye", "uyari", "yazi" })
            Ata(ses, ad, Klip("Efekt/" + ad + ".ogg"));

        // Yükleme ekranı
        var tuval = Tuval("YuklemeEkrani", 100); tuval.transform.SetParent(kok.transform);
        var grup = tuval.gameObject.AddComponent<CanvasGroup>();
        var arka = Resim(tuval.transform, "Arka", S("Arayuz/dolgu_duz"), Orta, Vector2.zero, Vector2.zero, new Color(0.02f, 0.36f, 0.52f), false);
        arka.type = Image.Type.Simple; arka.raycastTarget = true; Kapla(arka.rectTransform);
        Kapla(Resim(tuval.transform, "Isik", S("Efekt/circle_05"), Orta, Vector2.zero, Vector2.zero, new Color(0.6f, 0.95f, 1, 0.35f), false).rectTransform, -300);
        var kart = Panelcik(tuval.transform, "LogoKarti", Orta, new Vector2(0, 150), new Vector2(620, 440));
        Resim(kart.transform, "Logo", S("Logo/istanbul_akvaryum_dikey"), Orta, new Vector2(0, 4), new Vector2(500, 360));
        Yazi(tuval.transform, "Yukleniyor", "Yükleniyor...", 44, Color.white, Orta, new Vector2(0, -130), new Vector2(600, 60));
        var cubuk = Cubuk(tuval.transform, "Cubuk", Orta, new Vector2(0, -200), new Vector2(760, 40), Sari);
        var yol = Kutu(tuval.transform, "BalikYolu", Orta, new Vector2(0, -200), new Vector2(740, 40));
        var balik = Resim(yol, "Balik", S("Baliklar/fish_orange_outline"), Sol, Vector2.zero, new Vector2(110, 110));
        balik.rectTransform.pivot = Orta;
        Resim(tuval.transform, "IpucuIkon", Ik("kitap"), Orta, new Vector2(0, -290), new Vector2(54, 54));
        var ipucu = Yazi(tuval.transform, "Ipucu", "", 34, Buz, Orta, new Vector2(0, -365), new Vector2(1300, 90), TextAlignmentOptions.Center, false);
        var sg = tuval.gameObject.AddComponent<SahneGecis>();
        Ata(sg, "grup", grup); Ata(sg, "doluluk", cubuk); Ata(sg, "ipucu", ipucu); Ata(sg, "yuzenBalik", balik.rectTransform);
        grup.alpha = 0;

        // Bildirim
        tuval = Tuval("Bildirim", 110); tuval.transform.SetParent(kok.transform);
        Object.DestroyImmediate(tuval.GetComponent<GraphicRaycaster>());
        var bk = Panelcik(tuval.transform, "Kart", Ust, new Vector2(0, 220), new Vector2(760, 150));
        bk.raycastTarget = false;
        var daire = Resim(bk.transform, "Daire", S("Arayuz/yuvarlak_yellow"), Sol, new Vector2(24, 2), new Vector2(112, 112));
        var ikon = Resim(daire.transform, "Ikon", Ik("madalya"), Orta, new Vector2(0, 4), new Vector2(76, 76));
        var bas = Yazi(bk.transform, "Baslik", "", 40, Lacivert, SolUst, new Vector2(156, -20), new Vector2(580, 56), TextAlignmentOptions.Left);
        var ac = Yazi(bk.transform, "Aciklama", "", 30, Gri, SolUst, new Vector2(156, -74), new Vector2(580, 46), TextAlignmentOptions.Left, false);
        var bi = tuval.gameObject.AddComponent<Bildirim>();
        Ata(bi, "kart", bk.rectTransform); Ata(bi, "ikon", ikon); Ata(bi, "baslik", bas); Ata(bi, "aciklama", ac); Ata(bi, "gorevIkonu", Ik("takvim"));

        Kaydet(kok, "Assets/Resources/Sistem.prefab");
    }

    static void SesSatirlari(RectTransform govde, float y)
    {
        var sa = govde.gameObject.AddComponent<SesAyarlari>();
        var mb = YuvarlakDugme(govde, "Muzik", "blue", Ik("b_musicOn"), Ust, new Vector2(-250, y), 104, sa.MuzikDegistir);
        var eb = YuvarlakDugme(govde, "Efekt", "blue", Ik("b_audioOn"), Ust, new Vector2(-250, y - 130), 104, sa.EfektDegistir);
        Yazi(govde, "MuzikYazi", "Müzik", 34, Lacivert, Ust, new Vector2(70, y), new Vector2(440, 44), TextAlignmentOptions.Left);
        Yazi(govde, "EfektYazi", "Efektler", 34, Lacivert, Ust, new Vector2(70, y - 130), new Vector2(440, 44), TextAlignmentOptions.Left);
        var ms = Kaydirac(govde, "MuzikSeviye", Ust, new Vector2(70, y - 44), 440);
        var es = Kaydirac(govde, "EfektSeviye", Ust, new Vector2(70, y - 174), 440);
        Ata(sa, "muzikIkonu", mb.transform.Find("Ikon").GetComponent<Image>()); Ata(sa, "efektIkonu", eb.transform.Find("Ikon").GetComponent<Image>());
        Ata(sa, "muzikAcik", Ik("b_musicOn")); Ata(sa, "muzikKapali", Ik("b_musicOff"));
        Ata(sa, "efektAcik", Ik("b_audioOn")); Ata(sa, "efektKapali", Ik("b_audioOff"));
        Ata(sa, "muzikKaydirici", ms); Ata(sa, "efektKaydirici", es);
    }

    static void MenuArkaPlani(int tohum, Color su, Color uzak, Color yakin, string zemin, string doku)
    {
        var r = new System.Random(tohum);
        var k = KurucuBolum.Kamera(su, 5.4f);
        k.transform.position = new Vector3(12, 5.4f, -10);
        var cevre = KurucuBolum.Grup("Cevre");
        KurucuBolum.ArkaPlan(KurucuBolum.Grup("ArkaPlan", cevre), 24, 11, uzak, yakin, r);
        foreach (var p in cevre.GetComponentsInChildren<Paralaks>()) Object.DestroyImmediate(p);
        var h = System.Array.ConvertAll(zemin.Split(' '), int.Parse);
        KurucuBolum.Zemin(cevre, h, doku, r, false);
        OrtamKabarcigi(cevre, new Vector3(12, 4), new Vector3(24, 11, 0.1f), 4);
    }

    // =============== Ana menü ===============

    public static void AnaMenuSahnesi()
    {
        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        MenuArkaPlani(7, new Color(0.2f, 0.6f, 0.82f), new Color(0.33f, 0.67f, 0.85f), new Color(0.2f, 0.53f, 0.75f),
            "2 2 2 1 1 1 1 1 1 1 1 2 2 1 1 1 1 1 1 2 2 2 3 3", "sand");
        var vg = KurucuBolum.Grup("Baliklar");
        for (int i = 0; i < 9; i++)
        {
            var t = Veri.turler[i];
            var b = KurucuBolum.Koy("VitrinBaligi", vg, new Vector3(4 + i * 2, 5));
            Ata(b.GetComponent<VitrinBaligi>(), "havuz", new Rect(1, 1.8f, 22, 8));
            Ata(b.GetComponent<VitrinBaligi>(), "solaBakiyor", t.solaBakiyor);
            var sr = b.GetComponentInChildren<SpriteRenderer>();
            sr.sprite = t.gorsel;
            sr.transform.localScale = Vector3.one * (0.8f + i % 3 * 0.2f);
        }

        OlaySistemi();
        var tuval = Tuval("Arayuz", 0).transform;
        var menu = tuval.gameObject.AddComponent<AnaMenu>();

        // Başlık
        var baslik = Kutu(tuval, "Baslik", Sol, new Vector2(120, 330), new Vector2(900, 300));
        Resim(baslik, "Kaptan", S("Baliklar/fish_orange_outline"), Sol, new Vector2(-30, 10), new Vector2(260, 260));
        Yazi(baslik, "Ad", "SÜRÜ\nKAPTANI", 136, Sari, Sol, new Vector2(230, 10), new Vector2(700, 290), TextAlignmentOptions.Left, true, true).lineSpacing = -62;
        Yazi(tuval, "AltBaslik", "Mavi Rota Kurtarma Görevi", 44, Color.white, Sol, new Vector2(140, 158), new Vector2(900, 60), TextAlignmentOptions.Left, true, true);

        // Pencereler
        var ayar = Pencere(tuval, "AyarlarPaneli", "Ayarlar", new Vector2(760, 440), true);
        SesSatirlari(ayar.govde, -100);
        var nasil = NasilOynanir(tuval);
        var rozet = RozetPenceresi(tuval);
        var lider = LiderlikPenceresi(tuval);
        var kaynak = KaynakPenceresi(tuval);
        var gorunum = GorunumPenceresi(tuval, menu);
        IsimPenceresi(tuval, menu);

        // Ana butonlar
        Dugme(tuval, "Oyna", "green", "OYNA", 72, Sol, new Vector2(130, 40), new Vector2(520, 140), menu.Oyna, Ik("b_right"));
        Dugme(tuval, "Akvaryum", "blue", "Akvaryumum", 44, Sol, new Vector2(130, -100), new Vector2(520, 104), menu.Akvaryum, Veri.turler[7].gorsel);
        Dugme(tuval, "Liderlik", "blue", "Liderlik", 40, Sol, new Vector2(130, -216), new Vector2(252, 104), lider.Ac, Ik("kupa"));
        Dugme(tuval, "Rozetler", "blue", "Rozetler", 40, Sol, new Vector2(398, -216), new Vector2(252, 104), rozet.Ac, Ik("madalya"));
        YuvarlakDugme(tuval, "Ayarlar", "yellow", Ik("b_gear"), Sol, new Vector2(130, -346), 108, ayar.panel.Ac);
        YuvarlakDugme(tuval, "NasilOynanir", "yellow", Ik("b_question"), Sol, new Vector2(252, -346), 108, nasil.Ac);
        YuvarlakDugme(tuval, "Kaynaklar", "yellow", Ik("b_star"), Sol, new Vector2(374, -346), 108, kaynak.Ac);
        var cikis = YuvarlakDugme(tuval, "Cikis", "red", Ik("b_exit"), Sol, new Vector2(496, -346), 108, menu.Cikis);

        // Logo
        var logo = Panelcik(tuval, "LogoKarti", SagUst, new Vector2(-90, -60), new Vector2(560, 360));
        Resim(logo.transform, "Logo", S("Logo/istanbul_akvaryum_dikey"), Orta, new Vector2(0, 4), new Vector2(430, 310));

        // Oyuncu kartı
        var ok = Panelcik(tuval, "OyuncuKarti", SagUst, new Vector2(-90, -440), new Vector2(560, 250)).transform;
        var av = YuvarlakDugme(ok, "Avatar", "grey", S("Baliklar/fish_orange_outline"), SolUst, new Vector2(26, -28), 136, gorunum.Ac);
        var avI = av.transform.Find("Ikon").GetComponent<Image>(); avI.rectTransform.sizeDelta = new Vector2(112, 112);
        var ad = Yazi(ok, "Ad", "Kaptan", 46, Lacivert, SolUst, new Vector2(186, -26), new Vector2(270, 58), TextAlignmentOptions.Left);
        ad.enableAutoSizing = true; ad.fontSizeMin = 24; ad.fontSizeMax = 46;
        var rutbe = Yazi(ok, "Rutbe", "Acemi Yüzgeç", 34, Mavi, SolUst, new Vector2(186, -82), new Vector2(340, 44), TextAlignmentOptions.Left);
        YuvarlakDugme(ok, "IsimDegistir", "blue", Ik("b_singleplayer"), SagUst, new Vector2(-22, -22), 76, menu.IsimSor);
        var dd = Cubuk(ok, "Deneyim", SolUst, new Vector2(186, -132), new Vector2(344, 34), Sari);
        var dy = Yazi(ok, "DeneyimYazi", "0 / 0", 28, Gri, SolUst, new Vector2(186, -168), new Vector2(344, 40), TextAlignmentOptions.Left, false);
        Yazi(ok, "AvatarYazi", "Görünüm", 28, Mavi, SolUst, new Vector2(14, -168), new Vector2(160, 40));

        // Günlük görev
        var gk = Panelcik(tuval, "GunlukGorev", SagUst, new Vector2(-90, -710), new Vector2(560, 220)).transform;
        Resim(gk, "Ikon", Ik("takvim"), SolUst, new Vector2(34, -36), new Vector2(110, 110));
        Yazi(gk, "Baslik", "Günün Görevi", 30, Mavi, SolUst, new Vector2(170, -22), new Vector2(240, 42), TextAlignmentOptions.Left);
        var gm = Yazi(gk, "Metin", "", 34, Lacivert, SolUst, new Vector2(170, -62), new Vector2(356, 48), TextAlignmentOptions.Left);
        gm.enableAutoSizing = true; gm.fontSizeMin = 22; gm.fontSizeMax = 34;
        var gd = Cubuk(gk, "Ilerleme", SolUst, new Vector2(170, -116), new Vector2(360, 34), new Color(0.35f, 0.8f, 0.45f));
        var gi = Yazi(gk, "IlerlemeYazi", "0 / 0", 28, Gri, SolUst, new Vector2(170, -152), new Vector2(200, 40), TextAlignmentOptions.Left, false);
        Resim(gk, "Ates", Ik("ates"), SagUst, new Vector2(-172, -152), new Vector2(36, 36));
        var gs = Yazi(gk, "Seri", "0 gün seri", 28, new Color(0.9f, 0.4f, 0.1f), SagUst, new Vector2(-26, -152), new Vector2(142, 40), TextAlignmentOptions.Right);

        Yazi(tuval, "Not", "Eğitim amaçlı öğrenci projesidir. İstanbul Akvaryum logosu yalnızca eğitim amacıyla kullanılmıştır.", 24, Lacivert, Alt, new Vector2(0, 12), new Vector2(1500, 34),
            TextAlignmentOptions.Center, false);

        // Pencereler en üstte çizilsin
        foreach (var p in tuval.GetComponentsInChildren<Panel>(true)) p.transform.SetAsLastSibling();

        Ata(menu, "avatar", avI); Ata(menu, "ad", ad); Ata(menu, "rutbe", rutbe); Ata(menu, "deneyim", dy); Ata(menu, "deneyimDolgu", dd);
        Ata(menu, "gorevMetni", gm); Ata(menu, "gorevIlerleme", gi); Ata(menu, "gorevDolgu", gd); Ata(menu, "seri", gs);
        Ata(menu, "cikisDugmesi", cikis.gameObject);

        EditorSceneManager.SaveScene(sahne, "Assets/Scenes/AnaMenu.unity");
    }

    static void IsimPenceresi(Transform tuval, AnaMenu menu)
    {
        var (panel, g) = Pencere(tuval, "IsimPaneli", "Kaptanın Adı", new Vector2(820, 440), true);
        Yazi(g, "Aciklama", "Liderlik tablosunda bu isimle görüneceksin.\nYeni bir isim yeni bir yolculuk başlatır.", 32, Gri, Ust, new Vector2(0, -80), new Vector2(740, 90), TextAlignmentOptions.Center, false);
        var kutu = Resim(g, "Girdi", S("Arayuz/kare_beyaz"), Ust, new Vector2(0, -186), new Vector2(620, 96), Buz);
        kutu.raycastTarget = true;
        var alan = Kutu(kutu.transform, "Alan", Orta, Vector2.zero, Vector2.zero); Kapla(alan); alan.offsetMin = new Vector2(28, 8); alan.offsetMax = new Vector2(-28, -8);
        alan.gameObject.AddComponent<RectMask2D>();
        var yer = Yazi(alan, "Ornek", "Adını yaz...", 42, new Color(0.5f, 0.62f, 0.7f), Orta, Vector2.zero, Vector2.zero, TextAlignmentOptions.Left, false); Kapla(yer.rectTransform);
        var yazi = Yazi(alan, "Yazi", "", 42, Lacivert, Orta, Vector2.zero, Vector2.zero, TextAlignmentOptions.Left); Kapla(yazi.rectTransform);
        var giris = kutu.gameObject.AddComponent<TMP_InputField>();
        giris.textViewport = alan; giris.textComponent = yazi; giris.placeholder = yer; giris.characterLimit = 16; giris.targetGraphic = kutu;
        giris.fontAsset = Kalin; giris.pointSize = 42; giris.customCaretColor = true; giris.caretColor = Mavi; giris.caretWidth = 4;
        UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(giris.onSubmit, menu.IsimKaydet);
        Dugme(g, "Tamam", "green", "Hazırım!", 46, Alt, new Vector2(0, 34), new Vector2(340, 108), menu.IsimKaydet);
        Ata(menu, "isimPaneli", panel); Ata(menu, "isimGirdisi", giris); Ata(menu, "isimKapat", g.Find("Kapat").gameObject);
    }

    static Panel NasilOynanir(Transform tuval)
    {
        var (panel, g) = Pencere(tuval, "NasilOynanirPaneli", "Nasıl Oynanır?", new Vector2(1280, 800), true);
        (Sprite s, string b, string m)[] satir =
        {
            (S("Baliklar/fish_orange_outline"), "Yüz", "WASD, ok tuşları ya da basılı fare ile Kaptan'ı yönlendir."),
            (S("Baliklar/fish_blue_outline"), "Sürünü topla", "Baloncuktaki balıklara dokun, peşine takılsınlar."),
            (Ik("can_simidi"), "İstasyona götür", "Aynı anda ne kadar çok balık teslim edersen puan o kadar katlanır."),
            (S("Cop/plastik_sise"), "Denizi temizle", "Çöpleri art arda toplarsan daha çok puan alırsın."),
            (Ik("b_fastForward"), "Atıl", "Boşluk, Shift ya da sağ tık. Lastikleri kırar, müsilajı dağıtır."),
            (S("Canlilar/denizanasi"), "Dikkat et", "Denizanası ve köpekbalığı sürünü dağıtır, enerjini azaltır."),
            (S("Efekt/kabarciklar"), "Enerjini koru", "Hava kabarcıkları enerjini doldurur. Duraklatmak için Esc."),
        };
        for (int i = 0; i < satir.Length; i++)
        {
            float y = -80 - i * 97;
            Resim(g, "Ikon" + i, satir[i].s, SolUst, new Vector2(60, y), Vector2.one * 80, i == 4 ? Mavi : Color.white);
            Yazi(g, "Baslik" + i, satir[i].b, 36, Mavi, SolUst, new Vector2(170, y - 16), new Vector2(300, 50), TextAlignmentOptions.Left);
            Yazi(g, "Metin" + i, satir[i].m, 30, Lacivert, SolUst, new Vector2(460, y - 4), new Vector2(770, 76), TextAlignmentOptions.Left, false);
        }
        return panel;
    }

    static Panel KaynakPenceresi(Transform tuval)
    {
        var (panel, g) = Pencere(tuval, "KaynaklarPaneli", "Kaynaklar", new Vector2(1240, 900), true);
        Yazi(g, "Metin",
            "<b>Görseller</b>\nBalıklar, deniz dibi, arayüz, ikon ve parçacıklar: Kenney (kenney.nl), CC0\n" +
            "Çöpler, deniz canlıları ve rozet ikonları: Twemoji, © X Corp ve katkıda bulunanlar, CC BY 4.0\n\n" +
            "<b>Müzik</b>\nUnderwater Theme ve Underwater Theme II: Cleyton Kauffman, CC0\nAquaria: cynicmusic, CC0\n\n" +
            "<b>Ses efektleri</b>\nInterface Sounds, UI Pack ve Music Jingles: Kenney, CC0\n100 CC0 SFX: rubberduck, CC0\n\n" +
            "<b>Yazı tipi</b>\nBaloo 2: Ek Type, SIL Open Font License 1.1\n\n" +
            "<b>Logo</b>\nİstanbul Akvaryum, istanbulakvaryum.com kurumsal kimlik sayfası. Yalnızca eğitim amacıyla kullanılmıştır.",
            27, Lacivert, Ust, new Vector2(0, -80), new Vector2(1120, 800), TextAlignmentOptions.TopLeft, false);
        return panel;
    }

    static Panel RozetPenceresi(Transform tuval)
    {
        var (panel, g) = Pencere(tuval, "RozetPaneli", "Rozetler", new Vector2(1440, 800), true);
        var sayac = Yazi(g, "Sayac", "", 34, Gri, Ust, new Vector2(0, -64), new Vector2(500, 46));
        var liste = Kutu(g, "Liste", Ust, new Vector2(0, -124), new Vector2(1340, 640));
        var gl = liste.gameObject.AddComponent<GridLayoutGroup>();
        gl.cellSize = new Vector2(320, 310); gl.spacing = new Vector2(20, 16); gl.childAlignment = TextAnchor.UpperCenter;
        var k = Panelcik(liste, "Sablon", Orta, Vector2.zero, new Vector2(320, 310), Buz);
        Resim(k.transform, "Ikon", Ik("madalya"), Ust, new Vector2(0, -24), new Vector2(124, 124));
        Resim(k.transform, "Kilit", Ik("kilit"), Ust, new Vector2(54, -96), new Vector2(54, 54));
        Yazi(k.transform, "Ad", "Rozet", 34, Lacivert, Ust, new Vector2(0, -156), new Vector2(300, 46));
        Yazi(k.transform, "Aciklama", "", 25, Gri, Ust, new Vector2(0, -204), new Vector2(276, 76), TextAlignmentOptions.Top, false);
        k.gameObject.SetActive(false);
        var rp = panel.gameObject.AddComponent<RozetPaneli>();
        Ata(rp, "liste", liste); Ata(rp, "sablon", k.gameObject); Ata(rp, "sayac", sayac);
        return panel;
    }

    static Panel LiderlikPenceresi(Transform tuval)
    {
        var (panel, g) = Pencere(tuval, "LiderlikPaneli", "Liderlik Tablosu", new Vector2(1000, 880), true);
        Resim(g, "Logo", S("Logo/istanbul_akvaryum_yatay"), Ust, new Vector2(0, -44), new Vector2(330, 100));
        var liste = Kutu(g, "Liste", Ust, new Vector2(0, -144), new Vector2(880, 620));
        var vl = liste.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.spacing = 6; vl.childControlHeight = false; vl.childControlWidth = true; vl.childForceExpandHeight = false;
        var s = Resim(liste, "Sablon", S("Arayuz/kare_beyaz"), Orta, Vector2.zero, new Vector2(880, 72), Buz);
        Resim(s.transform, "Madalya", Ik("birinci"), Sol, new Vector2(24, 0), new Vector2(58, 58));
        Yazi(s.transform, "Sira", "4", 36, Gri, Sol, new Vector2(18, 0), new Vector2(70, 60));
        Yazi(s.transform, "Ad", "Oyuncu", 38, Lacivert, Sol, new Vector2(110, 0), new Vector2(480, 60), TextAlignmentOptions.Left);
        Yazi(s.transform, "Puan", "0", 38, Mavi, Sag, new Vector2(-30, 0), new Vector2(260, 60), TextAlignmentOptions.Right);
        s.gameObject.SetActive(false);
        var alt = Yazi(g, "AltBilgi", "", 30, Gri, Alt, new Vector2(0, 34), new Vector2(900, 50), TextAlignmentOptions.Center, false);
        var lp = panel.gameObject.AddComponent<LiderlikPaneli>();
        Ata(lp, "liste", liste); Ata(lp, "sablon", s.gameObject); Ata(lp, "altBilgi", alt);
        Ata(lp, "madalyalar", new Object[] { Ik("birinci"), Ik("ikinci"), Ik("ucuncu") });
        Ata(lp, "normal", Buz); Ata(lp, "benim", new Color(1, 0.9f, 0.55f));
        return panel;
    }

    static Panel GorunumPenceresi(Transform tuval, AnaMenu menu)
    {
        var (panel, g) = Pencere(tuval, "GorunumPaneli", "Kaptan Görünümü", new Vector2(1420, 520), true);
        Yazi(g, "Aciklama", "Puan topladıkça deneyimin artar, rütben yükselir ve yeni görünümler açılır.", 32, Gri, Ust, new Vector2(0, -72), new Vector2(1300, 46), TextAlignmentOptions.Center, false);
        var kartlar = new Object[5];
        for (int i = 0; i < 5; i++)
        {
            var k = Resim(g, "Kart" + i, S("Arayuz/panel"), Orta, new Vector2((i - 2) * 264, -38), new Vector2(248, 320), Buz);
            var b = DugmeYap(k, null);
            var c = b.colors; c.disabledColor = Color.white; b.colors = c;
            Resim(k.transform, "Balik", Veri.gorunumler[i], Ust, new Vector2(0, -14), new Vector2(170, 170));
            var t = Yazi(k.transform, "Ad", Veri.rutbeler[i].ad, 29, Lacivert, Alt, new Vector2(0, 84), new Vector2(230, 44));
            t.enableAutoSizing = true; t.fontSizeMin = 20; t.fontSizeMax = 30;
            Yazi(k.transform, "Durum", "Seç", 28, Mavi, Alt, new Vector2(0, 40), new Vector2(220, 40), TextAlignmentOptions.Center, false);
            kartlar[i] = b;
        }
        var gp = panel.gameObject.AddComponent<GorunumPaneli>();
        Ata(gp, "kartlar", kartlar); Ata(gp, "menu", menu);
        Ata(gp, "secili", new Color(1, 0.9f, 0.55f)); Ata(gp, "normal", Buz); Ata(gp, "kapali", new Color(0.78f, 0.84f, 0.88f));
        return panel;
    }

    // =============== Bölüm seçimi ===============

    public static void BolumSecimSahnesi()
    {
        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        MenuArkaPlani(21, new Color(0.13f, 0.48f, 0.7f), new Color(0.24f, 0.56f, 0.75f), new Color(0.14f, 0.43f, 0.63f),
            "3 3 2 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 2 2 3 3", "dirt");
        OlaySistemi();
        var tuval = Tuval("Arayuz", 0).transform;
        var bs = tuval.gameObject.AddComponent<BolumSecim>();

        YuvarlakDugme(tuval, "Geri", "yellow", Ik("b_left"), SolUst, new Vector2(50, -44), 116, bs.Geri);
        Yazi(tuval, "Baslik", "MAVİ ROTA", 100, Sari, Ust, new Vector2(0, -26), new Vector2(900, 120), TextAlignmentOptions.Center, true, true);
        var rota = Yazi(tuval, "RotaSkoru", "", 38, Color.white, Ust, new Vector2(0, -138), new Vector2(900, 54), TextAlignmentOptions.Center, true, true);
        var yk = Panelcik(tuval, "YildizSayaci", SagUst, new Vector2(-50, -44), new Vector2(250, 110));
        Resim(yk.transform, "Yildiz", S("Arayuz/yildiz_dolu"), Sol, new Vector2(24, 2), new Vector2(72, 72));
        var ty = Yazi(yk.transform, "Sayi", "0 / 9", 44, Lacivert, Sol, new Vector2(106, 2), new Vector2(130, 60), TextAlignmentOptions.Left);

        // Duraklar arasındaki kabarcık yolu
        Vector2[] yer = { new Vector2(-590, -90), new Vector2(0, -30), new Vector2(590, -90) };
        for (int a = 0; a < 2; a++)
            for (int i = 0; i < 4; i++)
            {
                float t = (i + 0.5f) / 4;
                Vector2 p = Vector2.Lerp(yer[a] + new Vector2(225, 0), yer[a + 1] - new Vector2(225, 0), t);
                Resim(tuval, "Yol", S("Cevre/bubble_c"), Orta, p + new Vector2(0, i % 2 == 0 ? 10 : -10), new Vector2(90, 90), new Color(1, 1, 1, 0.9f));
            }

        var duraklar = new Object[3];
        for (int i = 0; i < 3; i++)
        {
            var b = Veri.bolumler[i];
            var k = Resim(tuval, "Durak" + (i + 1), S("Arayuz/panel"), Orta, yer[i], new Vector2(450, 640));
            var d = DugmeYap(k, null);
            var serit = Resim(k.transform, "Serit", S("Arayuz/dugme_blue"), Ust, new Vector2(0, 40), new Vector2(300, 84));
            var st = Yazi(serit.transform, "Yazi", b.altBaslik, 40, Color.white, Orta, Vector2.zero, Vector2.zero); Kapla(st.rectTransform); st.rectTransform.offsetMin = new Vector2(0, 8);
            var daire = Resim(k.transform, "Daire", S("Arayuz/yuvarlak_beyaz"), Ust, new Vector2(0, -66), new Vector2(230, 230), Color.Lerp(b.renk, Color.white, 0.45f));
            Resim(k.transform, "Simge", b.simge, Ust, new Vector2(0, -98), new Vector2(166, 166));
            Yazi(k.transform, "Ad", b.ad, 58, Lacivert, Ust, new Vector2(0, -300), new Vector2(420, 70));
            Yazi(k.transform, "ZorlukYazi", "Zorluk", 28, Gri, Ust, new Vector2(-105, -374), new Vector2(130, 40), TextAlignmentOptions.Right, false);
            for (int z = 0; z < 5; z++)
                Resim(k.transform, "Damla", Ik("damla"), Ust, new Vector2(-18 + z * 36, -376), new Vector2(34, 34), z < b.zorluk ? Color.white : new Color(0.6f, 0.7f, 0.75f, 0.35f));
            var yl = Kutu(k.transform, "Yildizlar", Ust, new Vector2(0, -424), new Vector2(330, 100));
            for (int y = 0; y < 3; y++) Resim(yl, "Y" + y, S("Arayuz/yildiz_bos"), Orta, new Vector2((y - 1) * 104, 0), new Vector2(92, 92));
            Yazi(k.transform, "Rekor", "", 32, Mavi, Alt, new Vector2(0, 44), new Vector2(420, 48));
            Resim(k.transform, "Kilit", Ik("kilit"), Ust, new Vector2(0, -110), new Vector2(140, 140));
            duraklar[i] = d;
        }
        Ata(bs, "duraklar", duraklar); Ata(bs, "doluYildiz", S("Arayuz/yildiz_dolu")); Ata(bs, "bosYildiz", S("Arayuz/yildiz_bos"));
        Ata(bs, "toplamYildiz", ty); Ata(bs, "rotaSkoru", rota);
        EditorSceneManager.SaveScene(sahne, "Assets/Scenes/BolumSecim.unity");
    }

    // =============== Akvaryum ===============

    public static void AkvaryumSahnesi()
    {
        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        MenuArkaPlani(33, new Color(0.1f, 0.55f, 0.72f), new Color(0.2f, 0.63f, 0.76f), new Color(0.12f, 0.49f, 0.64f),
            "2 3 3 2 2 2 2 3 3 2 2 2 2 2 2 3 2 2 2 2 2 2 2 2", "sand");
        OlaySistemi();
        var tuval = Tuval("Arayuz", 0).transform;
        var ae = tuval.gameObject.AddComponent<AkvaryumEkrani>();

        YuvarlakDugme(tuval, "Geri", "yellow", Ik("b_left"), SolUst, new Vector2(50, -44), 116, ae.Geri);
        Yazi(tuval, "Baslik", "AKVARYUMUM", 92, Sari, SolUst, new Vector2(200, -36), new Vector2(800, 120), TextAlignmentOptions.Left, true, true);
        var il = Yazi(tuval, "Ilerleme", "", 40, Color.white, SolUst, new Vector2(206, -140), new Vector2(400, 54), TextAlignmentOptions.Left, true, true);

        // Bilgi kartı
        var k = Panelcik(tuval, "BilgiKarti", SagUst, new Vector2(-50, -44), new Vector2(520, 790)).transform;
        Resim(k, "Logo", S("Logo/istanbul_akvaryum_yatay"), Ust, new Vector2(0, -24), new Vector2(340, 110));
        Resim(k, "Daire", S("Arayuz/yuvarlak_beyaz"), Ust, new Vector2(0, -140), new Vector2(220, 220), new Color(0.7f, 0.9f, 0.96f));
        var bg = Resim(k, "Gorsel", Veri.turler[0].gorsel, Ust, new Vector2(0, -168), new Vector2(164, 164));
        var ba = Yazi(k, "Ad", "", 46, Lacivert, Ust, new Vector2(0, -366), new Vector2(480, 60)); ba.enableAutoSizing = true; ba.fontSizeMin = 28; ba.fontSizeMax = 46;
        var de = Yazi(k, "Deniz", "", 32, Mavi, Ust, new Vector2(0, -422), new Vector2(480, 44));
        var bi = Yazi(k, "Bilgi", "", 31, Lacivert, Ust, new Vector2(0, -474), new Vector2(450, 150), TextAlignmentOptions.Top, false);
        var sa = Yazi(k, "Sayi", "", 30, Gri, Ust, new Vector2(0, -626), new Vector2(450, 42));
        Dugme(k, "Site", "green", "Gerçeğini Gör", 36, Alt, new Vector2(0, 28), new Vector2(400, 96), ae.SiteyiAc, Ik("b_share"));

        // Tür şeridi
        var serit = Panelcik(tuval, "TurSeridi", Alt, new Vector2(0, 26), new Vector2(1500, 178));
        var kartlar = new Object[9];
        for (int i = 0; i < 9; i++)
        {
            var c = Resim(serit.transform, "Tur" + i, S("Arayuz/kare_beyaz"), Orta, new Vector2((i - 4) * 160, 2), new Vector2(146, 138), Buz);
            kartlar[i] = DugmeYap(c, null);
            Resim(c.transform, "Gorsel", Veri.turler[i].gorsel, Orta, Vector2.zero, new Vector2(112, 112));
        }
        Ata(ae, "kartlar", kartlar); Ata(ae, "baslik", ba); Ata(ae, "deniz", de); Ata(ae, "bilgi", bi); Ata(ae, "sayi", sa); Ata(ae, "ilerleme", il); Ata(ae, "buyukGorsel", bg);
        Ata(ae, "balikPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(P + "VitrinBaligi.prefab").GetComponent<VitrinBaligi>());
        Ata(ae, "havuz", new Rect(3.2f, 3.2f, 13, 5));
        EditorSceneManager.SaveScene(sahne, "Assets/Scenes/Akvaryum.unity");
    }

    // =============== Oyun içi ===============

    public static OyunArayuz OyunArayuzuKur(Transform istasyon)
    {
        OlaySistemi();
        var tuval = Tuval("Arayuz", 0).transform;
        var oa = tuval.gameObject.AddComponent<OyunArayuz>();
        Ata(oa, "istasyon", istasyon);

        var vurulma = Resim(tuval, "Vurulma", S("Arayuz/dolgu_duz"), Orta, Vector2.zero, Vector2.zero, new Color(1, 0.25f, 0.3f, 0), false);
        vurulma.type = Image.Type.Simple; Kapla(vurulma.rectTransform);

        // Göstergeler
        var g = Kutu(tuval, "Gostergeler", Orta, Vector2.zero, Vector2.zero); Kapla(g);
        var cg = g.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; cg.interactable = cg.blocksRaycasts = false;

        OkYap(g, oa, "istasyonOku", Ik("can_simidi"));
        OkYap(g, oa, "balikOku", S("Baliklar/fish_blue_outline"));

        var sol = Panelcik(g, "EnerjiKarti", SolUst, new Vector2(36, -32), new Vector2(520, 150)).transform;
        Resim(sol, "Ikon", S("Efekt/kabarciklar"), SolUst, new Vector2(22, -14), new Vector2(60, 60));
        var enerji = Cubuk(sol, "Enerji", SolUst, new Vector2(94, -22), new Vector2(402, 44), Color.green);
        Resim(sol, "PuanIkon", Ik("yildiz"), SolUst, new Vector2(24, -78), new Vector2(54, 54));
        var puan = Yazi(sol, "Puan", "0", 46, Lacivert, SolUst, new Vector2(94, -72), new Vector2(380, 62), TextAlignmentOptions.Left);

        var orta = Panelcik(g, "HedefKarti", Ust, new Vector2(0, -32), new Vector2(560, 104)).transform;
        Resim(orta, "BalikIkon", Ik("can_simidi"), Sol, new Vector2(26, 2), new Vector2(60, 60));
        var balik = Yazi(orta, "Balik", "0 / 5", 42, Lacivert, Sol, new Vector2(98, 2), new Vector2(210, 60), TextAlignmentOptions.Left);
        Resim(orta, "CopIkon", Ik("geri_donusum"), Sol, new Vector2(322, 2), new Vector2(60, 60));
        var cop = Yazi(orta, "Temizlik", "%0", 42, Lacivert, Sol, new Vector2(394, 2), new Vector2(150, 60), TextAlignmentOptions.Left);
        var suru = Yazi(g, "Suru", "", 40, Color.white, Ust, new Vector2(0, -142), new Vector2(600, 54), TextAlignmentOptions.Center, true, true);

        YuvarlakDugme(g, "Duraklat", "yellow", Ik("b_pause"), SagUst, new Vector2(-40, -32), 112, oa.Duraklat);
        var bitir = Dugme(g, "Bitir", "green", "Yola Devam (Enter)", 36, SagUst, new Vector2(-174, -38), new Vector2(440, 96), oa.Bitir);
        bitir.gameObject.SetActive(false);

        // Konuşma balonu
        var ko = Panelcik(g, "Konusma", Alt, new Vector2(0, -200), new Vector2(1180, 150));
        ko.raycastTarget = false;
        var kd = Resim(ko.transform, "Daire", S("Arayuz/yuvarlak_blue"), Sol, new Vector2(20, 2), new Vector2(118, 118));
        Resim(kd.transform, "Dede", S("Canlilar/kaplumbaga"), Orta, new Vector2(0, 2), new Vector2(84, 84));
        var km = Yazi(ko.transform, "Metin", "", 33, Lacivert, Sol, new Vector2(160, 2), new Vector2(990, 120), TextAlignmentOptions.Left, false);
        ko.gameObject.SetActive(false);

        // Hikâye
        var (hp, hg) = Pencere(tuval, "HikayePaneli", "", new Vector2(1240, 560), false);
        var hb = hg.Find("BaslikSeridi/Baslik").GetComponent<TMP_Text>();
        Resim(hg, "Logo", S("Logo/istanbul_akvaryum_yatay"), SagAlt, new Vector2(-40, 36), new Vector2(270, 100));
        var hd = Resim(hg, "Daire", S("Arayuz/yuvarlak_beyaz"), Sol, new Vector2(50, 40), new Vector2(270, 270), new Color(0.7f, 0.9f, 0.96f));
        Resim(hd.transform, "Kaptan", S("Baliklar/fish_orange_outline"), Orta, new Vector2(-18, 26), new Vector2(190, 190));
        Resim(hd.transform, "Dede", S("Canlilar/kaplumbaga"), Orta, new Vector2(54, -62), new Vector2(126, 126));
        var hm = Yazi(hg, "Metin", "", 37, Lacivert, SolUst, new Vector2(360, -90), new Vector2(820, 300), TextAlignmentOptions.TopLeft, false);
        var hs = Yazi(hg, "Sayfa", "1 / 3", 28, Gri, Alt, new Vector2(0, 160), new Vector2(200, 40));
        Dugme(hg, "Ileri", "green", "Devam", 42, Alt, new Vector2(0, 40), new Vector2(330, 108), oa.HikayeIlerlet);
        Dugme(hg, "Gec", "grey", "Geç", 34, SolAlt, new Vector2(60, 44), new Vector2(200, 96), oa.HikayeyiGec);

        // Soru
        var (sp, sg) = Pencere(tuval, "SoruPaneli", "Akvaryum Sorusu", new Vector2(1160, 830), false);
        var sm = Yazi(sg, "Soru", "", 42, Lacivert, Ust, new Vector2(0, -90), new Vector2(1040, 120));
        var secenek = new Object[3];
        for (int i = 0; i < 3; i++)
        {
            var s = Resim(sg, "Secenek" + i, S("Arayuz/panel"), Ust, new Vector2(0, -230 - i * 112), new Vector2(860, 102));
            secenek[i] = DugmeYap(s, null);
            var c = ((Button)secenek[i]).colors; c.disabledColor = Color.white; ((Button)secenek[i]).colors = c;
            var t = Yazi(s.transform, "Yazi", "", 36, Lacivert, Orta, Vector2.zero, Vector2.zero); Kapla(t.rectTransform); t.rectTransform.offsetMin = new Vector2(20, 6);
        }
        var sa = Yazi(sg, "Aciklama", "", 31, Gri, Alt, new Vector2(0, 150), new Vector2(1040, 90), TextAlignmentOptions.Center, false);
        var sd = Dugme(sg, "Devam", "green", "Devam", 42, Alt, new Vector2(0, 30), new Vector2(330, 104), oa.SoruDevam);

        // Duraklatma
        var (dp, dg) = Pencere(tuval, "DuraklatPaneli", "Duraklatıldı", new Vector2(780, 840), false);
        Resim(dg, "Logo", S("Logo/istanbul_akvaryum_yatay"), Ust, new Vector2(0, -56), new Vector2(330, 100));
        SesSatirlari(dg, -176);
        Dugme(dg, "Devam", "green", "Devam Et", 46, Alt, new Vector2(0, 268), new Vector2(560, 112), oa.DevamEt, Ik("b_right"));
        Dugme(dg, "Tekrar", "blue", "Yeniden Başla", 40, Alt, new Vector2(0, 152), new Vector2(560, 104), oa.Tekrar, Ik("b_return"));
        Dugme(dg, "Duraklar", "blue", "Duraklar", 36, Alt, new Vector2(-145, 40), new Vector2(270, 100), oa.BolumSec);
        Dugme(dg, "Menu", "blue", "Ana Menü", 36, Alt, new Vector2(145, 40), new Vector2(270, 100), oa.Menu);

        // Kaybetme
        var (kp, kg) = Pencere(tuval, "KaybetmePaneli", "Enerjin Bitti", new Vector2(860, 620), false);
        Resim(kg, "Logo", S("Logo/istanbul_akvaryum_yatay"), Ust, new Vector2(0, -56), new Vector2(330, 100));
        Resim(kg, "Kaptan", S("Baliklar/fish_orange_outline"), Ust, new Vector2(0, -146), new Vector2(150, 150)).transform.localRotation = Quaternion.Euler(0, 0, -20);
        var ky = Yazi(kg, "Metin", "", 34, Lacivert, Ust, new Vector2(0, -304), new Vector2(760, 130), TextAlignmentOptions.Center, false);
        Dugme(kg, "Tekrar", "green", "Tekrar Dene", 42, Alt, new Vector2(-180, 40), new Vector2(340, 108), oa.Tekrar);
        Dugme(kg, "Duraklar", "blue", "Duraklar", 42, Alt, new Vector2(180, 40), new Vector2(340, 108), oa.BolumSec);

        // Sonuç
        var (rp, rg) = Pencere(tuval, "SonucPaneli", "", new Vector2(1180, 900), false);
        var rb = rg.Find("BaslikSeridi/Baslik").GetComponent<TMP_Text>();
        Resim(rg, "Logo", S("Logo/istanbul_akvaryum_yatay"), Ust, new Vector2(0, -50), new Vector2(340, 110));
        var yildiz = new Object[3]; var kosul = new Object[3];
        for (int i = 0; i < 3; i++)
        {
            yildiz[i] = Resim(rg, "Yildiz" + i, S("Arayuz/yildiz_bos"), Ust, new Vector2((i - 1) * 280, -164), new Vector2(150, 150));
            kosul[i] = Yazi(rg, "Kosul" + i, "", 27, Gri, Ust, new Vector2((i - 1) * 280, -316), new Vector2(270, 76), TextAlignmentOptions.Top, false);
        }
        var dk = Resim(rg, "Dokum", S("Arayuz/kare_beyaz"), Ust, new Vector2(-200, -404), new Vector2(640, 300), Buz).transform;
        var d1 = Yazi(dk, "Adlar", "", 33, Lacivert, Sol, new Vector2(36, 0), new Vector2(380, 270), TextAlignmentOptions.Left, false);
        var d2 = Yazi(dk, "Puanlar", "", 33, Lacivert, Sag, new Vector2(-36, 0), new Vector2(200, 270), TextAlignmentOptions.Right);
        Yazi(rg, "ToplamYazi", "Toplam", 38, Gri, Ust, new Vector2(350, -430), new Vector2(380, 50));
        var tp = Yazi(rg, "Toplam", "0", 92, Mavi, Ust, new Vector2(350, -480), new Vector2(400, 110));
        var rk = Yazi(rg, "Rekor", "", 36, new Color(0.9f, 0.4f, 0.1f), Ust, new Vector2(350, -594), new Vector2(400, 50));
        Dugme(rg, "Duraklar", "blue", "Duraklar", 40, SolAlt, new Vector2(60, 40), new Vector2(300, 108), oa.BolumSec);
        Dugme(rg, "Tekrar", "blue", "Tekrar", 40, Alt, new Vector2(-60, 40), new Vector2(260, 108), oa.Tekrar);
        var sonraki = Dugme(rg, "Sonraki", "green", "Sonraki Durak", 40, SagAlt, new Vector2(-60, 40), new Vector2(390, 108), oa.Sonraki);

        Ata(oa, "gostergeler", cg); Ata(oa, "enerjiDolgu", enerji); Ata(oa, "puan", puan); Ata(oa, "balik", balik); Ata(oa, "temizlik", cop); Ata(oa, "suru", suru);
        var gr = new Gradient();
        gr.SetKeys(new[] { new GradientColorKey(new Color(1, 0.35f, 0.35f), 0.15f), new GradientColorKey(new Color(1, 0.8f, 0.3f), 0.45f), new GradientColorKey(new Color(0.35f, 0.88f, 0.6f), 0.75f) },
            new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
        Ata(oa, "enerjiRengi", gr);
        Ata(oa, "bitirDugmesi", bitir.gameObject); Ata(oa, "vurulmaParlamasi", vurulma);
        Ata(oa, "konusma", ko.rectTransform); Ata(oa, "konusmaMetni", km);
        Ata(oa, "hikayePaneli", hp); Ata(oa, "hikayeBaslik", hb); Ata(oa, "hikayeMetni", hm); Ata(oa, "hikayeSayfa", hs);
        Ata(oa, "soruPaneli", sp); Ata(oa, "soruMetni", sm); Ata(oa, "soruAciklama", sa); Ata(oa, "secenekler", secenek); Ata(oa, "soruDevam", sd.gameObject);
        Ata(oa, "secenekNormal", Buz); Ata(oa, "secenekDogru", new Color(0.6f, 0.95f, 0.65f)); Ata(oa, "secenekYanlis", new Color(1, 0.65f, 0.62f));
        Ata(oa, "duraklatPaneli", dp); Ata(oa, "kaybetmePaneli", kp); Ata(oa, "kaybetmeMetni", ky);
        Ata(oa, "sonucPaneli", rp); Ata(oa, "sonucBaslik", rb); Ata(oa, "dokum", d1); Ata(oa, "dokumPuan", d2); Ata(oa, "toplam", tp); Ata(oa, "rekor", rk);
        Ata(oa, "yildizlar", yildiz); Ata(oa, "yildizKosullari", kosul); Ata(oa, "doluYildiz", S("Arayuz/yildiz_dolu")); Ata(oa, "bosYildiz", S("Arayuz/yildiz_bos"));
        Ata(oa, "sonrakiDugme", sonraki); Ata(oa, "sonrakiYazi", sonraki.GetComponentInChildren<TMP_Text>());
        return oa;
    }

    static void OkYap(Transform g, OyunArayuz oa, string alan, Sprite ikon)
    {
        var ok = Kutu(g, alan, Orta, Vector2.zero, new Vector2(84, 84));
        var don = Kutu(ok, "Don", Orta, Vector2.zero, Vector2.zero);
        Resim(don, "Ok", S("Arayuz/ok"), Orta, new Vector2(62, 0), new Vector2(54, 54));
        var d = Resim(ok, "Daire", S("Arayuz/yuvarlak_beyaz"), Orta, Vector2.zero, new Vector2(84, 84));
        Resim(d.transform, "Ikon", ikon, Orta, Vector2.zero, new Vector2(58, 58));
        ok.gameObject.SetActive(false);
        Ata(oa, alan, ok);
    }

    // =============== Hepsi ===============

    [MenuItem("Suru Kaptani/Her Seyi Yeniden Kur")]
    public static void HerSeyiKur()
    {
        KurucuVeri.Veri();
        KurucuPrefab.Hepsi();
        SistemPrefabi();
        KurucuBolum.Hepsi();
        BolumSecimSahnesi();
        AkvaryumSahnesi();
        AnaMenuSahnesi();
        var sahneler = new[] { "AnaMenu", "BolumSecim", "Bolum1", "Bolum2", "Bolum3", "Akvaryum" };
        EditorBuildSettings.scenes = System.Array.ConvertAll(sahneler, a => new EditorBuildSettingsScene("Assets/Scenes/" + a + ".unity", true));
        AssetDatabase.SaveAssets();
    }
}
