using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MatteButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [SerializeField, Min(0f)] private float hoverScale = 1.04f;
    [SerializeField, Min(0f)] private float pressedScale = 0.97f;
    [SerializeField, Min(0f)] private float response = 18f;

    private Vector3 baseScale;
    private Vector3 targetScale;
    private bool pointerInside;

    private void Awake()
    {
        baseScale = transform.localScale;
        targetScale = baseScale;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            1f - Mathf.Exp(-response * Time.unscaledDeltaTime));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        pointerInside = true;
        targetScale = baseScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerInside = false;
        targetScale = baseScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = baseScale * pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = baseScale * (pointerInside ? hoverScale : 1f);
    }
}
