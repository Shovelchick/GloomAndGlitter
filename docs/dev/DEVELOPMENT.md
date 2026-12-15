❰ [Back to repository main page](../../README.md)

<div align="center">

  <h1>Gloom &amp; Glitter: Development</h1>

</div>

## Layout

| Path | Contents |
|------|----------|
| `src/Directory.Build.props` | Target framework (`GgTargetFramework`, default `net11.0`) and C# version. |
| `src/GloomAndGlitter/Core` | Game loop helpers: input, pixel font, particles, camera, asset cache. |
| `src/GloomAndGlitter/Art` | Procedural pixel art: tiles, backgrounds, hero, enemies, bosses, portraits, icons. |
| `src/GloomAndGlitter/Audio` | Synthesizer, music composer, SFX bank, playback. |
| `src/GloomAndGlitter/World` | Tile maps, level/area/door data. |
| `src/GloomAndGlitter/Entities` | Player physics and combat, enemies, bosses, projectiles. |
| `src/GloomAndGlitter/Items` | Item database and inventory. |
| `src/GloomAndGlitter/Dialog` | All dialog scripts. |
| `src/GloomAndGlitter/Scenes` | Title, gameplay, menus, dialog box, credits, autopilot. |
| `src/GloomAndGlitter/Save` | Game state and JSON save/settings. |
| `src/GloomAndGlitter.Tests` | xUnit tests. |
| `src/tools/maps.py` | Generates `World/LevelMaps.cs` from the ASCII level sources. |

## Build and test

```sh
dotnet build src/GloomAndGlitter.slnx
dotnet test  src/GloomAndGlitter.slnx
```

Add `-p:GgTargetFramework=net10.0` to use the .NET 10 SDK.

`LevelTests` simulates the real player physics with scripted inputs to prove every door,
chest, save mirror and boss is reachable with the abilities available at that point. Set
`GG_ART_OUT=<dir>` when running tests to dump contact sheets of all generated art.

## Autopilot modes

* `--capture <dir>`: plays a scripted tour and saves screenshots.
* `--bossrush <dir>`: fights every boss in order with a bot and prints PASS/FAIL and time.
* `GG_SAVE_DIR=<dir>`: overrides the save folder (useful for both modes).

Headless Linux example: `xvfb-run -a dotnet run --project src/GloomAndGlitter -- --bossrush /tmp/rush`

## Level map legend

`#` solid, `=` one-way platform, `^` spikes, `C` cracked wall (Glitter Bomb), `v` Mourning
Veil (dash through), `X` boss arena barrier, `P` start, `W`/`E` edge spawns, `1`-`9` doors,
`S` save mirror, `K` chest, `V` vendor, `t` torch, `B` boss; enemies `b` bat, `g` ghoul,
`k` skeleton, `r` gargoyle, `w` wraith, `s` spider, `h` hound, `i` imp, `n` knight, `c` crow.

***

❰ [Back to repository main page](../../README.md)
