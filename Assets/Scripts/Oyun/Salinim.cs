using UnityEngine;

/// Yosunlar için kökten hafif sallanma.
public class Salinim : MonoBehaviour
{
    [SerializeField] float aci = 5;
    [SerializeField] float hiz = 1.1f;
    float faz;

    void Awake() => faz = transform.position.x * 0.7f;

    void Update() => transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * hiz + faz) * aci);
}
