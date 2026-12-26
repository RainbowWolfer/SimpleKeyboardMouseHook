using KeyboardMouseHook.Core;
using KeyboardMouseHook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using static KeyboardMouseHook.Core.NativeMethods;

namespace SimpleKeyboardMouseHook.Tests;

[TestClass]
public sealed class KeyboardMouseEngineTests {
	private sealed class FakeMouseInputSink : IMouseInputSink {
		public int CursorX { get; set; } = 500;
		public int CursorY { get; set; } = 500;
		public HashSet<int> PhysicallyDownKeys { get; } = [];
		public List<(uint Flags, uint Data)> SentEvents { get; } = [];

		public bool TryGetCursorPos(out int x, out int y) {
			x = CursorX;
			y = CursorY;
			return true;
		}

		public void SetCursorPos(int x, int y) {
			CursorX = x;
			CursorY = y;
		}

		public void SendMouseFlag(uint flags, uint mouseData = 0) {
			SentEvents.Add((flags, mouseData));
		}

		public bool IsKeyPhysicallyDown(int vk) => PhysicallyDownKeys.Contains(vk);
	}

	private static KeyboardMouseEngine CreateEngine(FakeMouseInputSink sink, AppSettings? settings = null) {
		KeyboardMouseEngine engine = new(dispatcher: null, settings ?? new AppSettings(), sink, installSystemHook: false) {
			IsActive = true,
		};
		return engine;
	}

	[TestMethod]
	public void Move_SingleDirection_AcceleratesOverHoldDuration() {
		FakeMouseInputSink sink = new();
		AppSettings settings = new() { BaseSpeed = 200, MaxSpeed = 1000, FineSpeed = 100 };
		using KeyboardMouseEngine engine = CreateEngine(sink, settings);

		engine.PressedKeysForTest.Add(VK_D);

		int startX = sink.CursorX;
		engine.ProcessFrame(0.05, 100);
		int firstStep = sink.CursorX - startX;

		for (int i = 0; i < 10; i++) {
			engine.ProcessFrame(0.05, 150 + (i * 50));
		}

		int beforePeakX = sink.CursorX;
		engine.ProcessFrame(0.05, 700);
		int peakStep = sink.CursorX - beforePeakX;

		Assert.IsGreaterThan(0, firstStep);
		Assert.IsGreaterThan(firstStep * 3, peakStep);
		Assert.AreEqual(50, peakStep);
	}

	[TestMethod]
	public void Move_Diagonal_NormalizedToPreventFasterDiagonalSpeed() {
		FakeMouseInputSink sinkStraight = new();
		FakeMouseInputSink sinkDiagonal = new();
		AppSettings settings = new() { BaseSpeed = 400, MaxSpeed = 400, FineSpeed = 100 };

		using KeyboardMouseEngine straight = CreateEngine(sinkStraight, settings);
		using KeyboardMouseEngine diagonal = CreateEngine(sinkDiagonal, settings);

		straight.PressedKeysForTest.Add(VK_D);
		diagonal.PressedKeysForTest.Add(VK_D);
		diagonal.PressedKeysForTest.Add(VK_S);

		for (int i = 0; i < 20; i++) {
			straight.ProcessFrame(0.01, i * 10);
			diagonal.ProcessFrame(0.01, i * 10);
		}

		double straightDist = sinkStraight.CursorX - 500;
		double dx = sinkDiagonal.CursorX - 500;
		double dy = sinkDiagonal.CursorY - 500;
		double diagDist = Math.Sqrt((dx * dx) + (dy * dy));

		Assert.IsLessThan(2.0, Math.Abs(straightDist - diagDist), $"Expected diagonal distance ({diagDist:F1}) close to straight ({straightDist:F1}).");
	}

	[TestMethod]
	public void Move_FineModeWithCtrl_UsesFineSpeed() {
		FakeMouseInputSink sink = new();
		sink.PhysicallyDownKeys.Add(VK_LCONTROL);
		AppSettings settings = new() { BaseSpeed = 400, MaxSpeed = 1200, FineSpeed = 100 };
		using KeyboardMouseEngine engine = CreateEngine(sink, settings);

		engine.PressedKeysForTest.Add(VK_LCONTROL);
		engine.PressedKeysForTest.Add(VK_D);

		for (int i = 0; i < 10; i++) {
			engine.ProcessFrame(0.05, i * 50);
		}

		Assert.AreEqual(550, sink.CursorX);
	}

	[TestMethod]
	public void Click_CtrlSpace_SendsRightClickWithoutLeftClick() {
		FakeMouseInputSink sink = new();
		sink.PhysicallyDownKeys.Add(VK_LCONTROL);
		using KeyboardMouseEngine engine = CreateEngine(sink);

		engine.PressedKeysForTest.Add(VK_LCONTROL);
		engine.PressedKeysForTest.Add(VK_SPACE);
		engine.ProcessFrame(0.01, 10);

		engine.PressedKeysForTest.Remove(VK_SPACE);
		engine.ProcessFrame(0.01, 20);

		Assert.HasCount(2, sink.SentEvents);
		Assert.AreEqual(MOUSEEVENTF_RIGHTDOWN, sink.SentEvents[0].Flags);
		Assert.AreEqual(MOUSEEVENTF_RIGHTUP, sink.SentEvents[1].Flags);
	}

