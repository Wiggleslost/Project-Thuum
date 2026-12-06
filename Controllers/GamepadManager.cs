using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ThuumLauncher.Controllers
{
    public enum GamepadButton
    {
        DPadUp,
        DPadDown,
        DPadLeft,
        DPadRight,
        A,
        B,
        X,
        Y,
        LB,
        RB,
        LS,
        RS,
        Start,
        Back
    }

    public enum GamepadAxis
    {
        LeftStickX,
        LeftStickY,
        RightStickX,
        RightStickY,
        LeftTrigger,
        RightTrigger
    }

    public class GamepadState
    {
        public bool IsConnected { get; set; }
        public bool[] ButtonStates { get; set; } = new bool[14];
        public float[] AxisValues { get; set; } = new float[6];
    }

    public class GamepadEventArgs : EventArgs
    {
        public GamepadButton Button { get; set; }
        public bool IsPressed { get; set; }
        public int PlayerIndex { get; set; }
    }

    public class GamepadAxisEventArgs : EventArgs
    {
        public GamepadAxis Axis { get; set; }
        public float Value { get; set; }
        public int PlayerIndex { get; set; }
    }

    public class XInputConstants
    {
        public const uint ERROR_SUCCESS = 0;
        public const uint ERROR_DEVICE_NOT_CONNECTED = 1167;

        public const ushort XINPUT_GAMEPAD_DPAD_UP = 0x0001;
        public const ushort XINPUT_GAMEPAD_DPAD_DOWN = 0x0002;
        public const ushort XINPUT_GAMEPAD_DPAD_LEFT = 0x0004;
        public const ushort XINPUT_GAMEPAD_DPAD_RIGHT = 0x0008;
        public const ushort XINPUT_GAMEPAD_START = 0x0010;
        public const ushort XINPUT_GAMEPAD_BACK = 0x0020;
        public const ushort XINPUT_GAMEPAD_LEFT_THUMB = 0x0040;
        public const ushort XINPUT_GAMEPAD_RIGHT_THUMB = 0x0080;
        public const ushort XINPUT_GAMEPAD_LEFT_SHOULDER = 0x0100;
        public const ushort XINPUT_GAMEPAD_RIGHT_SHOULDER = 0x0200;
        public const ushort XINPUT_GAMEPAD_A = 0x1000;
        public const ushort XINPUT_GAMEPAD_B = 0x2000;
        public const ushort XINPUT_GAMEPAD_X = 0x4000;
        public const ushort XINPUT_GAMEPAD_Y = 0x8000;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct XINPUT_GAMEPAD
    {
        public ushort wButtons;
        public byte bLeftTrigger;
        public byte bRightTrigger;
        public short sThumbLX;
        public short sThumbLY;
        public short sThumbRX;
        public short sThumbRY;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct XINPUT_STATE
    {
        public uint dwPacketNumber;
        public XINPUT_GAMEPAD Gamepad;
    }

    public class GamepadManager : IDisposable
    {
        [DllImport("xinput1_4.dll", SetLastError = true)]
        private static extern uint XInputGetState(uint dwUserIndex, ref XINPUT_STATE pState);

        private GamepadState[] states = new GamepadState[4];
        private GamepadState[] previousStates = new GamepadState[4];
        private CancellationTokenSource? pollToken;
        private Task? pollTask;
        private int pollRateMs = 16;
        private bool disposed = false;

        public event EventHandler<GamepadEventArgs>? ButtonPressed;
        public event EventHandler<GamepadEventArgs>? ButtonReleased;
        public event EventHandler<GamepadAxisEventArgs>? AxisChanged;
        public event EventHandler? GamepadConnected;
        public event EventHandler? GamepadDisconnected;

        public bool IsEnabled { get; private set; } = false;
        public bool VibrateEnabled { get; set; } = true;

        public GamepadManager()
        {
            for (int i = 0; i < 4; i++)
            {
                states[i] = new GamepadState();
                previousStates[i] = new GamepadState();
            }
        }

        public void Start()
        {
            if (IsEnabled) return;
            if (disposed) throw new ObjectDisposedException(nameof(GamepadManager));

            IsEnabled = true;
            pollToken = new CancellationTokenSource();
            pollTask = PollGamepadsAsync(pollToken.Token);
        }

        public void Stop()
        {
            if (!IsEnabled) return;

            IsEnabled = false;
            pollToken?.Cancel();
            try { pollTask?.Wait(1000); } catch { }
        }

        private async Task PollGamepadsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    for (int i = 0; i < 4; i++)
                    {
                        UpdateGamepadState(i);
                    }
                    await Task.Delay(pollRateMs, token);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Gamepad polling error: {ex.Message}");
                }
            }
        }

        private void UpdateGamepadState(int playerIndex)
        {
            var state = states[playerIndex];
            var previousState = previousStates[playerIndex];

            var xinputState = new XINPUT_STATE();
            uint result = XInputGetState((uint)playerIndex, ref xinputState);

            if (result != XInputConstants.ERROR_SUCCESS)
            {
                if (state.IsConnected)
                {
                    state.IsConnected = false;
                    GamepadDisconnected?.Invoke(this, EventArgs.Empty);
                }
                return;
            }

            if (!state.IsConnected)
            {
                state.IsConnected = true;
                GamepadConnected?.Invoke(this, EventArgs.Empty);
            }

            var gamepad = xinputState.Gamepad;

            CheckButtonChanges(playerIndex, gamepad.wButtons, previousState);
            CheckAxisChanges(playerIndex, gamepad.bLeftTrigger, gamepad.bRightTrigger,
                           gamepad.sThumbLX, gamepad.sThumbLY, gamepad.sThumbRX, gamepad.sThumbRY, previousState);

            previousStates[playerIndex].ButtonStates = (bool[])state.ButtonStates.Clone();
            previousStates[playerIndex].AxisValues = (float[])state.AxisValues.Clone();
        }

        private void CheckButtonChanges(int playerIndex, ushort buttons, GamepadState previousState)
        {
            var state = states[playerIndex];
            var buttonMaps = new[]
            {
                (GamepadButton.DPadUp, XInputConstants.XINPUT_GAMEPAD_DPAD_UP),
                (GamepadButton.DPadDown, XInputConstants.XINPUT_GAMEPAD_DPAD_DOWN),
                (GamepadButton.DPadLeft, XInputConstants.XINPUT_GAMEPAD_DPAD_LEFT),
                (GamepadButton.DPadRight, XInputConstants.XINPUT_GAMEPAD_DPAD_RIGHT),
                (GamepadButton.A, XInputConstants.XINPUT_GAMEPAD_A),
                (GamepadButton.B, XInputConstants.XINPUT_GAMEPAD_B),
                (GamepadButton.X, XInputConstants.XINPUT_GAMEPAD_X),
                (GamepadButton.Y, XInputConstants.XINPUT_GAMEPAD_Y),
                (GamepadButton.LB, XInputConstants.XINPUT_GAMEPAD_LEFT_SHOULDER),
                (GamepadButton.RB, XInputConstants.XINPUT_GAMEPAD_RIGHT_SHOULDER),
                (GamepadButton.LS, XInputConstants.XINPUT_GAMEPAD_LEFT_THUMB),
                (GamepadButton.RS, XInputConstants.XINPUT_GAMEPAD_RIGHT_THUMB),
                (GamepadButton.Start, XInputConstants.XINPUT_GAMEPAD_START),
                (GamepadButton.Back, XInputConstants.XINPUT_GAMEPAD_BACK)
            };

            for (int i = 0; i < buttonMaps.Length; i++)
            {
                bool isPressed = (buttons & buttonMaps[i].Item2) != 0;
                bool wasPressed = previousState.ButtonStates[i];

                state.ButtonStates[i] = isPressed;

                if (isPressed && !wasPressed)
                {
                    ButtonPressed?.Invoke(this, new GamepadEventArgs
                    {
                        Button = buttonMaps[i].Item1,
                        IsPressed = true,
                        PlayerIndex = playerIndex
                    });
                }
                else if (!isPressed && wasPressed)
                {
                    ButtonReleased?.Invoke(this, new GamepadEventArgs
                    {
                        Button = buttonMaps[i].Item1,
                        IsPressed = false,
                        PlayerIndex = playerIndex
                    });
                }
            }
        }

        private void CheckAxisChanges(int playerIndex, byte leftTrigger, byte rightTrigger,
                                     short thumbLX, short thumbLY, short thumbRX, short thumbRY, GamepadState previousState)
        {
            var state = states[playerIndex];
            const float triggerScale = 1f / 255f;
            const float stickScale = 1f / 32768f;

            var axisValues = new[]
            {
                thumbLX * stickScale,
                thumbLY * stickScale,
                thumbRX * stickScale,
                thumbRY * stickScale,
                leftTrigger * triggerScale,
                rightTrigger * triggerScale
            };

            for (int i = 0; i < axisValues.Length; i++)
            {
                float newValue = axisValues[i];
                float oldValue = previousState.AxisValues[i];

                state.AxisValues[i] = newValue;

                if (Math.Abs(newValue - oldValue) > 0.1f)
                {
                    AxisChanged?.Invoke(this, new GamepadAxisEventArgs
                    {
                        Axis = (GamepadAxis)i,
                        Value = newValue,
                        PlayerIndex = playerIndex
                    });
                }
            }
        }

        public GamepadState GetState(int playerIndex)
        {
            return playerIndex >= 0 && playerIndex < 4 ? states[playerIndex] : new GamepadState();
        }

        public bool IsButtonPressed(int playerIndex, GamepadButton button)
        {
            if (playerIndex < 0 || playerIndex >= 4) return false;
            return states[playerIndex].ButtonStates[(int)button];
        }

        public float GetAxisValue(int playerIndex, GamepadAxis axis)
        {
            if (playerIndex < 0 || playerIndex >= 4) return 0f;
            return states[playerIndex].AxisValues[(int)axis];
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            Stop();
            pollToken?.Dispose();
        }
    }
}
