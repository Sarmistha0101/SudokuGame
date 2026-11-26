using UnityEngine;

/// <summary>Pops an object in with a bounce whenever it is shown, then keeps a gentle pulse. Used on "Congratulations!".</summary>
public class PopIn : MonoBehaviour
{
    public float duration = 0.6f;

    Vector3 baseScale = Vector3.one;
    float t;

    void Awake() { baseScale = transform.localScale; }

    void OnEnable()
    {
        t = 0f;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        if (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            const float c1 = 1.70158f, c3 = c1 + 1f;
            float e = 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);   // ease-out-back (overshoot)
            transform.localScale = baseScale * e;
        }
        else
        {
            transform.localScale = baseScale * (1f + 0.04f * Mathf.Sin(Time.unscaledTime * 3f));
        }
    }
}
