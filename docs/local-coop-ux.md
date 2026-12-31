# Local co-op UX for a shared screen

A player on the left wants to put a bot on the right. They move their stick right. **What should move?** The focus border. Their paddle, name, controller and score should stay exactly where they were.

Try it in [Puck Duel for Unity](../unity/PuckDuel). Connect two controllers. From the picker, use the left player’s stick to focus Right. Press the bottom face button to open the list. On a keyboard, use **1** and **2**. During play, **Start** or **C** returns to the picker.

![P1 on the left owns the teal border. P2 on the right keeps its orange card. Pad 4 is excluded from the list for Pad 5.](images/picker.png)

The teal player is driving the menu. The orange card is the seat they are editing. Pad 4 already controls Left, so it never appears in Right’s list. Back leaves both players in place.

## 1. Separate people, seats, devices and focus

Use an ID for each, even if a prototype only has two identical controllers. Puck Duel combines the player and the device for one session. A game with persistent profiles should keep them separate.

| State | Puck Duel example | When to change it |
| --- | --- | --- |
| Seat | Left, with the left goal and its score | A round starts or the rules explicitly reset the score |
| Input source | Pad 4, a phone ID or the WASD half of a keyboard | A player joins, confirms a different input, swaps or leaves |
| Menu owner | P1 on the left | A player intentionally starts navigating, leaves or hands off |
| Target | The right card | Navigation or a pointer moves focus |
| Highlighted option | Pad 5 in the list | The menu owner moves through the available choices |

**Keep the fill with the seat and the outline with the person acting.** Use the same colors in the picker, score display and rink. Put **YOU** on the owner. Put **Choosing** on the target and name both in a sentence. Read the screen in grayscale from the sofa. Players must still know who can press Confirm and what will change.

![P2 is now choosing for P1. The outline is orange and the left card stays teal.](images/right-edits-left.png)

For three to eight people, give the menu to one player at a time. Show their name next to the selected item and carry their color onto the focused game, filter and pause control. Keep that owner through roster updates. If they leave, hand control to another connected player and announce the handoff. If the owner was editing a seat, close the unfinished edit first.

## 2. Make a controller choice safe to explore

- **Join the first free seat.** When a player is already on the right, put their friend on the left. Keep unused keyboard halves available until someone actually uses or selects them.
- **Show a list.** Include the current controller, free inputs, keyboard halves and applicable bot choices. Give identical models different numbers. Offer **Test rumble** so people can identify a controller without guessing. Never identify a device solely by its display name.
- **Check ownership twice.** Filter the list when drawing it, then check again on confirmation. Store the highlighted device ID. If someone unplugs it, clear the highlight. The next device in the list must never inherit a pending confirmation.
- **Only Swap trades seats.** Moving a stick, opening a card, hovering, canceling, joining a third controller or tapping Play should never exchange two players. Each press performs one action. Require a return to neutral before repeating a menu direction.
- **One owner per open list.** If the other player taps a button while you browse, their input must not commit your choice. Keep Back available. Never leave a player trapped in a submenu after their controller disconnects.

The [Unity picker](../unity/PuckDuel/Packages/plus.controller.input/Runtime/ControllerPlusPicker.cs) owns the assignments. Its [navigation code](../unity/PuckDuel/Packages/plus.controller.input/Runtime/ControllerPlusPickerNavigation.cs) owns focus and the [panel](../unity/PuckDuel/Packages/plus.controller.input/Runtime/ControllerPlusPickerPanel.cs) draws both. When building your own UI, feed the same rule to drawing and selection.

```csharp
// In a custom picker, rebuild the rows after a roster change.
foreach (var device in picker.Choices)
    if (picker.CanPick(targetSide, device))
        AddRow(device.Id, device.Name);

// On Confirm, the roster may already have changed.
if (!picker.Pick(targetSide, highlightedDeviceId))
    RefreshChoices();

// Only the dedicated Swap action calls picker.Swap().
```

Here `AddRow` and `RefreshChoices` stand for your UI methods. For a web game, [open the browser picker](../examples/pick-sides). Use `picker.optionsFor(side)`, check the return value of `picker.choose(side, id)`, and call `picker.swap()` only on a deliberate swap.

