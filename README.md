# SpiritPick

Choose which animal the Spirit Caller staff summons: bear, moose, wolf or boar.

## Modes

| Mode | Summon |
|---|---|
| `Fill` (default) | the animal you have fewest of, so your casts rotate through the four |
| `Random` | like the normal game |
| `Bear`, `Moose`, `Wolf`, `Boar` | always that one |

The four animals share one limit: the staff's level is how many you can have in total, of any kind. A level 4 staff gives you 4, for example 4 bears or one of each. Past that, the oldest one goes away.

Change `Mode` while you play and the next cast uses it. A message shows the new mode.

## Install

Only you need it, nothing on the server. Needs [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

Download `SpiritPick-<version>.zip` from [Releases](../../releases), then:

- **r2modman / Thunderstore Mod Manager:** Settings > Import local mod, pick the zip.
- **Manual:** copy `plugins/SpiritPick.dll` from the zip into `BepInEx/plugins` of your Valheim folder.

Settings: `BepInEx/config/rkmax.SpiritPick.cfg`, key `Mode`.

## Build

```sh
dotnet build src/SpiritPick -c Release -p:Deploy=true   # close the game first
```

Valheim installed somewhere else: add `-p:ValheimDir=<path to Valheim>`. `scripts/package.sh` needs bash (Linux, macOS or WSL).

## More mods

Part of [NO fun mods](https://rkmax.github.io/valheim-no-fun-mods/), the index of my Valheim mods: each one removes something the game makes you suffer.

## Credits

Original mod, made from scratch, a sibling of [SkeletonPick](https://github.com/rkmax/valheim-skeleton-pick). Not based on or inspired by any other mod.

## License

[MIT](LICENSE)
