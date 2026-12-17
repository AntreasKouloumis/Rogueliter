# Plain Minesweeper

Classic Minesweeper: one board, reveal and flag, win or lose. No score, no runs, no modifiers. It is the basic game the Rogueliter skill turns into a score-attack roguelite.

## Use

1. Import the sample from **Window > Package Manager > Rogueliter > Samples**.
2. Pick **Tools > Rogueliter Lab > Build Plain Minesweeper Scene**. It saves `Assets/RogueliterLab/PlainMinesweeper.unity`.
3. Press Play. Left-click reveals, right-click or F flags, R starts a new board.

## Turning it into a roguelite

Ask your agent to turn this Minesweeper into a roguelite, or run `/rogueliter` in Claude Code. The rules live in `MinesweeperBoard`, which is seeded, so a run can replay any board. `PlainMinesweeper` raises an event for every reveal, flag, mine hit, win and new board; a run layer hooks into those, for example with each revealed cell as the scoring event in the package's `ScorePipeline`.
