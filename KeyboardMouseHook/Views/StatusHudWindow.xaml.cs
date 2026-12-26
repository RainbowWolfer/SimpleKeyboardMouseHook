using KeyboardMouseHook.Localization;
using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using static KeyboardMouseHook.Core.NativeMethods;

namespace KeyboardMouseHook.Views;

public partial class StatusHudWindow : Window {
	private static readonly SolidColorBrush ActiveDotBrush = CreateFrozenBrush(0x22, 0xC5, 0x5E);
	private static readonly SolidColorBrush InactiveDotBrush = CreateFrozenBrush(0x71, 0x71, 0x7A);
	private static readonly SolidColorBrush ActiveBorderBrush = CreateFrozenBrush(0x55, 0x22, 0xC5, 0x5E);
	private static readonly SolidColorBrush InactiveBorderBrush = CreateFrozenBrush(0x33, 0xFF, 0xFF, 0xFF);

	private readonly DispatcherTimer hideTimer;

	public StatusHudWindow() {
		InitializeComponent();

		hideTimer = new DispatcherTimer {
			Interval = TimeSpan.FromMilliseconds(1100),
		};
		hideTimer.Tick += HideTimer_Tick;

		SourceInitialized += StatusHudWindow_SourceInitialized;
	}

	public void ShowStatus(bool isActive) {
		hideTimer.Stop();
		BeginAnimation(OpacityProperty, null);

		StatusDot.Fill = isActive ? ActiveDotBrush : InactiveDotBrush;
		PillBorder.BorderBrush = isActive ? ActiveBorderBrush : InactiveBorderBrush;
		StatusText.Text = isActive ? Loc.Get("Hud.On") : Loc.Get("Hud.Off");

		Opacity = 0;
		if (!IsVisible) {
			Show();
		}

		UpdateLayout();
		PositionAtBottomCenter();

		DoubleAnimation fadeIn = new(0, 1, TimeSpan.FromMilliseconds(120)) {
			EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
		};
		BeginAnimation(OpacityProperty, fadeIn);

		hideTimer.Start();
	}

	public void CloseSafely() {
		hideTimer.Stop();
		Close();
	}

	private void PositionAtBottomCenter() {
		Rect workArea = SystemParameters.WorkArea;
		Left = workArea.Left + ((workArea.Width - ActualWidth) / 2.0);
		Top = workArea.Bottom - ActualHeight - 48;
	}

	private void HideTimer_Tick(object? sender, EventArgs e) {
		hideTimer.Stop();

		DoubleAnimation fadeOut = new(Opacity, 0, TimeSpan.FromMilliseconds(240)) {
			EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn },
		};
		fadeOut.Completed += (_, _) => {
			if (!hideTimer.IsEnabled) {
				Hide();
			}
		};
		BeginAnimation(OpacityProperty, fadeOut);
	}

	private void StatusHudWindow_SourceInitialized(object? sender, EventArgs e) {
		IntPtr hwnd = new WindowInteropHelper(this).Handle;
		long exStyle = GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64();
		exStyle |= WS_EX_NOACTIVATE | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW;
		SetWindowLongPtr(hwnd, GWL_EXSTYLE, new IntPtr(exStyle));
	}

	private static SolidColorBrush CreateFrozenBrush(byte r, byte g, byte b) {
		SolidColorBrush brush = new(Color.FromRgb(r, g, b));
		brush.Freeze();
		return brush;
	}

	private static SolidColorBrush CreateFrozenBrush(byte a, byte r, byte g, byte b) {
		SolidColorBrush brush = new(Color.FromArgb(a, r, g, b));
		brush.Freeze();
		return brush;
	}
}
