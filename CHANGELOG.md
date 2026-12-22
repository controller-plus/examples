# Changes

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
