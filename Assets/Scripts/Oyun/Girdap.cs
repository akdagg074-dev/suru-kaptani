using UnityEngine;

/// Çöp girdabı: içine çeker. Etrafında dönen çöpler toplanınca küçülüp yok olur.
public class Girdap : MonoBehaviour
{
    [SerializeField] float cekimYaricapi = 4.5f;
    [SerializeField] float cekim = 3.4f;
    [SerializeField] float merkezYaricapi = 0.6f;
    [SerializeField] float enerjiKaybi = 15;
    [SerializeField] Transform gorsel;
    [SerializeField] Transform copler;

    int baslangic;
    float guc = 1;

    void Awake() => baslangic = copler.childCount;

    void FixedUpdate()
    {
        copler.Rotate(0, 0, 28 * Time.fixedDeltaTime);
        gorsel.Rotate(0, 0, 160 * Time.fixedDeltaTime);

        float hedef = (float)copler.childCount / baslangic;
        guc = Mathf.MoveTowards(guc, hedef == 0 ? 0 : 0.4f + hedef * 0.6f, Time.fixedDeltaTime);
        gorsel.localScale = Vector3.one * guc;

        if (guc <= 0)
        {
            Efekt.Parilti(transform.position);
            BolumYonetici.I.GirdapSokuldu(transform.position);
            Destroy(gameObject);
            return;
        }

        var kaptan = BolumYonetici.I.Kaptan;
        Vector2 fark = (Vector2)transform.position - kaptan.Konum;
        if (fark.magnitude > cekimYaricapi) return;
        float yakinlik = 1 - fark.magnitude / cekimYaricapi;
        kaptan.DisKuvvet += fark.normalized * (cekim * guc * Mathf.Sqrt(yakinlik));
        kaptan.TehlikeTemasi(transform.position, merkezYaricapi * guc, enerjiKaybi);
    }

    void OnDrawGizmosSelected() => Gizmos.DrawWireSphere(transform.position, cekimYaricapi);
}
