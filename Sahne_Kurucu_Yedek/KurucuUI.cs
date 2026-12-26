using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static KurucuVeri;

/// Arayüz parçaları için kısa yardımcılar ve ortak renkler.
public static class KurucuUI
{
    public static readonly Color Lacivert = new Color(0.04f, 0.2f, 0.33f);
    public static readonly Color Mavi = new Color(0f, 0.58f, 0.78f);      // logodaki mavi
    public static readonly Color Gri = new Color(0.36f, 0.47f, 0.55f);
    public static readonly Color Sari = new Color(1f, 0.84f, 0.3f);
    public static readonly Color Buz = new Color(0.89f, 0.96f, 0.98f);

    public static readonly Vector2 Orta = new Vector2(0.5f, 0.5f);
    public static readonly Vector2 SolUst = new Vector2(0, 1), SagUst = new Vector2(1, 1), Ust = new Vector2(0.5f, 1);
    public static readonly Vector2 Sol = new Vector2(0, 0.5f), Sag = new Vector2(1, 0.5f), Alt = new Vector2(0.5f, 0), SolAlt = Vector2.zero, SagAlt = new Vector2(1, 0);

    public static Material Konturlu
    {
        get
        {
            const string yol = "Assets/Fontlar/Baloo2 Kalin Konturlu.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (!m) { m = new Material(Kalin.material); AssetDatabase.CreateAsset(m, yol); }
            m.shader = Kalin.material.shader;
            m.SetTexture("_MainTex", Kalin.atlasTexture);
            m.EnableKeyword("OUTLINE_ON");
            m.SetFloat("_OutlineWidth", 0.22f);
            m.SetColor("_OutlineColor", Lacivert);
            m.SetFloat("_FaceDilate", 0.18f);
            EditorUtility.SetDirty(m);
            return m;
        }
    }

    public static Canvas Tuval(string ad, int sira)
    {
        var go = new GameObject(ad, typeof(RectTransform));
        var c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = sira;
        var s = go.AddComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        s.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return c;
    }

