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

### 4. Tutorial, levels 1-3
- Level 1: 6 cards in one straight rank run (no stock needed); the hand always points at the next good card.
  GDD 9 (6 cards) wins over the GDD 4.2 table (8-10 cards), because it is the more specific rule.
- Level 2: 8 cards, one run that can change direction (teaches the rank rule); text only.
- Level 3: 10 cards in short runs, so the stock must be used; when no card can be taken the hand points at the stock.
- Texts are the GDD 9 sentences (`tutorial.1..3` in both JSON files), shown in the message line for the whole level.
- Note: levels 1-3 now look different from before (new generator settings).

### 5. Home screen and Baku level select
- Start: a **new player goes straight into level 1** (GDD 9: "no menu at first start"); a returning player sees
  the home screen.
- Home (`UI/HomeScreen.cs`): title, coins, current city, "Play - Level N" (continues at the highest open level),
  Levels, Settings.
- Level select (`UI/LevelSelectScreen.cs`): the 20 levels of the current city in a 4 x 5 grid. Locked = grey with
  a lock, open = number, hard (every 5th) = red circle, next level = yellow ring, best stars under each circle,
  city star total in the corner. Built for all 15 cities (`Meta/Cities.cs`), so after Baku it shows Istanbul, etc.
- Play screen: Menu button (top left), hearts and coins moved to a second row; win/lose panel got a Menu button.
- This is a plain level grid, not yet the scrolling travel map of GDD 5.4 (that is still open).

### 6. Settings screen
- `Meta/Settings.cs` (saved): music, sounds, vibration, card highlight (on by default), language.
- `UI/SettingsScreen.cs`: On/Off switches, language buttons English / Azərbaycan, version number.
  Changing the language reloads the texts and redraws the screen at once.
- Language: empty setting = device language (Azerbaijani device -> az, everything else -> en).
- Highlight off = no yellow glow on takeable cards (GDD 2.7 "hard mode").
- Music / sound / vibration switches are saved but do nothing yet: there is no audio or haptics until M5.
- Privacy policy, terms and "Restore purchases" are left for M6 (they need the IAP and the website).
- New test: en.json and az.json must have the same keys and no empty texts.

### 7. Animations
- Taken card flies in a small arc onto the table card, then the table card "pops".
- Drawing from the stock and using the joker also pop the table card.
- Blocked tap: card shakes, the blocking card flashes red (as before) and the lost heart pulses.
- Win/lose panel scales in; on a win the stars appear one by one.
- All animations are code-only (`UI/Anim.cs`), no Animator assets.
- Dev tool: menu `CardArrows > Export screen previews` renders Home, Levels, Settings and three play screens in
  en and az to `Logs/ScreenPreview/*.png` (in-memory save, real progress untouched). I used it to check the layout.
  It cannot show animations: those are **not visually checked**.
