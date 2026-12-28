using KeyboardMouseHook.Core;
using KeyboardMouseHook.Localization;
using KeyboardMouseHook.Models;
using KeyboardMouseHook.Views;
using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace KeyboardMouseHook;

public partial class App : Application {
	public const string Token = "RW.SimpleKeyboardMouseHook.WPF";
	public const string AppName = "Simple Keyboard Mouse Hook";

	private Mutex? singleInstanceMutex;
	private bool ownsMutex;
	private AppSettings settings = new();
	private KeyboardMouseEngine? engine;
	private TrayIcon? trayIcon;
	private StatusHudWindow? hudWindow;
	private bool isUpdatingMenu;

	private readonly MenuItem item_ToggleActive = new() {
		Header = "Active",
		InputGestureText = "Alt+F3",
		IsCheckable = true,
		IsChecked = false,
	};

	private readonly MenuItem item_BlockKeyboard = new() {
		Header = "Block Keyboard",
		IsCheckable = true,
		IsChecked = true,
	};

	private readonly MenuItem item_Settings = new() {
		Header = "Settings...",
	};

	private readonly MenuItem item_RestartAdmin = new() {
		Header = "Restart as Administrator",
	};

	private readonly MenuItem item_About = new() {
		Header = "About",
	};

	private readonly MenuItem item_Exit = new() {
		Header = "Exit",
	};

	protected override void OnStartup(StartupEventArgs e) {
		base.OnStartup(e);

		bool waitForPrevious = e.Args.Any(arg => string.Equals(arg, "--elevate", StringComparison.OrdinalIgnoreCase));
		if (!AcquireSingleInstance(waitForPrevious)) {
			Shutdown(0);
			return;
		}

		ShutdownMode = ShutdownMode.OnExplicitShutdown;
		DispatcherUnhandledException += OnDispatcherUnhandledException;

		settings = SettingsStore.Load();
		Loc.ApplyPreference(settings.Language);
		Loc.LanguageChanged += Loc_LanguageChanged;

		engine = new KeyboardMouseEngine(Dispatcher, settings);
		engine.ToggleRequested += Engine_ToggleRequested;

		ContextMenu contextMenu = BuildTrayContextMenu();

		trayIcon = new TrayIcon(GetTrayTooltip(isActive: false), initialActive: false) {
			ContextMenu = contextMenu,
		};
		trayIcon.Click += TrayIcon_Click;
	}

	private bool AcquireSingleInstance(bool waitForPrevious) {
		singleInstanceMutex = new Mutex(initiallyOwned: false, name: Token);
		try {
			TimeSpan timeout = waitForPrevious ? TimeSpan.FromSeconds(4) : TimeSpan.Zero;
			ownsMutex = singleInstanceMutex.WaitOne(timeout, exitContext: false);
		} catch (AbandonedMutexException) {
			ownsMutex = true;
		}

		if (!ownsMutex) {
			singleInstanceMutex.Dispose();
			singleInstanceMutex = null;
		}

		return ownsMutex;
	}

