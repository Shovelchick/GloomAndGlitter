# Gloom & Glitter

**Version 0.0.3 · Alpha**

*A gothic Metroidvania, served with a side of sequins.*

![Gloom & Glitter Fancy title art with a silver Gothic wordmark, rainbow ampersand, and jeweled lettering](src/GloomAndGlitter/Content/Fancy/title.png)

The Valley of Eternal Night is dark, damp and deadly serious. Its gargoyles brood, its
bishops chant, and its vampire count has not smiled in four hundred years. Then **Lux Valentine**
walks in with a pompadour, a rainbow sequin jacket, glitter heels, and absolutely no indoor voice.

## Play

From the repository root, run the game with the .NET 11 SDK and an OpenGL-capable graphics driver.

```sh
dotnet run --project src/GloomAndGlitter -c Release
```

The project also provides a .NET 10 build target.

```sh
dotnet run --project src/GloomAndGlitter -c Release -p:GgTargetFramework=net10.0
```

Press **F10** on the title screen or during play to switch graphics and audio modes.

- **Procedural** uses pixel art and the original synthesized soundtrack. It scales by whole pixels when the window fits the 480 × 270 canvas.
- **Fancy** uses realistic gothic textures and sprites, smoother animation, fog, lighting, and a stereo mix modeled on acoustic instruments and foley. It renders at the size of the 16:9 viewport, with crisp bitmap text and item icons.

## Controls

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Move | Arrows or WASD | D-pad or left stick |
| Jump / double jump | Z or Space, then press again in midair | A, then press again in midair |
| Attack / attack upward | X or J / hold Up or W while attacking | X / hold Up while attacking |
| Strut Dash, once unlocked | C, K, or Left Shift | RT or RB |
| Glitter Bomb, once unlocked | V or L | B |
| Pose to stun nearby enemies | T or P | Y |
| Interact with doors, mirrors, and shops | Up, W, or E | Up |
| Wardrobe | I or Tab | Back |
| Map | M | LB |
| Pause | Esc | Start |
| Switch graphics and audio modes | F10 | |
| Fullscreen | F11 or Left Alt+Enter | |

## Explore the valley

- Explore twelve interconnected rooms across the Ashen Cathedral, Weeping Catacombs, Thornwood Cemetery, and Crimson Spire. Use the map to navigate, vanity mirrors to save, and Madame Hemlock’s shop to stock up.
- Double jump from the start. Unlock Strut Dash to pass through Mourning Veils and Glitter Bombs to shatter cracked walls.
- Take on ten enemy types and eight boss encounters, each with dialogue and an enraged phase.
- Equip weapons, outfits, and accessories in the Wardrobe. Twelve weapons cover five fighting styles, from whips and thrusts to projectiles.

## Development

Gloom & Glitter uses MonoGame DesktopGL and .NET. The levels are ASCII tile maps, saves are JSON, and the music and sound effects are synthesized at runtime.

```sh
dotnet build src/GloomAndGlitter.slnx
dotnet test src/GloomAndGlitter.slnx
```

The xUnit suite covers gameplay systems, audio, art, and level reachability.

[Changelog](docs/CHANGELOG.md) · [Roadmap](docs/ROADMAP.md) · [Known issues](docs/KNOWN-ISSUES.md) · [Development guide](docs/dev/DEVELOPMENT.md)

## License

Copyright © 2026 A Pretty Cool Program. Distributed under the [Apache License 2.0](LICENSE).
