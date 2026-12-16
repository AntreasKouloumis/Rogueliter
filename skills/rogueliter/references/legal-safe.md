# Taking the structure, not the game

Rogueliter takes run structures from other games and dresses them in the source game's own world. This file is the rule set for doing that without copying anyone's expression. It is design guidance, not legal advice: for a commercial release, ask a lawyer in the countries you sell in.

## What is free to use

In US law, rules and mechanics are not protected by copyright. The US Copyright Office says the idea for a game, its name and its methods of play are not protected. In Tetris Holding v. Xio Interactive (2012), the court applied this, holding that copyright covers a game's artistic aspects and not its mechanical or utilitarian features.

So these are free: a score built from base, adds and multipliers; climbing targets; boss rounds with rule twists; a shop between rounds; modifier slots; rarity tiers.

## What is not

The same case shows where the line is. Xio's Mino copied Tetris on purpose and claimed to take only rules, but the court found it copied protected expression: the look of the pieces, their colours, the board's dimensions and other visual choices that the rules did not require. Look and feel counts.

Never take, from any game:

- **Names:** of the game, its items, its cards, its characters, its currencies, or its jargon for the score stages (for example, Balatro's "Chips" and "Mult" wording).
- **Text:** card or item descriptions, flavour text, tutorial lines.
- **Art and presentation:** sprites, card frames, the colour palette, the screen layout, fonts, the way numbers animate, UI shapes, sounds and music.
- **Trademarks and trade dress:** anything a player would recognise as that game's branding.

## How Rogueliter names things

Build all vocabulary from the source game. In roguelite Minesweeper, the base value is not "chips", it might be "cleared tiles"; a multiplier is a "detector" or a "flag streak". The theme of the source game supplies every name, icon and colour. If a name would make a player think of another game, replace it.

## Check before handing over a design

- Every name, term and label comes from the source game's world, or is a plain word.
- No card, item or screen layout mirrors another game's.
- The design doc lists its structural influences by name (crediting is fine), and says that no expression was taken.

## Sources

- [US Copyright Office: Games](https://www.copyright.gov/register/tx-games.html)
- [Tetris Holding v. Xio Interactive, opinion, D.N.J. 2012](https://cases.justia.com/federal/district-courts/new-jersey/njdce/3:2009cv06115/235418/61/0.pdf)
- [Loeb and Loeb: summary of Tetris Holding v. Xio Interactive](https://www.loeb.com/en/insights/publications/2012/06/tetris-holding-llc-v-xio-interactive-inc)
