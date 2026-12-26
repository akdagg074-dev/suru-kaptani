using UnityEngine;

public class Cop : MonoBehaviour
{
    [SerializeField] float salinim = 0.12f;
    Vector3 yer;
    float faz;
    bool alindi;

    void Awake()
    {
        yer = transform.localPosition;
        faz = Random.value * 10;
    }

    void Update()
    {
        transform.localPosition = yer + new Vector3(0, Mathf.Sin(Time.time * 1.2f + faz) * salinim);
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 0.8f + faz) * 14);
    }

    void OnTriggerEnter2D(Collider2D diger)
    {
        if (alindi || !diger.TryGetComponent(out KaptanBalik _) || !BolumYonetici.I.Oynaniyor) return;
        alindi = true;
        Efekt.Parilti(transform.position);
        BolumYonetici.I.CopToplandi(transform.position);
        Destroy(gameObject);
    }
}
