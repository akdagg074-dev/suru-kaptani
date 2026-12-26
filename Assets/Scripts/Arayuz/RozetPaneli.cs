using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RozetPaneli : MonoBehaviour
{
    [SerializeField] Transform liste;
    [SerializeField] GameObject sablon;
    [SerializeField] TMP_Text sayac;

    void OnEnable()
    {
        foreach (Transform c in liste) if (c.gameObject != sablon) Destroy(c.gameObject);

        int kazanilan = 0;
        foreach (var r in OyunVerisi.I.rozetler)
        {
            bool var = Kayit.Veri.rozetler.Contains(r.id);
            if (var) kazanilan++;
            var kart = Instantiate(sablon, liste).transform;
            kart.gameObject.SetActive(true);
            var ikon = kart.Find("Ikon").GetComponent<Image>();
            ikon.sprite = r.ikon;
            ikon.color = var ? Color.white : new Color(0.15f, 0.25f, 0.35f, 0.35f);
            kart.Find("Ad").GetComponent<TMP_Text>().text = r.ad;
            kart.Find("Aciklama").GetComponent<TMP_Text>().text = r.aciklama;
            kart.Find("Kilit").gameObject.SetActive(!var);
        }
        sayac.text = kazanilan + " / " + OyunVerisi.I.rozetler.Length + " rozet";
    }
}
