# THE LAST OATH — Gothic HUD Art-Only Pack

This ZIP contains **11 individual transparent RGBA PNG sprite images** for the confirmed HUD redesign. No source code, Unity scenes, prefab files, or existing `.meta` files are changed by this package. Place the included `Assets/_Project/Art/Sprites/UI/GothicHUD` directory into your existing Unity project.

## Basis inspected in GitHub
Repository `Gisang2923/Creative-Project-AdaptiveBoss`, development branch `feature/presentation`, Unity 6000.3.12f1. Confirm the up-to-date branch and any local changes before Codex modifies the project. The existing HUD layout in `BossBattle.unity` is `PlayerHUD/HUDContent/HPTrack/HPFill`, `Emblem/SwordMark`, `Heal_01..03`, `Precision_01..05/Core`; boss uses `BossHealthBarUI`.

## Assets
- `Player/HUD_OathEmblem.png` — original Oath seal, no flask, no numeric label.
- `Player/HUD_HPFrame.png` and `HUD_HPFill.png` — separate metal track and red HP fill; for decreasing HP use Image Type `Filled`, method `Horizontal`, origin `Left` on the **fill** only.
- `Player/HUD_HealSegment_On.png` / `Off.png` — single charge capsule graphics to repeat for three heal slots, without numbers.
- `Player/HUD_Precision_Empty.png`, `On.png`, `Max.png`, `Locked.png` — individual diamond sprites to use for the five Precision `Core` Images. `Max` is the crimson 5/5-ready visual.
- `Boss/HUD_BossHPFrame.png` / `HUD_BossHPFill.png` — boss's thin silver frame and separate crimson fill. The boss name is NOT baked into an image; retain the existing `???` or `종결` TMP label logic.

## Exact Codex handoff
1. Read the repository-root `AGENTS.md` and follow it without exception. Check the active branch, `git status`, current scene and files, and do not overwrite existing local changes. Do not commit/push without explicit permission.
2. Inspect `Assets/_Project/Scenes/BossBattle.unity`, `PlayerHUDView.cs`, `BossHealthBarUI.cs`, `PlayerHeal.cs`, `PlayerPrecisionStack.cs`, `PlayerProgressionRuntime.cs`, and all actual Inspector references. **Do not infer the current code from this document; verify actual current code.**
3. Replace appearance ONLY using included PNGs. Preserve all existing gameplay rules, event hookups and behavior (Health.OnHealthChanged, heal charge consumption, Precision gain/5-stack readiness/consumption/disabled states, HP growth, boss identity and HP). Preserve existing dialogue/cutscene HUD visibility and UI reference object identities.
4. Reuse existing `HPTrack/HPFill`, `Heal_01..03`, `Precision_01..05/Core`, `Emblem/SwordMark`, boss health and boss-name components. Avoid creating parallel combat/HUD state sources. If sprite-state switching requires new display logic, add it in a presentation-only script with minimal changes and keep Inspector serialized references.
5. Ensure all Sprite imports use `Sprite (2D and UI)` with alpha enabled, and frame/fill layers are correctly ordered. For fills, use Unity UI `Image.Type = Filled`, `Horizontal`, `Origin = Left` while keeping Health fillAmount as currently updated. Watch the empty frame's central dark recess: the red fill must be ABOVE this dark track, while the frame's visible metal boundaries stay unobscured.
6. Use Unity Editor APIs and an isolated Editor command, if necessary, rather than editing serialized `.unity` and `.prefab` YAML by raw strings. Preserve `.meta` GUIDs and avoid changes to systems outside this HUD task.
7. Verify in Play mode where possible: HP 100/50/0; heal counts 3/2/1/0; precision 0 through 5, crimson ready at 5/5, return to zero after Enhanced Heavy; Precision disabled; boss HP and names; dialogue/cutscene HUD hide/show; 1920×1080 and other game resolutions. If Play mode cannot run, mark them untested instead of claiming they passed.
8. Review git diff and report changed files, unchanged gameplay, manual Unity Inspector steps, tests and unverified items. Never force-push, reset, remove files, or create a commit without an explicit instruction.

## Visual mockups
`Previews/HUD_InGame_Mockup.jpg` shows a layout suggestion composed against the supplied battle screenshot; it is NOT a full game screenshot or a tested Unity render. `Previews/Player_Asset_Gallery.jpg` and `Boss_Asset_Gallery.jpg` are only art previews. Do not import gallery JPGs as sprites.

## Texture quality notes
The pieces are rendered in a detailed gothic painterly style with transparent edges. The frame ornaments should stay legible when downscaled. Since this is raster art with ornamental end caps, for significant length changes prefer preserving aspect ratio or 9-slice the FRAME if technically appropriate; never apply nine-slice to an Image set to Filled. Unity editor compilation and runtime validation are reserved for Codex/user.
