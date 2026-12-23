using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ScoreText
{
    public enum ScoreMotion { Roll, Pop, Drop, Glitch }

    /// A number that runs smoothly to its new value. Digits roll like a counter, swell while points pour in, and land with a slam.
    [AddComponentMenu("UI/Effects/Rolling Score")]
    public class RollingScore : MonoBehaviour
    {
        public TMP_FontAsset Font; [Tooltip("Optional outline or glow preset of that font")] public Material FontMaterial; public float Size = 180; public ScoreMotion Motion;
        public Color Top = Color.white, Bottom = new Color(1, 0.85f, 0.4f), HotTop = new Color(1, 0.95f, 0.5f), HotBottom = new Color(1, 0.25f, 0.1f);
        [Tooltip("How fast the number catches up")] public float Speed = 4.5f; [Range(0, 2)] public float Punch = 1; public bool Commas = true; [Tooltip("Width of a digit, compared with Size")] public float DigitWidth = 0.47f;
        [Tooltip("Optional effect behind the number")] public ScoreGlow Glow;
        public long Target { get; private set; } public double Shown { get; private set; } /// 0 calm, 1 on fire.
        public float Heat { get; private set; } public event Action<long> Landed;
        class Col { public RectTransform Root; public TextMeshProUGUI A, B; public int Digit = -1; public float Y, VY, Quiet = 1, Born; public Spring Size = new Spring(1), Tilt; }
        readonly List<Col> cols = new List<Col>(); readonly List<TextMeshProUGUI> commas = new List<TextMeshProUGUI>(); Spring all = new Spring(1); float width; bool running; RectTransform holder; double startGap = 1;

        public void Add(long points) => RunTo(Target + points);
        public void RunTo(long value)
        {
            double gap = Math.Abs(value - Shown); Target = value; running = true; startGap = Math.Max(1, gap); Heat = Mathf.Min(1, Heat + Mathf.Clamp01((float)(Math.Log10(gap + 1) / 6)) * 0.8f); all.Speed += 2 * Punch;
        }
        public void Set(long value) { Target = value; Shown = value; running = false; Heat = 0; }

        void Awake() { holder = new GameObject("digits", typeof(RectTransform)).GetComponent<RectTransform>(); holder.SetParent(transform, false); }
        /// Call after changing the font, material or size.
        public void Restyle() { foreach (var c in cols) { Dress(c.A); Dress(c.B); } foreach (var c in commas) Dress(c); }
        void Dress(TextMeshProUGUI t) { if (Font) t.font = Font; if (FontMaterial) t.fontSharedMaterial = FontMaterial; t.fontSize = Size; t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.NoWrap; t.enableVertexGradient = true; t.rectTransform.sizeDelta = new Vector2(Size, Size * 1.4f); }
        TextMeshProUGUI Text(Transform p) { var t = new GameObject("digit", typeof(RectTransform)).AddComponent<TextMeshProUGUI>(); t.transform.SetParent(p, false); Dress(t); return t; }
        static string[] names = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.04f), time = Time.unscaledTime;
            if (running)
            {
                double gap = Target - Shown, step = gap * (1 - Math.Exp(-dt * Speed)), least = Math.Sign(gap) * dt * Math.Max(6, startGap * 0.05); if (Math.Abs(step) < Math.Abs(least)) step = least;
                if (Math.Abs(step) >= Math.Abs(gap)) { Shown = Target; running = false; all.Speed += (4 + 5 * Heat) * Punch; foreach (var c in cols) c.Size.Speed += 3 * Punch; if (Glow) Glow.Burst(0.4f + Heat); Landed?.Invoke(Target); } else Shown += step;
            }
            else Heat = Mathf.MoveTowards(Heat, 0, dt * 0.35f);
            double left = Math.Abs(Target - Shown); long whole = (long)Math.Floor(Shown + 1e-6); int n = whole.ToString().TrimStart('-').Length; while (cols.Count < n) { var r = new GameObject("column", typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(holder, false); cols.Add(new Col { Root = r, A = Text(r), B = Text(r) }); cols[cols.Count - 1].Size.Value = 0; }
            float w = Size * DigitWidth, gapW = Size * 0.20f, want = n * w + (Commas ? (n - 1) / 3 * gapW : 0); width = width == 0 ? want : Mathf.Lerp(width, want, 1 - Mathf.Exp(-dt * 12)); double pow = 1; int comma = 0; float x = width / 2 - w / 2;
            for (int i = 0; i < cols.Count; i++, pow *= 10)
            {
                var c = cols[i]; bool on = i < n; c.Root.gameObject.SetActive(on); if (!on) { c.Digit = -1; c.Size.Value = 0; continue; }
                if (i > 0 && i % 3 == 0 && Commas) { while (commas.Count <= comma) { var t = Text(holder); t.text = ","; commas.Add(t); } var k = commas[comma++]; k.gameObject.SetActive(true); k.rectTransform.anchoredPosition = new Vector2(x + w / 2 - gapW / 2, 0); Tint(k, 1, time, i); x -= gapW; }
                int d = (int)(Math.Floor(Math.Floor(Shown + 1e-6) / pow) % 10); double low = Shown % pow, frac = i == 0 ? Shown - Math.Floor(Shown + 1e-6) : Math.Max(0, low - (pow - 1)); double soft = i == 0 ? 0 : Math.Max(0, (low / pow - 0.8) * 5) * Math.Min(1, left / pow); frac = Math.Min(1, Math.Max(Math.Max(0, frac), soft)); c.Quiet += dt;
                if (d != c.Digit) { bool slow = c.Quiet > 0.09f; c.Digit = d; c.Quiet = 0; if (slow) { c.Size.Speed += 4.5f * Punch; c.Tilt.Speed += UnityEngine.Random.Range(-160f, 160f) * Punch; } if (Motion == ScoreMotion.Drop) { c.Y = Mathf.Max(c.Y, slow ? 0.38f : 0.08f); c.VY = 0; } }
                int next = (d + (Target >= Shown ? 1 : 9)) % 10; float f = (float)frac; var a = c.A; var b = c.B; b.gameObject.SetActive(Motion == ScoreMotion.Roll && f > 0.001f);
                if (Motion == ScoreMotion.Roll) { Put(a, names[d], f, 1); if (f > 0.001f) Put(b, names[(d + 1) % 10], f - 1, 1); Tint(a, Mathf.Cos(f * 1.5708f), time, i); if (f > 0.001f) Tint(b, Mathf.Sin(f * 1.5708f), time, i); }
                else
                {
                    bool noisy = Motion == ScoreMotion.Glitch && running && (left > pow || Hash(i, time) > 0.7f); a.text = names[noisy ? (int)(Hash(i + 9, time) * 9.99f) : d]; a.rectTransform.localScale = Vector3.one; var off = Vector2.zero; if (noisy) off = new Vector2(Hash(i, time + 3) - 0.5f, Hash(i, time + 7) - 0.5f) * Size * 0.13f;
                    if (Motion == ScoreMotion.Drop) { c.VY -= 22 * dt; c.Y += c.VY * dt; if (c.Y < 0) { c.Y = 0; c.VY = c.VY < -1.2f ? -c.VY * 0.35f : 0; } off.y = c.Y * Size * 0.8f; } a.rectTransform.anchoredPosition = off; Tint(a, 1, time, i);
                }
                c.Size.Goal = 1; float s = Mathf.Clamp(c.Size.Step(dt, 420, 17), 0, 1.7f); c.Tilt.Goal = 0; c.Tilt.Step(dt, 300, 14); float jig = Heat * Heat * Size * 0.022f;
                c.Root.anchoredPosition = new Vector2(x + (Mathf.PerlinNoise(time * 21, i * 5) - 0.5f) * jig * 2, (Mathf.PerlinNoise(i * 5, time * 23) - 0.5f) * jig * 2 + Mathf.Sin(time * 5 - i * 0.7f) * Size * 0.018f * (0.3f + Heat)); c.Root.localScale = new Vector3(s, s, 1); c.Root.localEulerAngles = new Vector3(0, 0, Mathf.Clamp(c.Tilt.Value, -14, 14)); x -= w;
            }
            for (int i = comma; i < commas.Count; i++) commas[i].gameObject.SetActive(false);
            all.Goal = 1 + 0.16f * Heat * Punch; holder.localScale = Vector3.one * Mathf.Clamp(all.Step(dt, 260, 13), 0.5f, 1.8f); if (Glow) Glow.Heat = Heat;
        }
        static float Hash(float i, float t) => Mathf.Repeat(Mathf.Sin(i * 12.9f + Mathf.Floor(t * 24) * 78.2f) * 43758.5f, 1);
        void Put(TextMeshProUGUI t, string s, float f, float side) { if (t.text != s) t.text = s; float a = f * 1.5708f; t.rectTransform.anchoredPosition = new Vector2(0, Mathf.Sin(a) * Size * 0.62f * side); t.rectTransform.localScale = new Vector3(1, Mathf.Max(0.02f, Mathf.Cos(a)), 1); }
        void Tint(TextMeshProUGUI t, float alpha, float time, int i) { float h = Mathf.Clamp01(Heat * 1.2f - 0.1f + Mathf.Sin(time * 9 - i) * 0.12f * Heat); Color a = Color.Lerp(Top, HotTop, h), b = Color.Lerp(Bottom, HotBottom, h); t.colorGradient = new VertexGradient(a, a, b, b); t.alpha = alpha; }
    }
}
