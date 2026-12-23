using TMPro;
using UnityEngine;

namespace ScoreText
{
    public enum TextMotion { Slam, Jelly, Wave, Shake, Typewriter, Rainbow, Swing, Zoom }

    /// Animates every letter of a TextMeshPro text. Call Play() to run the entrance again; the text can be anything, in any font.
    [RequireComponent(typeof(TMP_Text))] [AddComponentMenu("UI/Effects/Text Fx")]
    public class TextFx : MonoBehaviour
    {
        public TextMotion Motion; [Range(0, 3)] public float Strength = 1; [Tooltip("Seconds between letters")] public float Stagger = 0.045f; [Tooltip("Seconds before it leaves. 0 = stays.")] public float Hold = 0; public bool PlayOnEnable = true;
        TMP_Text text; float born = -99;
        void Awake() => text = GetComponent<TMP_Text>();
        void OnEnable() { if (PlayOnEnable) Play(); }
        public void Play(string words = null) { if (!text) text = GetComponent<TMP_Text>(); if (words != null) text.text = words; born = Time.unscaledTime; }
        static float Out(float t) => 1 - Mathf.Pow(1 - Mathf.Clamp01(t), 3);
        static float Bounce(float t) => t <= 0 ? 0 : 1 - Mathf.Exp(-6.5f * t) * Mathf.Cos(15 * t);
        void LateUpdate()
        {
            text.ForceMeshUpdate(); var info = text.textInfo; float now = Time.unscaledTime, age = now - born, size = text.fontSize;
            for (int i = 0; i < info.characterCount; i++)
            {
                var ch = info.characterInfo[i]; if (!ch.isVisible) continue; var m = info.meshInfo[ch.materialReferenceIndex]; int v = ch.vertexIndex; float t = age - i * Stagger, s = 1, sy = 1, turn = 0, alpha = 1; Vector2 off = default;
                switch (Motion)
                {
                    case TextMotion.Slam: { float e = Out(t / 0.17f); s = Mathf.Lerp(3.2f, 1, e); alpha = Mathf.Clamp01(t / 0.07f); float hit = t - 0.17f; if (hit > 0) { float q = Mathf.Exp(-hit * 11) * Mathf.Cos(hit * 38) * 0.28f * Strength; s += q; sy = 1 - q * 1.4f; } turn = (1 - e) * (i % 2 == 0 ? 24 : -24) * Strength; break; }
                    case TextMotion.Jelly: { float b = Bounce(t * 1.1f); s = b; sy = t > 0 ? 1 + Mathf.Exp(-5 * t) * Mathf.Sin(19 * t) * 0.6f * Strength : 0; break; }
                    case TextMotion.Wave: off.y = Mathf.Sin(now * 5.5f - i * 0.55f) * size * 0.09f * Strength; turn = Mathf.Cos(now * 5.5f - i * 0.55f) * 5 * Strength; s = Out(t / 0.3f); break;
                    case TextMotion.Shake: { float f = Mathf.Floor(now * 26); off = new Vector2(Mathf.PerlinNoise(f * 1.37f, i * 3.1f) - 0.5f, Mathf.PerlinNoise(i * 3.1f, f * 1.71f) - 0.5f) * size * 0.16f * Strength; turn = (Mathf.PerlinNoise(f, i + 50) - 0.5f) * 22 * Strength; alpha = t > 0 ? 1 : 0; break; }
                    case TextMotion.Typewriter: alpha = t > 0 ? 1 : 0; off.y = Mathf.Max(0, 1 - t / 0.09f) * size * 0.18f * Strength; s = 1 + Mathf.Max(0, 1 - t / 0.12f) * 0.35f * Strength; break;
                    case TextMotion.Rainbow: off.y = Mathf.Abs(Mathf.Sin(now * 4 - i * 0.4f)) * size * 0.07f * Strength; s = Bounce(t); break;
                    case TextMotion.Swing: turn = t > 0 ? Mathf.Exp(-2.6f * t) * Mathf.Cos(t * 11) * 75 * Strength + Mathf.Sin(now * 2.4f - i * 0.5f) * 3 : 0; alpha = Mathf.Clamp01(t / 0.08f); break;
                    case TextMotion.Zoom: { float e = Out(t / 0.45f); s = Mathf.Lerp(0.15f, 1, e); off.x = (ch.origin + ch.xAdvance) / 2 * (e - 1); alpha = e; break; }
                }
                if (Hold > 0) { float o = Mathf.Clamp01((age - Hold - i * Stagger * 0.4f) / 0.22f); alpha *= 1 - o; off.y += o * o * size * 0.5f; }
                s = Mathf.Max(0, s); var pivot = new Vector3((ch.bottomLeft.x + ch.topRight.x) / 2, Motion == TextMotion.Swing ? ch.ascender : Motion == TextMotion.Jelly ? ch.baseLine : (ch.bottomLeft.y + ch.topRight.y) / 2); var q2 = Quaternion.Euler(0, 0, turn);
                for (int k = 0; k < 4; k++)
                {
                    m.vertices[v + k] = pivot + (Vector3)off + q2 * Vector3.Scale(m.vertices[v + k] - pivot, new Vector3(s, s * sy, 1)); Color32 c = m.colors32[v + k];
                    if (Motion == TextMotion.Rainbow) { byte a = c.a; c = Color.HSVToRGB(Mathf.Repeat(i * 0.07f - now * 0.35f + (k == 1 || k == 2 ? 0.08f : 0), 1), 0.62f, 1); c.a = a; }
                    c.a = (byte)(c.a * Mathf.Clamp01(alpha)); m.colors32[v + k] = c;
                }
            }
            text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices | TMP_VertexDataUpdateFlags.Colors32);
        }
    }
}
