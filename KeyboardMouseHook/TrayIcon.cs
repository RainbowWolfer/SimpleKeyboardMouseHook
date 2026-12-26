using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static KeyboardMouseHook.Core.NativeMethods;

namespace KeyboardMouseHook;

internal sealed class TrayIcon : IDisposable {
	private readonly HwndSource messageWindow;
	private readonly uint taskbarCreatedMessage;
	private readonly uint iconId;

	private IntPtr activeIconHandle;
	private IntPtr inactiveIconHandle;
	private IntPtr currentIconHandle;
	private string tooltip;
	private bool isAdded;
	private bool isDisposed;

	public ContextMenu? ContextMenu { get; set; }

	public event EventHandler? Click;
	public event EventHandler? DoubleClick;

	public TrayIcon(string tooltip, bool initialActive = false, uint iconId = 1) {
		this.tooltip = tooltip ?? string.Empty;
		this.iconId = iconId;
		taskbarCreatedMessage = RegisterWindowMessage("TaskbarCreated");

		HwndSourceParameters parameters = new("KeyboardMouseHook.TrayMessageWindow") {
			Width = 0,
			Height = 0,
			PositionX = 0,
			PositionY = 0,
			WindowStyle = 0,
			ExtendedWindowStyle = WS_EX_TOOLWINDOW,
		};

		messageWindow = new HwndSource(parameters);
		messageWindow.AddHook(WndProc);

		BuildDualStateIcons();
		currentIconHandle = initialActive ? activeIconHandle : inactiveIconHandle;
		AddNotifyIcon();
	}

	public void SetState(bool isActive, string newTooltip) {
		if (isDisposed) {
			return;
		}

		tooltip = newTooltip ?? string.Empty;
		currentIconHandle = isActive ? activeIconHandle : inactiveIconHandle;
		if (isAdded) {
			UpdateNotifyIcon(NIM_MODIFY);
		}
	}

	public void Dispose() {
		if (isDisposed) {
			return;
		}
		isDisposed = true;

		if (isAdded) {
			NOTIFYICONDATA data = CreateNotifyIconData(0);
			Shell_NotifyIcon(NIM_DELETE, ref data);
			isAdded = false;
		}

		if (activeIconHandle != IntPtr.Zero) {
			DestroyIcon(activeIconHandle);
			activeIconHandle = IntPtr.Zero;
		}
		if (inactiveIconHandle != IntPtr.Zero && inactiveIconHandle != activeIconHandle) {
			DestroyIcon(inactiveIconHandle);
			inactiveIconHandle = IntPtr.Zero;
		}
		currentIconHandle = IntPtr.Zero;

		messageWindow.RemoveHook(WndProc);
		messageWindow.Dispose();
	}

	private void BuildDualStateIcons() {
		int width = Math.Max(16, GetSystemMetrics(SM_CXSMICON));
		int height = Math.Max(16, GetSystemMetrics(SM_CYSMICON));
		IntPtr baseIcon = LoadBaseIconHandle(width, height);

		if (baseIcon == IntPtr.Zero) {
			return;
		}

		try {
			BitmapSource baseBitmap = Imaging.CreateBitmapSourceFromHIcon(
				baseIcon,
				Int32Rect.Empty,
				BitmapSizeOptions.FromWidthAndHeight(width, height));

			activeIconHandle = CreateActiveIconHandle(baseBitmap, width, height);
			inactiveIconHandle = CreateInactiveIconHandle(baseBitmap, width, height);
		} catch (Exception ex) {
			Debug.WriteLine(ex);
		}

		if (activeIconHandle == IntPtr.Zero) {
			activeIconHandle = baseIcon;
			baseIcon = IntPtr.Zero;
		}
		if (inactiveIconHandle == IntPtr.Zero) {
			inactiveIconHandle = baseIcon != IntPtr.Zero ? baseIcon : LoadBaseIconHandle(width, height);
			baseIcon = IntPtr.Zero;
		}

		if (baseIcon != IntPtr.Zero) {
			DestroyIcon(baseIcon);
		}
	}

