using UnityEngine;

public class Denizanasi : MonoBehaviour
{
    [SerializeField] Vector2 yol = new Vector2(0, 2);
    [SerializeField] float hiz = 0.8f;
    [SerializeField] float yaricap = 0.5f;
    [SerializeField] float enerjiKaybi = 12;
    [SerializeField] Transform gorsel;

    Vector2 merkez;
    float faz;

    void Awake()
    {
        merkez = transform.position;
        faz = Random.value * Mathf.PI * 2;
    }

    void FixedUpdate()
    {
        float t = Time.time * hiz + faz;
        transform.position = merkez + yol * Mathf.Sin(t);
        float kasilma = Mathf.Sin(t * 4) * 0.07f;
        gorsel.localScale = new Vector3(1 + kasilma, 1 - kasilma, 1);
        BolumYonetici.I.Kaptan.TehlikeTemasi(transform.position, yaricap, enerjiKaybi);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 m = Application.isPlaying ? (Vector3)merkez : transform.position;
        Gizmos.DrawLine(m - (Vector3)yol, m + (Vector3)yol);
    }
}
