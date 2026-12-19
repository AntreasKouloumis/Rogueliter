<p align="center"><img src=".github/icon.png" width="96" alt="Rogueliter"></p>

# Rogueliter

Turns a simple game into a roguelite with multipliers, modifiers and boss rules.

**Any game, one more run.** Part of [LudoGrade](https://github.com/AntreasKouloumis/LudoGrade).

## What it does

- Finds the core action of a simple game (revealing a tile, sinking a cup, placing a digit) and turns it into a scoring event.
- Designs the run around it: a base, add and multiply score, targets that climb faster than the base score, boss rules that break habits, a shop and 20 to 40 modifiers with rarities and synergy tags.
- Names everything from the source game's own world, never from another game.
- Checks the numbers for dominant synergies, runaway multipliers, dead modifiers and walls, then hands the design to [WaterCrack](https://github.com/AntreasKouloumis/WaterCrack) for the incentive check.
- Scaffolds it in Unity with the Rogueliter package.

## Install

**Agent skill.** In the open [Agent Skills](https://agentskills.io) format, so it runs in Claude Code, Codex, Cursor, GitHub Copilot and other agents that read SKILL.md files. Copy `skills/rogueliter` into your agent's skills folder (for Claude Code: `.claude/skills/`), or:

```
npx skills add AntreasKouloumis/Rogueliter
```

**Unity package (optional).** Score pipeline, modifier slots, run state, seeded random and build statistics. In Unity, **Window > Package Manager > + > Install package from git URL...**:

```
https://github.com/AntreasKouloumis/Rogueliter.git?path=/Packages/com.ludograde.rogueliter
```

Requires Unity 6.0 or newer.

## Use

Ask your agent to make the roguelite version of a game ("roguelite Minesweeper"), or run `/rogueliter` in Claude Code. You get a design doc with worked scoring examples, a target table, boss rules, the shop, the modifier list, balance notes and a naming check, plus optional Unity scaffolding.

## Sources

- [Game Informer: interview with Balatro's creator LocalThunk (2024)](https://www.gameinformer.com/interview/2024/03/21/balatro-was-almost-called-joker-poker-and-other-details-from-its-creator)
- [Game Developer: how Slay the Spire's devs use data to balance their roguelike deck-builder](https://gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder)
- [US Copyright Office: Games](https://www.copyright.gov/register/tx-games.html)
- [Tetris Holding v. Xio Interactive, D.N.J. 2012](https://cases.justia.com/federal/district-courts/new-jersey/njdce/3:2009cv06115/235418/61/0.pdf)

## Status

In development. Skill, references and package are in place; the Plain Minesweeper sample is in place; roguelite Minesweeper, built from the tool's output, comes next.

## License

MIT. See [LICENSE](LICENSE).
