using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace DevPulseBuddy.App.Services;

public class HotkeyManager : IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private const int HotkeyId = 9001;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private readonly IntPtr _hwnd;
    private readonly HwndSource _source;
    private Action? _onTriggered;

    public static HotkeyManager Attach(Window window, Action onTriggered)
    {
        var helper = new WindowInteropHelper(window);
        helper.EnsureHandle();
        return new HotkeyManager(helper.Handle, window, onTriggered);
    }

    private HotkeyManager(IntPtr hwnd, Window window, Action onTriggered)
    {
        _hwnd = hwnd;
        _onTriggered = onTriggered;
        _source = HwndSource.FromHwnd(hwnd)!;
        _source.AddHook(WndProc);

        // Ctrl+Shift+Space
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_SHIFT = 0x0004;
        const uint VK_SPACE = 0x20;

        RegisterHotKey(_hwnd, HotkeyId, MOD_CONTROL | MOD_SHIFT, VK_SPACE);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY && wParam.ToInt32() == HotkeyId)
        {
            _onTriggered?.Invoke();
            handled = true;
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        UnregisterHotKey(_hwnd, HotkeyId);
        _source.RemoveHook(WndProc);
        _onTriggered = null;
    }
}
