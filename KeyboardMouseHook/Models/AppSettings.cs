using KeyboardMouseHook.Localization;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace KeyboardMouseHook.Models;

public sealed class AppSettings {
	public string Language { get; set; } = Loc.LangSystem;
	public bool BlockKeyboard { get; set; } = true;
	public double BaseSpeed { get; set; } = 240;
	public double MaxSpeed { get; set; } = 1100;
	public double FineSpeed { get; set; } = 100;
	public int ScrollIntervalMs { get; set; } = 35;
	public bool NaturalScroll { get; set; } = false;
	public bool EnableSideButtons { get; set; } = true;
	public bool EnableDragLock { get; set; } = true;
	public bool PlayToggleSound { get; set; } = true;
	public bool ShowStatusHud { get; set; } = true;

	public void Normalize() {
		Language = Loc.NormalizePreference(Language);
		BaseSpeed = Math.Clamp(BaseSpeed, 60, 800);
		MaxSpeed = Math.Clamp(MaxSpeed, BaseSpeed, 2400);
		FineSpeed = Math.Clamp(FineSpeed, 30, BaseSpeed);
		ScrollIntervalMs = Math.Clamp(ScrollIntervalMs, 15, 200);
	}

	public AppSettings Clone() {
		return new AppSettings {
			Language = Language,
			BlockKeyboard = BlockKeyboard,
			BaseSpeed = BaseSpeed,
			MaxSpeed = MaxSpeed,
			FineSpeed = FineSpeed,
			ScrollIntervalMs = ScrollIntervalMs,
			NaturalScroll = NaturalScroll,
			EnableSideButtons = EnableSideButtons,
			EnableDragLock = EnableDragLock,
			PlayToggleSound = PlayToggleSound,
			ShowStatusHud = ShowStatusHud,
		};
	}
}

public static class SettingsStore {
	private static readonly JsonSerializerOptions serializerOptions = new() {
		WriteIndented = true,
	};

	public static string SettingsDirectory => Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"RainbowWolfer",
		"SimpleKeyboardMouseHook");

	public static string SettingsFilePath => Path.Combine(SettingsDirectory, "settings.json");

	public static AppSettings Load() {
		try {
			if (!File.Exists(SettingsFilePath)) {
				return new AppSettings();
			}

			string json = File.ReadAllText(SettingsFilePath);
			AppSettings? loaded = JsonSerializer.Deserialize<AppSettings>(json, serializerOptions);
			AppSettings settings = loaded ?? new AppSettings();
			settings.Normalize();
			return settings;
		} catch (Exception ex) {
			Debug.WriteLine(ex);
			return new AppSettings();
		}
	}

	public static void Save(AppSettings settings) {
		try {
			settings.Normalize();
			Directory.CreateDirectory(SettingsDirectory);
			string json = JsonSerializer.Serialize(settings, serializerOptions);
			File.WriteAllText(SettingsFilePath, json);
		} catch (Exception ex) {
			Debug.WriteLine(ex);
		}
	}
}

public static class AutoStartHelper {
	private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
	private const string ValueName = "SimpleKeyboardMouseHook";

	public static bool IsEnabled() {
		try {
			using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
			object? value = key?.GetValue(ValueName);
			return value is string text && !string.IsNullOrWhiteSpace(text);
		} catch (Exception ex) {
			Debug.WriteLine(ex);
			return false;
		}
	}

	public static bool SetEnabled(bool enabled) {
		try {
			using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
			if (key is null) {
				return false;
			}

			if (enabled) {
				string? exePath = Environment.ProcessPath;
				if (string.IsNullOrWhiteSpace(exePath)) {
					return false;
				}
				key.SetValue(ValueName, $"\"{exePath}\"");
			} else {
				key.DeleteValue(ValueName, throwOnMissingValue: false);
			}

			return true;
		} catch (Exception ex) {
			Debug.WriteLine(ex);
			return false;
		}
	}
}
