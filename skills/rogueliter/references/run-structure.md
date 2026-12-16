# Run structure

The parts of a score-attack roguelite run, in the order a player meets them. Rogueliter maps a basic game onto these parts. Each part names what it does, the design choices it needs, and how it connects to the others.

Balatro's creator has said its largest influence was Luck Be a Landlord, a roguelike with no enemy where the goal is a high score, and that its card rules came from the shedding game Big Two rather than poker. That lineage is the template: one repeatable scoring action, a target that climbs, and modifiers that bend the score.

## 1. scoring-event: the action that scores

- **What:** The single action from the source game that produces a score: clearing a Minesweeper region, sinking a cup in beer pong, completing a Sudoku row.
- **Choices:** what counts as one event; what the base value of an event is; how many events fit in one round.
- **Rule:** the scoring event must be the source game's core action, unchanged. If players can score without doing it, the remix has lost its source.

## 2. score-formula: base, add, multiply

- **What:** Every event's score goes through fixed stages: base value, then additive bonuses, then multipliers, in that order, and the round total is the sum.
- **Choices:** what feeds the base (the event's own size or difficulty), what feeds the adds, what feeds the multipliers.
- **Rule:** keep the order fixed and visible, and show each stage as it resolves; the climb from small numbers to huge ones is the payoff. The Rogueliter package's `ScorePipeline` runs the stages in this order and raises an event per stage for JuicePack to hook into.

## 3. target-curve: what you must reach

- **What:** Each round has a score target; missing it ends the run. Targets climb faster than a player's base score so that modifiers become necessary.
- **Choices:** rounds per stage, the growth factor between rounds, where boss rounds sit.
- **Rule:** the first rounds should be winnable with no modifiers; by the middle of a run, a run without synergy should fail. Check with the simulator (balance.md).

## 4. boss-rules: a twist that breaks a habit

- **What:** Boss rounds add a rule that blocks one common strategy for that round only: a scoring event type that counts for nothing, a smaller hand, a hidden board.
- **Choices:** a pool of boss rules, each written against a strategy the player is likely to have.
- **Rule:** a boss rule should demand adaptation, not end runs at random. If one boss rule kills most builds, it is a wall, not a twist.

## 5. shop: spend to change your build

- **What:** Between rounds the player spends currency earned from scoring on modifiers, upgrades to the base actions, and rerolls.
- **Choices:** currency per round (and interest for saving, if any), slot limits, prices, how many offers, reroll cost.
- **Rule:** a limit on modifier slots forces choices; without one, the best play is to buy everything.

## 6. modifiers: the build

- **What:** Persistent effects that change scoring: add to base, add to adds, multiply, retrigger, or change the rules of the source game.
- **Choices:** the modifier pool, their rarity tiers, and their synergy tags.
- **Rule:** every modifier needs a build it belongs to. Mega Crit's measure for Slay the Spire is the useful one: a card that players rarely pick is effectively not in the game, and a card that shows up in too many winning decks is too strong.

## 7. rarity-tiers and synergy-tags

- **What:** Rarity controls how often a modifier is offered; tags group modifiers that combo (all that care about a certain board shape, all that grow over the run).
- **Rule:** each tag needs enough members to build around, and each tag's best combo should be strong but not reachable every run.

## Sources

- [Game Informer: Balatro was almost called Joker Poker (interview with LocalThunk, 2024)](https://www.gameinformer.com/interview/2024/03/21/balatro-was-almost-called-joker-poker-and-other-details-from-its-creator)
- [GamesRadar: Balatro's creator on Luck Be a Landlord as its largest influence](https://www.gamesradar.com/astonishingly-balatros-creator-had-never-even-played-slay-the-spire-and-intentionally-cut-myself-off-from-roguelikes-to-create-the-best-game-possible)
- [Game Developer: how Slay the Spire's devs use data to balance their roguelike deck-builder](https://gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder)
