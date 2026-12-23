# Score Text

Numbers that run smoothly to their new value and land with a slam, plus eight animations for any text.

![Score Text](docs/ScoreText-2-jackpot.jpg)

The demo is a pinball score board.

**[See it moving and read the guide](https://claude.ai/artifact/SzBFzU7QzjyhRjT73rabr7#score-text)**

## Looks

Demo looks: **Inferno, Casino, Neon, Candy**. Digits: Roll, Pop, Drop, Glitch. Glow: Fire, Rays, Rings, Sparks. Text: Slam, Jelly, Wave, Shake, Typewriter, Rainbow, Swing, Zoom.

## Use it

1. Add **UI > Effects > Rolling Score** to an empty UI object and set its `Font`. Call `Add(500)`.
2. Optional: put a **Score Glow** behind it and assign it to `Glow`. It heats up as points pour in.
3. For any other text, add **Text Fx** to a TextMeshPro object and call `Play("Nice!")`.

**Try changing:** `Speed`, `Punch` and `Motion` on the Rolling Score.

## Which part does what

| File | Job |
|---|---|
| `Assets/ScoreText/Runtime/RollingScore.cs` | Motion: rolling digits, springs, heat |
| `Assets/ScoreText/Runtime/TextFx.cs` | Procedural animation: moves every letter's corners |
| `Assets/ScoreText/Runtime/ScoreText.shader`, `ScoreGlow.cs` | Shader: fire, rays, rings, stars and the landing burst |

## Get it

- **In another project:** import `Export/ScoreText.unitypackage`
- **Here:** open this folder in Unity and play `Assets/ScoreText/Demo/Demo.unity`
- **Rebuild the demo or the package:** use the **Score Text** menu in Unity

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Assets/ScoreText/Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