    public static void OlaySistemi()
    {
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    /// Çapa ve pivot aynı noktadadır.
    public static RectTransform Kutu(Transform e, string ad, Vector2 capa, Vector2 yer, Vector2 boyut, Vector2? pivot = null)
    {
        var rt = new GameObject(ad, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(e, false);
        rt.anchorMin = rt.anchorMax = capa;
        rt.pivot = pivot ?? capa;
        rt.anchoredPosition = yer;
        rt.sizeDelta = boyut;
        return rt;
    }

    public static RectTransform Kapla(RectTransform rt, float bosluk = 0)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.one * bosluk; rt.offsetMax = -Vector2.one * bosluk;
        return rt;
    }

    public static Image Resim(Transform e, string ad, Sprite s, Vector2 capa, Vector2 yer, Vector2 boyut, Color? renk = null, bool oran = true)
    {
        var i = Kutu(e, ad, capa, yer, boyut).gameObject.AddComponent<Image>();
        i.sprite = s;
        i.color = renk ?? Color.white;
        i.raycastTarget = false;
        if (s && s.border != Vector4.zero) i.type = Image.Type.Sliced; else i.preserveAspect = oran;
        return i;
    }

    public static Image Panelcik(Transform e, string ad, Vector2 capa, Vector2 yer, Vector2 boyut, Color? renk = null)
    {
        var i = Resim(e, ad, S("Arayuz/panel"), capa, yer, boyut, renk);
        i.raycastTarget = true;
        return i;
    }

    public static TMP_Text Yazi(Transform e, string ad, string metin, float punto, Color renk, Vector2 capa, Vector2 yer, Vector2 boyut,
        TextAlignmentOptions hiza = TextAlignmentOptions.Center, bool kalin = true, bool kontur = false)
    {
        var t = Kutu(e, ad, capa, yer, boyut).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = kalin ? Kalin : YariKalin;
        if (kontur) t.fontSharedMaterial = Konturlu;
        t.text = metin;
        t.fontSize = punto;
        t.color = renk;
        t.alignment = hiza;
        t.raycastTarget = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }

    public static Button Dugme(Transform e, string ad, string renk, string metin, float punto, Vector2 capa, Vector2 yer, Vector2 boyut, UnityAction olay, Sprite ikon = null)
    {
        var i = Resim(e, ad, S("Arayuz/dugme_" + renk), capa, yer, boyut);
        var b = DugmeYap(i, olay);
        Color yaziRengi = renk == "grey" ? Lacivert : renk == "yellow" ? new Color(0.4f, 0.2f, 0) : Color.white;
        float pay = ikon ? boyut.y * 0.86f : 0;
        var t = Yazi(i.transform, "Yazi", metin, punto, yaziRengi, Orta, Vector2.zero, Vector2.zero);
        Kapla(t.rectTransform);
        t.rectTransform.offsetMin = new Vector2(pay + 16, 8); t.rectTransform.offsetMax = new Vector2(-16, 0);
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.enableAutoSizing = true; t.fontSizeMin = 20; t.fontSizeMax = punto;
        if (ikon) Resim(i.transform, "Ikon", ikon, Sol, new Vector2(boyut.y * 0.26f, 4), Vector2.one * boyut.y * 0.58f, ikon.name.StartsWith("b_") ? yaziRengi : Color.white);
        return b;
    }

    public static Button YuvarlakDugme(Transform e, string ad, string renk, Sprite ikon, Vector2 capa, Vector2 yer, float cap, UnityAction olay)
    {
        var i = Resim(e, ad, S("Arayuz/yuvarlak_" + renk), capa, yer, new Vector2(cap, cap));
        Resim(i.transform, "Ikon", ikon, Orta, new Vector2(0, cap * 0.035f), Vector2.one * cap * 0.52f,
            ikon.name.StartsWith("b_") ? (renk == "yellow" ? new Color(0.4f, 0.2f, 0) : renk == "grey" ? Lacivert : Color.white) : Color.white);
        return DugmeYap(i, olay);
    }

    public static Button DugmeYap(Image i, UnityAction olay)
    {
        i.raycastTarget = true;
        var b = i.gameObject.AddComponent<Button>();
        b.targetGraphic = i;
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        var c = b.colors;
        c.highlightedColor = new Color(0.94f, 0.98f, 1); c.pressedColor = new Color(0.8f, 0.88f, 0.92f); c.disabledColor = new Color(0.85f, 0.88f, 0.9f, 0.95f);
        c.fadeDuration = 0.08f;
        b.colors = c;
        i.gameObject.AddComponent<Dugme>();
        if (olay != null) UnityEventTools.AddPersistentListener(b.onClick, olay);
        return b;
    }

    /// Dolan çubuk. Dönen Image.fillAmount ile kullanılır.
    public static Image Cubuk(Transform e, string ad, Vector2 capa, Vector2 yer, Vector2 boyut, Color renk)
    {
        var arka = Resim(e, ad, S("Arayuz/kare_beyaz"), capa, yer, boyut, new Color(0.04f, 0.2f, 0.33f, 0.55f));
        arka.pixelsPerUnitMultiplier = 1.6f;
        var maske = Kutu(arka.transform, "Maske", Orta, Vector2.zero, Vector2.zero);
        Kapla(maske, 5);
        var mi = maske.gameObject.AddComponent<Image>();
        mi.sprite = S("Arayuz/kare_beyaz"); mi.type = Image.Type.Sliced; mi.pixelsPerUnitMultiplier = 2f; mi.raycastTarget = false;
        maske.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        var d = Kutu(maske, "Dolgu", Orta, Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
        Kapla(d.rectTransform, -2);
        d.sprite = S("Arayuz/dolgu_duz"); d.type = Image.Type.Filled; d.fillMethod = Image.FillMethod.Horizontal; d.color = renk; d.raycastTarget = false;
        return d;
    }

    public static Slider Kaydirac(Transform e, string ad, Vector2 capa, Vector2 yer, float en)
    {
        var rt = Kutu(e, ad, capa, yer, new Vector2(en, 60));
        var arka = Resim(rt, "Arka", S("Arayuz/kare_beyaz"), Orta, Vector2.zero, new Vector2(en, 24), new Color(0.75f, 0.85f, 0.9f));
        arka.pixelsPerUnitMultiplier = 2.5f; arka.raycastTarget = true;
        var dolAlan = Kutu(rt, "DolguAlani", Orta, Vector2.zero, new Vector2(en, 24));
        var dol = Resim(dolAlan, "Dolgu", S("Arayuz/kare_beyaz"), Sol, Vector2.zero, new Vector2(0, 24), Mavi);
        dol.pixelsPerUnitMultiplier = 2.5f;
        dol.rectTransform.anchorMin = Vector2.zero; dol.rectTransform.anchorMax = new Vector2(1, 1); dol.rectTransform.sizeDelta = Vector2.zero;
        var tutAlan = Kutu(rt, "TutamakAlani", Orta, Vector2.zero, new Vector2(en - 30, 60));
        var tut = Resim(tutAlan, "Tutamak", S("Arayuz/yuvarlak_beyaz"), Orta, Vector2.zero, new Vector2(54, 54));
        tut.raycastTarget = true;
        var s = rt.gameObject.AddComponent<Slider>();
        s.fillRect = dol.rectTransform; s.handleRect = tut.rectTransform; s.targetGraphic = tut;
        s.navigation = new Navigation { mode = Navigation.Mode.None };
        return s;
    }

    /// Karartmalı açılır pencere. İçerik için govde döner.
    public static (Panel panel, RectTransform govde) Pencere(Transform e, string ad, string baslik, Vector2 boyut, bool kapat)
    {
        var rt = Kutu(e, ad, Orta, Vector2.zero, Vector2.zero);
        Kapla(rt);
        var kara = rt.gameObject.AddComponent<Image>();
        kara.color = new Color(0.02f, 0.1f, 0.2f, 0.72f);
        rt.gameObject.AddComponent<CanvasGroup>();
        var panel = rt.gameObject.AddComponent<Panel>();
        var govde = Panelcik(rt, "Govde", Orta, Vector2.zero, boyut).rectTransform;
        KurucuPrefab.Ata(panel, "govde", govde);
        if (baslik != null)
        {
            var serit = Resim(govde, "BaslikSeridi", S("Arayuz/dugme_blue"), Ust, new Vector2(0, 52), new Vector2(Mathf.Min(boyut.x - 120, 760), 108));
            var t = Yazi(serit.transform, "Baslik", baslik, 56, Color.white, Orta, new Vector2(0, 6), Vector2.zero);
            Kapla(t.rectTransform); t.rectTransform.offsetMin = new Vector2(0, 10);
        }
        if (kapat) YuvarlakDugme(govde, "Kapat", "red", S("Ikonlar/b_cross"), SagUst, new Vector2(34, 34), 92, panel.Kapat);
        rt.gameObject.SetActive(false);
        return (panel, govde);
    }
}
