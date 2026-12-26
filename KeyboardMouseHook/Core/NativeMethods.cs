using System;
using System.Runtime.InteropServices;

namespace KeyboardMouseHook.Core;

internal static class NativeMethods {
	public const int WH_KEYBOARD_LL = 13;
	public const int WM_KEYDOWN = 0x0100;
	public const int WM_KEYUP = 0x0101;
	public const int WM_SYSKEYDOWN = 0x0104;
	public const int WM_SYSKEYUP = 0x0105;

	public const int WM_USER = 0x0400;
	public const int WM_TRAYICON = WM_USER + 1;
	public const int WM_LBUTTONUP = 0x0202;
	public const int WM_LBUTTONDBLCLK = 0x0203;
	public const int WM_RBUTTONUP = 0x0205;
	public const int WM_CONTEXTMENU = 0x007B;

	public const uint NIM_ADD = 0x00000000;
	public const uint NIM_MODIFY = 0x00000001;
	public const uint NIM_DELETE = 0x00000002;

	public const uint NIF_MESSAGE = 0x00000001;
	public const uint NIF_ICON = 0x00000002;
	public const uint NIF_TIP = 0x00000004;

	public const uint IMAGE_ICON = 1;
	public const uint LR_DEFAULTCOLOR = 0x00000000;
	public const int SM_CXSMICON = 49;
	public const int SM_CYSMICON = 50;
	public const int IDI_APPLICATION = 32512;

	public const int GWL_EXSTYLE = -20;
	public const int WS_EX_TRANSPARENT = 0x00000020;
	public const int WS_EX_TOOLWINDOW = 0x00000080;
	public const int WS_EX_NOACTIVATE = 0x08000000;

	public const uint INPUT_MOUSE = 0;

	public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
	public const uint MOUSEEVENTF_LEFTUP = 0x0004;
	public const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
	public const uint MOUSEEVENTF_RIGHTUP = 0x0010;
	public const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
	public const uint MOUSEEVENTF_MIDDLEUP = 0x0040;
	public const uint MOUSEEVENTF_XDOWN = 0x0080;
	public const uint MOUSEEVENTF_XUP = 0x0100;
	public const uint MOUSEEVENTF_WHEEL = 0x0800;
	public const uint MOUSEEVENTF_HWHEEL = 0x1000;

	public const uint XBUTTON1 = 0x0001;
	public const uint XBUTTON2 = 0x0002;

	public const int VK_SHIFT = 0x10;
	public const int VK_MENU = 0x12;
	public const int VK_SPACE = 0x20;
	public const int VK_A = 0x41;
	public const int VK_D = 0x44;
	public const int VK_E = 0x45;
	public const int VK_F = 0x46;
	public const int VK_Q = 0x51;
	public const int VK_S = 0x53;
	public const int VK_W = 0x57;
	public const int VK_F3 = 0x72;
	public const int VK_LSHIFT = 0xA0;
	public const int VK_RSHIFT = 0xA1;
	public const int VK_LCONTROL = 0xA2;
	public const int VK_RCONTROL = 0xA3;
	public const int VK_LMENU = 0xA4;
	public const int VK_RMENU = 0xA5;

	public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

	[StructLayout(LayoutKind.Sequential)]
	public struct POINT {
		public int X;
		public int Y;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct KBDLLHOOKSTRUCT {
		public uint vkCode;
		public uint scanCode;
		public uint flags;
		public uint time;
		public IntPtr dwExtraInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct INPUT {
		public uint type;
		public InputUnion U;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct InputUnion {
		[FieldOffset(0)]
		public MOUSEINPUT mi;
		[FieldOffset(0)]
		public KEYBDINPUT ki;
		[FieldOffset(0)]
		public HARDWAREINPUT hi;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct MOUSEINPUT {
		public int dx;
		public int dy;
		public uint mouseData;
		public uint dwFlags;
		public uint time;
		public IntPtr dwExtraInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct KEYBDINPUT {
		public ushort wVk;
		public ushort wScan;
		public uint dwFlags;
		public uint time;
		public IntPtr dwExtraInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct HARDWAREINPUT {
		public uint uMsg;
		public ushort wParamL;
		public ushort wParamH;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct NOTIFYICONDATA {
		public uint cbSize;
		public IntPtr hWnd;
		public uint uID;
		public uint uFlags;
		public uint uCallbackMessage;
		public IntPtr hIcon;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string szTip;
		public uint dwState;
		public uint dwStateMask;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string szInfo;
		public uint uVersion;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string szInfoTitle;
		public uint dwInfoFlags;
		public Guid guidItem;
		public IntPtr hBalloonIcon;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct ICONINFO {
		[MarshalAs(UnmanagedType.Bool)]
		public bool fIcon;
		public int xHotspot;
		public int yHotspot;
		public IntPtr hbmMask;
		public IntPtr hbmColor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct BITMAPINFOHEADER {
		public uint biSize;
		public int biWidth;
		public int biHeight;
		public ushort biPlanes;
		public ushort biBitCount;
		public uint biCompression;
		public uint biSizeImage;
		public int biXPelsPerMeter;
		public int biYPelsPerMeter;
		public uint biClrUsed;
		public uint biClrImportant;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct BITMAPINFO {
		public BITMAPINFOHEADER bmiHeader;
		public uint bmiColors;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool UnhookWindowsHookEx(IntPtr hhk);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll")]
	public static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetCursorPos(int X, int Y);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetCursorPos(out POINT lpPoint);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool Shell_NotifyIcon(uint dwMessage, ref NOTIFYICONDATA lpData);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	public static extern uint ExtractIconEx(string lpszFile, int nIconIndex, IntPtr[]? phiconLarge, IntPtr[]? phiconSmall, uint nIcons);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern uint RegisterWindowMessage(string lpString);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int GetSystemMetrics(int nIndex);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr LoadImage(IntPtr hInst, IntPtr name, uint type, int cx, int cy, uint fuLoad);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr CreateIconIndirect(ref ICONINFO piconinfo);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DestroyIcon(IntPtr hIcon);

	[DllImport("gdi32.dll", SetLastError = true)]
	public static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO pbmi, uint iUsage, out IntPtr ppvBits, IntPtr hSection, uint dwOffset);

	[DllImport("gdi32.dll", SetLastError = true)]
	public static extern IntPtr CreateBitmap(int nWidth, int nHeight, uint cPlanes, uint cBitsPerPel, IntPtr lpvBits);

	[DllImport("gdi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeleteObject(IntPtr hObject);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
	public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
	public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr GetModuleHandle(string? lpModuleName);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool Beep(uint dwFreq, uint dwDuration);

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

	public static void ApplyDarkTitleBar(IntPtr hwnd) {
		if (hwnd == IntPtr.Zero) {
			return;
		}
		int useDark = 1;
		_ = DwmSetWindowAttribute(hwnd, 20, ref useDark, sizeof(int));
	}

	public static void SendMouseFlag(uint flags, uint mouseData = 0) {
		INPUT[] inputs = [
			new INPUT {
				type = INPUT_MOUSE,
				U = new InputUnion {
					mi = new MOUSEINPUT {
						dwFlags = flags,
						mouseData = mouseData,
					},
				},
			},
		];
		_ = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
	}
}
