# SpiritPick

Valheim BepInEx mod. Choose which animal the Spirit Caller staff summons.

Config file `BepInEx/config/rkmax.SpiritPick.cfg`, section `General`, key `Mode`:

| Value | Summon |
|---|---|
| `Fill` (default) | a species still under its cap, fewest followers first |
| `Random` | vanilla: bear, moose, wolf or boar at random |
| `Bear`, `Moose`, `Wolf`, `Boar` | always that animal |

The game keeps as many followers of each species as the staff's item level and unsummons the oldest of that species past it, so `Fill` reaches the full total (4 species x item level) with one cast per animal. A single species caps at the item level.

The file is watched while the game runs: edit `Mode` and the next cast uses it. A message shows the new mode.

Client only, other players need nothing: the caster's client picks the prefab and spawns it.

Build and deploy (game closed): `dotnet build src/SpiritPick -c Release -p:Deploy=true`.
