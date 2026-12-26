using KeyboardMouseHook.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using static KeyboardMouseHook.Core.NativeMethods;

namespace KeyboardMouseHook.Core;

internal interface IMouseInputSink {
	bool TryGetCursorPos(out int x, out int y);
	void SetCursorPos(int x, int y);
	void SendMouseFlag(uint flags, uint mouseData = 0);
	bool IsKeyPhysicallyDown(int vk);
}

internal sealed class Win32MouseInputSink : IMouseInputSink {
	public static readonly Win32MouseInputSink Instance = new();

	public bool TryGetCursorPos(out int x, out int y) {
		if (GetCursorPos(out POINT pt)) {
			x = pt.X;
			y = pt.Y;
			return true;
		}
		x = 0;
		y = 0;
		return false;
	}

	public void SetCursorPos(int x, int y) {
		NativeMethods.SetCursorPos(x, y);
	}

	public void SendMouseFlag(uint flags, uint mouseData = 0) {
		NativeMethods.SendMouseFlag(flags, mouseData);
	}

	public bool IsKeyPhysicallyDown(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;
}

internal sealed class KeyboardMouseEngine : IDisposable {
	internal const double AccelerationDurationSeconds = 0.45;
	internal const double DiagonalNormalizer = 0.7071067811865476;
	internal const int WheelDelta = 120;

	private readonly Dispatcher? dispatcher;
	private readonly DispatcherTimer? tickTimer;
	private readonly IMouseInputSink sink;
	private readonly LowLevelKeyboardProc? hookProc;
	private readonly HashSet<int> pressedKeys = [];
	private readonly List<int> staleKeysBuffer = [];
	private readonly Stopwatch frameStopwatch = new();
	private readonly bool hookInstalled;

	private IntPtr hookId;
	private AppSettings settings;
	private bool isActive;
	private bool isDisposed;

	private bool lastAltF3;
	private bool lastFDown;
	private bool dragLocked;
	private bool leftButtonDown;
	private bool rightButtonDown;
	private bool middleButtonDown;
	private bool xButton1Down;
	private bool xButton2Down;

	private double moveHoldSeconds;
	private double accumX;
	private double accumY;
	private long lastScrollTick;

	public event EventHandler? ToggleRequested;

	internal bool IsDragLocked => dragLocked;
	internal bool IsLeftButtonDown => leftButtonDown;
	internal HashSet<int> PressedKeysForTest => pressedKeys;

	public bool IsActive {
		get => isActive;
		set {
			if (isActive == value) {
				return;
			}

			isActive = value;
			if (isActive) {
				frameStopwatch.Restart();
				moveHoldSeconds = 0;
				accumX = 0;
				accumY = 0;
				tickTimer?.Start();
			} else {
				tickTimer?.Stop();
				frameStopwatch.Stop();
				ResetInputState();
			}
		}
	}

	public KeyboardMouseEngine(Dispatcher dispatcher, AppSettings settings)
		: this(dispatcher, settings, Win32MouseInputSink.Instance, installSystemHook: true) {
	}

	internal KeyboardMouseEngine(Dispatcher? dispatcher, AppSettings settings, IMouseInputSink sink, bool installSystemHook) {
		this.dispatcher = dispatcher;
		this.settings = settings;
		this.sink = sink;
		hookInstalled = installSystemHook;

		if (dispatcher is not null) {
			tickTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(8), DispatcherPriority.Send, OnTick, dispatcher);
			tickTimer.Stop();
		}

		if (installSystemHook) {
			hookProc = HookCallback;
			hookId = InstallHook(hookProc);
			SystemEvents.SessionSwitch += SystemEvents_SessionSwitch;
		}
	}

	public void UpdateSettings(AppSettings updated) {
		settings = updated;
		if (!settings.EnableDragLock && dragLocked) {
			dragLocked = false;
			if (leftButtonDown && !pressedKeys.Contains(VK_SPACE)) {
				sink.SendMouseFlag(MOUSEEVENTF_LEFTUP);
				leftButtonDown = false;
			}
		}
	}

