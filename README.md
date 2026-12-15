<div align="center">

  <h1>Gloom &amp; Glitter</h1>

  ![Version 0.0.2](https://img.shields.io/badge/Version-0.0.2-teal)&nbsp;
  ![STAGE](https://img.shields.io/badge/ALPHA-red)&nbsp;
  ![LICENSE](https://img.shields.io/badge/License-Apache-blue)&nbsp;
  ![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20MacOS%20%7C%20Linux-lightgrey)&nbsp;

  <h3>A gothic Metroidvania, served with a side of sequins.</h3>

</div>

***

<div align="center">

  <img alt="Lux running through the Nave of Ash" src=".github/repository/readme/03_nave_run.png" width="720">
  <h6>Lux, in full sequins, in the Nave of Ash</h6>

</div>

***

<h6 align="center">

  [CHANGELOG](docs/CHANGELOG.md)&nbsp;&bull;&nbsp;[ROADMAP](docs/ROADMAP.md)&nbsp;&bull;&nbsp;[KNOWN ISSUES](docs/KNOWN-ISSUES.md)&nbsp;&bull;&nbsp;[DEVELOPMENT](docs/dev/DEVELOPMENT.md)

</h6>

***

| CONTENTS                                  |
|-------------------------------------------|
| [About Gloom &amp; Glitter](#about-gloom--glitter) |
| [How it works](#how-it-works)             |
| [Getting started](#getting-started)       |
| [Usage](#usage)                           |
| [Built with](#built-with)                 |
| [License](#license)                       |

***

## About Gloom &amp; Glitter

The Valley of Eternal Night is dark, damp and deadly serious. Its gargoyles brood, its
bishops chant, its vampire count has not smiled in four hundred years. Then **Lux** walks in:
pompadour, rainbow sequin jacket, glitter heels and absolutely no indoor voice.

Gloom &amp; Glitter is an original 2D Metroidvania built with MonoGame. The world, monsters and
music are gothic and sincere. The hero is loudly, joyfully, unapologetically gay.

### Features

* **Four gothic settings, twelve levels.** The Ashen Cathedral, the Weeping Catacombs,
  Thornwood Cemetery and the Crimson Spire, three interconnected rooms each, with save
  mirrors, secrets and a map screen.
* **Ability-gated exploration.** Sashay Leap (double jump), Strut Dash (dash through the
  Mourning Veils) and Glitter Bombs (shatter cracked walls) open new routes.
* **Eight boss and mini-boss fights**, each with pre-fight and defeat dialog with Lux and
  a second, enraged phase: Vesper, Archdeacon Morrowgrave, the Ossuary Warden, Mother
  Marrow, Blackfang, Selenne, the Hollowmere and Count Vauclair.
* **Ten gothic enemy types**: bats, ghouls, skeletons, gargoyles, wraiths, spiders,
  hellhounds, imps, revenant knights and crows.
* **"The Wardrobe" inventory.** 12 weapons in five fighting styles (slash, thrust, whip,
  spin, shot), 16 head/body/feet pieces, 8 accessories, 4 consumables, and key items.
  Equipped gear changes Lux's sprite and portraits.
* **Fabulous effects.** Rainbow afterimages, confetti and heart bursts, a stun-everything
  Pose, sparkle trails, a disco-synth sting on every pickup.
* **Two presentation modes.** Procedural uses pixel art and the original synthesized soundtrack.
  Fancy adds high-resolution gothic textures and sprites, smooth movement, fog and lighting,
  and a stereo soundtrack and effects mix modeled on acoustic instruments and foley.
* Shop (Hemlock the undertaker), save/continue, settings (volume, window scale, fullscreen,
  screen shake), keyboard and gamepad.

<div align="center">
  <img alt="Title screen" src=".github/repository/readme/01_title.png" width="360">
  <img alt="The Wardrobe" src=".github/repository/readme/06_wardrobe.png" width="360">
  <img alt="Archdeacon Morrowgrave" src=".github/repository/readme/09_boss_morrowgrave_dialog.png" width="360">
  <img alt="Count Vauclair" src=".github/repository/readme/11_boss_vauclair.png" width="360">
</div>

## How it works

Both modes use a 480x270 gameplay canvas. Procedural renders at 480x270 with integer scaling.
Fancy renders at 1440x810 using photo textures and smoother camera and sprite transforms.
Music and sound effects in both modes are synthesized into PCM buffers. Levels are ASCII tile maps (`World/LevelMaps.cs`) linked by
edges and doors. Saves are JSON in your user application-data folder.

## Getting started

### Requirements

| Requirement | Minimum version | Notes |
|-------------|-----------------|-------|
| .NET SDK    | 11.0            | The project targets `net11.0` and C# 15. See the note below for .NET 10. |
| OpenGL      | 3.0             | MonoGame DesktopGL. |
| OpenAL      | any             | For audio. The game runs silently if no audio device is found. |

## Usage

```sh
dotnet run --project src/GloomAndGlitter -c Release
```

To build with the .NET 10 SDK instead, add `-p:GgTargetFramework=net10.0`.

| Action | Keyboard | Gamepad |
|--------|----------|---------|
| Move | Arrows / WASD | D-pad / left stick |
| Jump (double jump once unlocked) | Z / Space | A |
| Attack (hold Up to attack upward) | X / J | X |
| Dash | C / K / Left Shift | RT / RB |
| Glitter Bomb | V / L | B |
| Pose (stuns nearby enemies) | T / P | Y |
| Interact (doors, mirrors, shop) | Up / W / E | Up |
| Wardrobe | I / Tab | Back |
| Map | M | LB |
| Pause | Esc | Start |
| Switch Fancy and Procedural modes | F10 | |
| Fullscreen | F11 / Alt+Enter | |

## Built with

* [MonoGame](https://monogame.net) 3.8 (DesktopGL) - Windowing, rendering, input and audio playback.
* [.NET](https://dotnet.microsoft.com) - Runtime and SDK.
* [xUnit](https://xunit.net) - Tests, including a physics-based reachability check of every level.

## License

Copyright &copy; 2026  
Distributed under the [Apache 2.0 License](LICENSE)

***

<h6 align="center">

  [DEVELOPMENT](docs/dev/DEVELOPMENT.md)&nbsp;&bull;&nbsp;[KNOWN ISSUES](docs/KNOWN-ISSUES.md)

</h6>