	private ContextMenu BuildTrayContextMenu() {
		isUpdatingMenu = true;
		item_ToggleActive.IsChecked = false;
		item_BlockKeyboard.IsChecked = settings.BlockKeyboard;
		isUpdatingMenu = false;

		ApplyTrayLocalization();

		item_Settings.Icon = CreateMenuIcon("M12,15.5 A3.5,3.5 0 1 0 12,8.5 A3.5,3.5 0 1 0 12,15.5 Z M19.4,13.5 L21,12 L19.4,10.5 L19.8,8.3 L17.7,7.5 L17.1,5.3 L14.9,5.5 L13.4,3.8 L12,5.1 L10.6,3.8 L9.1,5.5 L6.9,5.3 L6.3,7.5 L4.2,8.3 L4.6,10.5 L3,12 L4.6,13.5 L4.2,15.7 L6.3,16.5 L6.9,18.7 L9.1,18.5 L10.6,20.2 L12,18.9 L13.4,20.2 L14.9,18.5 L17.1,18.7 L17.7,16.5 L19.8,15.7 Z");
		item_RestartAdmin.Icon = CreateMenuIcon("M12,3 L19,6 V11.5 C19,16.1 16,19.9 12,21 C8,19.9 5,16.1 5,11.5 V6 Z");
		item_About.Icon = CreateMenuIcon("M12,3 A9,9 0 1 0 12,21 A9,9 0 1 0 12,3 Z M12,10.5 V16 M12,7.5 V8");
		item_Exit.Icon = CreateMenuIcon("M10,5 H6 A2,2 0 0 0 4,7 V17 A2,2 0 0 0 6,19 H10 M15,16 L19,12 L15,8 M19,12 H9");

		item_ToggleActive.Click += Item_ToggleActive_Click;
		item_BlockKeyboard.Click += Item_BlockKeyboard_Click;
		item_Settings.Click += Item_Settings_Click;
		item_RestartAdmin.Click += Item_RestartAdmin_Click;
		item_About.Click += Item_About_Click;
		item_Exit.Click += Item_Exit_Click;

		ContextMenu contextMenu = new() {
			Style = TryFindResource("TrayContextMenuStyle") as Style,
		};
		Style? menuItemStyle = TryFindResource("TrayMenuItemStyle") as Style;
		Style? separatorStyle = TryFindResource("TraySeparatorStyle") as Style;

		item_ToggleActive.Style = menuItemStyle;
		item_BlockKeyboard.Style = menuItemStyle;
		item_Settings.Style = menuItemStyle;
		item_RestartAdmin.Style = menuItemStyle;
		item_About.Style = menuItemStyle;
		item_Exit.Style = menuItemStyle;

		contextMenu.Items.Add(item_ToggleActive);
		contextMenu.Items.Add(item_BlockKeyboard);
		contextMenu.Items.Add(new Separator { Style = separatorStyle });
		contextMenu.Items.Add(item_Settings);
		if (!IsRunningAsAdministrator()) {
			contextMenu.Items.Add(item_RestartAdmin);
		}
		contextMenu.Items.Add(item_About);
		contextMenu.Items.Add(new Separator { Style = separatorStyle });
		contextMenu.Items.Add(item_Exit);

		return contextMenu;
	}

	private void Loc_LanguageChanged(object? sender, EventArgs e) {
		ApplyTrayLocalization();
		bool active = engine?.IsActive ?? false;
		trayIcon?.SetState(active, GetTrayTooltip(active));
	}

	private void ApplyTrayLocalization() {
		item_ToggleActive.Header = Loc.Get("Tray.Active");
		item_BlockKeyboard.Header = Loc.Get("Tray.BlockKeyboard");
		item_Settings.Header = Loc.Get("Tray.Settings");
		item_RestartAdmin.Header = Loc.Get("Tray.RestartAdmin");
		item_About.Header = Loc.Get("Tray.About");
		item_Exit.Header = Loc.Get("Tray.Exit");
	}

	private Path CreateMenuIcon(string geometryData) {
		Brush strokeBrush = TryFindResource("TextSecondaryBrush") as Brush ?? Brushes.LightGray;
		return new Path {
			Width = 14,
			Height = 14,
			Stretch = Stretch.Uniform,
			Data = Geometry.Parse(geometryData),
			Stroke = strokeBrush,
			StrokeThickness = 1.8,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round,
		};
	}

	private void Engine_ToggleRequested(object? sender, EventArgs e) {
		if (engine is null) {
			return;
		}
		SetActiveState(!engine.IsActive, showFeedback: true);
	}

	private void TrayIcon_Click(object? sender, EventArgs e) {
		if (engine is null) {
			return;
		}
		SetActiveState(!engine.IsActive, showFeedback: true);
	}

	private void Item_ToggleActive_Click(object sender, RoutedEventArgs e) {
		if (isUpdatingMenu || engine is null) {
			return;
		}
		SetActiveState(item_ToggleActive.IsChecked, showFeedback: true);
	}

