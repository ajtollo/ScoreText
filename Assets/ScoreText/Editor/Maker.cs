using ScoreText.Demo;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static ScoreText.EditorTools.Kit;

namespace ScoreText.EditorTools
{
    static class Maker
    {
        /// A font preset with an outline and a hard shadow. The build keeps the outline because the material asset uses it.
        static Material Letters(string n, string outline, float width, string shadow, float sx, float sy, float soft = 0)
        {
            string p = Root + "Demo/Art/letters_" + n + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Face.material); AssetDatabase.CreateAsset(m, p); }
            m.EnableKeyword("OUTLINE_ON"); m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_OutlineColor", Hex(outline)); m.SetFloat("_OutlineWidth", width); m.SetFloat("_FaceDilate", width * 0.6f); m.SetColor("_UnderlayColor", Hex(shadow)); m.SetFloat("_UnderlayOffsetX", sx); m.SetFloat("_UnderlayOffsetY", sy); m.SetFloat("_UnderlayDilate", 0.25f); m.SetFloat("_UnderlaySoftness", soft); EditorUtility.SetDirty(m); return m;
        }
        static PinballBoard.Style S(string n, string wall, string top, string bot, string hotT, string hotB, string glow, string core, string accent, Material l, ScoreMotion m, GlowStyle g, TextMotion t) => new PinballBoard.Style { Name = n, Wall = Hex(wall), Top = Hex(top), Bottom = Hex(bot), HotTop = Hex(hotT), HotBottom = Hex(hotB), Glow = Hex(glow), Core = Hex(core), Accent = Hex(accent), Letters = l, Motion = m, Behind = g, Praise = t };
        public static void Make()
        {
            var c = UI; var demo = new GameObject("Demo").AddComponent<PinballBoard>(); demo.Cam = Cam;
            demo.Looks = new[]
            {
                S("Inferno", "2A0F1C", "FFFFFF", "FFD9A0", "FFF3B0", "FF5A1F", "FF3B14", "FFC83D", "FFC83D", Letters("inferno", "3A0A10", 0.22f, "12040A", 0.6f, -0.6f), ScoreMotion.Roll, GlowStyle.Fire, TextMotion.Slam),
                S("Casino", "0E4D3A", "FFF6CF", "E2A93B", "FFFFFF", "FFC21A", "1F7A58", "F6D365", "FFFFFF", Letters("casino", "5B2A00", 0.20f, "06281E", 0.7f, -0.7f), ScoreMotion.Drop, GlowStyle.Rays, TextMotion.Swing),
                S("Neon", "07051A", "E8FDFF", "35E7F2", "FFFFFF", "FF3DA5", "35E7F2", "FF3DA5", "FF3DA5", Letters("neon", "0E2A6B", 0.12f, "2358FF", 0, 0, 0.75f), ScoreMotion.Glitch, GlowStyle.Rings, TextMotion.Shake),
                S("Candy", "FFC2D9", "FFFFFF", "FF8FC0", "FFFBD6", "A66BFF", "FFFFFF", "FFE45C", "FFE45C", Letters("candy", "8A2D6B", 0.24f, "C04C8E", 0.5f, -0.8f), ScoreMotion.Pop, GlowStyle.Sparks, TextMotion.Jelly),
            };
            demo.Glow = Add<ScoreGlow>(c, "glow", 0, 70, 1800, 640); demo.Glow.raycastTarget = false;
            var title = Label(c, "High score", 0, 420, 1200, 130, 90, Color.white); demo.Title = title.gameObject.AddComponent<TextFx>(); demo.Title.Motion = TextMotion.Wave; demo.Title.Strength = 0.6f;
            demo.Score = Add<RollingScore>(c, "score", 0, 40, 1600, 300); demo.Score.Font = Face; demo.Score.Size = 250; demo.Score.Glow = demo.Glow;
            demo.Praise = Label(c, "", 0, 255, 1400, 180, 150, Color.white).gameObject.AddComponent<TextFx>(); demo.Praise.Hold = 1.3f; demo.Praise.Stagger = 0.03f; demo.Praise.PlayOnEnable = false; demo.Combo = Label(c, "", 0, -185, 900, 110, 84, Color.white);
            string[] n = { "Bumper", "Ramp", "Multiball", "Jackpot" }; string[] col = { "4C6FFF", "17A673", "8E44DD", "FF3B5C" }; demo.Hits = new Button[4]; for (int i = 0; i < 4; i++) demo.Hits[i] = Btn(c, n[i], -540 + i * 360, -325, 330, 120, Hex(col[i]), Color.white, 56);
            demo.Look = Btn(c, "Look: Inferno", -190, -465, 440, 92, Color.white, Hex("231942"), 44); demo.LookName = demo.Look.GetComponentInChildren<TMP_Text>(); demo.Clear = Btn(c, "Clear", 250, -465, 260, 92, Color.white, Hex("231942"), 44);
        }
    }
}
