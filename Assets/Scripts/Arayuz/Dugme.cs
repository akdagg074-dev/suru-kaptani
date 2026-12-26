using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Bütün butonlara aynı ses ve büyüme tepkisini verir.
[RequireComponent(typeof(Selectable))]
public class Dugme : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
    Selectable dugme;
    float hedef = 1;

    void Awake() => dugme = GetComponent<Selectable>();

    void OnEnable()
    {
        hedef = 1;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * hedef, Time.unscaledDeltaTime * 16);
    }

    public void OnPointerEnter(PointerEventData e) { if (dugme.interactable) hedef = 1.06f; }
    public void OnPointerExit(PointerEventData e) => hedef = 1;
    public void OnPointerDown(PointerEventData e) { if (dugme.interactable) hedef = 0.95f; }
    public void OnPointerUp(PointerEventData e) => hedef = 1;
    public void OnPointerClick(PointerEventData e) { if (dugme.interactable) Ses.Cal(Ses.I.tik); }
}
