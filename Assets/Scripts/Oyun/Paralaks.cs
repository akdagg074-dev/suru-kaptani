using UnityEngine;

/// 0: dünya ile aynı, 1: kameraya yapışık.
public class Paralaks : MonoBehaviour
{
    [SerializeField] [Range(0, 1)] float oranX = 0.5f;
    [SerializeField] [Range(0, 1)] float oranY = 0.2f;
    Transform kamera;
    Vector3 bas;

    void Start()
    {
        kamera = Camera.main.transform;
        bas = transform.position;
    }

    void LateUpdate() => transform.position = bas + new Vector3(kamera.position.x * oranX, kamera.position.y * oranY);
}
