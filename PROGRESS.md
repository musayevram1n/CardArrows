# PROGRESS

Work log for the autonomous session of 22 Dec 2026 (owner away, no questions asked).
Each task: compile check, EditMode tests in batch mode, separate commit, push to main.

## Decisions

### 1. Arrows and suits as code-drawn sprites
- Chose code-drawn sprites (`Assets/Scripts/UI/Icons.cs`) over TextMeshPro: TMP needs its
  "Essential Resources" imported by hand and a font asset that contains the glyphs; sprites need nothing.
- Icons: arrow, 4 suits, heart (lives), star, lock, pointing hand, coin, circle, rounded rectangle
  (9-sliced, used for cards and buttons). All white, tinted in code.
- Dev tool: menu `CardArrows > Export icon preview` writes the icons as PNG to `Logs/IconPreview/`.

### 2. Saving progress (PlayerPrefs)
- `Meta/Progress.cs` (pure C#) behind `ISaveService`; `Services/PlayerPrefsSaveService.cs` stores it.
  Saved: highest unlocked level, best stars per level, coins. Flushed after each win and when the app pauses.
- GDD 15.3 says a JSON file in `persistentDataPath`; you asked for PlayerPrefs. Because of the interface,
  switching later means one new class.
- Coins: full reward (10 + 5 x stars, x2 on hard levels) only on the **first** win of a level; replays pay only
  for newly earned stars. Reason: otherwise level 1 could be replayed for endless coins. City bonus (+100) once,
  on the first win of level 20, 40, ...
- The game opens at the highest unlocked level (until the home screen exists).
