using KeyboardMouseHook.Core;
using KeyboardMouseHook.Localization;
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
		Loc.LanguageChanged += Loc_LanguageChanged;
		Closed += (_, _) => {
			Loc.LanguageChanged -= Loc_LanguageChanged;
			instance = null;
		};

		ApplyLocalization();
		LoadFromSettings(currentSettings);
	}

	private void Loc_LanguageChanged(object? sender, EventArgs e) {
		ApplyLocalization();
	}

	private void ApplyLocalization() {
		Title = Loc.Get("Settings.WindowTitle");
		SectionCursorText.Text = Loc.Get("Settings.SectionCursor");
		BaseSpeedLabel.Text = Loc.Get("Settings.BaseSpeed");
		MaxSpeedLabel.Text = Loc.Get("Settings.MaxSpeed");
		FineSpeedLabel.Text = Loc.Get("Settings.FineSpeed");
		ScrollIntervalLabel.Text = Loc.Get("Settings.ScrollInterval");
		SectionBehaviorText.Text = Loc.Get("Settings.SectionBehavior");
		LanguageLabel.Text = Loc.Get("Settings.Language");
		LangSystemText.Text = Loc.Get("Settings.LangSystem");
		LangEnglishText.Text = Loc.Get("Settings.LangEnglish");
		LangChineseText.Text = Loc.Get("Settings.LangChinese");
		BlockKeyboardText.Text = Loc.Get("Settings.BlockKeyboard");
		SideButtonsText.Text = Loc.Get("Settings.SideButtons");
		DragLockText.Text = Loc.Get("Settings.DragLock");
		NaturalScrollText.Text = Loc.Get("Settings.NaturalScroll");
		PlaySoundText.Text = Loc.Get("Settings.PlaySound");
		ShowHudText.Text = Loc.Get("Settings.ShowHud");
		AutoStartText.Text = Loc.Get("Settings.AutoStart");
		ResetDefaultsText.Text = Loc.Get("Settings.ResetDefaults");
		DoneButtonText.Text = Loc.Get("Settings.Done");
	}

	private void LoadFromSettings(AppSettings settings) {
		isLoading = true;
		try {
			BaseSpeedSlider.Value = settings.BaseSpeed;
			MaxSpeedSlider.Value = settings.MaxSpeed;
			FineSpeedSlider.Value = settings.FineSpeed;
			ScrollIntervalSlider.Value = settings.ScrollIntervalMs;

			string normalizedLang = Loc.NormalizePreference(settings.Language);
			LangSystemRadio.IsChecked = normalizedLang == Loc.LangSystem;
			LangEnglishRadio.IsChecked = normalizedLang == Loc.LangEnglish;
			LangChineseRadio.IsChecked = normalizedLang == Loc.LangChinese;

			BlockKeyboardCheck.IsChecked = settings.BlockKeyboard;
			SideButtonsCheck.IsChecked = settings.EnableSideButtons;
			DragLockCheck.IsChecked = settings.EnableDragLock;
			NaturalScrollCheck.IsChecked = settings.NaturalScroll;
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

	private string GetSelectedLanguage() {
		if (LangEnglishRadio.IsChecked == true) {
			return Loc.LangEnglish;
		}
		if (LangChineseRadio.IsChecked == true) {
			return Loc.LangChinese;
		}
		return Loc.LangSystem;
	}

	private void EmitCurrentSettings() {
		AppSettings updated = new() {
			Language = GetSelectedLanguage(),
			BlockKeyboard = BlockKeyboardCheck.IsChecked == true,
			BaseSpeed = Math.Round(BaseSpeedSlider.Value),
			MaxSpeed = Math.Round(MaxSpeedSlider.Value),
			FineSpeed = Math.Round(FineSpeedSlider.Value),
			ScrollIntervalMs = (int)Math.Round(ScrollIntervalSlider.Value),
			NaturalScroll = NaturalScrollCheck.IsChecked == true,
			EnableSideButtons = SideButtonsCheck.IsChecked == true,
			EnableDragLock = DragLockCheck.IsChecked == true,
			PlayToggleSound = PlaySoundCheck.IsChecked == true,
			ShowStatusHud = ShowHudCheck.IsChecked == true,
		};
		updated.Normalize();
		onSettingsChanged(updated);
	}

	private void LanguageRadio_Checked(object sender, RoutedEventArgs e) {
		if (isLoading || !IsInitialized) {
			return;
		}
		EmitCurrentSettings();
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

		EmitCurrentSettings();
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
