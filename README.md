# Controller+ examples

Play **Puck Duel** against a bot or a friend. See how the game handles controller choices, late arrivals and vibration in the [local co-op UX guide](docs/local-coop-ux.md).

[**Download for Apple silicon Macs**](https://controller.plus/downloads/controller-plus-puck-duel-1.4.2-mac-arm64.zip) · [**Download the Unity project**](https://controller.plus/downloads/controller-plus-puck-duel-1.4.2-unity.zip) · [Browse the code](unity/PuckDuel) · [All examples](docs/README.md)

![Mika joins the open left side in Puck Duel while Sage plays on the right](docs/images/cover.png)

## Puck Duel 1.4.2

Scan the QR code, plug in a gamepad or share a keyboard. First to five goals wins. Push the left stick a little to line up your shot or to the rim to sprint. Watch the label next to your side to see whether your phone is using **WebRTC** or the **Relay**. Press the puck against a wall and you’ll feel one tap as it slips away.

| Left chooses for Right | Burst toward the puck |
| --- | --- |
| ![Teal border around the orange side being edited](docs/images/picker.png) | ![A left joystick and a Burst button](docs/images/joystick.png) |
| The border identifies who is navigating. The list excludes the other player’s pad. | Tap **Burst** or press **X**. A close hit aims at the goal. |

Press **Start** or **C** to change controllers. Pick **Play vs bot** to return to solo play, even with two controllers connected. Choose **Open to join** to let a friend back in. [See every control](unity/PuckDuel/README.md) or [run the co-op checks](docs/local-coop-ux.md#run-the-checks).

**Open in Unity** with Unity Hub → Add → Add project from disk. Select [`unity/PuckDuel`](unity/PuckDuel), open `Assets/PuckDuel/PuckDuel.unity` and press **Play**. The project includes the Controller+ package. We built it with Unity 6000.7.0f1. [Build and controls guide](unity/PuckDuel/README.md)

## Try the browser picker

Use Node.js 22 or newer and Git. Run these commands from the repository root.

```sh
npm ci
npm run setup
npm test
npm start
```

Open the printed address. Press a button on a connected gamepad or choose **Add phones** to show a QR code. Setup downloads [SDK 0.30.1](https://github.com/controller-plus/sdk/tree/v0.30.1) and checks the pinned commit. Unity needs none of these commands.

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
