// karakterler.ai içindeki çizimleri oyundaki görsellerin üstüne yazar.
// Kullanım: karakterler.ai açıkken File > Scripts > Other Script... > bu dosya.
// Boş bıraktığın alanlar atlanır. Eski görseller ilk seferde Cizimler/Eski_Gorseller içine yedeklenir.
(function () {
    // çalışma alanı adı -> [oyundaki piksel boyutu, yazılacak dosyalar]
    var HEDEF = {
        fish_orange_outline: [128, ["Baliklar/fish_orange_outline"]],
        fish_blue_outline: [128, ["Baliklar/fish_blue_outline", "Baliklar/fish_blue"]],
        fish_grey_outline: [128, ["Baliklar/fish_grey_outline"]],
        fish_pink_outline: [128, ["Baliklar/fish_pink_outline"]],
        fish_green_outline: [128, ["Baliklar/fish_green_outline", "Baliklar/fish_green"]],
        fish_red_outline: [128, ["Baliklar/fish_red_outline"]],
        fish_brown_outline: [128, ["Baliklar/fish_brown_outline"]],
        kelebek_baligi: [256, ["Canlilar/kelebek_baligi"]],
        ahtapot: [256, ["Canlilar/ahtapot"]],
        kaplumbaga: [256, ["Canlilar/kaplumbaga"]],
        denizanasi: [256, ["Canlilar/denizanasi"]],
        kopekbaligi: [256, ["Canlilar/kopekbaligi"]]
    };

    if (app.documents.length === 0) return "Önce karakterler.ai dosyasını aç.";
    var doc = app.activeDocument;
    var burasi = new File($.fileName).parent;
    var gorseller = new Folder(burasi.parent.fullName + "/Assets/Gorseller");
    if (!gorseller.exists) return "Assets/Gorseller bulunamadı.";
    var yedek = new Folder(burasi.fullName + "/Eski_Gorseller");
    if (!yedek.exists) yedek.create();

    function cizimVarMi(r) {
        for (var i = 0; i < doc.pageItems.length; i++) {
            var p = doc.pageItems[i];
            if (p.hidden || p.layer.name === "KILAVUZ" || !p.layer.visible) continue;
            var b = p.visibleBounds, x = (b[0] + b[2]) / 2, y = (b[1] + b[3]) / 2;
            if (x > r[0] && x < r[2] && y < r[1] && y > r[3]) return true;
        }
        return false;
    }

    var kilavuz = doc.layers.getByName("KILAVUZ");
    var eskiGorunur = kilavuz.visible, eskiAlan = doc.artboards.getActiveArtboardIndex();
    kilavuz.visible = false;
    var aktarilan = [], bos = [];
    try {
        for (var a = 0; a < doc.artboards.length; a++) {
            var alan = doc.artboards[a], h = HEDEF[alan.name];
            if (!h) continue;
            if (!cizimVarMi(alan.artboardRect)) { bos.push(alan.name); continue; }
            doc.artboards.setActiveArtboardIndex(a);
            var o = new ExportOptionsPNG24();
            o.transparency = true;
            o.antiAliasing = true;
            o.artBoardClipping = true;
            o.horizontalScale = o.verticalScale = h[0] / (alan.artboardRect[2] - alan.artboardRect[0]) * 100;
            for (var d = 0; d < h[1].length; d++) {
                var dosya = new File(gorseller.fullName + "/" + h[1][d] + ".png");
                var y = new File(yedek.fullName + "/" + dosya.name);
                if (dosya.exists && !y.exists) dosya.copy(y.fsName);
                doc.exportFile(dosya, ExportType.PNG24, o);
            }
            aktarilan.push(alan.name);
        }
    } finally {
        kilavuz.visible = eskiGorunur;
        doc.artboards.setActiveArtboardIndex(eskiAlan);
    }
    var sonuc = "Aktarılan (" + aktarilan.length + "): " + aktarilan.join(", ") + "\nBoş, atlanan (" + bos.length + "): " + bos.join(", ");
    if (app.userInteractionLevel !== UserInteractionLevel.DONTDISPLAYALERTS) alert(sonuc);
    return sonuc;
})();
