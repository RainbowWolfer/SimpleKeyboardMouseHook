using KeyboardMouseHook.Core;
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
		Title = $"About - {App.AppName}";

		Version? version = Assembly.GetExecutingAssembly().GetName().Version;
		if (version is not null) {
			VersionText.Text = $"v{version.Major}.{version.Minor}.{version.Build}";
		}

		SourceInitialized += (_, _) => NativeMethods.ApplyDarkTitleBar(new WindowInteropHelper(this).Handle);
		Closed += AboutDialog_Closed;
	}

	private void AboutDialog_Closed(object? sender, EventArgs e) {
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