	public void Dispose() {
		if (isDisposed) {
			return;
		}
		isDisposed = true;

		if (hookInstalled) {
			SystemEvents.SessionSwitch -= SystemEvents_SessionSwitch;
		}
		tickTimer?.Stop();
		frameStopwatch.Stop();
		ResetInputState();

		if (hookId != IntPtr.Zero) {
			UnhookWindowsHookEx(hookId);
			hookId = IntPtr.Zero;
		}
	}

	private void SystemEvents_SessionSwitch(object sender, SessionSwitchEventArgs e) {
		if (e.Reason is SessionSwitchReason.SessionLock or SessionSwitchReason.ConsoleDisconnect or SessionSwitchReason.RemoteDisconnect) {
			if (dispatcher is not null) {
				_ = dispatcher.BeginInvoke(ResetInputState);
			} else {
				ResetInputState();
			}
		}
	}

	internal void ResetInputState() {
		dragLocked = false;
		lastFDown = false;
		ReleaseMouseButtons();
		pressedKeys.Clear();
		moveHoldSeconds = 0;
		accumX = 0;
		accumY = 0;
		lastScrollTick = 0;
	}

	private void ReleaseMouseButtons() {
		if (leftButtonDown) {
			sink.SendMouseFlag(MOUSEEVENTF_LEFTUP);
			leftButtonDown = false;
		}
		if (rightButtonDown) {
			sink.SendMouseFlag(MOUSEEVENTF_RIGHTUP);
			rightButtonDown = false;
		}
		if (middleButtonDown) {
			sink.SendMouseFlag(MOUSEEVENTF_MIDDLEUP);
			middleButtonDown = false;
		}
		if (xButton1Down) {
			sink.SendMouseFlag(MOUSEEVENTF_XUP, XBUTTON1);
			xButton1Down = false;
		}
		if (xButton2Down) {
			sink.SendMouseFlag(MOUSEEVENTF_XUP, XBUTTON2);
			xButton2Down = false;
		}
	}

	internal void ReconcileStuckKeys() {
		if (pressedKeys.Count == 0) {
			return;
		}

		staleKeysBuffer.Clear();
		foreach (int vk in pressedKeys) {
			// 被低级钩子拦截的按键不会进入 Windows 异步键盘状态表，绝不能用 GetAsyncKeyState 判定为抬起
			if (settings.BlockKeyboard && ShouldBlockKey(vk)) {
				continue;
			}
			if (!sink.IsKeyPhysicallyDown(vk)) {
				staleKeysBuffer.Add(vk);
			}
		}

		foreach (int vk in staleKeysBuffer) {
			pressedKeys.Remove(vk);
		}
	}

	private void OnTick(object? sender, EventArgs e) {
		if (!isActive) {
			tickTimer?.Stop();
			return;
		}

		double dt = frameStopwatch.Elapsed.TotalSeconds;
		frameStopwatch.Restart();
		if (dt > 0.05) {
			dt = 0.05;
		}

		ProcessFrame(dt, Environment.TickCount64);
	}

	internal void ProcessFrame(double dt, long nowTickMs) {
		if (!isActive) {
			return;
		}

		ReconcileStuckKeys();

		bool shift = IsShiftDown();
		bool ctrl = IsCtrlDown();
		bool w = pressedKeys.Contains(VK_W);
		bool a = pressedKeys.Contains(VK_A);
		bool s = pressedKeys.Contains(VK_S);
		bool d = pressedKeys.Contains(VK_D);

		if (shift) {
			moveHoldSeconds = 0;
			accumX = 0;
			accumY = 0;
			HandleScroll(w, a, s, d, nowTickMs);
		} else {
			HandleCursorMovement(w, a, s, d, ctrl, dt);
		}

		HandleMouseButtons(ctrl, shift);
	}

