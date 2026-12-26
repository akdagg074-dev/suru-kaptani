using System.Collections;
using UnityEngine;

/// Müzik ve efekt çalar. Resources/Sistem prefabı içinde yaşar.
public class Ses : MonoBehaviour
{
    public static Ses I { get; private set; }

    [SerializeField] AudioSource muzikKaynagi;
    [SerializeField] AudioSource efektKaynagi;

    public AudioClip menuMuzigi;
    public AudioClip tik, cop, katil, teslim, kabarcik, atilim, carpma, dogru, yanlis, kazan, kaybet, rozet, seviye, uyari, yazi;

    Coroutine gecis;

    public static bool MuzikAcik
    {
        get => PlayerPrefs.GetInt("sk_muzik", 1) == 1;
        set { PlayerPrefs.SetInt("sk_muzik", value ? 1 : 0); I.muzikKaynagi.mute = !value; }
    }

    public static bool EfektAcik
    {
        get => PlayerPrefs.GetInt("sk_efekt", 1) == 1;
        set { PlayerPrefs.SetInt("sk_efekt", value ? 1 : 0); I.efektKaynagi.mute = !value; }
    }

    public static float MuzikSeviyesi
    {
        get => PlayerPrefs.GetFloat("sk_muzik_sv", 0.6f);
        set { PlayerPrefs.SetFloat("sk_muzik_sv", value); I.muzikKaynagi.volume = value; }
    }

    public static float EfektSeviyesi
    {
        get => PlayerPrefs.GetFloat("sk_efekt_sv", 0.8f);
        set { PlayerPrefs.SetFloat("sk_efekt_sv", value); I.efektKaynagi.volume = value; }
    }

    void Awake()
    {
        I = this;
        muzikKaynagi.volume = MuzikSeviyesi;
        efektKaynagi.volume = EfektSeviyesi;
        muzikKaynagi.mute = !MuzikAcik;
        efektKaynagi.mute = !EfektAcik;
    }

    public static void Cal(AudioClip klip, float perde = 1f, float ses = 1f)
    {
        I.efektKaynagi.pitch = perde;
        I.efektKaynagi.PlayOneShot(klip, ses);
    }

    public static void MuzikCal(AudioClip klip, float hiz = 1f)
    {
        if (I.muzikKaynagi.clip == klip && I.muzikKaynagi.isPlaying) return;
        if (I.gecis != null) I.StopCoroutine(I.gecis);
        I.gecis = I.StartCoroutine(I.MuzikGecisi(klip, hiz));
    }

    IEnumerator MuzikGecisi(AudioClip klip, float hiz)
    {
        while (muzikKaynagi.isPlaying && muzikKaynagi.volume > 0.01f)
        {
            muzikKaynagi.volume -= Time.unscaledDeltaTime * 1.2f;
            yield return null;
        }
        muzikKaynagi.clip = klip;
        muzikKaynagi.pitch = hiz;
        muzikKaynagi.volume = MuzikSeviyesi;
        muzikKaynagi.Play();
    }
}