	private static IntPtr CreateActiveIconHandle(BitmapSource baseBitmap, int width, int height) {
		DrawingVisual visual = new();
		using (DrawingContext dc = visual.RenderOpen()) {
			dc.DrawImage(baseBitmap, new Rect(0, 0, width, height));

			double radius = Math.Max(3.2, width * 0.23);
			double stroke = Math.Max(1.2, width * 0.08);
			Point center = new(width - radius - (stroke * 0.5), height - radius - (stroke * 0.5));
			Brush badgeFill = new SolidColorBrush(Color.FromRgb(0x22, 0xC5, 0x5E));
			Pen badgeStroke = new(new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A)), stroke);
			dc.DrawEllipse(badgeFill, badgeStroke, center, radius, radius);
		}

		RenderTargetBitmap rendered = new(width, height, 96, 96, PixelFormats.Pbgra32);
		rendered.Render(visual);

		int stride = width * 4;
		byte[] pixels = new byte[stride * height];
		rendered.CopyPixels(pixels, stride, 0);
		return CreateIconFromBgraPixels(pixels, width, height);
	}

	private static IntPtr CreateInactiveIconHandle(BitmapSource baseBitmap, int width, int height) {
		FormatConvertedBitmap converted = new(baseBitmap, PixelFormats.Bgra32, null, 0);
		int stride = width * 4;
		byte[] pixels = new byte[stride * height];
		converted.CopyPixels(pixels, stride, 0);

		// 保留原始 Alpha 通道做 Rec.709 柔和灰化，一眼区分待机态
		for (int i = 0; i < pixels.Length; i += 4) {
			byte a = pixels[i + 3];
			if (a == 0) {
				continue;
			}
			double gray = (0.114 * pixels[i]) + (0.587 * pixels[i + 1]) + (0.299 * pixels[i + 2]);
			byte muted = (byte)Math.Clamp(gray * 0.88, 0, 255);
			pixels[i] = muted;
			pixels[i + 1] = muted;
			pixels[i + 2] = muted;
			pixels[i + 3] = (byte)(a * 0.78);
		}

		return CreateIconFromBgraPixels(pixels, width, height);
	}

	private static IntPtr CreateIconFromBgraPixels(byte[] pixels, int width, int height) {
		BITMAPINFO bmi = new() {
			bmiHeader = new BITMAPINFOHEADER {
				biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>(),
				biWidth = width,
				biHeight = -height,
				biPlanes = 1,
				biBitCount = 32,
				biCompression = 0,
			},
		};

		IntPtr colorBitmap = CreateDIBSection(IntPtr.Zero, ref bmi, 0, out IntPtr bitsPtr, IntPtr.Zero, 0);
		if (colorBitmap == IntPtr.Zero || bitsPtr == IntPtr.Zero) {
			return IntPtr.Zero;
		}

		IntPtr maskBitmap = IntPtr.Zero;
		try {
			Marshal.Copy(pixels, 0, bitsPtr, pixels.Length);
			maskBitmap = CreateBitmap(width, height, 1, 1, IntPtr.Zero);
			if (maskBitmap == IntPtr.Zero) {
				return IntPtr.Zero;
			}

			ICONINFO iconInfo = new() {
				fIcon = true,
				xHotspot = 0,
				yHotspot = 0,
				hbmColor = colorBitmap,
				hbmMask = maskBitmap,
			};

			return CreateIconIndirect(ref iconInfo);
		} finally {
			DeleteObject(colorBitmap);
			if (maskBitmap != IntPtr.Zero) {
				DeleteObject(maskBitmap);
			}
		}
	}

	private void AddNotifyIcon() {
		if (UpdateNotifyIcon(NIM_ADD)) {
			isAdded = true;
		}
	}

	private bool UpdateNotifyIcon(uint command) {
		NOTIFYICONDATA data = CreateNotifyIconData(NIF_MESSAGE | NIF_ICON | NIF_TIP);
		return Shell_NotifyIcon(command, ref data);
	}

	private NOTIFYICONDATA CreateNotifyIconData(uint flags) {
		string tip = tooltip.Length > 127 ? tooltip[..127] : tooltip;
		return new NOTIFYICONDATA {
			cbSize = (uint)Marshal.SizeOf<NOTIFYICONDATA>(),
			hWnd = messageWindow.Handle,
			uID = iconId,
			uFlags = flags,
			uCallbackMessage = WM_TRAYICON,
			hIcon = currentIconHandle,
			szTip = tip,
		};
	}

	private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) {
		if (taskbarCreatedMessage != 0 && (uint)msg == taskbarCreatedMessage) {
			AddNotifyIcon();
			return IntPtr.Zero;
		}

		if (msg == WM_TRAYICON) {
			int mouseMessage = (int)(lParam.ToInt64() & 0xFFFF);
			switch (mouseMessage) {
				case WM_LBUTTONUP:
					Click?.Invoke(this, EventArgs.Empty);
					handled = true;
					break;
				case WM_LBUTTONDBLCLK:
					DoubleClick?.Invoke(this, EventArgs.Empty);
					handled = true;
					break;
				case WM_RBUTTONUP:
				case WM_CONTEXTMENU:
					ShowContextMenu();
					handled = true;
					break;
			}
		}

		return IntPtr.Zero;
	}

	private void ShowContextMenu() {
		if (ContextMenu is null) {
			return;
		}

		SetForegroundWindow(messageWindow.Handle);
		ContextMenu.Placement = PlacementMode.MousePoint;
		ContextMenu.IsOpen = true;
	}

	private static IntPtr LoadBaseIconHandle(int width, int height) {
		IntPtr moduleHandle = GetModuleHandle(null);
		IntPtr handle = LoadImage(moduleHandle, new IntPtr(IDI_APPLICATION), IMAGE_ICON, width, height, LR_DEFAULTCOLOR);
		if (handle != IntPtr.Zero) {
			return handle;
		}

		string? processPath = Environment.ProcessPath;
		if (!string.IsNullOrEmpty(processPath)) {
			IntPtr[] smallIcons = new IntPtr[1];
			if (ExtractIconEx(processPath, 0, null, smallIcons, 1) > 0 && smallIcons[0] != IntPtr.Zero) {
				return smallIcons[0];
			}
		}

		return IntPtr.Zero;
	}
}