	private void Item_BlockKeyboard_Click(object sender, RoutedEventArgs e) {
		if (isUpdatingMenu) {
			return;
		}

		AppSettings updated = settings.Clone();
		updated.BlockKeyboard = item_BlockKeyboard.IsChecked;
		ApplySettings(updated, syncDialog: true);
	}

	private void Item_Settings_Click(object sender, RoutedEventArgs e) {
		SettingsDialog.ShowInstance(settings, updated => ApplySettings(updated, syncDialog: false));
	}

	private void Item_RestartAdmin_Click(object sender, RoutedEventArgs e) {
		string? exePath = Environment.ProcessPath;
		if (string.IsNullOrWhiteSpace(exePath)) {
			return;
		}

		try {
			ProcessStartInfo startInfo = new(exePath, "--elevate") {
				UseShellExecute = true,
				Verb = "runas",
			};
			Process.Start(startInfo);
			Shutdown();
		} catch (Exception ex) {
			Debug.WriteLine(ex);
		}
	}

	private void Item_About_Click(object sender, RoutedEventArgs e) {
		AboutDialog.ShowInstance();
	}

	private void Item_Exit_Click(object sender, RoutedEventArgs e) {
		Shutdown();
	}

	private void SetActiveState(bool active, bool showFeedback) {
		if (engine is null) {
			return;
		}

		engine.IsActive = active;

		isUpdatingMenu = true;
		item_ToggleActive.IsChecked = active;
		isUpdatingMenu = false;

		trayIcon?.SetState(active, GetTrayTooltip(active));

		if (showFeedback) {
			if (settings.ShowStatusHud) {
				hudWindow ??= new StatusHudWindow();
				hudWindow.ShowStatus(active);
			}

			if (settings.PlayToggleSound) {
				PlayToggleChime(active);
			}
		}
	}

	private void ApplySettings(AppSettings updated, bool syncDialog) {
		updated.Normalize();
		settings = updated;
		Loc.ApplyPreference(settings.Language);
		engine?.UpdateSettings(settings);
		SettingsStore.Save(settings);

		isUpdatingMenu = true;
		item_BlockKeyboard.IsChecked = settings.BlockKeyboard;
		isUpdatingMenu = false;

		if (syncDialog) {
			SettingsDialog.SyncFromExternal(settings);
		}
	}

	private static void PlayToggleChime(bool active) {
		_ = Task.Run(() => {
			try {
				if (active) {
					NativeMethods.Beep(880, 45);
					NativeMethods.Beep(1175, 55);
				} else {
					NativeMethods.Beep(660, 45);
					NativeMethods.Beep(440, 55);
				}
			} catch (Exception ex) {
				Debug.WriteLine(ex);
			}
		});
	}

	private static string GetTrayTooltip(bool isActive) =>
		isActive ? Loc.Get("Tray.TooltipActive") : Loc.Get("Tray.TooltipPaused");

	private static bool IsRunningAsAdministrator() {
		try {
			using WindowsIdentity identity = WindowsIdentity.GetCurrent();
			WindowsPrincipal principal = new(identity);
			return principal.IsInRole(WindowsBuiltInRole.Administrator);
		} catch (Exception ex) {
			Debug.WriteLine(ex);
			return false;
		}
	}

	private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e) {
		Debug.WriteLine(e.Exception);
	}

	protected override void OnExit(ExitEventArgs e) {
		Loc.LanguageChanged -= Loc_LanguageChanged;
		hudWindow?.CloseSafely();
		engine?.Dispose();
		trayIcon?.Dispose();

		if (singleInstanceMutex is not null) {
			if (ownsMutex) {
				try {
					singleInstanceMutex.ReleaseMutex();
				} catch (Exception ex) {
					Debug.WriteLine(ex);
				}
			}
			singleInstanceMutex.Dispose();
			singleInstanceMutex = null;
		}

		base.OnExit(e);
	}
}
