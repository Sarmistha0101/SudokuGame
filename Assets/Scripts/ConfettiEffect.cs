using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Colourful falling confetti made from simple UI rectangles (no assets needed). Call Burst().</summary>
public class ConfettiEffect : MonoBehaviour
{
    public RectTransform area;          // usually the Win panel
    public int count = 140;

    class Piece
    {
        public RectTransform rt;
        public Vector2 vel;
        public float spin, life, sway, swaySpeed;
    }

    readonly List<Piece> pieces = new List<Piece>();
    static readonly Color[] Colors =
    {
        new Color(0.91f, 0.30f, 0.24f), new Color(0.95f, 0.77f, 0.06f), new Color(0.18f, 0.80f, 0.44f),
        new Color(0.20f, 0.60f, 0.86f), new Color(0.61f, 0.35f, 0.71f), new Color(1.00f, 0.55f, 0.26f)
    };

    public void Burst()
    {
        Clear();
        if (area == null) area = (RectTransform)transform;
        float w = area.rect.width, h = area.rect.height;

        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Confetti", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(area, false);
            var img = go.GetComponent<Image>();
            img.color = Colors[Random.Range(0, Colors.Length)];
            img.raycastTarget = false;

            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(Random.Range(14f, 26f), Random.Range(24f, 40f));
            rt.anchoredPosition = new Vector2(Random.Range(-w / 2f, w / 2f), h / 2f + Random.Range(0f, 500f));
            rt.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

            pieces.Add(new Piece
            {
                rt = rt,
                vel = new Vector2(Random.Range(-60f, 60f), Random.Range(-950f, -450f)),
                spin = Random.Range(-360f, 360f),
                life = Random.Range(3.5f, 5.5f),
                sway = Random.Range(40f, 140f),
                swaySpeed = Random.Range(2f, 5f)
            });
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        for (int i = pieces.Count - 1; i >= 0; i--)
        {
            var p = pieces[i];
            p.life -= dt;
            if (p.life <= 0f || p.rt == null)
            {
                if (p.rt != null) Destroy(p.rt.gameObject);
                pieces.RemoveAt(i);
                continue;
            }
            Vector2 move = p.vel;
            move.x += Mathf.Sin(Time.time * p.swaySpeed + i) * p.sway;
            p.rt.anchoredPosition += move * dt;
            p.rt.Rotate(0, 0, p.spin * dt);
        }
    }

    void OnDisable() { Clear(); }

    void Clear()
    {
        foreach (var p in pieces)
            if (p.rt != null) Destroy(p.rt.gameObject);
        pieces.Clear();
    }
}
