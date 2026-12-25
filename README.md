<p align="center">
  <img src="https://raw.githubusercontent.com/Sokenzane/REPO-CursedValuables/main/icon.png" alt="" width="160">
</p>

# Cursed Valuables

**Adds cursed loot worth up to three times the price. Carry it, and it may call the monsters to you.**

On every level, about **one valuable in twenty is cursed**. It sells for at least double its normal price, but its curse is active for as long as someone carries it.

Works in solo and multiplayer. **Only the host needs the mod**: every curse goes through the game's own networking, so players without it play normally. Players who also install it see the purple aura and know which curse they are holding.

## The curses

| Curse | While the valuable is carried | Default |
|---|---|---|
| **Beacon** | It calls nearby monsters to its position. | Monsters within 15 m investigate, every 5 s. |
| **Anchor** | It grows heavier the longer you hold it. Drop it and it slowly returns to its normal weight. | +25% weight per second, up to 4x. |
| **Whisper** | The carrier's voice whispers creepy lines (text-to-speech, heard by everyone nearby), and monsters close by hear it. | Every 10 to 20 s, monsters within 8 m investigate. |
| **Fragile** | It loses value every second it is held, with small cracks. | 3% of its value per second. The curse alone never takes it below 25%, so it never destroys it (falls and hits still can). |

Fragile is only given to valuables that can break. Monster orbs and surplus bags are never cursed.

## How to spot one

A cursed valuable gives off a **faint, flickering purple aura**. You only see it from up close (6 m by default), so look carefully before you grab. While you hold a cursed valuable, a line at the bottom of the screen tells you which curse it carries.

The aura and the hint need the mod on your side. Without it, a cursed valuable looks like any other one; only its price gives it away.

## Installation

Use a mod manager (r2modman, Thunderstore Mod Manager): it also installs BepInEx. By hand, copy `CursedValuables.dll` into `BepInEx/plugins/`.

## Configuration

All settings live in `BepInEx/config/Sokenzane.CursedValuables.cfg`. With [REPOConfig](https://thunderstore.io/c/repo/p/REPOModding/REPOConfig/) installed you can change them from the in-game menu.

Curse rules are read **from the host**. Visual settings are personal.

<details>
<summary>All settings</summary>

| Section | Setting | Default | What it does |
|---|---|---|---|
| General | `Enabled` | `true` | Turns cursed valuables on or off. |
| General | `CursedChancePercent` | `5` | Chance for each valuable to be cursed. |
| General | `MinPerLevel` / `MaxPerLevel` | `1` / `5` | Bounds on the number of cursed valuables per level. |
| General | `ValueMultiplierMin` / `ValueMultiplierMax` | `2` / `3` | Price multiplier of a cursed valuable. |
| Each curse | `Enabled` | `true` | Removes the curse from the draw. |
| Beacon | `Radius`, `IntervalSeconds` | `15`, `5` | How far and how often it calls monsters. |
| Anchor | `GrowthPerSecond`, `MaxMultiplier` | `0.25`, `4` | How fast and how far the weight grows. |
| Whisper | `IntervalMinSeconds`, `IntervalMaxSeconds`, `NoiseRadius` | `10`, `20`, `8` | Whisper rhythm, and how far monsters hear it (0 = they don't). |
| Fragile | `LossPercentPerSecond`, `FloorPercent` | `3`, `25` | Value drain and the lowest value the curse can reach. |
| Visuals | `AuraEnabled` | `true` | Shows the purple aura. |
| Visuals | `AuraVisibleDistance` | `6` | Distance in meters from which the aura shows. |
| Visuals | `AuraIntensity` | `1.2` | Brightness of the aura. |
| Visuals | `RevealCurseWhenHeld` | `true` | Shows the curse's name while you hold it. |
| Developer | `DevMenuEnabled` | `false` | Test menu for the host. Leave it off in normal games. |
| Developer | `DevMenuKey` | `F10` | Key that opens the test menu. |

Keys are picked from a list (F1-F12, Insert, Home, numpad...), so REPOConfig shows them as a selector. With the optional [Sokenzane Mods Dev Menu](https://thunderstore.io/c/repo/p/Sokenzane/Sokenzane_Mods_Dev_Menu/) 1.8.0 or later, the same commands are in its **F9** menu, next to those of the other Sokenzane mods.

</details>

<details>
<summary>Language: English and French</summary>

The mod's texts come in English and French. Set `Language` in the "1. General" section of the config (or in REPOConfig): `Auto`, the default, follows the game's own language setting; `English` and `French` force one. It only changes your screen, so each player can pick their own, and it applies right away. In French, the option names in REPOConfig and the descriptions in the config file (what r2modman shows) are translated too; the keys in the file stay the same, so your settings carry over. The whispers are spoken in the host's language.

</details>

## Compatibility

No Harmony patch, so it stacks with other mods. Works with custom valuables, Taxman Contracts and Safe Cracking.

<details>
<summary>Compatibility details and API for other mods</summary>

- No Harmony patch: the mod only reads game state and calls the game's own methods, so it stacks with other mods.
- Works with custom valuables from other mods (anything the game treats as a valuable).
- Plays well with [Taxman Contracts](https://thunderstore.io/c/repo/p/Sokenzane/TaxmanContracts/): a cursed valuable can be the Intact Delivery target, which makes Fragile a very bad day. With both mods, the Taxman can also offer the **Cursed Cargo** contract: extract a cursed valuable for a bonus.
- Other mods can ask which valuables are cursed through the public `CursedValuables.CursedApi` class (`IsEnabled()`, `CursedCount()`, `IsCursed(GameObject)`), and the host can curse a given valuable with `Curse(GameObject)`, with no hard dependency.
- Plays well with Safe Cracking: a cracked safe can hold a cursed valuable.
- Custom network event 158 (tagged), used only to show auras on modded clients.

</details>

## AI disclosure

This mod was made with the help of generative AI. The code, the icon and this README were made with **Claude**, Anthropic's AI model, following Sokenzane's ideas and direction. Sokenzane designed the mod and decides what goes into each release.

## Source and license

Download on Thunderstore: https://thunderstore.io/c/repo/p/Sokenzane/CursedValuables/

Source code: https://github.com/Sokenzane/REPO-CursedValuables

Released under the MIT License (see LICENSE).
