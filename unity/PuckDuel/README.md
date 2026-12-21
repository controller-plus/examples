# Puck Duel 1.2.0 for Unity

Use Unity Hub to open this folder with Unity 6000.7.0f1. Let Package Manager finish fetching the Unity dependencies, including Input System 6.7.0. Controller+ Input 0.27.0 is embedded under `Packages/plus.controller.input`. The scene is already in Assets. You can skip importing the package sample.

1. Open `Assets/PuckDuel/PuckDuel.unity` and press **Play**.
2. Scan the QR code on screen with a phone, connect a regular controller or use the keyboard. Local controllers work offline. The phone room uses the Controller+ service.
3. The bot takes the empty side. Tap **Swap**, press **Tab** or use the west face button to switch sides. Choose **Play** or press **Space** to serve.
4. Tap **Smash** as the puck reaches your half. Your paddle lunges toward the puck and a forward hit aims at the less guarded part of the goal. Watch for the meter beside your score to turn green again after 1.6 seconds. First to five wins.

A second controller can take the bot’s side even after play begins. Both players keep their score. Click **Join here** or press **C** for the QR code. To change controllers, use **C**, **Escape** or the gamepad’s **Start** button. A disconnect pauses play. Choose **Resume** to continue.

| Controller | Move | Smash |
| --- | --- | --- |
| Phone | Left joystick with Layout set to Auto | Tap Smash |
| Gamepad | Left stick or D-pad | Bottom face button |
| Keyboard | WASD | F |
| Keyboard | Arrow keys | Right Shift |

## Build a player

In **File → Build Profiles**, select a desktop platform with build support installed. Check that `Assets/PuckDuel/PuckDuel.unity` is enabled in the Scene List. Choose **Build** and an empty output folder. Start a standalone player with `--offline` to skip opening a phone room.

The [Mac download](https://controller.plus/downloads#puck-duel) is for Apple silicon. See [the Unity integration](https://github.com/controller-plus/sdk/blob/v0.27.0/docs/puck-duel.md) for the reusable picker.

## Read the code

- [PuckDuel.cs](Assets/PuckDuel/PuckDuel.cs) sets the phone layout, handles joins, serves the puck and draws the rink.
- [ControllerPlusPicker.cs](Packages/plus.controller.input/Runtime/ControllerPlusPicker.cs) assigns phones, gamepads and keyboard halves.
- [ControllerPlusPickerPanel.cs](Packages/plus.controller.input/Runtime/ControllerPlusPickerPanel.cs) draws the optional picker.

The [Controller+ SDK Integration License 0.1](LICENSE.md) permits commercial game integration. Keep the license and notices. The Bricolage Grotesque and DM Sans font licenses are in `Assets/PuckDuel/Resources`.
