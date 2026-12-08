
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public static class KeyboardHook
{
    private const int WH_KEYBOARD_LL = 13;

    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int WM_SYSKEYUP = 0x0105;

    private static IntPtr hookId = IntPtr.Zero;
    private static bool isLocked;

    private delegate IntPtr LowLevelKeyboardProc(
        int nCode, IntPtr wParam, IntPtr lParam);

    private static LowLevelKeyboardProc callback = HookCallback;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(
        int idHook,
        LowLevelKeyboardProc callback,
        IntPtr hMod,
        uint threadId);

    [DllImport("user32.dll")]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(
        IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetModuleHandle(string lpModuleName);

    public static void Initialize()
    {
        if (hookId != IntPtr.Zero)
            return;
        Process process = Process.GetCurrentProcess();
        hookId = SetWindowsHookEx(
            WH_KEYBOARD_LL,
            callback,
            GetModuleHandle(process.MainModule.ModuleName),
            0);
        if (hookId == IntPtr.Zero)
            throw new System.ComponentModel.Win32Exception(
                Marshal.GetLastWin32Error());
    }

    private static void RunPowerCfg(string arguments)
    {
        using (Process process = Process.Start(new ProcessStartInfo
        {
            FileName = "powercfg.exe",
            Arguments = arguments,
            CreateNoWindow = true,
            UseShellExecute = false,
            WindowStyle = ProcessWindowStyle.Hidden
        }))
        {
            process.WaitForExit();
        }
    }

    public static void DisablePowerButton()
    {
        RunPowerCfg("/setacvalueindex SCHEME_CURRENT SUB_BUTTONS PBUTTONACTION 0");
        RunPowerCfg("/setdcvalueindex SCHEME_CURRENT SUB_BUTTONS PBUTTONACTION 0");
        RunPowerCfg("/setactive SCHEME_CURRENT");
    }

    public static void EnablePowerButton()
    {
        RunPowerCfg("/setacvalueindex SCHEME_CURRENT SUB_BUTTONS PBUTTONACTION 1");
        RunPowerCfg("/setdcvalueindex SCHEME_CURRENT SUB_BUTTONS PBUTTONACTION 1");
        RunPowerCfg("/setactive SCHEME_CURRENT");
    }

    public static void SetLocked(bool locked)
    {
        isLocked = locked;
        if (isLocked)
        {
            DisablePowerButton();
        }
        else
        {
            EnablePowerButton();
        }
    }

    private static IntPtr HookCallback(
        int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && isLocked)
        {
            int message = wParam.ToInt32();

            if (message == WM_KEYDOWN ||
                message == WM_KEYUP ||
                message == WM_SYSKEYDOWN ||
                message == WM_SYSKEYUP)
            {
                return (IntPtr)1;
            }
        }
        return CallNextHookEx(
            hookId, nCode, wParam, lParam);
    }

    public static void Dispose()
    {
        if (hookId != IntPtr.Zero)
        {
            UnhookWindowsHookEx(hookId);
            hookId = IntPtr.Zero;
        }
        isLocked = false;
    }
}
