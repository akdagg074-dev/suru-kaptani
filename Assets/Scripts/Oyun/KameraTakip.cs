using UnityEngine;

[RequireComponent(typeof(Camera))]
public class KameraTakip : MonoBehaviour
{
    public static KameraTakip I { get; private set; }

    [SerializeField] Transform hedef;
    [SerializeField] Rect sinir;
    [SerializeField] float yumusaklik = 0.22f;

    Camera kamera;
    Vector3 hiz;
    Vector3 konum;
    float sarsinti;

    void Awake()
    {
        I = this;
        kamera = GetComponent<Camera>();
        konum = Sinirla(hedef.position);
        transform.position = konum;
    }

    public void Salla(float siddet) => sarsinti = siddet;

    void LateUpdate()
    {
        konum = Vector3.SmoothDamp(konum, Sinirla(hedef.position), ref hiz, yumusaklik);
        sarsinti = Mathf.MoveTowards(sarsinti, 0, Time.deltaTime * 0.8f);
        transform.position = konum + (Vector3)(Random.insideUnitCircle * sarsinti);
    }

    Vector3 Sinirla(Vector3 p)
    {
        float y = kamera.orthographicSize;
        float x = y * kamera.aspect;
        p.x = sinir.width < x * 2 ? sinir.center.x : Mathf.Clamp(p.x, sinir.xMin + x, sinir.xMax - x);
        p.y = sinir.height < y * 2 ? sinir.center.y : Mathf.Clamp(p.y, sinir.yMin + y, sinir.yMax - y);
        p.z = -10;
        return p;
    }
}
