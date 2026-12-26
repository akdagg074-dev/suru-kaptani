using UnityEngine;

/// Kutu içindeki kaptanı kendi sağ yönüne doğru iter.
[RequireComponent(typeof(BoxCollider2D))]
public class Akinti : MonoBehaviour
{
    [SerializeField] float kuvvet = 3.2f;

    void OnTriggerStay2D(Collider2D diger)
    {
        if (diger.TryGetComponent(out KaptanBalik kaptan))
            kaptan.DisKuvvet += (Vector2)transform.right * kuvvet;
    }
}
