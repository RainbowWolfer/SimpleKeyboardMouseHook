using KeyboardMouseHook.Core;
using KeyboardMouseHook.Localization;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Navigation;

namespace KeyboardMouseHook;

public partial class AboutDialog : Window {
	private static AboutDialog? instance;

	public static void ShowInstance() {
		instance ??= new AboutDialog();
		if (!instance.IsVisible) {
			instance.Show();
		}
		if (instance.WindowState == WindowState.Minimized) {
			instance.WindowState = WindowState.Normal;
		}
		instance.Activate();
	}

	public AboutDialog() {
		InitializeComponent();

		Version? version = Assembly.GetExecutingAssembly().GetName().Version;
		if (version is not null) {
			VersionText.Text = $"v{version.Major}.{version.Minor}.{version.Build}";
		}

		ApplyLocalization();
		Loc.LanguageChanged += Loc_LanguageChanged;
		SourceInitialized += (_, _) => NativeMethods.ApplyDarkTitleBar(new WindowInteropHelper(this).Handle);
		Closed += AboutDialog_Closed;
	}

	private void Loc_LanguageChanged(object? sender, EventArgs e) {
		ApplyLocalization();
	}

	private void ApplyLocalization() {
		Title = Loc.Get("About.WindowTitle");
		ByAuthorText.Text = Loc.Get("About.ByAuthor");
		ShortcutsTitleText.Text = Loc.Get("About.Shortcuts");
		KeyToggleText.Text = Loc.Get("About.Key.Toggle");
		KeyMoveText.Text = Loc.Get("About.Key.Move");
		KeyFineText.Text = Loc.Get("About.Key.Fine");
		KeyScrollText.Text = Loc.Get("About.Key.Scroll");
		KeyLeftClickText.Text = Loc.Get("About.Key.LeftClick");
		KeyRightClickText.Text = Loc.Get("About.Key.RightClick");
		KeyMiddleClickText.Text = Loc.Get("About.Key.MiddleClick");
		KeyDragLockText.Text = Loc.Get("About.Key.DragLock");
		KeySideButtonsText.Text = Loc.Get("About.Key.SideButtons");
		FooterHintText.Text = Loc.Get("About.FooterHint");
		CloseButtonText.Text = Loc.Get("About.Close");
	}

	private void AboutDialog_Closed(object? sender, EventArgs e) {
		Loc.LanguageChanged -= Loc_LanguageChanged;
		instance = null;
	}

	private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e) {
		e.Handled = true;

		try {
			Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
		} catch (Exception ex) {
			Debug.WriteLine(ex);
		}
	}

	private void Close_Click(object sender, RoutedEventArgs e) {
		Close();
	}
}
