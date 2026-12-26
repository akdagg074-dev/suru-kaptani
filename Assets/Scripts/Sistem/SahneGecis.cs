using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Logolu yükleme ekranı ile sahne değiştirir.
public class SahneGecis : MonoBehaviour
{
    static SahneGecis I;

    [SerializeField] CanvasGroup grup;
    [SerializeField] Image doluluk;
    [SerializeField] TMP_Text ipucu;
    [SerializeField] RectTransform yuzenBalik;
    [SerializeField] float enAzSure = 1.4f;

    bool mesgul;

    void Awake()
    {
        I = this;
        grup.alpha = 0;
        grup.blocksRaycasts = false;
    }

    public static void Git(string sahne)
    {
        if (!I.mesgul) I.StartCoroutine(I.Gecis(sahne));
    }

    public static void Yenile() => Git(SceneManager.GetActiveScene().name);

    IEnumerator Gecis(string sahne)
    {
        mesgul = true;
        grup.blocksRaycasts = true;
        var ipuclari = OyunVerisi.I.yuklemeIpuclari;
        ipucu.text = ipuclari[Random.Range(0, ipuclari.Length)];
        Ilerleme(0);
        yield return Soldur(1);

        var yukleme = SceneManager.LoadSceneAsync(sahne);
        yukleme.allowSceneActivation = false;
        float sure = 0;
        while (sure < enAzSure || yukleme.progress < 0.9f)
        {
            sure += Time.unscaledDeltaTime;
            Ilerleme(Mathf.Min(sure / enAzSure, yukleme.progress / 0.9f));
            yield return null;
        }
        Time.timeScale = 1;
        yukleme.allowSceneActivation = true;
        yield return yukleme;

        yield return Soldur(0);
        grup.blocksRaycasts = false;
        mesgul = false;
    }

    void Ilerleme(float oran)
    {
        oran = Mathf.Clamp01(oran);
        doluluk.fillAmount = oran;
        float en = ((RectTransform)yuzenBalik.parent).rect.width;
        yuzenBalik.anchoredPosition = new Vector2(oran * en, Mathf.Sin(Time.unscaledTime * 6) * 6);
    }

    IEnumerator Soldur(float hedef)
    {
        while (!Mathf.Approximately(grup.alpha, hedef))
        {
            grup.alpha = Mathf.MoveTowards(grup.alpha, hedef, Time.unscaledDeltaTime * 4);
            yield return null;
        }
    }
}
