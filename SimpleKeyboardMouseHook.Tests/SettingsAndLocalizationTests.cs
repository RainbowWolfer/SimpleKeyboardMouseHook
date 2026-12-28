using KeyboardMouseHook.Core;
using KeyboardMouseHook.Localization;
using KeyboardMouseHook.Models;
using KeyboardMouseHook.Views;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SimpleKeyboardMouseHook.Tests;

[TestClass]
public sealed class SettingsAndLocalizationTests {
	[TestMethod]
	public void AppSettings_Normalize_ClampsOutOfRangeValues() {
		AppSettings settings = new() {
			Language = "unknown-lang",
			BaseSpeed = 10,
			MaxSpeed = 5,
			FineSpeed = 999,
			ScrollIntervalMs = 2,
		};

		settings.Normalize();

		Assert.AreEqual(Loc.LangSystem, settings.Language);
		Assert.AreEqual(60, settings.BaseSpeed);
		Assert.AreEqual(60, settings.MaxSpeed);
		Assert.AreEqual(60, settings.FineSpeed);
		Assert.AreEqual(15, settings.ScrollIntervalMs);
	}

	[TestMethod]
	public void AppSettings_Clone_CreatesIndependentCopy() {
		AppSettings original = new() {
			Language = Loc.LangChinese,
			BaseSpeed = 300,
			NaturalScroll = true,
			EnableDragLock = false,
		};

		AppSettings copy = original.Clone();
		copy.BaseSpeed = 500;
		copy.NaturalScroll = false;

		Assert.AreEqual(300, original.BaseSpeed);
		Assert.IsTrue(original.NaturalScroll);
		Assert.AreEqual(Loc.LangChinese, copy.Language);
		Assert.IsFalse(copy.EnableDragLock);
	}

	[TestMethod]
	public void NativeMethods_StructSizes_Match64BitWin32Abi() {
		Assert.AreEqual(40, Marshal.SizeOf<NativeMethods.INPUT>());
		Assert.AreEqual(976, Marshal.SizeOf<NativeMethods.NOTIFYICONDATA>());
	}

	[TestMethod]
	public void Loc_EnglishAndChinese_HaveExactKeyParity() {
		HashSet<string> enKeys = [.. Loc.EnglishKeys];
		HashSet<string> zhKeys = [.. Loc.ChineseKeys];

		Assert.IsTrue(enKeys.SetEquals(zhKeys), "English and Chinese localization dictionaries must contain identical keys.");

		Loc.ApplyPreference(Loc.LangEnglish);
		foreach (string key in enKeys) {
			Assert.IsFalse(string.IsNullOrWhiteSpace(Loc.Get(key)), $"Missing English text for key: {key}");
		}

		Loc.ApplyPreference(Loc.LangChinese);
		foreach (string key in zhKeys) {
			Assert.IsFalse(string.IsNullOrWhiteSpace(Loc.Get(key)), $"Missing Chinese text for key: {key}");
		}
	}

	[TestMethod]
	public void Loc_ApplyPreference_SwitchesLanguageAndRaisesEvent() {
		int changedCount = 0;
		void Handler(object? sender, System.EventArgs e) => changedCount++;

		Loc.ApplyPreference(Loc.LangEnglish);
		Loc.LanguageChanged += Handler;
		try {
			Loc.ApplyPreference(Loc.LangChinese);
			Assert.IsTrue(Loc.IsChinese);
			Assert.AreEqual("设置...", Loc.Get("Tray.Settings"));

			Loc.ApplyPreference(Loc.LangEnglish);
			Assert.IsFalse(Loc.IsChinese);
			Assert.AreEqual("Settings...", Loc.Get("Tray.Settings"));
			Assert.AreEqual(2, changedCount);
		} finally {
			Loc.LanguageChanged -= Handler;
		}
	}

	[TestMethod]
	public void SettingsDialog_ScrollSpeedConversion_MapsMonotonicallyWithinBounds() {
		Assert.AreEqual(5, SettingsDialog.IntervalMsToScrollStepsPerSecond(200));
		Assert.AreEqual(65, SettingsDialog.IntervalMsToScrollStepsPerSecond(15));
		Assert.AreEqual(200, SettingsDialog.ScrollStepsPerSecondToIntervalMs(5));
		Assert.AreEqual(15, SettingsDialog.ScrollStepsPerSecondToIntervalMs(65));

		int slowInterval = SettingsDialog.ScrollStepsPerSecondToIntervalMs(10);
		int fastInterval = SettingsDialog.ScrollStepsPerSecondToIntervalMs(40);
		Assert.IsGreaterThan(fastInterval, slowInterval);
	}
}