	private void HandleScroll(bool w, bool a, bool s, bool d, long nowTickMs) {
		if (!w && !a && !s && !d) {
			return;
		}

		if (nowTickMs - lastScrollTick < settings.ScrollIntervalMs) {
			return;
		}
		lastScrollTick = nowTickMs;

		int dir = settings.NaturalScroll ? -1 : 1;

		if (w) {
			sink.SendMouseFlag(MOUSEEVENTF_WHEEL, unchecked((uint)(WheelDelta * dir)));
		}
		if (s) {
			sink.SendMouseFlag(MOUSEEVENTF_WHEEL, unchecked((uint)(-WheelDelta * dir)));
		}
		if (a) {
			sink.SendMouseFlag(MOUSEEVENTF_HWHEEL, unchecked((uint)(-WheelDelta * dir)));
		}
		if (d) {
			sink.SendMouseFlag(MOUSEEVENTF_HWHEEL, unchecked((uint)(WheelDelta * dir)));
		}
	}

	private void HandleCursorMovement(bool w, bool a, bool s, bool d, bool fineMode, double dt) {
		double dirX = (d ? 1.0 : 0.0) - (a ? 1.0 : 0.0);
		double dirY = (s ? 1.0 : 0.0) - (w ? 1.0 : 0.0);

		if (dirX == 0 && dirY == 0) {
			moveHoldSeconds = 0;
			accumX = 0;
			accumY = 0;
			return;
		}

		if (dirX != 0 && dirY != 0) {
			dirX *= DiagonalNormalizer;
			dirY *= DiagonalNormalizer;
		}

		double speed;
		if (fineMode) {
			moveHoldSeconds = 0;
			speed = settings.FineSpeed;
		} else {
			moveHoldSeconds = Math.Min(moveHoldSeconds + dt, AccelerationDurationSeconds);
			double progress = moveHoldSeconds / AccelerationDurationSeconds;
			double eased = progress * progress;
			speed = settings.BaseSpeed + ((settings.MaxSpeed - settings.BaseSpeed) * eased);
		}

		accumX += dirX * speed * dt;
		accumY += dirY * speed * dt;

		int stepX = (int)Math.Truncate(accumX);
		int stepY = (int)Math.Truncate(accumY);

		if (stepX != 0 || stepY != 0) {
			accumX -= stepX;
			accumY -= stepY;

			if (sink.TryGetCursorPos(out int currentX, out int currentY)) {
				sink.SetCursorPos(currentX + stepX, currentY + stepY);
			}
		}
	}

	private void HandleMouseButtons(bool ctrl, bool shift) {
		if (settings.EnableDragLock) {
			bool fDown = pressedKeys.Contains(VK_F);
			if (fDown && !lastFDown) {
				dragLocked = !dragLocked;
				if (dragLocked && !leftButtonDown) {
					sink.SendMouseFlag(MOUSEEVENTF_LEFTDOWN);
					leftButtonDown = true;
				} else if (!dragLocked && leftButtonDown && !pressedKeys.Contains(VK_SPACE)) {
					sink.SendMouseFlag(MOUSEEVENTF_LEFTUP);
					leftButtonDown = false;
				}
			}
			lastFDown = fDown;
		} else {
			lastFDown = false;
		}

		bool space = pressedKeys.Contains(VK_SPACE);

		if (!space) {
			if (leftButtonDown && !dragLocked) {
				sink.SendMouseFlag(MOUSEEVENTF_LEFTUP);
				leftButtonDown = false;
			}
			if (rightButtonDown) {
				sink.SendMouseFlag(MOUSEEVENTF_RIGHTUP);
				rightButtonDown = false;
			}
			if (middleButtonDown) {
				sink.SendMouseFlag(MOUSEEVENTF_MIDDLEUP);
				middleButtonDown = false;
			}
		} else if (dragLocked) {
			// 在拖拽锁定状态下按 Space 立即解锁并释放左键
			dragLocked = false;
			if (leftButtonDown) {
				sink.SendMouseFlag(MOUSEEVENTF_LEFTUP);
				leftButtonDown = false;
			}
		} else if (!leftButtonDown && !rightButtonDown && !middleButtonDown) {
			// 严格按修饰键分流，杜绝 Ctrl+Space / Shift+Space 误触左键
			if (ctrl) {
				sink.SendMouseFlag(MOUSEEVENTF_RIGHTDOWN);
				rightButtonDown = true;
			} else if (shift) {
				sink.SendMouseFlag(MOUSEEVENTF_MIDDLEDOWN);
				middleButtonDown = true;
			} else {
				sink.SendMouseFlag(MOUSEEVENTF_LEFTDOWN);
				leftButtonDown = true;
			}
		}

		if (settings.EnableSideButtons) {
			bool q = pressedKeys.Contains(VK_Q);
			bool eKey = pressedKeys.Contains(VK_E);

			if (q && !xButton1Down) {
				sink.SendMouseFlag(MOUSEEVENTF_XDOWN, XBUTTON1);
				xButton1Down = true;
			} else if (!q && xButton1Down) {
				sink.SendMouseFlag(MOUSEEVENTF_XUP, XBUTTON1);
				xButton1Down = false;
			}

			if (eKey && !xButton2Down) {
				sink.SendMouseFlag(MOUSEEVENTF_XDOWN, XBUTTON2);
				xButton2Down = true;
			} else if (!eKey && xButton2Down) {
				sink.SendMouseFlag(MOUSEEVENTF_XUP, XBUTTON2);
				xButton2Down = false;
			}
		} else {
			if (xButton1Down) {
				sink.SendMouseFlag(MOUSEEVENTF_XUP, XBUTTON1);
				xButton1Down = false;
			}
			if (xButton2Down) {
				sink.SendMouseFlag(MOUSEEVENTF_XUP, XBUTTON2);
				xButton2Down = false;
			}
		}
	}

