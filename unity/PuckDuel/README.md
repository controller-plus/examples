# Puck Duel 1.1.0 for Unity

Use Unity Hub to open this folder with Unity 6000.7.0f1. Let Package Manager finish fetching the Unity dependencies, including Input System 6.7.0. Controller+ Input 0.24.1 is embedded under `Packages/plus.controller.input`. The scene is already in Assets. You can skip importing the package sample.

1. Open `Assets/PuckDuel/PuckDuel.unity` and press **Play**.
2. Scan the QR code on screen with a phone, connect a regular controller or use the keyboard. Local controllers work offline. The phone room uses the Controller+ service.
3. Move the stick toward the side you want. To swap, click the middle arrows or press **Tab**. The next controller takes the open side, including during play. Using a keyboard half reserves it.
4. Press **Space**, **Enter** or the bottom face button to serve. Move with the left stick, WASD or the arrow keys. First to five wins. Press the same button for a rematch.

Press **C**, **Escape** or **Start** to change players. On the phone, choose **Sides**. You can also click the open side over a goal to show the QR code. A dropped controller pauses play. To restore the requested left joystick, set **Menu → Layout → Auto** on the phone.

## Build a player

In **File → Build Profiles**, select a desktop platform with build support installed. Check that `Assets/PuckDuel/PuckDuel.unity` is enabled in the Scene List. Choose **Build** and an empty output folder. Start a standalone player with `--offline` to skip opening a phone room.

The [Mac download](https://controller.plus/downloads#puck-duel) is for Apple silicon. See [the Unity integration](https://github.com/controller-plus/sdk/blob/v0.24.1/docs/puck-duel.md) for the reusable picker.

## Read the code

- [PuckDuel.cs](Assets/PuckDuel/PuckDuel.cs) sets the phone layout, handles joins, serves the puck and draws the rink.
- [ControllerPlusPicker.cs](Packages/plus.controller.input/Runtime/ControllerPlusPicker.cs) assigns phones, gamepads and keyboard halves.
- [ControllerPlusPickerPanel.cs](Packages/plus.controller.input/Runtime/ControllerPlusPickerPanel.cs) draws the optional picker.

The [Controller+ SDK Integration License 0.1](LICENSE.md) permits commercial game integration. Keep the license and notices. The Bricolage Grotesque and DM Sans font licenses are in `Assets/PuckDuel/Resources`.
