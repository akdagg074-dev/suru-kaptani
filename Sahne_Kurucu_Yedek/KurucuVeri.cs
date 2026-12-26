using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// Import ayarları, fontlar ve OyunVerisi.
public static class KurucuVeri
{
    public const string G = "Assets/Gorseller/";
    public static Sprite S(string yol)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(G + yol + ".png");
        if (!s) Debug.LogError("Sprite yok: " + yol);
        return s;
    }
    public static AudioClip Klip(string yol)
    {
        var k = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/" + yol);
        if (!k) Debug.LogError("Ses yok: " + yol);
        return k;
    }
    public static TMP_FontAsset Kalin => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fontlar/Baloo2 Kalin.asset");
    public static TMP_FontAsset YariKalin => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fontlar/Baloo2 Orta.asset");

    public static void ImportAyarlari()
    {
        AssetDatabase.StartAssetEditing();
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Gorseller" }))
        {
            string yol = AssetDatabase.GUIDToAssetPath(guid);
            var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.mipmapEnabled = yol.Contains("/Cop/") || yol.Contains("/Canlilar/") || yol.Contains("/Ikonlar/") || yol.Contains("/Baliklar/");
            imp.alphaIsTransparency = true;
            imp.filterMode = FilterMode.Bilinear;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            bool twemoji = yol.Contains("/Cop/") || yol.Contains("/Canlilar/") || yol.Contains("girdap") || yol.Contains("kabarciklar");
            imp.spritePixelsPerUnit = yol.Contains("/Efekt/") && !twemoji ? 512 : twemoji ? 256 : 128;
            if (yol.Contains("/Arayuz/") || yol.Contains("/Logo/")) { imp.spritePixelsPerUnit = 100; imp.textureCompression = TextureImporterCompression.Uncompressed; }

            var ayar = new TextureImporterSettings();
            imp.ReadTextureSettings(ayar);
            ayar.spriteMeshType = SpriteMeshType.FullRect;
            ayar.spriteAlignment = (int)SpriteAlignment.Center;
            string ad = Path.GetFileNameWithoutExtension(yol);
            // Yosun ve kayalar kökten sallansın diye alttan hizalı
            if (ad.StartsWith("seaweed") || ad.StartsWith("rock") || ad.StartsWith("background_seaweed") || ad.StartsWith("background_rock") || ad == "mercan")
                ayar.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            Vector4 k = Vector4.zero;
            if (ad.StartsWith("dugme_")) k = new Vector4(28, 32, 28, 24);
            else if (ad == "panel") k = new Vector4(28, 32, 28, 28);
            else if (ad == "panel_yatay") k = new Vector4(28, 32, 28, 28);
            else if (ad == "girdi" || ad == "dolgu_blue" || ad == "kare_beyaz") k = new Vector4(24, 24, 24, 24);
            ayar.spriteBorder = k;
            imp.SetTextureSettings(ayar);
            EditorUtility.SetDirty(imp);
            imp.SaveAndReimport();
        }
        foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Sesler" }))
        {
            string yol = AssetDatabase.GUIDToAssetPath(guid);
            var imp = (AudioImporter)AssetImporter.GetAtPath(yol);
            var a = imp.defaultSampleSettings;
            bool muzik = yol.Contains("/Muzik/");
            a.loadType = muzik ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            a.compressionFormat = AudioCompressionFormat.Vorbis;
            a.quality = muzik ? 0.5f : 0.8f;
            imp.defaultSampleSettings = a;
            imp.loadInBackground = muzik;
            imp.SaveAndReimport();
        }
        AssetDatabase.StopAssetEditing();
        AssetDatabase.Refresh();
    }

    public static void Fontlar()
    {
        FontYap("Baloo2-ExtraBold", "Baloo2 Kalin");
        FontYap("Baloo2-SemiBold", "Baloo2 Orta");
        AssetDatabase.SaveAssets();
    }

    static void FontYap(string ttf, string ad)
    {
        string yol = "Assets/Fontlar/" + ad + ".asset";
        AssetDatabase.DeleteAsset(yol);
        var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fontlar/" + ttf + ".ttf");
        var fa = TMP_FontAsset.CreateFontAsset(font, 64, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic);
        fa.name = ad;
        string harfler = "ABCÇDEFGĞHIİJKLMNOÖPQRSŞTUÜVWXYZabcçdefgğhıijklmnoöpqrsştuüvwxyzâîûÂÎÛ0123456789 .,:;!?'\"()[]{}<>/\\|-_+*=%&#@•–—…’‘“”°₺";
        fa.TryAddCharacters(harfler, out string eksik);
        if (!string.IsNullOrEmpty(eksik)) Debug.LogWarning(ad + " eksik: " + eksik);
        AssetDatabase.CreateAsset(fa, yol);
        fa.material.name = ad + " Material";
        AssetDatabase.AddObjectToAsset(fa.material, fa);
        foreach (var t in fa.atlasTextures) { t.name = ad + " Atlas"; AssetDatabase.AddObjectToAsset(t, fa); }
        EditorUtility.SetDirty(fa);
    }

    static Soru Sr(string m, string a, string b, string c, int d, string ac) =>
        new Soru { metin = m, secenekler = new[] { a, b, c }, dogru = d, aciklama = ac };

    public static OyunVerisi Veri()
    {
        Directory.CreateDirectory("Assets/Resources");
        const string yol = "Assets/Resources/OyunVerisi.asset";
        var v = AssetDatabase.LoadAssetAtPath<OyunVerisi>(yol);
        if (!v) { v = ScriptableObject.CreateInstance<OyunVerisi>(); AssetDatabase.CreateAsset(v, yol); }

        v.turler = new[]
        {
            Tur("Hamsi", "Karadeniz", "Karadeniz'in simgesidir. Büyük sürüler halinde yüzer ve planktonla beslenir.", "Baliklar/fish_blue_outline"),
            Tur("Yılan Balığı", "Karadeniz", "Üremek için Avrupa kıyılarından Sargasso Denizi'ne kadar binlerce kilometre yüzer.", "Baliklar/fish_grey_outline"),
            Tur("Barbun", "Karadeniz", "Çenesindeki iki bıyıkla kumu yoklayıp yiyecek arar.", "Baliklar/fish_pink_outline"),
            Tur("Lapin", "Marmara", "Kayalık ve yosunlu kıyılarda yaşar. Yuvayı erkek balık yapar ve korur.", "Baliklar/fish_green_outline"),
            Tur("Mercan Balığı", "Marmara", "Güçlü dişleriyle kabuklu canlıları kırıp yiyebilir.", "Baliklar/fish_red_outline"),
            Tur("Ahtapot", "Marmara", "Üç kalbi vardır ve kanı mavidir. Tehlikede mürekkep püskürtür.", "Canlilar/ahtapot"),
            Tur("Balon Balığı", "Pasifik", "Korkunca su yutarak kendini top gibi şişirir.", "Baliklar/fish_brown_outline"),
            Tur("Kelebek Balığı", "Pasifik", "Mercan resiflerinde yaşar. Resif zarar görürse yuvasız kalır.", "Canlilar/kelebek_baligi", true),
            Tur("Deniz Kaplumbağası", "Pasifik", "Suda yüzen naylon poşeti denizanası sanıp yutabilir.", "Canlilar/kaplumbaga"),
        };

        v.gorunumler = new[] { "orange", "pink", "blue", "green", "red" }.Select(r => S("Baliklar/fish_" + r + "_outline")).ToArray();
        v.rutbeler = new[]
        {
            new RutbeBilgisi { ad = "Acemi Yüzgeç", puan = 0 },
            new RutbeBilgisi { ad = "Kıyı Kaptanı", puan = 2500 },
            new RutbeBilgisi { ad = "Boğaz Kaptanı", puan = 7000 },
            new RutbeBilgisi { ad = "Okyanus Kaptanı", puan = 14000 },
            new RutbeBilgisi { ad = "Deniz Efsanesi", puan = 25000 },
        };

        v.rozetler = new[]
        {
            Rz("ilk_kurtaris", "İlk Kurtarış", "İlk balığını istasyona ulaştır", "Ikonlar/can_simidi"),
            Rz("kalabalik_suru", "Kalabalık Sürü", "Tek seferde 6 balık teslim et", "Ikonlar/madalya"),
            Rz("temiz_deniz", "Temiz Deniz", "Bir bölümde bütün çöpleri topla", "Ikonlar/geri_donusum"),
            Rz("dokunulmaz", "Dokunulmaz", "Bir bölümü hiç çarpmadan bitir", "Ikonlar/kalkan"),
            Rz("cop_avcisi", "Çöp Avcısı", "Toplam 100 çöp topla", "Ikonlar/hedef"),
            Rz("su_bilgesi", "Su Bilgesi", "Toplam 5 soruyu doğru cevapla", "Ikonlar/beyin"),
            Rz("mavi_rota", "Mavi Rota", "Üç durağı da tamamla", "Ikonlar/dunya"),
            Rz("seri", "Sadık Dost", "3 gün üst üste günlük görev bitir", "Ikonlar/ates"),
        };

        v.gorevler = new[]
        {
            new GorevBilgisi { tur = GorevTuru.CopTopla, metin = "25 çöp topla", hedef = 25 },
            new GorevBilgisi { tur = GorevTuru.BalikTeslim, metin = "10 balığı istasyona ulaştır", hedef = 10 },
            new GorevBilgisi { tur = GorevTuru.TopluTeslim, metin = "Tek seferde 5 balık teslim et", hedef = 5 },
            new GorevBilgisi { tur = GorevTuru.UcYildiz, metin = "Bir durağı 3 yıldızla bitir", hedef = 1 },
            new GorevBilgisi { tur = GorevTuru.DogruCevap, metin = "2 bilgi sorusunu doğru cevapla", hedef = 2 },
        };

        v.baslangicSkorlari = new[]
        {
            new RakipSkor { ad = "Yunus Reis", puan = 12500 },
            new RakipSkor { ad = "Mercan", puan = 9000 },
            new RakipSkor { ad = "Yengeç Yakup", puan = 6500 },
            new RakipSkor { ad = "Midye", puan = 4000 },
            new RakipSkor { ad = "Minik Karides", puan = 2000 },
        };

        v.yuklemeIpuclari = new[]
        {
            "Sürün ne kadar kalabalıksa teslimde o kadar çok puan kazanırsın.",
            "Denizanası sürünün ortasına değerse arkadaki balıklar kaçar.",
            "Art arda topladığın çöpler daha çok puan verir.",
            "Soluduğumuz oksijenin yaklaşık yarısı denizlerden gelir.",
            "Çöpünü geri dönüşüme atmak bir deniz canlısını kurtarabilir.",
            "Denizanalarının beyni ve kalbi yoktur.",
        };

        v.bitisHikayesi = new[]
        {
            "Pasifik'in son balığı da istasyona ulaştı. Suyun altında koca bir sürü ay ışığında parlıyor.",
            "<b>Dede Kaplumbağa:</b> Bir zamanlar seni de bu ekip iyileştirmişti Kaptan. Bugün sen yüzlercesine umut oldun.",
            "Denizler bize emanet. Kurtardığın dostları akvaryumunda ziyaret et, hikâyelerini öğren ve başkalarına da anlat!",
        };

        v.bolumler = new[]
        {
            new BolumBilgisi
            {
                ad = "Karadeniz", altBaslik = "1. Durak", sahne = "Bolum1", simge = S("Baliklar/fish_blue"),
                renk = new Color(0.16f, 0.5f, 0.72f), muzik = Klip("Muzik/underwater_theme.mp3"), muzikHizi = 1f,
                hedefBalik = 5, enerjiAzalmasi = 1f, zorluk = 1, yeniOge = "Denizanalarına dikkat et!",
                hikaye = new[]
                {
                    "Bir yıl önce küçük bir balık, ağlara dolanmış halde bulundu. İstanbul Akvaryum ekibi onu iyileştirip denize geri bıraktı. Adını da <b>Kaptan</b> koydular.",
                    "Dün gece büyük bir fırtına kıyıdaki bütün çöpleri denize taşıdı. Balıklar yollarını kaybetti, sürüler dağıldı.",
                    "<b>Dede Kaplumbağa:</b> Kaptan, ekip üç denize birer tedavi istasyonu kurdu. Yolu bilen tek kişi sensin. Arkadaşlarını topla ve onları istasyona götür!",
                },
                ilkBalikSozu = "Harika! Şimdi sürüyü istasyona götür. Kalabalık sürü çok puan demek ama korumak da zorlaşır.",
                hedefSozu = "Hedefe ulaştın! <b>Enter</b> ile yola devam edebilir ya da kalıp denizi tamamen temizleyebilirsin.",
                sorular = new[]
                {
                    Sr("Karadeniz'de canlıların çoğu neden üst katmanda yaşar?", "Derinde oksijen yoktur", "Derinde su çok sıcaktır", "Derinde balina vardır", 0, "Karadeniz'in derin sularında oksijen bulunmaz, zehirli hidrojen sülfür vardır."),
                    Sr("Denizanasında aşağıdakilerden hangisi vardır?", "Beyin", "Kalp", "Dokunaç", 2, "Denizanalarının beyni ve kalbi yoktur ama dokunaçları vardır."),
                    Sr("Plajda çöpünü atacak kutu bulamadın. Ne yaparsın?", "Kuma gömerim", "Yanımda götürürüm", "Denize bırakırım", 1, "Kuma gömülen çöp de rüzgâr ve dalgayla denize karışır."),
                },
            },
            new BolumBilgisi
            {
                ad = "Marmara", altBaslik = "2. Durak", sahne = "Bolum2", simge = S("Baliklar/fish_green"),
                renk = new Color(0.1f, 0.5f, 0.55f), muzik = Klip("Muzik/aquaria.mp3"), muzikHizi = 1f,
                hedefBalik = 7, enerjiAzalmasi = 1.15f, zorluk = 3, yeniOge = "Müsilajı ve lastikleri atılımla dağıt!",
                hikaye = new[]
                {
                    "Kaptan, Karadeniz'in soğuk sularından Boğaz'ın akıntısına kapılıp Marmara'ya ulaştı. Ama burada su bulanıktı.",
                    "<b>Dede Kaplumbağa:</b> Bu beyaz örtüye <b>müsilaj</b> derler, yani deniz salyası. Kirlilik ve ısınan su onu büyütüyor. İçinde yüzmek seni yorar.",
                    "<b>Dede Kaplumbağa:</b> Hızla içinden geçersen dağılır. Bazı dostların da lastiklere sıkışmış, onları da <b>atılımla</b> kurtarabilirsin!",
                },
                ilkBalikSozu = "Boğaz akıntısı seni sürükleyebilir. Akıntıyı arkana alırsan çok hızlı yüzersin!",
                hedefSozu = "Hedef tamam, Marmara nefes alıyor! <b>Enter</b> ile Pasifik'e geçebilir ya da temizliğe devam edebilirsin.",
                sorular = new[]
                {
                    Sr("Müsilajın (deniz salyası) artmasına ne sebep olur?", "Çok balık olması", "Kirlilik ve ısınan su", "Gemi sesleri", 1, "Kirlilik, durgun su ve sıcaklık artışı birleşince müsilaj çoğalır."),
                    Sr("Ahtapotun kaç kalbi vardır?", "Bir", "İki", "Üç", 2, "Ahtapotun üç kalbi vardır ve kanı mavidir."),
                    Sr("Marmara'yı temiz tutmak için evde ne yapabiliriz?", "Atık yağı lavaboya dökmeyiz", "Musluğu açık bırakırız", "Daha çok deterjan kullanırız", 0, "Lavaboya dökülen yağ suyu kirletir. Atık yağlar toplama noktasına götürülmelidir."),
                },
            },
            new BolumBilgisi
            {
                ad = "Pasifik", altBaslik = "3. Durak", sahne = "Bolum3", simge = S("Canlilar/kelebek_baligi"),
                renk = new Color(0.1f, 0.28f, 0.58f), muzik = Klip("Muzik/aquaria.mp3"), muzikHizi = 1.15f,
                hedefBalik = 9, enerjiAzalmasi = 1.3f, zorluk = 5, yeniOge = "Köpekbalığına ve çöp girdabına dikkat et!",
                hikaye = new[]
                {
                    "Uzun bir yolculuğun sonunda Kaptan, dünyanın en büyük okyanusuna vardı. Burada akıntılar çöpleri bir araya topluyor.",
                    "<b>Dede Kaplumbağa:</b> İşte <b>çöp girdabı</b>. Etrafında dönen çöpleri toplarsan gücünü kaybeder ve dağılır.",
                    "<b>Dede Kaplumbağa:</b> Aç bir köpekbalığı da buralarda dolaşıyor. Kötü değil, sadece meraklı ama sürün onu görünce dağılır. Son durak Kaptan, sana güveniyoruz!",
                },
                ilkBalikSozu = "Köpekbalığının üstünde ünlem görürsen seni fark etmiştir. Atıl ve uzaklaş!",
                hedefSozu = "Başardın! <b>Enter</b> ile rotayı bitirebilir ya da kalan dostlarını da kurtarabilirsin.",
                sorular = new[]
                {
                    Sr("Büyük Pasifik Çöp Alanı nasıl oluştu?", "Akıntılar çöpleri topladı", "Balıklar taşıdı", "Volkan patladı", 0, "Okyanus akıntıları, denize karışan plastikleri Hawaii ile Kaliforniya arasında toplar."),
                    Sr("Deniz kaplumbağası naylon poşeti ne sanabilir?", "Yosun topu", "Denizanası", "Taş", 1, "Suda yüzen poşet denizanasına benzer. Yutan kaplumbağa hastalanır."),
                    Sr("Balon balığı nasıl şişer?", "Hava üfleyerek", "Su yutarak", "Çok yiyerek", 1, "Tehlike anında hızla su yutar ve top gibi şişer."),
                },
            },
        };
        EditorUtility.SetDirty(v);
        AssetDatabase.SaveAssets();
        return v;
    }

    static TurBilgisi Tur(string ad, string deniz, string bilgi, string gorsel, bool sol = false) =>
        new TurBilgisi { ad = ad, deniz = deniz, bilgi = bilgi, gorsel = S(gorsel), solaBakiyor = sol };

    static RozetBilgisi Rz(string id, string ad, string ac, string ikon) =>
        new RozetBilgisi { id = id, ad = ad, aciklama = ac, ikon = S(ikon) };
}