	private bool IsShiftDown() =>
		pressedKeys.Contains(VK_LSHIFT) || pressedKeys.Contains(VK_RSHIFT) || pressedKeys.Contains(VK_SHIFT);

	private bool IsCtrlDown() =>
		pressedKeys.Contains(VK_LCONTROL) || pressedKeys.Contains(VK_RCONTROL);

	private bool IsAltDown() =>
		pressedKeys.Contains(VK_LMENU) || pressedKeys.Contains(VK_RMENU) || pressedKeys.Contains(VK_MENU);

	private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam) {
		if (nCode >= 0) {
			KBDLLHOOKSTRUCT kbData = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
			int vk = (int)kbData.vkCode;
			int msg = (int)wParam;

			if (msg is WM_KEYDOWN or WM_SYSKEYDOWN) {
				pressedKeys.Add(vk);
			} else if (msg is WM_KEYUP or WM_SYSKEYUP) {
				pressedKeys.Remove(vk);
			}

			bool altF3 = IsAltDown() && vk == VK_F3;
			if (altF3 && !lastAltF3 && msg is WM_KEYDOWN or WM_SYSKEYDOWN) {
				lastAltF3 = true;
				pressedKeys.Remove(VK_F3);
				if (dispatcher is not null) {
					_ = dispatcher.BeginInvoke(() => ToggleRequested?.Invoke(this, EventArgs.Empty));
				} else {
					ToggleRequested?.Invoke(this, EventArgs.Empty);
				}
				return new IntPtr(1);
			}

			if (vk == VK_F3 && msg is WM_KEYUP or WM_SYSKEYUP) {
				lastAltF3 = false;
				if (IsAltDown()) {
					return new IntPtr(1);
				}
			} else if (!altF3) {
				lastAltF3 = false;
			}

			if (isActive && settings.BlockKeyboard && ShouldBlockKey(vk)) {
				return new IntPtr(1);
			}
		}

		return CallNextHookEx(hookId, nCode, wParam, lParam);
	}

	internal bool ShouldBlockKey(int vk) {
		if (vk is VK_W or VK_A or VK_S or VK_D or VK_SPACE or VK_LSHIFT or VK_RSHIFT) {
			return true;
		}
		if (settings.EnableSideButtons && vk is VK_Q or VK_E) {
			return true;
		}
		if (settings.EnableDragLock && vk == VK_F) {
			return true;
		}
		return false;
	}

	private static IntPtr InstallHook(LowLevelKeyboardProc proc) {
		using Process curProcess = Process.GetCurrentProcess();
		using ProcessModule? curModule = curProcess.MainModule;
		return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule?.ModuleName), 0);
	}
}