![The web picker offers Morgan and the keyboard halves for Right. River is already on the left.](images/browser-options.png)

## 3. Give solo players a way back

![A newly connected gamepad joins Right at 2 to 1 while Mira keeps Left](../unity/PuckDuel/Media/duel-joined.png)

A wireless gamepad just took the bot’s side. Mira still leads 2–1. The next serve waits a moment so the new player can find the paddle.

An automatic bot fills a vacancy. A bot someone explicitly picked is a choice worth protecting.

| What happens | Expected behavior |
| --- | --- |
| One player joins | Show **Play vs Bot**. A friend can still join. |
| A second player joins the open side during a rally | Show their name and side. Keep both scores. Give them a fresh serve. |
| P1 wants to play alone again | Open Right, choose **Play vs bot**, then resume. P2 can leave the pad plugged in. |
| That pad sends input or another pad connects | Keep the selected bot. An unused controller cannot start the match. |
| P1 chooses **Open to join** | Allow another controller to take the side again. A waiting controller may be available immediately. |
| Someone drops unexpectedly | Pause, clear held actions and stop feedback. Let them reconnect, choose another input or continue against a bot. |

![An explicitly selected bot stays in place. Open to join makes the seat available.](images/bot-options.png)

In Puck Duel, `AllowSolo` enables a bot, `IsBot(side)` tells the game which paddle to drive, `PickBot(side)` reserves the side and `OpenToJoin(side)` releases it. The game implements the opponent. Avoid adding a fake connected gamepad just to fill a slot.

For private roles, hidden cards or puzzles, a bot might reveal information. Hold the absent player’s place, pause or admit a new player next round. Tell a late arrival which rule applies and when they can play.

## 4. Show the controls that work right now

![The controls panel identifies both pads and explains movement, Burst, changing devices and pausing.](images/controls.png)

List actions for the input assigned to each seat. A phone paired with a desktop virtual gamepad appears to Unity as a gamepad. A phone scanning the game's QR receives a game-specific layout. Test both.

| Context | Useful actions |
| --- | --- |
| Picker | Start, switch focus, choose a controller, swap and help |
| Editing an input | Browse, confirm, cancel, toggle vibration and test the highlighted pad |
| Rally | Move, Burst and pause |
| Match over | Rematch or return to controller selection |

Do not assume **X** is in the same position on every pad. Controller+ can label the top button X on the classic layout and the left button X on the standard layout. PlayStation uses a cross at the bottom. In the rally, Puck Duel accepts all three positions for Burst, because no other action competes for them. If your game needs all four buttons, show the correct glyphs and let players remap them.

When a screen changes, consume the press that opened it. A held confirmation must not fire the next action. Test with a player who has never seen the game and watch what they press before explaining the controls.

## 5. Make an action feel useful before it succeeds

![Mira uses Burst from the left. The player on the gamepad defends the right goal with the score at 2 to 1.](../unity/PuckDuel/Media/duel-rally.png)

In [PuckDuel.cs](../unity/PuckDuel/Assets/PuckDuel/PuckDuel.cs), `ReadShots` detects a press, `Drive` moves the paddle, and `Hit` resolves contact. Keep these separate so you can tell a missed input from a missed shot.

- **Far away**, Burst immediately moves the paddle toward the puck. Show a ring and a short pulse. Respect the center line. A miss cannot redirect a puck across the rink.
- **Close up**, catch a puck in front even when it just started to move away. Aim at the less guarded part of the goal. Give impact a stronger pulse and a colored trail.
- **During recovery**, show a meter beside the owning player’s score. A tap in the final 0.19 seconds can fire as soon as the action becomes ready. A held button never repeats. Puck Duel uses a 0.72-second recharge. Tune these values for your own round length and speed.
- **Against a bot**, give the opponent a reaction interval and a slower return. A beginner should have time to read the puck’s direction and move before the next shot.

## 6. Route feedback to the person who acted

Use the input assigned to the seat. A global “current gamepad” can change as soon as someone else touches a stick.

```csharp
var player = side == 0 ? picker.Left : picker.Right;
if (!picker.IsBot(side))
    picker.Pulse(player, 0.45f, 0.68f, 115);
```

