using System.Collections;
using UnityEngine;

/// Açılıp kapanırken yumuşak geçiş yapan pencere.
[RequireComponent(typeof(CanvasGroup))]
public class Panel : MonoBehaviour
{
    [SerializeField] RectTransform govde;
    CanvasGroup grup;

    public bool Acik => gameObject.activeSelf;

    public void Ac()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(Oynat(0, 1));
    }

    public void Kapat()
    {
        if (!gameObject.activeInHierarchy) return;
        StopAllCoroutines();
        StartCoroutine(Oynat(1, 0));
    }

    IEnumerator Oynat(float bas, float son)
    {
        if (!grup) grup = GetComponent<CanvasGroup>();
        grup.interactable = son > 0;
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime * 6)
        {
            float d = Mathf.Lerp(bas, son, t);
            grup.alpha = d;
            govde.localScale = Vector3.one * (0.85f + 0.15f * Mathf.Sin(d * Mathf.PI / 2));
            yield return null;
        }
        grup.alpha = son;
        govde.localScale = Vector3.one;
        if (son == 0) gameObject.SetActive(false);
    }
}
