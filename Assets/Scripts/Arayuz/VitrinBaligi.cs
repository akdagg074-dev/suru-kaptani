using UnityEngine;

/// Menü ve akvaryumda kendi halinde gezen balık.
public class VitrinBaligi : MonoBehaviour
{
    [SerializeField] SpriteRenderer gorsel;
    [SerializeField] Rect havuz;
    [SerializeField] bool solaBakiyor;
    [SerializeField] float enAzHiz = 0.6f, enCokHiz = 1.6f;

    Vector2 hedef;
    Vector2 konum;
    float hiz;
    float faz;

    public void Kur(TurBilgisi tur, Rect alan)
    {
        gorsel.sprite = tur.gorsel;
        solaBakiyor = tur.solaBakiyor;
        havuz = alan;
    }

    void Start()
    {
        faz = Random.value * 10;
        konum = RastgeleNokta();
        YeniHedef();
    }

    void Update()
    {
        konum = Vector2.MoveTowards(konum, hedef, hiz * Time.deltaTime);
        if (Vector2.Distance(konum, hedef) < 0.1f) YeniHedef();
        transform.position = new Vector3(konum.x, konum.y + Mathf.Sin(Time.time * 2 + faz) * 0.12f, transform.position.z);
    }

    void YeniHedef()
    {
        hedef = RastgeleNokta();
        hiz = Random.Range(enAzHiz, enCokHiz);
        gorsel.flipX = (hedef.x < konum.x) != solaBakiyor;
    }

    Vector2 RastgeleNokta() => new Vector2(Random.Range(havuz.xMin, havuz.xMax), Random.Range(havuz.yMin, havuz.yMax));
}
