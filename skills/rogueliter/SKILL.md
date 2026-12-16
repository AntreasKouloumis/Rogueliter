---
name: rogueliter
description: Turns a simple game (Minesweeper, Sudoku, beer pong, Snake) into a score-attack roguelite design, with a base-add-multiply scoring pipeline, climbing targets, boss rules, a shop and modifiers, all named from the source game's own world, plus Unity scaffolding. Use when the user wants to remix a game into a roguelite, add a run structure or multipliers to a game, or make a game Balatro-like.
---

# Rogueliter

Take a basic game and design the roguelite version of it: the same core action, now feeding a score that climbs through multipliers, against targets that climb faster, with a shop of modifiers between rounds. Everything is named from the source game. Then hand the design to WaterCrack for the incentive check.

## What you need

- **The source game.** Its rules, its core action and its theme. If it is the user's own game, read its code.
- **The platform and session length.** A phone game wants short runs; a PC game can run longer.
- **Any constraints.** Art style, existing systems to keep, a target run length.

If the user only names a game ("make roguelite Minesweeper"), assume a single-player PC game with 20 to 30 minute runs, say so, and go on.

## Step 1: Find the core action

Name the one action a player repeats most in the source game and that the game is about: revealing a tile, placing a digit, throwing a ball. That action stays exactly as it is. List what makes one instance of it better than another (size, difficulty, risk, accuracy): those become the inputs to the score.

## Step 2: Map it to a scoring event

Using [references/run-structure.md](references/run-structure.md), define:

1. The **scoring event**: what one instance of the core action scores, and its base value.
2. The **score formula**: base, then adds, then multipliers, in that fixed order. Say what feeds each stage.
3. A **round**: how many actions or how much time a round gives, and what ends it.

Show three worked examples of an event being scored, from a plain one to a lucky one, with the numbers.

## Step 3: Design the run layer

Still following run-structure.md:

1. **Target curve:** the target per round for a full run, as a table. Round 1 must be winnable with no modifiers.
2. **Boss rules:** 6 to 10, each aimed at a strategy players will lean on.
3. **Shop:** currency per round, slot limit, prices, rerolls, and what is on offer.
4. **Modifiers:** 20 to 40 for a first version, each with its effect on the formula, its rarity, its tags and the build it belongs to. Make sure every tag has enough members to build around.

Then check the numbers against [references/balance.md](references/balance.md): run the target curve against a few plausible builds by hand, or with the package's simulator, and flag dominant synergies, runaway multipliers, dead modifiers and walls.

## Step 4: Name everything from the source game

Follow [references/legal-safe.md](references/legal-safe.md). Take structure only. Every name, label, icon idea and colour comes from the source game's world or is a plain word. Never reuse another game's names, card text, art, palette or score-stage wording. Run the checklist at the end of that file and include the result in the design doc.

## Step 5: Hand off

1. Write the design doc: the source game and its core action, the scoring formula with worked examples, the target table, boss rules, shop, the modifier list, the balance notes and the naming check.
2. Offer Unity scaffolding with the Rogueliter package (`https://github.com/AntreasKouloumis/Rogueliter.git?path=/Packages/com.ludograde.rogueliter`, after asking): a `ScorePipeline` wired to the scoring event, `ModifierSlots`, `RunState` with the target table, and a `SeededRandom` for reproducible runs. Hook JuicePack to the pipeline's stage events so each stage of the score can be felt.
3. Hand the design to the WaterCrack skill if it is installed: give it the design doc and the intended behaviours (use the core action well, build toward a synergy, adapt to boss rules), and include its findings. If it is not installed, say that the incentive check is still to do.

## Limits

- The legal guidance is design practice, not legal advice. For a commercial release, the user should check with a lawyer where they sell.
- Balance from a design doc is a first pass; the numbers are only settled by simulated and real runs.