The [feedback code](../unity/PuckDuel/Packages/plus.controller.input/Runtime/ControllerPlusPickerFeedback.cs) uses one route at a time. A game QR uses Controller+ phone feedback. Physical and desktop virtual pads use Unity’s motor output. A keyboard gets the same visible cues. A device, operating system or player setting may suppress vibration. Sound mute and vibration are independent.

Run `Poll` every frame and `RefreshDevices` in a custom overlay. Stop motors on timeout, reassignment, pause, loss of focus and exit. Test with sound muted, vibration off and two identical controllers. A simulated motor report proves the command was sent. Check the feel on a real device separately.

### One tap for one collision

Press a paddle into a corner and keep pushing. The puck should come back into the rink and your controller should go quiet, even if you never release the stick.

1. **In the game**, trigger feedback on the first impact. The solver may still correct overlap every step. Puck Duel waits until the puck has cleared the paddle by more than 7 game units for 55 ms before rearming a normal hit. At a rail, the paddle yields and the puck leaves at an angle. A new Burst can still hit.
2. **In the SDK**, give each controller its own deadline. The picker leaves a 45 ms gap after a pulse. Equal or weaker repeats can extend the quiet period only. A stronger shot can replace a dash. A late tap loses its meaning, so the Unity output queue expires unsent short pulses. Never make a stop wait for a cooldown.
3. **On the device**, end the motor locally even if a stop packet never arrives. Bound repeated short effects separately from a long continuous vibration. Test a second controller at the same time so a busy first player cannot suppress the second.

### Check the direction after a rebound

A puck can travel the full length of a rail without leaving it. Measure the gap from the rail that trapped it. In Puck Duel, press the puck into each corner and keep the stick held. Check that it moves a puck width away from both rails. Repeat on the bot’s side. A squeeze should give one pulse, even if the paddle stays in contact.

Then check each post. A shot just inside the opening should score once, a shot just outside should rebound, and a shallow shot already going into the goal should keep going.

## 7. Keep a seat through a network change

![Mira uses a WebRTC channel for the left paddle while the bot plays on the right.](images/webrtc.png)

One phone may have a fast local connection while the next uses a server. Keep a single input device per player. Put the route near that player’s name and keep the score, selected paddle and vibration setting when the route changes.

