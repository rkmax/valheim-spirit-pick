# SpiritPick

Valheim BepInEx mod. Choose which animal the Spirit Caller staff summons.

Config file `BepInEx/config/rkmax.SpiritPick.cfg`, section `General`, key `Mode`:

| Value | Summon |
|---|---|
| `Fill` (default) | the species with the fewest followers, so casts rotate through the four |
| `Random` | vanilla: bear, moose, wolf or boar at random |
| `Bear`, `Moose`, `Wolf`, `Boar` | always that animal |

The four animals share one cap: the game keeps as many spirit animals in total as the staff's item level (1 to 4) and unsummons the oldest of any species past it. A level 4 staff gives at most 4 animals, for example 4 bears or one of each.

The file is watched while the game runs: edit `Mode` and the next cast uses it. A message shows the new mode.

Client only, other players need nothing: the caster's client picks the prefab and spawns it.

Build and deploy (game closed): `dotnet build src/SpiritPick -c Release -p:Deploy=true`.

## Credits

Original mod, a sibling of [SkeletonPick](https://github.com/rkmax/valheim-skeleton-pick). Written from scratch against Valheim's own code; not based on or inspired by another mod.
