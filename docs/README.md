# Games and starters

[Open Puck Duel in Unity](../unity/PuckDuel) or [download the Mac player](https://controller.plus/downloads#puck-duel). The project includes the controller package, fonts and a playable scene.

![Mira uses Burst from the left. The player on the gamepad defends the right goal with the score at 2 to 1.](../unity/PuckDuel/Media/duel-rally.png)

## Building a game for the couch

[Local co-op UX guide](local-coop-ux.md) · [Puck Duel controls](../unity/PuckDuel/README.md) · [Browser picker](../examples/pick-sides)

![The left phone player opens the right controller list. A teal outline surrounds the orange card.](../unity/PuckDuel/Media/duel-options.png)

Mira’s teal outline shows who is navigating. The orange card stays orange because she is changing the other player’s setup.

## Run a starter

Follow the [Node and Git setup](../README.md#try-the-browser-picker) once from the root of this repository. Each starter lists any additional tools it needs.

| Start with | What you can try |
| --- | --- |
| [Browser picker](../examples/pick-sides) | Mix two phones, gamepads and a shared keyboard. |
| [Phaser](../examples/phaser-arena) · [Wheel Race](../examples/wheel-race) · [Flight](../examples/flight) | Compare two-player controls, steering and flight. |
| [Private Choice](../examples/private-choice) · [Test driver](../examples/testing) | Send each phone its own screen and test it. |
| [Godot](../examples/godot-local) · [LÖVE](../examples/love-dots) · [Pygame](../examples/pygame-starter) | Read phone input from a game engine. |
| [Native C](../examples/native-c) · [Native session](../examples/native-session) | Compare a Node bridge with a native connection. |
| [Rhythm timing](../examples/rhythm-timing) · [Local host](../examples/developer-host) | Calibrate a tap or run your own host. |

| [Flight](../examples/flight) | [The private quiz](../examples/private-choice) |
| --- | --- |
| ![Two planes lining up with the same ring](images/flight.png) | ![Results after both players answer the question](images/private-choice.png) |

## Browser games and demos

The links under each image open the hosted game or its game logic. The shared rules and state live in [examples/games](../examples/games). The hosted website and relay run separately.

| Bumper Circuit | Sky Slalom | Orbit Crew |
| --- | --- | --- |
| ![Bumper Circuit](images/bumper-circuit-640.webp) | ![Sky Slalom](images/sky-slalom-640.webp) | ![Orbit Crew](images/orbit-crew-640.webp) |
| [Play](https://controller.plus/play#game=bumper-circuit) · [Code](../examples/games/racer.mjs) | [Play](https://controller.plus/play#game=sky-slalom) · [Code](../examples/games/flight.mjs) | [Play](https://controller.plus/play#game=orbit-crew) · [Code](../examples/games/arena.mjs) |

| Midnight Table | Ink Heist | Signal Vault |
| --- | --- | --- |
| ![Midnight Table](images/midnight-table-640.webp) | ![Ink Heist](images/ink-heist-640.webp) | ![Signal Vault](images/signal-vault-640.webp) |
| [Play](https://controller.plus/play#game=midnight-table) · [Code](../examples/games/vampire.mjs) | [Play](https://controller.plus/play#game=ink-heist) · [Code](../examples/games/drawing.mjs) | [Play](https://controller.plus/play#game=signal-vault) · [Code](../examples/games/heist.mjs) |

| Rally Court | Racket Demo | Gamepad Demo |
| --- | --- | --- |
| ![Rally Court](images/tennis-640.webp) | ![Racket Demo](images/racket-demo-640.webp) | ![Gamepad Demo](images/gamepad-demo-640.webp) |
| [Play](https://controller.plus/play#game=rally-court) · [Code](../examples/games/tennis.mjs) | [Play](https://controller.plus/play#game=racket-demo) · [Code](../examples/games/racket.mjs) | [Play](https://controller.plus/play#game=gamepad-demo) · [Code](../examples/games/gamepad-demo.mjs) |

| Shooter Demo | Plane Demo |
| --- | --- |
| ![Shooter Demo](images/shooter-demo-640.webp) | ![Plane Demo](images/plane-demo-640.webp) |
| [Play](https://controller.plus/play#game=shooter-demo) · [Code](../examples/games/shooter.mjs) | [Play](https://controller.plus/play#game=plane-demo) · [Code](../examples/games/plane-demo.mjs) |

| Car Demo | Run and Gun Demo |
| --- | --- |
| ![Car Demo](images/car-demo-640.webp) | ![Run and Gun Demo](images/run-and-gun-demo-640.webp) |
| [Play](https://controller.plus/play#game=car-demo) · [Code](../examples/games/car-demo.mjs) | [Play](https://controller.plus/play#game=run-and-gun-demo) · [Code](../examples/games/run-and-gun.mjs) |
