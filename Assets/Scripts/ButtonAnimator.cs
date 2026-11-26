using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Button animation: grows on hover, shrinks on press. Optional gentle idle "breathing".</summary>
public class ButtonAnimator : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.08f;
    public float pressScale = 0.92f;
    public float speed = 12f;
    public bool idleBreathing;          // slow pulse while nobody touches the button

    Vector3 baseScale = Vector3.one;
    bool hover, down;

    void Awake() { baseScale = transform.localScale; }

    void OnEnable()
    {
        transform.localScale = baseScale;
        hover = down = false;
    }

    void Update()
    {
        float target = down ? pressScale : hover ? hoverScale : 1f;
        if (idleBreathing && !hover && !down)
            target = 1f + 0.04f * Mathf.Sin(Time.unscaledTime * 2.5f);

        float k = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale * target, k);
    }

    public void OnPointerEnter(PointerEventData e) { hover = true; }
    public void OnPointerExit(PointerEventData e) { hover = false; down = false; }
    public void OnPointerDown(PointerEventData e) { down = true; }
    public void OnPointerUp(PointerEventData e) { down = false; }
}
