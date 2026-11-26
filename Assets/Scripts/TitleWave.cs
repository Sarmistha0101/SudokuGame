using TMPro;
using UnityEngine;

/// <summary>Makes a TextMeshPro title bounce like a wave, with a soft colour shimmer. Put it on the SUDOKU title.</summary>
[RequireComponent(typeof(TMP_Text))]
public class TitleWave : MonoBehaviour
{
    public float amplitude = 18f;   // how high the letters jump
    public float speed = 3f;        // wave speed
    public float spread = 0.6f;     // delay between neighbouring letters

    TMP_Text text;

    void Awake() { text = GetComponent<TMP_Text>(); }

    void Update()
    {
        text.ForceMeshUpdate();
        var info = text.textInfo;
        float t = Time.unscaledTime;

        for (int i = 0; i < info.characterCount; i++)
        {
            var ch = info.characterInfo[i];
            if (!ch.isVisible) continue;

            int mi = ch.materialReferenceIndex;
            int vi = ch.vertexIndex;
            var verts = info.meshInfo[mi].vertices;
            var cols = info.meshInfo[mi].colors32;

            Vector3 offset = new Vector3(0f, Mathf.Sin(t * speed + i * spread) * amplitude, 0f);
            Color32 c = Color.HSVToRGB(0.6f + 0.07f * Mathf.Sin(t * 2f + i * 0.5f), 0.8f, 0.7f);

            for (int j = 0; j < 4; j++)
            {
                verts[vi + j] += offset;
                cols[vi + j] = c;
            }
        }

        text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices | TMP_VertexDataUpdateFlags.Colors32);
    }
}
