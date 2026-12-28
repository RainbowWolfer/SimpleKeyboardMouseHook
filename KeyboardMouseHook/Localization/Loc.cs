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
		["Settings.MaxSpeed"] = "Max Speed",
		["Settings.FineSpeed"] = "Fine Speed (Ctrl)",
		["Settings.ScrollSpeed"] = "Scroll Speed",
		["Settings.ScrollSpeedFormat"] = "{0} steps/s",
		["Settings.SectionBehavior"] = "Behavior & Feedback",
		["Settings.Language"] = "Language",
		["Settings.LangSystem"] = "Follow System",
		["Settings.LangEnglish"] = "English",
		["Settings.LangChinese"] = "简体中文",
		["Settings.BlockKeyboard"] = "Block mapped keys while active",
		["Settings.SideButtons"] = "Enable Q / E side buttons",
		["Settings.SideButtonsTooltip"] = "Map Q and E to browser Back and Forward.",
		["Settings.DragLock"] = "Enable F drag lock",
		["Settings.DragLockTooltip"] = "Press F to hold or release the left mouse button.",
		["Settings.NaturalScroll"] = "Natural scrolling",
		["Settings.NaturalScrollTooltip"] = "Invert vertical and horizontal wheel direction.",
		["Settings.PlaySound"] = "Play toggle chime",
		["Settings.ShowHud"] = "Show status pill on toggle",
		["Settings.AutoStart"] = "Start with Windows",
		["Settings.ResetDefaults"] = "Reset Defaults...",
		["Settings.ResetConfirmTitle"] = "Reset Settings",
		["Settings.ResetConfirmBody"] = "Reset cursor speed, scroll rate, shortcuts and feedback options to defaults?",
		["Settings.Done"] = "Done",

		["About.WindowTitle"] = "About - Simple Keyboard Mouse Hook",
		["About.ByAuthor"] = "By RainbowWolfer  ·  ",
		["About.Shortcuts"] = "Shortcuts",
		["About.Key.Toggle"] = "Toggle active / paused mode",
		["About.Key.Move"] = "Move cursor smoothly",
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
		["Settings.FineSpeed"] = "精调速度（Ctrl）",
		["Settings.ScrollSpeed"] = "滚轮速度",
		["Settings.ScrollSpeedFormat"] = "{0} 格/秒",
		["Settings.SectionBehavior"] = "行为与反馈",
		["Settings.Language"] = "界面语言",
		["Settings.LangSystem"] = "跟随系统",
		["Settings.LangEnglish"] = "English",
		["Settings.LangChinese"] = "简体中文",
		["Settings.BlockKeyboard"] = "启用时拦截已映射按键",
		["Settings.SideButtons"] = "启用 Q / E 侧键",
		["Settings.SideButtonsTooltip"] = "将 Q / E 映射为浏览器后退与前进。",
		["Settings.DragLock"] = "启用 F 键拖拽锁定",
		["Settings.DragLockTooltip"] = "按 F 键切换鼠标左键按住或释放。",
		["Settings.NaturalScroll"] = "自然滚动",
		["Settings.NaturalScrollTooltip"] = "反转垂直与水平滚轮滚动方向。",
		["Settings.PlaySound"] = "切换时播放提示音",
		["Settings.ShowHud"] = "切换时显示状态胶囊",
		["Settings.AutoStart"] = "随 Windows 开机自启",
		["Settings.ResetDefaults"] = "恢复默认...",
		["Settings.ResetConfirmTitle"] = "恢复默认设置",
		["Settings.ResetConfirmBody"] = "将光标速度、滚轮速度、快捷键和反馈选项全部恢复为默认值？",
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
