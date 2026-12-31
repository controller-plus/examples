# Changes

## 1.6.1 (31 December 2026)

- DRIFT, BOOST, FIRE and START are black hardware keys in a steel ring now. The thin red line around BOOST shows how much boost is left. New pictures of [Wheel race](examples/wheel-race) and of the wheel in the [co-op guide](docs/local-coop-ux.md).
- Tilt is on from the start in Wheel and Flight. If the phone needs permission, it asks the first time you tap the wheel or the dial. There is no separate key for it any more.
- Everything uses SDK 0.45.0, the Unity package inside Puck Duel included. Its phone controller has [Practice](https://controller.plus/docs/practice.html): sixteen small pixel games to play while you wait. The Puck Duel downloads stay at 1.4.3.

## 1.6.0 (31 December 2026)

- The driving and flying games put their own large buttons beside the pedals: DRIFT next to the brake and BOOST next to the gas in Car Demo and Bumper Circuit, with a ring of lights that shows how much boost is left. The arrows and the four small buttons are gone from their wheel.
- START opens a menu on the phone in Car Demo, Plane Demo, Bumper Circuit and Sky Slalom. RESET CAR is in there now.
- While a room waits for players, the chosen game plays itself behind its title.
- [Wheel race](examples/wheel-race) has a BOOST button and shows how to name the buttons your own game uses. [Flight](examples/flight) does the same with SIGNAL.
- Everything uses SDK 0.44.4, the Unity package inside Puck Duel included. The Puck Duel downloads stay at 1.4.3.

## 1.5.1 (2026-12-27)

Rally Court accepts keyboard presses and releases when the page has no permission to read physical gamepads. The local example includes the fallback so the Unity project and SDK pin can stay unchanged.

## 1.5.0 (23 December 2026)

- The browser games are the ones you play on [controller.plus/play](https://controller.plus/play) now. Bumper Circuit is a night race in electric bumper cars at a funfair. Sky Slalom flies through striped rings down a red-rock canyon. Rally Court and Racket Demo have redrawn courts.
- Racket Demo starts in two steps: tap MOTION, then hold the racket straight until the bar is full. A slow first ball follows.
- Everything uses SDK 0.34.2. A phone that lost its Wi-Fi comes back on the same seat within seconds. In the side picker it gets its side back too.
- The local starters keep running when a browser sends a broken connection request. Before, one such request ended the game.
- The Unity package inside Puck Duel keeps every phone connected while a game loads a scene. The Puck Duel downloads stay at 1.4.3.

## 1.4.1 (22 December 2026)

Puck Duel 1.4.3 uses Controller+ Input 0.31.2. A puck squeezed against the boards comes back into the rink. Unity checks now cover both bot goals, all four rails, corners under pressure and shots on either side of the posts.

## 1.4.0 (22 December 2026)

The browser starters now use SDK 0.31.0. Car Demo and Bumper Circuit take the latest pedal position, and a gear shift produces one vibration. Run and Gun preserves the new Remote stick response and reduces overshoot at the end of a pan. The [co-op guide](docs/local-coop-ux.md) shows how to check that steering releases while a pedal stays held.

## 1.3.2 (22 December 2026)

A visual walkthrough shows how a phone and gamepad share a Puck Duel match. See the lobby, mid-match join, controller options and rally, plus the Phaser, flight, racing and quiz starters.

## 1.3.1 (22 December 2026)

Puck Duel 1.4.2 uses Controller+ Input 0.30.1. Stick distance controls both the first step and the paddle’s cruising speed. Release the stick to brake, or reverse it to turn quickly. The version stays visible beside the game title and at the bottom of the rink. The [co-op guide](docs/local-coop-ux.md) and offline tests cover fine movement, diagonals, release and reversal.

## 1.3.0 (22 December 2026)

- Puck Duel 1.4.0 uses Controller+ Input 0.29.0 and Unity WebRTC 3.0.0. Watch the route beside each phone player. A player keeps the same paddle if the game falls back to the relay.
- Paddles reverse direction faster. A puck pressed into a corner slides free and produces a single tap.
- The [co-op guide](docs/local-coop-ux.md) covers motor cooldowns, testing a blocked connection and measuring input delay. The offline checks reproduce a pinned puck in each corner.

## 1.2.0 (22 December 2026)

- [Local co-op UX guide](docs/local-coop-ux.md) with Puck Duel screenshots, implementation notes and regression checks.
- Puck Duel 1.3.0 adds available controller lists, a menu owner border, a persistent bot option, a shorter Burst on X and rumble on contact.
- The browser picker and Unity project use SDK 0.28.0. Choose a free input or use Swap to trade sides.

## 1.1.0 (21 December 2026)

- Play Puck Duel 1.2.0 against a bot or a friend. A second player can replace the bot without resetting the score.
- Swap sides in the picker. In a rally, tap Smash to lunge at the puck and aim a shot.
- The Unity project and web starters use Controller+ SDK 0.27.0.

## 1.0.1 (2026-12-21)

Submitting a pull request now grants All Blue LLC permission to use the contribution commercially under the [contributor license](CONTRIBUTING.md). The public source license is unchanged.

## 1.0.0 (2026-12-21)

- Open Puck Duel 1.1.0 as a complete Unity project. A late player fills the open side and each phone gets a left joystick in Auto layout.
- Try the browser picker, engine starters and game logic with Controller+ SDK 0.24.1.