- **Check both ends.** A phone needs a game that supports peer input. In the [Unity adapter](../unity/PuckDuel/Packages/plus.controller.input/Runtime/ControllerPlusPeers.cs), set `EnablePeerInput` before opening the room. The complete project includes Unity WebRTC 3.0.0. Use `HasPeerInput(id)` to show the active path. The phone distinguishes a direct link from a TURN connection.
- **Try the fallback during a rally.** Block the peer path in your test setup, then reverse the stick and tap once. The paddle should change direction, the tap should count once and the menu should stay closed. Reject older snapshots across the handoff. Release input after silence without repeating an action that was already held.
- **Measure the whole trip.** Relay ping covers the phone to the relay and back. It misses the game’s connection and the time spent waiting for Unity. Log a sequence number at receive, input update and render on the game’s clock. Send a rapid series of reversals at 100 updates per second, insert a 100 ms pause, then release. Compare the last arrival with the first frame at rest. If the queue keeps growing after every burst, check whether the network reader is waiting for a frame per message.
- **Keep the two phone setups distinct.** A phone using the game QR connects to the game. A phone using the desktop companion appears to the game as a regular pad. Check that path in the companion. [Compare routes and ping measurements](https://controller.plus/docs/connections.html#routes-and-latency).

## 8. Keep small stick movements small

Try to park a paddle one puck-width to the left. A player should be able to creep that far without having to flick the stick or time a full-speed dash.

1. **Measure thumb distance from the center of the well.** A drawn cap moves a shorter distance than your thumb. In the Controller+ touch layout, the inner 4% rests at zero, full strength starts at 96% and a smooth curve gives more room for aiming. Quarter, half and three-quarter pushes send about 19%, 45% and 74% strength. Use one radius for both axes to keep diagonal direction intact.
2. **Preserve the value through the connection.** For a virtual pad, test the desktop Gamepad profile. A key mapping can only send down or up. For a direct phone, compare the received value and the picker value. Do the same after switching to the relay. Once a source sends 100%, downstream code cannot recover the original thumb position.
3. **Apply a dead zone once.** Controller+ touch sticks already center themselves. The [Unity picker](../unity/PuckDuel/Packages/plus.controller.input/Runtime/ControllerPlusPicker.cs) keeps direct phone input intact. A physical pad can drift at rest. Puck Duel uses a 4% radial dead zone for physical and desktop virtual pads. For a worn controller, increase it or use Unity’s default. Leave project-wide settings alone.
4. **Measure the first step and the cruising speed.** Use the vector’s length for acceleration and keep the vector itself for target velocity. Normalizing a tiny push makes it as fast as a full one. Brake promptly when the player lets go or reverses. Leave deliberate dashes independent of stick distance.

The [game’s Drive method](../unity/PuckDuel/Assets/PuckDuel/PuckDuel.cs) runs at a fixed physics step. To check movement, start away from a wall, compare the distance in one step and again after 100 ms. Test both directions and a diagonal. A keyboard or D-pad should still give an immediate full-speed target.

## 9. Test the controller while the game is playing

![The wheel of Car Demo, turned, with DRIFT beside the brake, BOOST beside the gas and the gas left at a quarter](images/quarter-gas.webp)

Slide the gas to a quarter, let go and steer. It stays where you left it, so that thumb is free for BOOST. Stop the motion stream while the phone stays connected. The front wheels should straighten and the gas must stay at a quarter. Slide it down to stop accelerating. Check both the game QR and the desktop Gamepad profile. On a keyboard profile check the direction keys individually.

- Treat analog pedals as the most recent value. Preserve brief digital presses that begin and end between game ticks.
- When a sound and an explicit motor pulse describe the same hit, send the sound with an empty vibration pattern. Stop the motor when the player loses control.
- A stick tap near center clicks. A press within 300 ms after a tap holds the click while the stick moves. Test a smooth fast flick, a second finger and a canceled touch. None should add a click.
- In Run and Gun, compare the same thumb distance on the Remote and Gamepad. Check the time it takes the view to stop on direct and bursty connections. Keep the trigger timestamp separate from the predicted display pose.

## Run the checks

1. Run `npm ci`, `npm run setup` and `npm test` from the repository root for the browser picker and project consistency checks.
2. On an Apple silicon Mac with Unity 6000.7.0f1 and Mac build support, run `npm run test:puck-duel` with `UNITY_EDITOR` set to the editor executable. The [offline fixture](../tests/puck-duel/PickerChecks.cs) uses a temporary copy of the project and simulated devices.
3. Run the following physical checks on the target platform. Record the build, device, route and observed result for each. Keep QR codes and room links out of shared captures.

| Check | Fail the build if |
| --- | --- |
| Open Right from Left, and then Left from Right | The border has the target’s color, the owner is unclear, or the editing pad appears in the other list. |
| Unplug a highlighted controller before confirming | Another controller is assigned without a new choice. |
| Keep a bot with a second pad still connected | The next button press silently replaces the bot. |
| Swap, bring a friend in, then drop and return | An occupied seat changes, the score resets or a held action fires again. |
| Tap X far away, at contact and just after the bounce | The press has no visible response when ready, or a distant miss moves the puck. |
| Try a game QR, a desktop virtual pad and a physical pad | Vibration goes to the wrong person, continues after pause or disappears when sound is muted. |
| Move a stick a quarter, halfway, three quarters and fully through its travel | Two pushes give the same speed, a diagonal goes faster, release drifts or a reversal keeps accelerating the wrong way. |
| Compare the same phone over a game QR and a virtual pad | A gentle push is lost or hits full speed in either setup. Check the desktop profile and compare input before and after each dead zone. |
| Hold the puck in all four corners, release, then hit it again | The puck stays pinned, a motor runs on or the next clean hit gives no feedback. |
| Interrupt the peer path mid-rally and restore it | A player moves seats, a button repeats or the stick stays held after release. |
| Hand a menu to the next person in a party game | Focus, the owner’s name and their color disagree, or both players can confirm the same choice. |

When you change a binding, seat rule or feedback route, update the relevant row, screenshot and regression test in the same change. For a new game, document any deliberate exception, especially when private information or turn order prevents a mid-round join.
