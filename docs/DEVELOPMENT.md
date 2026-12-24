# Development notes

## Layout

```
CursedValuables/
├── src/                 C# sources (BepInEx 5 plugin, netstandard2.1)
│   ├── Plugin.cs        Entry point, creates the persistent runtime object
│   ├── ModConfig.cs     All BepInEx config entries
│   ├── Curse.cs         Curse types and English texts (whisper lines)
│   ├── CurseManager.cs  Host rules (roll, value, curse effects), client view, auras
│   ├── Net.cs           Photon custom event (host -> clients list of cursed valuables)
│   ├── CurseAura.cs     Faint purple light following a cursed valuable
│   ├── CurseHud.cs      the curse and its effect while holding one
│   └── DevMenu.cs       Keyboard-driven dev / test menu (host only, off by default)
├── scripts/             build.ps1 (build + install to r2modman), package.ps1 (Thunderstore zip)
├── assets/icon.png      256x256 Thunderstore icon (copy also at the root for packaging)
├── manifest.json        Thunderstore manifest
├── README.md            Thunderstore page
└── CHANGELOG.md
```

## Building

Requires the .NET SDK (6.0 or newer). From PowerShell, in the project folder:

```powershell
.\scripts\build.ps1                 # builds and copies the DLL into the "Taxman Dev" r2modman profile
.\scripts\build.ps1 -Profile "Mod Asghans"   # or into another profile
.\scripts\package.ps1               # builds and writes dist\CursedValuables-<version>.zip
```

The project references the game DLLs in `H:\Games\Steam\steamapps\common\REPO\REPO_Data\Managed` and BepInEx from the
`Taxman Dev` r2modman profile. Override with `-p:REPOManagedDir=...` and `-p:BepInExCoreDir=...` when calling `dotnet build`.
`Krafs.Publicizer` (NuGet) gives compile-time access to the game's internal members; no game file is modified or shipped.

When installing by hand into an r2modman profile, also add an entry to the profile's `mods.yml`
(`installMode: managed`, `onlineSource: false`), otherwise r2modman does not list the mod (it still loads).

## How it works

- **Host only decides.** `CurseManager` runs on the host (or in solo). About 2.5 s after a level is generated, once every
  valuable has its price (`dollarValueSet`), it rolls each eligible valuable against `CursedChancePercent`, clamps the count to
  `MinPerLevel`/`MaxPerLevel`, and gives each one a random enabled curse. Excluded: monster orbs (`EnemyValuable`),
  surplus bags (`SurplusValuable`), valuables already in the extraction zone; Fragile only for breakable valuables.
- **Price.** `ValuableObject.DollarValueSetRPC` (RPC to all, master-only on the receiving side), the same call the game uses when
  it prices a valuable, so every client agrees. The level's haul goal is not changed: cursed loot makes the quota easier, which is the reward.
- **"Carried".** `PhysGrabObject.playerGrabbing` is non-empty (synced by the game to the host).
- **Beacon.** `EnemyDirector.SetInvestigate(center, Radius)` every `IntervalSeconds`, first call 1 s after pick-up.
- **Anchor.** `PhysGrabObject.OverrideMass(massOriginal * factor, 0.25 s)` renewed every frame. Mass is master-authoritative
  and the game resets it by itself when the override stops. The factor decays at 0.5x per second once dropped.
- **Whisper.** The host sends the game's `PlayerAvatar.ChatMessageSendRPC(text, crouching: true, "en-US")` on the carrier's
  avatar (the game accepts it from the master), so the carrier's TTS voice whispers for everyone. In solo, `ChatMessageSpeak`
  is called directly (fallback: on-screen text). Each whisper also calls `SetInvestigate` with `NoiseRadius`.
- **Fragile.** Every 1.5 s of holding, `PhysGrabObjectImpactDetector.Break(loss, center, breakLevelLight)`, the game's own synced
  damage path (crack sound, "-$" pop-up). Capped so the value never goes below `FloorPercent` (min 16%, the game destroys
  valuables under 15%).
- **Sync.** The host sends the list of cursed `PhotonView` ids and their curse (Photon event 158, payload tagged `"CRV"` +
  protocol version) on every change and every 3 s, which also covers late joiners. Clients only accept it from the master client.
  This is cosmetic: it drives the aura and the hint only.
- **Safety.** No Harmony patch. Every loop is wrapped in try/catch with a rate-limited log.

### Event codes

Checked in Sokenzane's r2modman profiles: REPOLib allocates `NetworkedEvent` codes from 3 upward (used by RobeStalker, MapVote,
MapVotePlusPlus, RetrievePlayerUpgrades, BoobeesValuables...); hardcoded codes seen: 156 (Taxman Contracts), 171/202
(LateJoinNow), 177 (EmberWords), 190 (NajRoles). 158 is free.

## Dev menu

Enable it with `DevMenuEnabled = true` (section `7. Developer`); it is enabled in the `Taxman Dev` r2modman profile.
**F10** opens it (F6 is Taxman Contracts' menu, F9 the Dev Hub). Left/Right picks a curse, Up/Down an action, Enter runs it:

- Curse the valuable I hold (with the selected curse; changes the curse if it already has one)
- Lift the curse of the valuable I hold (price back to normal, keeping the damage ratio)
- Roll this level's curses again
- Whisper now (through the host's own avatar)
- Toggle bright auras (visible from 200 m)

The bottom of the menu lists every cursed valuable with its curse, value, distance and state.

## Testing checklist

Solo:
1. Enter a level. The BepInEx log shows `New level: N cursed valuable(s)` with names and prices.
2. Dev menu > bright auras: purple lights show where the cursed ones are. Turn it off, walk up to one: the faint aura appears within ~6 m.
3. Grab it: the "CURSED: ..." line shows at the bottom.
4. Beacon: carry it near a monster, the monster comes to investigate.
5. Anchor: hold it for ~10 s, it becomes very hard to lift; drop it, it gets lighter again.
6. Whisper: your character whispers a line every 10 to 20 s.
7. Fragile: small cracks and "-$" pop-ups while held; the value stops at 25%.

Multiplayer (host with the mod, one friend with it, one without):
1. Both modded players see the auras and the hint; the unmodded friend plays normally.
2. The unmodded friend carrying a Whisper valuable: everyone hears their voice whisper.
3. Extracting a cursed valuable adds the same (boosted) amount on every client.

## Dev Hub

`src/DevHubEntry.cs` is the public static class the optional Sokenzane Dev Hub looks for (by name, through reflection). Keep its property names (`Title`, `Key`, `Enabled`, `Open`). `DevMenu.Instance` / `DevMenu.IsOpen` back it. Keys come from `src/KeyChoices.cs` (`AcceptableValueList<string>`, a selector in REPOConfig).

## Public API

`src/CursedApi.cs` (public, keep it stable): `IsEnabled()`, `CursedCount()` (-1 before the level is rolled or off-host), `IsCursed(GameObject)`. Used by Taxman Contracts (Cursed Cargo) through reflection.
