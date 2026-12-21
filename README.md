# Controller+ examples

Play **Puck Duel** with two phones, plug in a gamepad or share a keyboard. Then open the Unity project and see how a second player can join in the middle of a rally.

[**Download for Apple silicon Macs**](https://controller.plus/downloads/controller-plus-puck-duel-1.1.0-mac-arm64.zip) · [**Download the Unity project**](https://controller.plus/downloads/controller-plus-puck-duel-1.1.0-unity.zip) · [Browse the code](unity/PuckDuel) · [All examples](docs/README.md)

![Mika joins the open left side in Puck Duel while Sage plays on the right](docs/images/cover.png)

## Puck Duel 1.1.0

First to five wins. Scan the QR code on the rink with a phone. The next controller takes the open side automatically, even after you swap sides or start playing. A new player gets a fresh serve. Both players keep their score.

| Pick a side | Move your paddle |
| --- | --- |
| ![Two open sides with keyboard controls and a swap button](docs/images/picker.png) | ![Phone with a left joystick and Sides button](docs/images/joystick.png) |
| Push the stick left or right. Press **Tab** to swap. | Leave **Menu → Layout** on **Auto** for the left joystick. |

Press **Space** to play. Press **C** or tap **Sides** to change controllers. For two players at one keyboard, use **WASD** and the **arrow keys**. Local play works offline.

**Open in Unity** with Unity Hub → Add → Add project from disk. Select [`unity/PuckDuel`](unity/PuckDuel), open `Assets/PuckDuel/PuckDuel.unity` and press **Play**. The project includes the Controller+ package. We built it with Unity 6000.7.0f1. [Build and controls guide](unity/PuckDuel/README.md)

## Try the browser picker

Use Node.js 22 or newer and Git. Run these commands from the repository root.

```sh
npm ci
npm run setup
npm test
npm start
```

Open the printed address. Press a button on a connected gamepad or choose **Add phones** to show a QR code. Setup downloads [SDK 0.24.1](https://github.com/controller-plus/sdk/tree/v0.24.1) and checks the pinned commit. Unity needs none of these commands.

[![Choose sides in a browser. Both sides are open.](docs/images/pick-sides.png)](examples/pick-sides)

## More games to explore

| [Bumper Circuit](examples/games/racer.mjs) | [Sky Slalom](examples/games/flight.mjs) | [Ink Heist](examples/games/drawing.mjs) |
| --- | --- | --- |
| ![Racing](docs/images/bumper-circuit-640.webp) | ![Flying](docs/images/sky-slalom-640.webp) | ![Drawing](docs/images/ink-heist-640.webp) |

[See all 13 browser games and demos](docs/README.md) or start with [Godot](examples/godot-local), [Phaser](examples/phaser-arena), [Pygame](examples/pygame-starter), [LÖVE](examples/love-dots) or [C](examples/native-c).

## License and contributions

The [Controller+ SDK Integration License 0.1](LICENSE.md) allows you to use and modify this integration code in games, including commercial games. Keep the license and copyright notices. The license prohibits harm to players and unauthorized interference with the apps. Third-party files keep their own licenses.

By submitting a pull request, you agree to the [contributor license](CONTRIBUTING.md). You keep ownership and allow All Blue LLC to use and relicense your contribution commercially.

[Report an issue](https://github.com/controller-plus/examples/issues) · [Report security concerns privately](SECURITY.md) · [SDK documentation](https://controller.plus/developers)
