# Rogueliter for Unity

Runtime package for [Rogueliter](https://github.com/AntreasKouloumis/Rogueliter).

- `ScorePipeline`: base, add and multiply stages in a fixed order, with an event after each stage.
- `ModifierSlots` and `SimpleModifier` (a ScriptableObject for data-only modifiers).
- `RunState` and `TargetCurve`: rounds, targets, currency, win and loss.
- `SeededRandom`: deterministic SplitMix64, with forks per subsystem.
- `BuildStats`: pick rates, win rates and the share of winning builds per modifier, to flag dominant and dead modifiers.

Install from git: `https://github.com/AntreasKouloumis/Rogueliter.git?path=/Packages/com.ludograde.rogueliter`
