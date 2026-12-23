Shader "ScoreText/ScoreText"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Fx.cginc"
            // a: heat, style, width/height, seconds since the burst.  b: core colour.  c: burst strength.
            half4 frag(V i) : SV_Target
            {
                float heat = i.a.x, style = i.a.y, wide = i.a.z, since = i.a.w, t = _FxTime; float2 uv = i.uv.xy, p = (uv - 0.5) * float2(wide, 1); half3 outer = i.color.rgb, core = i.b.rgb, col = outer; float a = 0, edge = smoothstep(0, 0.12, uv.x) * smoothstep(1, 0.88, uv.x);
                if (style < 0.5)                                              // fire
                {
                    float2 q = float2(p.x * 2.4, uv.y * 1.7 - t * 1.25); q.x += (Noise(q * 1.7 + 9) - 0.5) * 0.55; float n = Fbm(q * 1.9) * 0.7 + Noise(q * float2(5, 2.6)) * 0.3, tall = heat * 0.80 * edge * (1 - pow(abs(uv.x * 2 - 1), 3) * 0.8), f = tall * (0.42 + n * 0.95) - uv.y;
                    a = Edge(f) * step(0.01, heat); col = lerp(outer, core, Edge(f - 0.13 - 0.05 * n)); col = lerp(col, half3(1, 1, 0.92), Edge(f - 0.40 - 0.05 * n)); float2 g = float2(p.x * 7, uv.y * 7 - t * 3.2), id = floor(g); float sp = Edge(0.09 * Hash(id) - length(frac(g) - 0.5 - 0.3 * (Hash(id + 7) - 0.5))) * step(0.82, Hash(id + 3)) * step(uv.y, tall * 1.15); a = max(a, sp); a *= smoothstep(0, 0.05, uv.y); if (sp > 0.5) col = core;
                }
                else if (style < 1.5)                                         // turning rays
                {
                    float ang = atan2(p.y, p.x), len = length(p / float2(max(1, wide * 0.62), 1)), ray = Edge(sin(ang * 14 + t * 1.1) * 0.12), ray2 = Edge(sin(ang * 9 - t * 0.7) * 0.12 - 0.05); a = max(ray * 0.75, ray2) * smoothstep(0.52, 0.10, len) * saturate(heat * 1.6); col = lerp(outer, core, ray2 * 0.8);
                }
                else if (style < 2.5)                                         // echo rings
                {
                    float2 b = abs(p) - float2(wide * 0.5 - 0.5, 0) * 0.72; float len = length(max(b, 0)); for (int k = 0; k < 3; k++) { float f = frac(t * 0.8 + k / 3.0), r = 0.16 + f * 0.32; a = max(a, Edge(0.008 * (1.6 - f) - abs(len - r)) * (1 - f) * saturate(heat * 2)); } a = max(a, Edge(0.15 - len) * 0.16 * saturate(heat * 2)); col = lerp(outer, core, uv.x);
                }
                else                                                          // twinkling stars
                {
                    for (int k = 0; k < 2; k++) { float2 g = p * (5 + 4 * k) + float2(0, -t * (0.5 + 0.35 * k)), id = floor(g), o = frac(g) - 0.5 - 0.35 * (float2(Hash(id + 1), Hash(id + 5)) - 0.5); float tw = pow(0.5 + 0.5 * sin(t * 6 + Hash(id) * 50), 2), star = 0.13 * tw - sqrt(abs(o.x) * abs(o.y)) * 0.9 - length(o) * 0.35; float hit = Edge(star) * step(1 - 0.75 * heat, Hash(id + 11)); a = max(a, hit); if (hit > 0.5) col = k ? core : outer; } a *= edge * smoothstep(0, 0.15, uv.y) * smoothstep(1, 0.85, uv.y);
                }
                if (since < 1.2) { float e = 1 - pow(1 - saturate(since / 0.5), 3); float2 b = max(abs(p) - float2(wide * 0.5 - 0.5, 0) * 0.6 * (0.6 + 0.4 * e), 0); float ring = Edge(0.05 * (1 - e) * i.c.x - abs(length(b) - 0.08 - 0.40 * e)); float flash = pow(saturate(1 - since / 0.16), 2) * smoothstep(0.42, 0, length(b)) * 0.8; col = lerp(col, core, max(ring, flash)); a = max(a, max(ring, flash)); }
                return Finish(col, style < 0.5 ? a : a * edge, i);
            }
            ENDCG
        }
    }
}
