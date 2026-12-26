using KeyboardMouseHook.Core;
using KeyboardMouseHook.Models;
using System;
using System.Windows;
using System.Windows.Interop;

namespace KeyboardMouseHook.Views;

public partial class SettingsDialog : Window {
	private static SettingsDialog? instance;

	private readonly Action<AppSettings> onSettingsChanged;
	private bool isLoading = true;

	public static void ShowInstance(AppSettings currentSettings, Action<AppSettings> onSettingsChanged) {
		if (instance is null) {
			instance = new SettingsDialog(currentSettings, onSettingsChanged);
		} else {
			instance.LoadFromSettings(currentSettings);
		}

		if (!instance.IsVisible) {
			instance.Show();
		}
		if (instance.WindowState == WindowState.Minimized) {
			instance.WindowState = WindowState.Normal;
		}
		instance.Activate();
	}

	public static void SyncFromExternal(AppSettings settings) {
		instance?.LoadFromSettings(settings);
	}

	public SettingsDialog(AppSettings currentSettings, Action<AppSettings> onSettingsChanged) {
		this.onSettingsChanged = onSettingsChanged;
		InitializeComponent();

		SourceInitialized += (_, _) => NativeMethods.ApplyDarkTitleBar(new WindowInteropHelper(this).Handle);
		Closed += (_, _) => instance = null;

		LoadFromSettings(currentSettings);
	}

	private void LoadFromSettings(AppSettings settings) {
		isLoading = true;
		try {
			BaseSpeedSlider.Value = settings.BaseSpeed;
			MaxSpeedSlider.Value = settings.MaxSpeed;
			FineSpeedSlider.Value = settings.FineSpeed;
			ScrollIntervalSlider.Value = settings.ScrollIntervalMs;

			BlockKeyboardCheck.IsChecked = settings.BlockKeyboard;
			SideButtonsCheck.IsChecked = settings.EnableSideButtons;
			PlaySoundCheck.IsChecked = settings.PlayToggleSound;
			ShowHudCheck.IsChecked = settings.ShowStatusHud;
			AutoStartCheck.IsChecked = AutoStartHelper.IsEnabled();

			RefreshValueLabels();
		} finally {
			isLoading = false;
		}
	}

	private void RefreshValueLabels() {
		BaseSpeedValueText.Text = $"{(int)Math.Round(BaseSpeedSlider.Value)} px/s";
		MaxSpeedValueText.Text = $"{(int)Math.Round(MaxSpeedSlider.Value)} px/s";
		FineSpeedValueText.Text = $"{(int)Math.Round(FineSpeedSlider.Value)} px/s";
		ScrollIntervalValueText.Text = $"{(int)Math.Round(ScrollIntervalSlider.Value)} ms";
	}

	private void SettingControl_Changed(object sender, RoutedEventArgs e) {
		if (isLoading || !IsInitialized) {
			return;
		}

		isLoading = true;
		try {
			if (MaxSpeedSlider.Value < BaseSpeedSlider.Value) {
				MaxSpeedSlider.Value = BaseSpeedSlider.Value;
			}
			if (FineSpeedSlider.Value > BaseSpeedSlider.Value) {
				FineSpeedSlider.Value = BaseSpeedSlider.Value;
			}
			RefreshValueLabels();
		} finally {
			isLoading = false;
		}

		AppSettings updated = new() {
			BlockKeyboard = BlockKeyboardCheck.IsChecked == true,
			BaseSpeed = Math.Round(BaseSpeedSlider.Value),
			MaxSpeed = Math.Round(MaxSpeedSlider.Value),
			FineSpeed = Math.Round(FineSpeedSlider.Value),
			ScrollIntervalMs = (int)Math.Round(ScrollIntervalSlider.Value),
			EnableSideButtons = SideButtonsCheck.IsChecked == true,
			PlayToggleSound = PlaySoundCheck.IsChecked == true,
			ShowStatusHud = ShowHudCheck.IsChecked == true,
		};
		updated.Normalize();
		onSettingsChanged(updated);
	}

	private void AutoStartCheck_Changed(object sender, RoutedEventArgs e) {
		if (isLoading || !IsInitialized) {
			return;
		}

		bool desired = AutoStartCheck.IsChecked == true;
		if (!AutoStartHelper.SetEnabled(desired)) {
			isLoading = true;
			AutoStartCheck.IsChecked = AutoStartHelper.IsEnabled();
			isLoading = false;
		}
	}

	private void ResetDefaults_Click(object sender, RoutedEventArgs e) {
		AppSettings defaults = new();
		LoadFromSettings(defaults);
		onSettingsChanged(defaults);
	}

	private void Close_Click(object sender, RoutedEventArgs e) {
		Close();
	}
}
