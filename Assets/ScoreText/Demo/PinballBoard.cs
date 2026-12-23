using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScoreText.Demo
{
    /// A pinball score board: small hits tick, big hits pour in, and praise lands on top.
    public class PinballBoard : MonoBehaviour, ITour
    {
        [Serializable] public class Style { public string Name; public Color Wall, Top, Bottom, HotTop, HotBottom, Glow, Core, Accent; public Material Letters; public ScoreMotion Motion; public GlowStyle Behind; public TextMotion Praise; }
        public Style[] Looks; public RollingScore Score; public TextFx Praise, Title; public Button[] Hits; public Button Look, Clear; public TMP_Text LookName, Combo; public Camera Cam; public ScoreGlow Glow; int look, combo; float last = -9; long[] points = { 150, 2500, 48000, 1250000 };
        static readonly string[] small = { "Nice!", "Good!", "Tasty!" }, big = { "Fantastic!", "Unreal!", "On fire!" };
        void Start() { for (int i = 0; i < Hits.Length; i++) { int k = i; Hits[i].onClick.AddListener(() => Hit(k)); } Look.onClick.AddListener(() => SetLook((look + 1) % Looks.Length)); Clear.onClick.AddListener(() => { Score.Set(0); combo = 0; Combo.text = ""; Title.Play(); }); SetLook(0); Score.Set(12480); }
        public void Hit(int k)
        {
            combo = Time.unscaledTime - last < 2.2f ? combo + 1 : 1; last = Time.unscaledTime; Score.Add(points[k] * Mathf.Min(combo, 5)); Combo.text = combo > 1 ? "x" + Mathf.Min(combo, 5) + " combo" : "";
            Praise.Play(k == 3 ? "JACKPOT!" : k == 2 ? big[combo % 3] : k == 1 ? small[combo % 3] : "+" + points[0] * Mathf.Min(combo, 5));
        }
        public void SetLook(int k)
        {
            look = k; var s = Looks[k]; LookName.text = "Look: " + s.Name; Cam.backgroundColor = s.Wall; Score.Top = s.Top; Score.Bottom = s.Bottom; Score.HotTop = s.HotTop; Score.HotBottom = s.HotBottom; Score.FontMaterial = s.Letters; Score.Motion = s.Motion; Score.Restyle(); Glow.Style = s.Behind; Glow.color = s.Glow; Glow.Core = s.Core;
            Praise.Motion = s.Praise; var t = Praise.GetComponent<TMP_Text>(); t.fontSharedMaterial = s.Letters; t.color = s.Accent; t = Title.GetComponent<TMP_Text>(); t.fontSharedMaterial = s.Letters; t.color = s.Top; Title.Play(); Combo.fontSharedMaterial = s.Letters; Combo.color = s.Accent;
        }
        public IEnumerator Tour(Func<string, IEnumerator> shot)
        {
            WaitForSecondsRealtime W(float s) => new WaitForSecondsRealtime(s);
            Hit(1); yield return W(0.25f); yield return shot("ScoreText-1-running"); yield return W(0.4f); Hit(2); yield return W(0.35f); Hit(3); yield return W(0.55f); yield return shot("ScoreText-2-jackpot"); yield return W(3); yield return shot("ScoreText-3-landed"); if (Score.Shown != Score.Target) Debug.LogError("score did not land: " + Score.Shown + " of " + Score.Target);
            for (int k = 1; k < Looks.Length; k++) { SetLook(k); Hit(2); yield return W(0.3f); Hit(3); yield return W(0.75f); yield return shot("ScoreText-look-" + Looks[k].Name.Replace(" ", "-")); yield return W(1.2f); }
        }
    }
}
