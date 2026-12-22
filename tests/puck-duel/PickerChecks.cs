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
        Check(Application.version == PuckDuel.SampleVersion, "Visible version matches the standalone player");
        Check(game.Choosing && game.Lobby == null, "Picker starts offline");
        InputSystem.RegisterLayout<TestPad>();
        var one = InputSystem.AddDevice<TestPad>();
        yield return null;
        yield return null;
        var left = picker.Left;
        Check(left.Pad == one && game.BotSide == 1, "First pad plays against a bot");
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var type = typeof(PuckDuel);
        var drive = (Action<int,float>)Delegate.CreateDelegate(typeof(Action<int,float>), game, type.GetMethod("Drive", flags));
        var velocity = (Vector2[])type.GetField("vel", flags).GetValue(game);
        var reset = (Action)Delegate.CreateDelegate(typeof(Action), game, type.GetMethod("Place", flags));
        var tick = (Action<float>)Delegate.CreateDelegate(typeof(Action<float>), game, type.GetMethod("Tick", flags));
        var disc = type.GetProperty("Puck");
        var speed = type.GetField("speed", flags);
        var positions = (Vector2[])type.GetField("pos", flags).GetValue(game);
        void SetPuck(Vector2 start, Vector2 movement)
        {
            reset();
            type.GetField("timer", flags).SetValue(game, 0f);
            disc.SetValue(game, start);
            speed.SetValue(game, movement);
        }

        // A vertical puck beside the goal could bounce between the two
        // corners indefinitely. Measure travel across the rail, not along it.
        for (int side = 1; side >= 0; side--)
        {
            float rail = side == 0 ? 98 : 1102;
            float inward = side == 0 ? 1 : -1;
            Check(game.BotSide == side, "Bot guards the test goal");
            SetPuck(new Vector2(rail, 495), new Vector2(0, 345));
            positions[side] = new Vector2(rail + 25 * inward, 338);
            for (int n = 0; n < 100; n++) tick(1f / 180);
            Check((game.Puck.x - rail) * inward > 46 && game.LeftScore + game.RightScore == 0,
                "A glide beside the bot goal clears the rail without awarding a point");

            SetPuck(new Vector2(rail + 3 * inward, 516), new Vector2(310 * inward, -95));
            positions[side] = new Vector2(rail + 35 * inward, 503);
            for (int n = 0; n < 90; n++) tick(1f / 180);
            Check((game.Puck.x - rail) * inward > 46 && game.LeftScore + game.RightScore == 0,
                "A bot squeezing the puck releases it into play");
            picker.Swap();
        }
        reset();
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
        for (int n = 0; n < 360; n++) picker.Pulse(left, .5f, .6f, 110);
        Check(one.pulses == 1, "Repeated taps cannot queue or prolong a vibration");
        picker.Pulse(left, .9f, 1f, 170);
        Check(one.pulses == 2, "A stronger hit can replace the first pulse");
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
        InputSystem.QueueStateEvent(one, new GamepadState());
        yield return null;
        yield return null;
        // Take the same steps from a fresh position so a rail never limits speed.
        var minBefore = InputSystem.settings.defaultDeadzoneMin;
        var maxBefore = InputSystem.settings.defaultDeadzoneMax;
        float first = 0, cruising = 0;
        foreach (float push in new float[] { .02f, .1f, .25f, .5f, .75f, 1f })
        {
            InputSystem.QueueStateEvent(one, new GamepadState { leftStick = new Vector2(push, 0) });
            yield return null;
            yield return null;
            reset();
            drive(0, 1f / 180);
            float step = velocity[0].x;
            for (int i = 1; i < 18; i++) drive(0, 1f / 180);
            if (push == .02f) Check(step == 0 && velocity[0] == Vector2.zero, "Resting drift stays still");
            else Check(step > first && velocity[0].x > cruising, "A deeper push increases first step and speed at " + push);
            first = step;
            cruising = velocity[0].x;
        }
        InputSystem.QueueStateEvent(one, new GamepadState { leftStick = Vector2.left });
        yield return null;
        yield return null;
        reset();
        velocity[0] = Vector2.right * cruising;
        for (int i = 0; i < 7; i++) drive(0, 1f / 180);
        Check(velocity[0].x < 0, "Full reversal crosses zero within seven steps");
        InputSystem.QueueStateEvent(one, new GamepadState { leftStick = new Vector2(.6f, .8f) });
        yield return null;
        yield return null;
        reset();
        for (int i = 0; i < 18; i++) drive(0, 1f / 180);
        Check(Mathf.Abs(velocity[0].magnitude - cruising) < .1f && velocity[0].y < 0, "Diagonal speed and orientation");
        InputSystem.QueueStateEvent(one, new GamepadState());
        yield return null;
        yield return null;
        reset();
        velocity[0] = Vector2.right * cruising;
        for (int i = 0; i < 7; i++) drive(0, 1f / 180);
        Check(velocity[0] == Vector2.zero && picker.Move(0) == Vector2.zero, "Release brakes within seven steps");
        Check(InputSystem.settings.defaultDeadzoneMin == minBefore && InputSystem.settings.defaultDeadzoneMax == maxBefore,
            "No global stick settings changed");
        // Pin the puck between the pad and each corner for two seconds of physics.
        // Run the solver directly so the result is independent of rendering speed.
        for (int side = 0; side < 2; side++)
        for (int edge = 0; edge < 2; edge++)
        {
            var pad = side == 0 ? one : two;
            var other = side == 0 ? two : one;
            var dir = new Vector2(side == 0 ? 1 : -1, edge == 0 ? 1 : -1);
            InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = new Vector2(-dir.x, dir.y) });
            yield return null;
            yield return null;
            picker.StopFeedback();

            var corner = new Vector2(side == 0 ? 101 : 1099, edge == 0 ? 148 : 591);
            SetPuck(corner, dir * 215);
            positions[side] = corner + dir * 21;
            int hits = pad.pulses, stops = pad.stops, elsewhere = other.pulses;
            bool clearedBoth = false;
            int score = game.LeftScore + game.RightScore;
            for (int n = 0; n < 360; n++)
            {
                tick(1f / 180);
                Vector2 travel = game.Puck - corner;
                if (n < 108 && travel.x * dir.x > 46 && travel.y * dir.y > 46) clearedBoth = true;
            }
            Check(clearedBoth && game.LeftScore + game.RightScore == score,
                "A held squeeze clears both rails in corner " + side + "," + edge);
            InputSystem.QueueStateEvent(pad, new GamepadState());
            yield return new WaitForSecondsRealtime(.3f);
            Check(pad.pulses == hits + 1 && pad.stops == stops + 1 && other.pulses == elsewhere,
                "One contact gives one pulse and a stop on the correct pad");
        }
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            float rail = side == 0 ? 98 : 1102;
            float wall = side == 0 ? 145 : 594;
            SetPuck(new Vector2(600, wall), new Vector2(390, 0));
            for (int n = 0; n < 90; n++) tick(1f / 180);
            Check((game.Puck.y - wall) * sign > 46, "Parallel travel leaves the long wall");
            foreach (float post in new float[] { -1, 1 })
            {
                int beforeGoal = game.LeftScore + game.RightScore;
                SetPuck(new Vector2(rail + sign, 369.5f + 86 * post), new Vector2(-420 * sign, 0));
                tick(1f / 180);
                Check(((Vector2)speed.GetValue(game)).x * sign > 405 && game.LeftScore + game.RightScore == beforeGoal,
                    "Outside the post, the rail returns the shot");
                SetPuck(new Vector2(rail + sign, 369.5f + 84 * post), new Vector2(-420 * sign, 0));
                for (int n = 0; n < 30; n++) tick(1f / 180);
                Check(game.LeftScore + game.RightScore == beforeGoal + 1, "Just inside the post scores once");
            }
            int points = game.LeftScore + game.RightScore;
            SetPuck(new Vector2(rail - sign * 21, 369.5f), new Vector2(-12 * sign, 228));
            for (int n = 0; n < 60; n++) tick(1f / 180);
            Check(game.LeftScore + game.RightScore == points + 1, "Shallow shot entering the goal is not steered away");
        }
        InputSystem.RemoveDevice(two);
        yield return null;
        yield return null;
        Check(game.Choosing && picker.Left == left, "Device loss pauses without moving the other player");
        File.AppendAllText(Result, "PASS\n");
        Application.Quit(0);
    }
}
