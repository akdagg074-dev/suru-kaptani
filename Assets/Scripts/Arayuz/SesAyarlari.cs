using UnityEngine;
using UnityEngine.UI;

/// Müzik ve efekt için aç/kapa düğmeleri ile kaydırıcılar. Menüde ve duraklatmada ortak.
public class SesAyarlari : MonoBehaviour
{
    [SerializeField] Image muzikIkonu, efektIkonu;
    [SerializeField] Sprite muzikAcik, muzikKapali, efektAcik, efektKapali;
    [SerializeField] Slider muzikKaydirici, efektKaydirici;

    void OnEnable()
    {
        muzikKaydirici.SetValueWithoutNotify(Ses.MuzikSeviyesi);
        efektKaydirici.SetValueWithoutNotify(Ses.EfektSeviyesi);
        Yenile();
    }

    void Start()
    {
        muzikKaydirici.onValueChanged.AddListener(v => Ses.MuzikSeviyesi = v);
        efektKaydirici.onValueChanged.AddListener(v => Ses.EfektSeviyesi = v);
    }

    void OnDisable() => PlayerPrefs.Save();

    public void MuzikDegistir()
    {
        Ses.MuzikAcik = !Ses.MuzikAcik;
        Yenile();
    }

    public void EfektDegistir()
    {
        Ses.EfektAcik = !Ses.EfektAcik;
        Yenile();
    }

    void Yenile()
    {
        muzikIkonu.sprite = Ses.MuzikAcik ? muzikAcik : muzikKapali;
        efektIkonu.sprite = Ses.EfektAcik ? efektAcik : efektKapali;
        muzikKaydirici.interactable = Ses.MuzikAcik;
        efektKaydirici.interactable = Ses.EfektAcik;
    }
}
