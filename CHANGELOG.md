# Changelog

All notable changes to this mod are documented here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the mod uses [Semantic Versioning](https://semver.org/).

## [1.2.5] - 2026-12-25

### Changed
- With [Sokenzane Mods Dev Menu](https://thunderstore.io/c/repo/p/Sokenzane/Sokenzane_Mods_Dev_Menu/) 1.8.0, the test commands are lines of its **F9** menu. Without it, the mod's own test menu works as before.

## [1.2.4] - 2026-12-25

### Changed
- New first line and introduction on the mod page. The mod itself is the same as 1.2.3.

## [1.2.3] - 2026-12-24

### Changed
- New on-screen text while you hold a cursed valuable: the game's own font, the curse in purple and its effect below.

## [1.2.2] - 2026-12-23

### Changed
- Shorter page: settings, language and compatibility details open with a click.

No gameplay change.

## [1.2.1] - 2026-12-22

### Added
- The test menu lists the last commands used, across all the Sokenzane test menus.

### Changed
- The test menu has the same look as the other Sokenzane mods: same place, same layout, only the accent colour changes. Values and ON / OFF states line up on the right, and the panel scales with the screen height.

## [1.2.0] - 2026-12-21

### Added
- French translation. New `Language` setting (Auto, English, French) in "1. General": Auto follows the game's language. Local to each player and applied right away. Whispers are spoken in the host's language.
- In French, the option names in REPOConfig and the option descriptions in the config file are translated too.
- `CursedApi.Curse(GameObject)` for other mods: the host can curse a given valuable with a random curse that fits it. Safe Cracking uses it so a safe can hold a cursed valuable.

No change for players who don't use another mod that calls it.

## [1.1.1] - 2026-12-16

### Changed
- New icon, in the shared look of the Sokenzane mods (3D render on a hazard-striped plinth, with the (S) stamp).
- The README links to the [Sokenzane Mods Dev Menu](https://thunderstore.io/c/repo/p/Sokenzane/Sokenzane_Mods_Dev_Menu/), now released (it was called Dev Hub).

No gameplay change.

## [1.1.0] - 2026-12-15

### Notes

- AI disclosure added to the README and to the assembly metadata, as Thunderstore asks. The README no longer links to Dev Hub, which is not released yet.

### Added
- Public `CursedValuables.CursedApi` (`IsEnabled()`, `CursedCount()`, `IsCursed(GameObject)`) so other mods can react to curses without a hard dependency. Taxman Contracts uses it for its Cursed Cargo contract.
- Dev menu listed in the optional Sokenzane Dev Hub (public `DevHubEntry` class).

### Changed
- `DevMenuKey` is picked from a list, shown as a selector in REPOConfig (default still F10).

## [1.0.0] - 2026-12-15

### Added
- About one valuable in twenty is cursed on each level and is worth two to three times its price.
- Four curses, active while the valuable is carried: Beacon (calls monsters), Anchor (grows heavier), Whisper (the carrier whispers through text-to-speech, monsters hear it) and Fragile (loses value, never below 25% from the curse alone).
- Faint purple aura around cursed valuables, visible from up close, and an on-screen hint naming the curse while you hold one.
- Host-only rules: players without the mod play normally.
- Configuration for every curse, the chance, the bounds per level and the price multiplier.
- Developer / test menu (off by default, host only, F10): curse or uncurse the held valuable, roll the level's curses again, whisper on demand, bright auras, live list of cursed valuables.
