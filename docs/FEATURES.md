# Features

Open the menu with **F1** or **Insert**, or with the **MOD MENU** button on the game's main menu. The Player, Stats and World actions only work during a run; the status line at the bottom of the menu tells you if you need to start one first. The Unlocks tab works anywhere, including the main menu.

## Player

| Option | What it does |
|---|---|
| God mode | You take no damage and can't die; your HP is topped up every half second. |
| Infinite refreshes, skips and banishes | Keeps all three at 99 on level-up and shop screens. |
| Gold +1,000 / +10,000 / +1,000,000 | Adds gold to the current run. |
| +1 level / +5 levels / +10,000 XP | Levels you up straight away (you still pick the upgrades). |
| Silver +1,000 / +100,000 | Adds silver, the currency kept between runs. |
| Full heal | Restores your HP to max. |

## Stats

Each stat has `-` and `+` buttons that step through preset values, and a reset button.

**Multipliers** (1 = normal): Damage, Attack Speed, Move Speed, Size, Pickup Range, Gold Gain, XP Gain, Silver Gain, Crit Damage, Duration, Projectile Speed, Jump Height, Knockback, Lifesteal, Max HP, HP Regen, Enemy Amount, Enemy HP, Enemy Speed, Enemy Damage.
Steps: 0, 0.1, 0.25, 0.5, 0.75, 1, 1.5, 2, 3, 5, 10, 25, 50, 100, 1000.

**Added on top** (0 = normal): Projectiles, Bounces, Jumps (steps 0 to 50) and Crit Chance (0 to 1, where 1 = 100%).

Changes apply on top of your build and take effect immediately.

Presets:

- **One-Punch**: damage x1000
- **Speed Demon**: move speed x3, attack speed x5
- **Reset all**: everything back to normal

## World

| Option | What it does |
|---|---|
| Game speed | 0.1x to 5x. Applies whenever the menu is closed. |
| Freeze all enemies | Enemies stop moving until you turn it off. |
| Kill all enemies | Kills every enemy currently alive. |

## Unlocks

Changes your saved progress (the progression save) and saves it straight away, so it stays after a restart.

| Option | What it does |
|---|---|
| Unlock everything | All of the below, plus every other unlockable, and turns any items you had disabled back on. |
| Heroes & skins | Unlocks every character and skin. |
| Weapons, tomes & items | Unlocks every weapon, tome and item. |
| Hats | Unlocks every hat. |
| Achievements | Completes every achievement and claims its reward. |
| Max shop upgrades | Sets every permanent shop upgrade to its max level. |
| Max hero XP | Gives every character 1,000,000 XP. |
| Silver +10,000 / +1,000,000 / +99,999,999 | Adds silver. |
| Restore backup | Before the first unlock the mod copies your save to `progression.json.modmenu-backup` next to it. This button puts that copy back and reloads it. Only shown when a backup exists. |

The unlock lists come from the game's own data, so new content from game updates is included.

## Settings

| Option | What it does |
|---|---|
| Pause the game while this menu is open | On by default. Turn off to keep playing behind the menu. |

## Leaderboards

Leaderboard uploads are always blocked while the mod is loaded, so modded runs never reach the online leaderboards.

## Look and feel

The menu builds itself from the game's own assets at runtime:

- fonts: **Alagard** (titles, buttons) and **Pixter Granular** (text)
- the frame from the game's windows and the game's button art and colours
- icons from the game's data: heroes, tomes, items, weapons, maps and shop upgrades
- the game's inline icons (gold, silver, skull, clock, check, cross)
- the yellow selection arrows on hover, and the menu click / move sounds
