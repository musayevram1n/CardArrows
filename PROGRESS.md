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

### 3. Boosters: Hint, Undo, Joker
- Rules in `Core/GameState.cs`: `Undo()` reverts the last take/draw/joker but **keeps lost lives** (GDD 6.2);
  `UseJoker()` puts a joker on the foundation that accepts any rank.
- Inventory in `Meta/Boosters.cs`: unlocks at level 5 (Hint), 10 (Joker), 15 (Undo); free 3 / 2 / 3 given once
  when the level is first reached; when the count is 0, pressing the button buys one for 60 / 90 / 40 coins.
- Hint (`Generation/HintFinder.cs`):
  1. first checks whether the level's planned solution still works from the current position (instant);
  2. otherwise runs the solver (`Generation/Solver.cs`, bit-mask DFS with memory, 600k-node limit);
  3. if the search is too big, shows any legal move (best effort);
  4. if the position is proven lost, it says so and **does not spend** the hint.
  Reason for step 1: the solver alone needed more than 2 million positions on some big levels (e.g. 246) from the
  start; with fewer cards left it is fast.
- The hint is shown by a pointing hand over the card (or over the stock button).
- UI was split into `App` (canvas, save, navigation) and screens (`GameScreen`, `EndPanel`, `CardView`, `Anim`).
