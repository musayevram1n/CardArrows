# Balance tool (bots)

Editor only: nothing here goes into the game build.

| File | What it does |
|---|---|
| `Bot.cs` | Plays a deal with the real rules. **Naive** takes any card that fits. **Smart** looks for the longest run it can see and overlooks something now and then. Neither uses boosters, taps blocked cards or knows the stock. |
| `Targets.cs` | Target win rates (GDD 4.2). Win rate = average of both bots, first try, no boosters. |
| `DealStats.cs` | Win rates of one deal and its star thresholds. |
| `Tuner.cs` | Makes deals until 8 of them hit the target of a level. |
| `Baker.cs` | Does that for all levels and builds the text of `levels.json`. |
| `DifficultyReport.cs` | Plays the finished file again with other random games and writes `docs/difficulty.md`. |

## How to use (Unity menu)

1. **CardArrows > Bake levels.json** makes and balances all 300 levels (8 deals each). Takes 10-30 minutes.
   Needed after any change to the generator, the hidden luck (`HiddenLuck`, `LuckProfile`), the bots or the targets.
2. **CardArrows > Balance report** checks the file and writes `docs/difficulty.md` (about 5 minutes). The console lists levels outside the target.

Batch mode: `Unity.exe -batchmode -quit -projectPath <copy of the project> -executeMethod CardArrows.EditorTools.LevelBaker.Bake`
(or `BalanceReport.Export`). Use a copy if the editor has the project open.

Baking is deterministic: the same code always makes the same file. New deals change what players see, so bake only on purpose.
The numbers come from bots. Real players will differ: compare with `level_complete` / `level_fail` from analytics later.
