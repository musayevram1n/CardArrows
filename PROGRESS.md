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