	[TestMethod]
	public void Click_ShiftSpace_SendsMiddleClickWithoutLeftClick() {
		FakeMouseInputSink sink = new();
		using KeyboardMouseEngine engine = CreateEngine(sink);

		engine.PressedKeysForTest.Add(VK_LSHIFT);
		engine.PressedKeysForTest.Add(VK_SPACE);
		engine.ProcessFrame(0.01, 10);

		engine.PressedKeysForTest.Remove(VK_SPACE);
		engine.ProcessFrame(0.01, 20);

		Assert.HasCount(2, sink.SentEvents);
		Assert.AreEqual(MOUSEEVENTF_MIDDLEDOWN, sink.SentEvents[0].Flags);
		Assert.AreEqual(MOUSEEVENTF_MIDDLEUP, sink.SentEvents[1].Flags);
	}

	[TestMethod]
	public void DragLock_KeyF_HoldsLeftUntilSpaceOrDeactivate() {
		FakeMouseInputSink sink = new();
		using KeyboardMouseEngine engine = CreateEngine(sink);

		// 按 F 开启拖拽锁定
		engine.PressedKeysForTest.Add(VK_F);
		engine.ProcessFrame(0.01, 10);
		engine.PressedKeysForTest.Remove(VK_F);
		engine.ProcessFrame(0.01, 20);

		Assert.IsTrue(engine.IsDragLocked);
		Assert.IsTrue(engine.IsLeftButtonDown);
		Assert.HasCount(1, sink.SentEvents);
		Assert.AreEqual(MOUSEEVENTF_LEFTDOWN, sink.SentEvents[0].Flags);

		// 按 Space 立即解锁并释放左键
		engine.PressedKeysForTest.Add(VK_SPACE);
		engine.ProcessFrame(0.01, 30);

		Assert.IsFalse(engine.IsDragLocked);
		Assert.IsFalse(engine.IsLeftButtonDown);
		Assert.HasCount(2, sink.SentEvents);
		Assert.AreEqual(MOUSEEVENTF_LEFTUP, sink.SentEvents[1].Flags);
	}

	[TestMethod]
	public void Scroll_NormalAndNatural_InvertsWheelDelta() {
		FakeMouseInputSink sinkNormal = new();
		FakeMouseInputSink sinkNatural = new();

		using KeyboardMouseEngine normal = CreateEngine(sinkNormal, new AppSettings { NaturalScroll = false, ScrollIntervalMs = 20 });
		using KeyboardMouseEngine natural = CreateEngine(sinkNatural, new AppSettings { NaturalScroll = true, ScrollIntervalMs = 20 });

		normal.PressedKeysForTest.Add(VK_LSHIFT);
		normal.PressedKeysForTest.Add(VK_W);
		normal.ProcessFrame(0.01, 100);

		natural.PressedKeysForTest.Add(VK_LSHIFT);
		natural.PressedKeysForTest.Add(VK_W);
		natural.ProcessFrame(0.01, 100);

		Assert.AreEqual(MOUSEEVENTF_WHEEL, sinkNormal.SentEvents[0].Flags);
		Assert.AreEqual(unchecked((uint)KeyboardMouseEngine.WheelDelta), sinkNormal.SentEvents[0].Data);

		Assert.AreEqual(MOUSEEVENTF_WHEEL, sinkNatural.SentEvents[0].Flags);
		Assert.AreEqual(unchecked((uint)(-KeyboardMouseEngine.WheelDelta)), sinkNatural.SentEvents[0].Data);
	}

	[TestMethod]
	public void ReconcileStuckKeys_PreservesBlockedKeysAndCleansUnblockedStale() {
		FakeMouseInputSink sink = new();
		using KeyboardMouseEngine engine = CreateEngine(sink, new AppSettings { BlockKeyboard = true });

		engine.PressedKeysForTest.Add(VK_W);
		engine.PressedKeysForTest.Add(VK_A);
		engine.PressedKeysForTest.Add(VK_SPACE);
		engine.PressedKeysForTest.Add(VK_F);
		engine.PressedKeysForTest.Add(VK_LCONTROL); // 未被拦截，且未在 PhysicallyDownKeys 中

		engine.ReconcileStuckKeys();

		Assert.IsTrue(engine.PressedKeysForTest.Contains(VK_W));
		Assert.IsTrue(engine.PressedKeysForTest.Contains(VK_A));
		Assert.IsTrue(engine.PressedKeysForTest.Contains(VK_SPACE));
		Assert.IsTrue(engine.PressedKeysForTest.Contains(VK_F));
		Assert.IsFalse(engine.PressedKeysForTest.Contains(VK_LCONTROL));
	}

	[TestMethod]
	public void Deactivate_ReleasesHeldButtonsAndClearsPressedKeys() {
		FakeMouseInputSink sink = new();
		using KeyboardMouseEngine engine = CreateEngine(sink);

		engine.PressedKeysForTest.Add(VK_SPACE);
		engine.ProcessFrame(0.01, 10);
		Assert.IsTrue(engine.IsLeftButtonDown);

		engine.IsActive = false;

		Assert.IsFalse(engine.IsLeftButtonDown);
		Assert.IsEmpty(engine.PressedKeysForTest);
		Assert.AreEqual(MOUSEEVENTF_LEFTUP, sink.SentEvents[^1].Flags);
	}
}
