# CLAUDE.md: instructions for Claude Code in this project

## Who you work with
- The owner is not a professional programmer. Explain what you did in short, plain **Azerbaijani**. Code, comments, commit messages and file names stay in English.
- Before a big change, say in 2–3 sentences what you plan to do. Ask only when a decision is really the owner's (game design, money, store, anything public).
- The owner tests in the Unity Editor on **Windows** and on an **iPhone through AltStore**. There is **no Mac**: never suggest steps that need Xcode on a local Mac, except for the final App Store release (see GDD §15.5).

## Read first
- `GDD.md` is the source of truth for every game rule, number and screen. If code and GDD disagree, ask; do not silently change the design.
- When the owner and you agree on a design change, update `GDD.md` in the same commit.

## Project facts
- Game: **Card Arrows**, a solitaire (TriPeaks) + arrow puzzle hybrid. Portrait, 2D, iOS first.
- Engine: Unity 6 LTS (version in `ProjectSettings/ProjectVersion.txt`). UI with uGUI.
- Reference prototype (HTML/JS, working rules and level generator): `docs/prototype/index.html`, tab "4A · Kart oxları" (functions `cardGen`, `rayClear`, `cardCanTake`, `cardAnyMove`). Port its logic to C#; do not invent new rules. Ignore the other two tabs.

## Architecture rules
1. **Game logic is plain C#** (no `MonoBehaviour`, no `UnityEngine` types) in `Assets/Scripts/Core`, `Assets/Scripts/Generation`, `Assets/Scripts/Meta`. Views in `Assets/Scripts/UI` only call into it.
2. **Determinism:** use our own seeded PRNG (`Core/Prng.cs`), never `UnityEngine.Random` or `System.Random`, in anything that builds levels.
3. **Build scenes from code** as far as reasonable: one `Main` scene, UI panels and prefabs created or wired by script, so the owner has little manual Editor work. When a manual Editor step is unavoidable, give exact click-by-click steps.
4. **Services behind interfaces** (`IAdsService`, `IIapService`, `IAnalyticsService`, `ISaveService`, `IAudioService`, `IHaptics`). Use mock implementations until milestone M6.
5. **Tests:** every rule in `Core` and `Generation` gets EditMode tests (`Assets/Tests/EditMode`). The level generator must have a test that generates many seeds and proves each level is solvable with the planned move order.
6. Keep files small and focused. No third-party packages without asking.
7. Text the player sees comes from localization files (`Assets/Resources/Localization/<lang>.json`), never hard-coded strings.

## Workflow
- Work milestone by milestone (GDD §16). At the end of each step: make sure the project compiles, tests pass, then commit with a clear English message and push.
- Check Unity compile errors yourself by reading the Editor log: `%LOCALAPPDATA%\Unity\Editor\Editor.log` on Windows.
- The iOS test build runs only by hand: GitHub → Actions → "iOS test build" → Run workflow. Do not start it for every small change; it spends limited macOS minutes. Tell the owner when a build is worth testing on the phone.

## Never
- Never commit secrets: `.ulf` license files, passwords, Apple keys (`.p8`, `.p12`), `.env`.
- Never edit `.github/workflows/ios-build.yml` signing settings without asking.
- Never change Bundle ID, product name or prices without the owner's OK.
