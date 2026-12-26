using System;
using System.Collections.Generic;
using System.Globalization;

namespace KeyboardMouseHook.Localization;

public static class Loc {
	public const string LangSystem = "system";
	public const string LangEnglish = "en";
	public const string LangChinese = "zh-CN";

	private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal) {
		["Tray.Active"] = "Active",
		["Tray.BlockKeyboard"] = "Block Keyboard",
		["Tray.Settings"] = "Settings...",
		["Tray.RestartAdmin"] = "Restart as Administrator",
		["Tray.About"] = "About",
		["Tray.Exit"] = "Exit",
		["Tray.TooltipActive"] = "Simple Keyboard Mouse Hook (Active)",
		["Tray.TooltipPaused"] = "Simple Keyboard Mouse Hook (Paused)",

		["Hud.On"] = "Mouse Mode ON",
		["Hud.Off"] = "Mouse Mode OFF",

		["Settings.WindowTitle"] = "Settings - Simple Keyboard Mouse Hook",
		["Settings.SectionCursor"] = "Cursor & Scroll",
		["Settings.BaseSpeed"] = "Base Speed",
		["Settings.MaxSpeed"] = "Max Speed (Accelerated)",
		["Settings.FineSpeed"] = "Fine Speed (Hold Ctrl)",
		["Settings.ScrollInterval"] = "Scroll Interval (Lower = Faster)",
		["Settings.SectionBehavior"] = "Behavior & Feedback",
		["Settings.Language"] = "Language",
		["Settings.LangSystem"] = "Follow System",
		["Settings.LangEnglish"] = "English",
		["Settings.LangChinese"] = "简体中文",
		["Settings.BlockKeyboard"] = "Block mapped keys while active",
		["Settings.SideButtons"] = "Enable Q / E as Mouse Back / Forward",
		["Settings.DragLock"] = "Enable F to toggle left-button drag lock",
		["Settings.NaturalScroll"] = "Natural scrolling (invert wheel direction)",
		["Settings.PlaySound"] = "Play chime when toggling mode",
		["Settings.ShowHud"] = "Show on-screen status pill when toggling",
		["Settings.AutoStart"] = "Start automatically with Windows",
		["Settings.ResetDefaults"] = "Reset Defaults",
		["Settings.Done"] = "Done",

		["About.WindowTitle"] = "About - Simple Keyboard Mouse Hook",
		["About.ByAuthor"] = "By RainbowWolfer  ·  ",
		["About.Shortcuts"] = "Shortcuts",
		["About.Key.Toggle"] = "Toggle active / paused mode",
		["About.Key.Move"] = "Move cursor (smooth acceleration)",
		["About.Key.Fine"] = "Fine slow-speed cursor precision",
		["About.Key.Scroll"] = "Vertical / horizontal mouse wheel",
		["About.Key.LeftClick"] = "Left click / hold to drag",
		["About.Key.RightClick"] = "Right click",
		["About.Key.MiddleClick"] = "Middle click",
		["About.Key.DragLock"] = "Toggle left-button drag lock",
		["About.Key.SideButtons"] = "Browser Back / Forward side buttons",
		["About.FooterHint"] = "Click tray icon to toggle · Right-click for menu",
		["About.Close"] = "Close",
	};

	private static readonly Dictionary<string, string> Chinese = new(StringComparer.Ordinal) {
		["Tray.Active"] = "启用鼠标模式",
		["Tray.BlockKeyboard"] = "拦截映射按键",
		["Tray.Settings"] = "设置...",
		["Tray.RestartAdmin"] = "以管理员身份重启",
		["Tray.About"] = "关于",
		["Tray.Exit"] = "退出",
		["Tray.TooltipActive"] = "Simple Keyboard Mouse Hook (已启用)",
		["Tray.TooltipPaused"] = "Simple Keyboard Mouse Hook (已暂停)",

		["Hud.On"] = "鼠标模式 已开启",
		["Hud.Off"] = "鼠标模式 已暂停",

		["Settings.WindowTitle"] = "设置 - Simple Keyboard Mouse Hook",
		["Settings.SectionCursor"] = "光标与滚轮",
		["Settings.BaseSpeed"] = "起步速度",
		["Settings.MaxSpeed"] = "加速上限",
		["Settings.FineSpeed"] = "精调速度（按住 Ctrl）",
		["Settings.ScrollInterval"] = "滚轮间隔（越小越快）",
		["Settings.SectionBehavior"] = "行为与反馈",
		["Settings.Language"] = "界面语言",
		["Settings.LangSystem"] = "跟随系统",
		["Settings.LangEnglish"] = "English",
		["Settings.LangChinese"] = "简体中文",
		["Settings.BlockKeyboard"] = "启用时拦截已映射按键",
		["Settings.SideButtons"] = "启用 Q / E 模拟浏览器后退 / 前进",
		["Settings.DragLock"] = "启用 F 键切换左键拖拽锁定",
		["Settings.NaturalScroll"] = "自然滚动（反转滚轮方向）",
		["Settings.PlaySound"] = "切换模式时播放轻提示音",
		["Settings.ShowHud"] = "切换模式时显示底部状态胶囊",
		["Settings.AutoStart"] = "随 Windows 开机自启动",
		["Settings.ResetDefaults"] = "恢复默认",
		["Settings.Done"] = "完成",

		["About.WindowTitle"] = "关于 - Simple Keyboard Mouse Hook",
		["About.ByAuthor"] = "作者 RainbowWolfer  ·  ",
		["About.Shortcuts"] = "快捷键速查",
		["About.Key.Toggle"] = "切换启用 / 暂停状态",
		["About.Key.Move"] = "平滑加减速移动光标",
		["About.Key.Fine"] = "慢速像素级精细微调",
		["About.Key.Scroll"] = "垂直 / 水平鼠标滚轮滚动",
		["About.Key.LeftClick"] = "鼠标左键点击 / 按住拖拽",
		["About.Key.RightClick"] = "鼠标右键点击",
		["About.Key.MiddleClick"] = "鼠标中键点击",
		["About.Key.DragLock"] = "切换左键拖拽锁定",
		["About.Key.SideButtons"] = "浏览器后退 / 前进侧键",
		["About.FooterHint"] = "左键单击托盘图标切换 · 右键打开菜单",
		["About.Close"] = "关闭",
	};

	private static string preference = LangSystem;
	private static bool useChinese = DetectSystemChinese();

	public static event EventHandler? LanguageChanged;

	public static string Preference => preference;

	public static bool IsChinese => useChinese;

	internal static IReadOnlyCollection<string> EnglishKeys => English.Keys;

	internal static IReadOnlyCollection<string> ChineseKeys => Chinese.Keys;

	public static string NormalizePreference(string? value) {
		if (string.Equals(value, LangEnglish, StringComparison.OrdinalIgnoreCase)) {
			return LangEnglish;
		}
		if (string.Equals(value, LangChinese, StringComparison.OrdinalIgnoreCase) ||
			string.Equals(value, "zh", StringComparison.OrdinalIgnoreCase) ||
			string.Equals(value, "zh-Hans", StringComparison.OrdinalIgnoreCase)) {
			return LangChinese;
		}
		return LangSystem;
	}

	public static void ApplyPreference(string? value) {
		string normalized = NormalizePreference(value);
		bool nextChinese = ResolveChinese(normalized);
		bool changed = !string.Equals(preference, normalized, StringComparison.Ordinal) || useChinese != nextChinese;

		preference = normalized;
		useChinese = nextChinese;

		if (changed) {
			LanguageChanged?.Invoke(null, EventArgs.Empty);
		}
	}

	public static string Get(string key) {
		Dictionary<string, string> table = useChinese ? Chinese : English;
		if (table.TryGetValue(key, out string? value)) {
			return value;
		}
		if (English.TryGetValue(key, out string? fallback)) {
			return fallback;
		}
		return key;
	}

	private static bool ResolveChinese(string normalized) => normalized switch {
		LangChinese => true,
		LangEnglish => false,
		_ => DetectSystemChinese(),
	};

	private static bool DetectSystemChinese() {
		return CultureInfo.CurrentUICulture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
	}
}
