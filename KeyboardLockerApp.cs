
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

public class KeyboardLockerApp : ApplicationContext
{
    private NotifyIcon trayIcon;
    private bool isLocked = false;
    private Icon lockedIcon;
    private Icon unlockedIcon;

    public KeyboardLockerApp()
    {
        KeyboardHook.Initialize();
        lockedIcon = LoadEmbeddedIcon("lock_green.ico");
        unlockedIcon = LoadEmbeddedIcon("lock_grey.ico");

        var menu = new ContextMenuStrip();
        menu.Items.Add("Toggle keyboard lock", null,
            (s, e) => SetLock(!isLocked));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (s, e) => Exit());

        trayIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Keyboard Locker - UNLOCKED",
            ContextMenuStrip = menu,
            Visible = true
        };

        trayIcon.MouseClick += (s, e) =>
        {
            if (e.Button == MouseButtons.Left)
                SetLock(!isLocked);
        };
        UpdateIcon();
    }

    private Icon LoadEmbeddedIcon(string resourceName)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        using (Stream stream = assembly.GetManifestResourceStream(
            "KeyboardLocker." + resourceName))
        {
            if (stream == null)
            {
                return SystemIcons.Application;
            }
            return new Icon(stream);
        }
    }

    private void SetLock(bool locked)
    {
        isLocked = locked;
        KeyboardHook.SetLocked(isLocked);
        UpdateIcon();
    }

    private void UpdateIcon()
    {
        trayIcon.Icon = isLocked ? lockedIcon : unlockedIcon;
        trayIcon.Text = isLocked
            ? "Keyboard Locker - LOCKED"
            : "Keyboard Locker - UNLOCKED";
    }

    private void Exit()
    {
        KeyboardHook.Dispose();
        trayIcon.Visible = false;
        trayIcon.Dispose();
        ExitThread();
    }
}
