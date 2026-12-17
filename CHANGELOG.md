# Changelog

## Unreleased

- Agent skill (SKILL.md): finds the core action, maps it to a scoring event, designs the run layer, names everything from the source game, then hands the design to WaterCrack.
- References: run structure, taking the structure but not the expression (with the Tetris v. Xio opinion and the US Copyright Office on games), and balance checks after Slay the Spire's pick-rate and win-rate method.
- Unity runtime package: ScorePipeline, ModifierSlots, SimpleModifier, RunState, TargetCurve, SeededRandom and BuildStats, with Edit Mode tests for the scoring order, determinism and build statistics.
- Claude Code plugin wrapper with the /rogueliter command.
- Plain Minesweeper sample: seeded classic Minesweeper with no score or runs, the basic game to turn into a roguelite, with every reveal, flag, win and loss exposed as an event.
