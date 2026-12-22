# Controller+ examples

[![Puck Duel for Unity. The phone’s stick and Burst button sit beside the two-player air hockey match.](docs/images/cover.png)](unity/PuckDuel)

**One player has a gamepad. The other has a phone.** Play air hockey together on one screen, or take on the bot while you wait for a friend. First to five wins.

[**Download for Apple silicon Macs**](https://controller.plus/downloads/controller-plus-puck-duel-1.4.2-mac-arm64.zip) · [**Download the Unity project**](https://controller.plus/downloads/controller-plus-puck-duel-1.4.2-unity.zip) · [Browse the code](unity/PuckDuel) · [All examples](docs/README.md)

## Puck Duel 1.4.2

### 1. Scan to play

Open Puck Duel on your Mac or press Play in Unity. Scan the game’s QR with a phone. Your screen becomes a joystick with one big **Burst** button. You can play against the bot right away.

![The opening screen with a preview QR linking to downloads and two available sides](unity/PuckDuel/Media/duel-join.png)

*The QR codes in these pictures open the [downloads page](https://controller.plus/downloads#puck-duel). To join a match, scan the one in your own game.*

### 2. Hand a friend the gamepad

Connect a supported USB or Bluetooth gamepad, even mid-match. As soon as Unity recognizes it, your friend takes the open bot side. The score stays put and a fresh serve gives them time to get ready.

![Mira’s phone on Left and a wireless controller on Right](unity/PuckDuel/Media/duel-pair.png)

### 3. Pick a different controller

Press **Start** or **C**. Mira is on Left, but she’s changing Right. Her teal outline moves across the screen. The orange card tells her which side will change. Only **Swap** trades places.

![Mira keeps Left while opening the controller options for Right](unity/PuckDuel/Media/duel-options.png)

Want to play alone again? Choose **Play vs bot**. A newly connected pad waits until you choose **Open to join**.

### 4. Take the shot

Move with the left stick. Push a little to line up a shot or all the way to sprint. Tap **Burst** on your phone or press **X** on a gamepad to dash. Get close for a shot at the open part of the goal.

![The phone player hits Burst while the gamepad player defends the orange goal](unity/PuckDuel/Media/duel-rally.png)

[See every control](unity/PuckDuel/README.md#play-with-a-controller) · [Build a local co-op picker](docs/local-coop-ux.md) · [Run the controller tests](docs/local-coop-ux.md#run-the-checks)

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

## Start with a small game

| [Phaser arena](examples/phaser-arena) | [Wheel race](examples/wheel-race) | [Private quiz](examples/private-choice) |
| --- | --- | --- |
| ![Two players racing for a gold disc](docs/images/phaser-arena.png) | ![Two cars on a three-lap oval](docs/images/wheel-race.png) | ![The quiz reveals the answer and scores after both players choose](docs/images/private-choice.png) |
| Dash for the disc. | Tilt to steer. | Reveal both answers. |

## License and contributions

The [Controller+ SDK Integration License 0.1](LICENSE.md) allows you to use and modify this integration code in games, including commercial games. Keep the license and copyright notices. The license prohibits harm to players and unauthorized interference with the apps. Third-party files keep their own licenses.

By submitting a pull request, you agree to the [contributor license](CONTRIBUTING.md). You keep ownership and allow All Blue LLC to use and relicense your contribution commercially.

[Report an issue](https://github.com/controller-plus/examples/issues) · [Report security concerns privately](SECURITY.md) · [SDK documentation](https://controller.plus/developers)
