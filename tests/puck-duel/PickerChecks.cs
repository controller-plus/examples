using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// The runner adds this file only to its temporary project.
public sealed class PickerChecks : MonoBehaviour
{
    public sealed class TestPad : Gamepad
    {
        public int pulses;
        public int stops;
        public override void SetMotorSpeeds(float low, float high)
        {
            if (low > 0 || high > 0) pulses++;
            else stops++;
        }
    }

    static string Result => Environment.GetEnvironmentVariable("PUCK_CHECK_RESULT");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!string.IsNullOrEmpty(Result)) new GameObject("Example checks").AddComponent<PickerChecks>();
    }

    void Check(bool passed, string description)
    {
        File.AppendAllText(Result, (passed ? "OK " : "FAIL ") + description + "\n");
        if (passed) return;
        Application.Quit(2);
        throw new InvalidOperationException(description);
    }

    IEnumerator Tap(Gamepad pad, GamepadButton button)
    {
        InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(button));
        yield return null;
        yield return null;
        InputSystem.QueueStateEvent(pad, new GamepadState());
        yield return null;
        yield return null;
    }

    IEnumerator Start()
    {
        // Ignore any real pads within this test player only.
        foreach (var pad in Gamepad.all) InputSystem.DisableDevice(pad, true);
        yield return new WaitForSecondsRealtime(.4f);
        var game = FindFirstObjectByType<PuckDuel>();
        var picker = game.Picker;
        Check(game.Choosing && game.Lobby == null, "Picker starts offline");
        InputSystem.RegisterLayout<TestPad>();
        var one = InputSystem.AddDevice<TestPad>();
        yield return null;
        yield return null;
        var left = picker.Left;
        Check(left.Pad == one && game.BotSide == 1, "First pad plays against a bot");
        var two = InputSystem.AddDevice<TestPad>();
        yield return null;
        yield return null;
        var right = picker.Right;
        Check(picker.Left == left && right.Pad == two, "Second pad takes the open side");
        Check(!picker.CanPick(1, left) && !picker.Pick(1, left.Id), "Occupied choice is hidden and rejected");
        yield return Tap(one, GamepadButton.DpadRight);
        yield return Tap(one, GamepadButton.South);
        Check(picker.OwnerSide == 0 && picker.EditingSide == 1, "Left edits Right");
        yield return Tap(two, GamepadButton.South);
        Check(picker.Left == left && picker.Right == right && picker.EditingSide == 1, "Non-owner cannot confirm");
        yield return Tap(one, GamepadButton.East);
        Check(!picker.IsChoosingDevice && picker.Left == left && picker.Right == right, "Back preserves both assignments");
        picker.Swap();
        Check(picker.Right == left && picker.Left == right, "Explicit swap trades players");
        picker.Swap();
        Check(picker.PickBot(1), "A player can choose to keep the bot");
        yield return Tap(two, GamepadButton.South);
        Check(picker.BotLocked(1) && game.Choosing, "Idle pad cannot take the bot or start");
        picker.OpenToJoin(1);
        Check(picker.Right == right, "Open to join admits the waiting pad");
        picker.Pulse(left, .5f, .6f, 110);
        yield return new WaitForSecondsRealtime(.2f);
        Check(one.pulses > 0 && one.stops > 0 && two.pulses == 0, "Vibration reaches one pad and ends");
        picker.SetVibration(left, false);
        int before = one.pulses;
        picker.Pulse(left, .7f, .9f, 110);
        Check(one.pulses == before, "Vibration opt-out is per device");
        picker.SetVibration(left, true);
        game.Play();
        yield return new WaitForSecondsRealtime(1.18f);
        InputSystem.QueueStateEvent(one, new GamepadState().WithButton(GamepadButton.West));
        yield return null;
        yield return null;
        Check(!game.Choosing && game.Charge(0) < 1 && game.Charge(1) == 1, "X fires the owning player's Burst");
        yield return new WaitForSecondsRealtime(.85f);
        Check(game.Charge(0) == 1, "A held button does not repeat");
        InputSystem.RemoveDevice(two);
        yield return null;
        yield return null;
        Check(game.Choosing && picker.Left == left, "Device loss pauses without moving the other player");
        File.AppendAllText(Result, "PASS\n");
        Application.Quit(0);
    }
}
