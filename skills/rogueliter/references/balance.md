# Balance checks

What to look for once a run structure has numbers. Each check has how to detect it, ideally with seeded simulation runs (the package's `BuildStats`), and the usual fix. The principle comes from Slay the Spire's designers: the aim is not that every modifier is equally strong, but that every one has a purpose and is a reasonable pick.

## dominant-synergy: one build wins everything

- **Detect:** across many seeded runs, one modifier or tag appears in more than a set share of winning builds (default 60%), or its win rate when picked is far above the rest.
- **Fix:** raise its rarity or price, make it compete for the same slot as its partners, or add a boss rule that checks it. Do not cut it to useless; give its rivals a reason to be picked.

## runaway-multiplier: the score escapes the curve

- **Detect:** in simulation, the score in later rounds outgrows the target curve by orders of magnitude, so the rest of the run has no tension. Watch for multipliers that multiply other multipliers, or that grow every event with no cap.
- **Fix:** make the target curve steeper in late rounds, apply growth per round instead of per event, or cap the stacking.

## dead-modifier: never picked, never wins

- **Detect:** pick rate when offered is low, and win rate when picked is no better than not picking it. In Mega Crit's terms, a card nobody picks is basically not in the game.
- **Fix:** give it a niche (a tag it enables), change what it applies to, or remove it.

## wall: a round that ends most runs

- **Detect:** a share of runs ending at one round, or one boss rule, far above the rounds around it.
- **Fix:** smooth the target step, or rewrite the boss rule to demand adaptation rather than punish all builds.

## no-choice shop

- **Detect:** the best purchase is the same in most shops (always the multiplier, always the reroll), or currency is so plentiful that players buy everything.
- **Fix:** slot limits, rising prices, interest for saving, or offers that compete for the same slot.

Hand the finished numbers to WaterCrack for the incentive check, so it can confirm the run rewards the play you intend.

## Sources

- [Game Developer: how Slay the Spire's devs use data to balance their roguelike deck-builder](https://gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder)
- [GDC Vault: Slay the Spire, Metrics Driven Design and Balance (Anthony Giovannetti, GDC 2019)](https://gdcvault.com/play/1025731)
- [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)
