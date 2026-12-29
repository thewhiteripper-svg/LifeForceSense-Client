# LifeForceSense (client)

BepInEx 6 (IL2CPP) plugin for **SPT 5.0.x / EFT 1.3.5**: press the hotkey and every
bot within a radius is highlighted with a see-through silhouette, colour-coded
by bot type — at the cost of energy and hydration, with a chance of tremors,
concussion and pain once the effect ends. Install together with the
[LifeForceSense server mod](../LifeForceSense-Server).

## Requirements

- SPT 5.0.x with BepInEx 6 (IL2CPP).
- No extra plugins: TaxonomyColor names are mapped through the game's own
  colour table, and `#RRGGBB` / `#RRGGBBAA` hex is parsed directly.

## Install

Copy `LifeForceSense.dll` into `BepInEx/plugins/LifeForceSense/` (or extract
the release zip into the game folder; it has that layout).

## Use

Press the hotkey (**Keypad5** by default). For the next `Duration` seconds,
every living bot within `Radius` metres is drawn as a solid, through-wall
silhouette: scavs yellow, PMCs blue, bosses red, raiders orange, cultists
purple, zombies dark red. Bots that die or leave the radius lose their
silhouette; bots entering range gain one. Recharging starts when the effect
ends.

When the effect ends, tremor, concussion and pain are each rolled for
separately. At most `Max Debuffs` of them are applied; if more succeed, the
ones dropped are chosen at random. Each lasts its own duration.

## Configuration

`BepInEx/config/com.thewhiteripper.lifeforcesense.cfg`:

| Section | Setting | Default |
| --- | --- | --- |
| `1. LifeForceSense` | `Hotkey` | `Keypad5` |
| | `Radius` | `100` m |
| | `Cooldown` | `30` s |
| | `Duration` | `10` s |
| `2. Costs & Side Effects` | `Tremor Chance` | `30` % |
| | `Concussion Chance` | `25` % |
| | `Pain Chance` | `20` % |
| | `Max Debuffs` | `2` (0–3) |
| | `Tremor Duration` | `10` s |
| | `Concussion Duration` | `10` s |
| | `Pain Duration` | `10` s |
| | `Hydration Cost` | `15` |
| | `Energy Cost` | `10` |
| `3. Silhouette Colours` | Scav / PMC / Boss / Raider / Cultist / Rogue / Zombie / Other | `#F4CE42` `#4AC6FF` `#FF3B3B` `#FF9D2E` `#B16BFF` `#7CE577` `#8B0000` `#FFFFFF` |

Colours are picked with a colour picker in the F1 menu, with a swatch of the
current colour. A colour changed in the menu is used the next time the ability
is activated.

Rogues are coloured as raiders, and bots that fit no other category fall back
to the scav colour, so the `Rogue` and `Other` entries are not currently used.

**Server sync:** with the server mod installed, its `config/config.json`
provides the starting value for every setting except `Hotkey`: radius,
cooldown, duration, the costs, the debuff chances, `Max Debuffs`, the debuff
durations and the colours. A setting only takes its value from the server
file while it is at its built-in default. Once you change it in the F1 menu,
your value is saved in the cfg file and kept on later starts.

## Building

Requires the .NET SDK (net10.0) and an SPT 5.0.x install at `..\..`.

```powershell
.\build-and-deploy.bat   # rebuild, deploy to BepInEx/plugins/LifeForceSense/, fresh release zip
dotnet build -c Release   # copies LifeForceSense.dll into BepInEx/plugins/LifeForceSense/ and makes ReleaseZip/
```

Close the game before deploying: the plugin DLL is locked while it runs.
