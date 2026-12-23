using UnityEngine;
using UnityEngine.UI;

namespace ScoreText
{
    public enum GlowStyle { Fire, Rays, Rings, Sparks }

    /// The effect behind a score. It grows with Heat and flashes on Burst().
    [AddComponentMenu("UI/Effects/Score Glow")]
    public class ScoreGlow : FxGraphic
    {
        public GlowStyle Style; [Range(0, 1)] public float Heat; public Color Core = new Color(1, 0.9f, 0.4f); float shown, burst = 9, power;
        public void Burst(float strength) { burst = 0; power = Mathf.Clamp(strength, 0.2f, 1.4f); }
        protected override void Tick(float dt) { shown = Mathf.Lerp(shown, Heat, 1 - Mathf.Exp(-dt * 6)); burst += dt; SetVerticesDirty(); }
        protected override void OnPopulateMesh(VertexHelper vh) { vh.Clear(); var r = GetPixelAdjustedRect(); float h = Application.isPlaying ? shown : Heat; if (h < 0.004f && burst > 1.2f) return; Quad(vh, r, color, new Vector4(h, (int)Style, r.width / Mathf.Max(1, r.height), burst), Linear(Core), new Vector4(power, 0, 0, 0)); }
    }
}
