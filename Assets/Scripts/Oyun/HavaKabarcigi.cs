using UnityEngine;

/// Enerji verir, bir süre sonra yeniden oluşur.
public class HavaKabarcigi : MonoBehaviour
{
    [SerializeField] float enerji = 25;
    [SerializeField] float yenilenme = 18;
    [SerializeField] Transform gorsel;

    float bekle;
    float faz;

    void Awake() => faz = Random.value * 10;

    void Update()
    {
        bekle -= Time.deltaTime;
        float hedef = bekle > 0 ? 0 : 1 + Mathf.Sin(Time.time * 2.5f + faz) * 0.06f;
        gorsel.localScale = Vector3.one * Mathf.MoveTowards(gorsel.localScale.x, hedef, Time.deltaTime * 3);
        gorsel.localPosition = new Vector3(0, Mathf.Sin(Time.time + faz) * 0.15f);
    }

    void OnTriggerStay2D(Collider2D diger)
    {
        if (bekle > 0 || BolumYonetici.I.Enerji > 97 || !diger.TryGetComponent(out KaptanBalik _)) return;
        bekle = yenilenme;
        gorsel.localScale = Vector3.zero;
        BolumYonetici.I.EnerjiDegis(enerji);
        Efekt.Kabarcik(transform.position);
        Efekt.Yazi(transform.position, "+" + enerji + " enerji", new Color(0.6f, 0.95f, 1));
        Ses.Cal(Ses.I.kabarcik);
    }
}
