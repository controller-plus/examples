# Puck Duel 1.4.3 for Unity

**One player has a gamepad. The other has a phone.** Play air hockey together on one screen, or take on the bot while you wait for a friend. First to five wins.

![Mira uses Burst from the left. The player on the gamepad defends the right goal with the score at 2 to 1.](Media/duel-rally.png)

[Play on an Apple silicon Mac](https://controller.plus/downloads#puck-duel) · [Read the code](#read-the-code) · [Build a player](#build-a-player)

Use Unity Hub to open this folder with Unity 6000.7.0f1. Let Package Manager finish fetching the Unity dependencies, including Input System 6.7.0. Controller+ Input 0.31.2 is embedded under `Packages/plus.controller.input`. The scene is already in Assets. You can skip importing the package sample.

1. Open `Assets/PuckDuel/PuckDuel.unity` and press **Play**.
2. Scan the QR code on screen with a phone, connect a regular controller or use the keyboard. Local controllers work offline. The phone room uses the Controller+ service.
3. Use the left stick to move and **Burst** to attack. First to five wins.

## Play on a phone and a gamepad

![The opening screen with a preview QR linking to downloads and two available sides](Media/duel-join.png)

The QR codes in these pictures open the [Puck Duel downloads](https://controller.plus/downloads#puck-duel). To join a match, scan the code in your own game.

Start a rally against the bot. When a friend connects a gamepad that Unity recognizes, they take the open side. Your paddle stays yours, the score stays put and a fresh serve gives them time to get ready.

![A newly connected gamepad joins Right at 2 to 1 while Mira keeps Left](Media/duel-joined.png)

## Phone connection

![Mira’s phone on Left and a wireless controller on Right](Media/duel-pair.png)

Unity fetches `com.unity.webrtc` 3.0.0 from its registry. Allow local network access when prompted. Watch **Relay** change to **WebRTC** beside your side when the phone opens a data channel. Check the phone to see whether that channel is direct or goes through a nearby server. If it cannot open, the game keeps using the room server. Players keep their seats as the route changes.

The room can share one player’s Pro relay without changing anyone else’s subscription. [What the ping measures](https://controller.plus/docs/connections.html#what-ping-measures).

To test feedback, keep pushing into a corner. A single contact gives one tap. The puck comes off the rail at an angle, even when the bot presses from the other side. Pull back, then hit it again to feel a fresh pulse.

Look for **v1.4.3** beside the title or next to **Controllers** at the bottom of the rink. It stays visible between points and during a rematch.

## Control your speed

Move the left stick a little to line up the paddle. Push it halfway to follow the puck and to the rim to sprint. Let go to brake. Burst still makes the same short dash at any stick position. The D-pad and keyboard give full-speed directions.

With a game QR, `ControllerPlusPicker.Move(side)` keeps the strength the phone sends. With a desktop virtual pad, use the **Gamepad** profile to keep analog movement. Mapping the stick to arrow keys gives the game only pressed or released.

Puck Duel sets `GamepadDeadzone = 0.04f` on the picker for physical and virtual pads. This affects only that picker. Other games can leave the property unset for Unity’s default or raise it if a controller drifts. In `Drive`, multiply the movement vector by top speed and use its length for acceleration. Keep that length when changing direction.

## Play with a controller

![The left phone player opens the right controller list. A teal outline surrounds the orange card.](Media/duel-options.png)

Choose **Play** with one player and a bot takes the other side. A friend can join during a rally. Their controller replaces the bot, both scores stay and a fresh serve gives them time to get ready.

Open **Choose controller** on either side to see the current device and available alternatives. The teal or orange border shows who is navigating. The card’s fill shows which side will change. Only **Swap** exchanges the players.

To return to solo play, press **Start** or **C**, open the other side and choose **Play vs bot**. The other controller can stay connected. To let a friend back in, choose **Open to join** or select their controller.

Tap **Burst** to dash toward the puck. A close forward hit aims for the open part of the goal. Even from far away the paddle moves toward the puck, stopping at the center line. The green meter refills in 0.72 seconds. Release and tap again for the next burst.

| Action | Phone paired with the game | Gamepad | Keyboard |
| --- | --- | --- | --- |
| Start or resume | Play or Resume | Bottom face button | Space |
| Choose a controller | Change | Top or left face button | 1 for Left, 2 for Right |
| Browse options | Left stick | Stick or D-pad | Arrow keys |
| Confirm or go back | Choose or Back | Bottom or right face button | Enter or Escape |
| Swap players | Swap | Focus the center arrows and confirm | Tab |
| Move the paddle | Left joystick | Left stick or D-pad | WASD or arrow keys |
| Burst | Burst | X or bottom face button | F or X for WASD, Right Shift for arrows |
| Pause for controllers | Start | Start | C or Escape |
| See the controls in the picker | Help | Right face button | F1 |

For a phone paired with the desktop companion as a virtual gamepad, follow the **Gamepad** column. Open the side’s options to test rumble or turn vibration off. Sound has its own switch.

[Local co-op UX guide for developers](https://github.com/controller-plus/examples/blob/main/docs/local-coop-ux.md)

![The phone and the gamepad have their own lists of actions for moving, Burst, changing sides and pausing](Media/duel-help.png)

The in-game controls guide changes with each seat. Here the phone player has a **Burst** key and the gamepad player can use **X** or the bottom face button.

## Build a player

In **File → Build Profiles**, select a desktop platform with build support installed. Check that `Assets/PuckDuel/PuckDuel.unity` is enabled in the Scene List. Choose **Build** and an empty output folder. Start a standalone player with `--offline` to skip opening a phone room.

The [Mac download](https://controller.plus/downloads#puck-duel) is for Apple silicon. See [the Unity integration](https://github.com/controller-plus/sdk/blob/v0.31.2/docs/puck-duel.md) for the reusable picker.

## Read the code

- [PuckDuel.cs](Assets/PuckDuel/PuckDuel.cs) sets the phone layout, handles joins, serves the puck and draws the rink.
- [ControllerPlusPicker.cs](Packages/plus.controller.input/Runtime/ControllerPlusPicker.cs) assigns phones, gamepads and keyboard halves.
- [ControllerPlusPickerNavigation.cs](Packages/plus.controller.input/Runtime/ControllerPlusPickerNavigation.cs) keeps focus separate from assignments.
- [ControllerPlusPickerFeedback.cs](Packages/plus.controller.input/Runtime/ControllerPlusPickerFeedback.cs) routes vibration to a phone or gamepad and stops its motors.
- [ControllerPlusPickerPanel.cs](Packages/plus.controller.input/Runtime/ControllerPlusPickerPanel.cs) draws the optional picker.

The [Controller+ SDK Integration License 0.1](LICENSE.md) permits commercial game integration. Keep the license and notices. The Bricolage Grotesque and DM Sans font licenses are in `Assets/PuckDuel/Resources`.
