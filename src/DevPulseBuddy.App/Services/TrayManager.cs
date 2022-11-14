using System;
using System.Windows;
using System.Windows.Forms;
using DevPulseBuddy.App.Views;
using DevPulseBuddy.App.Views.MeetingMode;
using DevPulseBuddy.App.Settings;
using DevPulseBuddy.App.Views.Standup;
using DevPulseBuddy.Core.Services;
using Application = System.Windows.Application;

namespace DevPulseBuddy.App.Services;

public class TrayManager : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly OverlayWindow _overlay;
    private readonly TimerService _timerService;

    public TrayManager(OverlayWindow overlay, TimerService timerService)
    {
        _overlay = overlay;
        _timerService = timerService;

        _notifyIcon = new NotifyIcon
        {
            Text = "DevPulse Buddy",
            Icon = System.Drawing.SystemIcons.Application,
            Visible = true,
            ContextMenuStrip = BuildContextMenu()
        };

        _notifyIcon.DoubleClick += (_, _) => ShowOverlay();
    }

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Open overlay", null, (_, _) => ShowOverlay());
        menu.Items.Add("Hide overlay", null, (_, _) => _overlay.Hide());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Projects...", null, (_, _) => OpenProjects());
        menu.Items.Add("Tasks...", null, (_, _) => OpenTasks());
        menu.Items.Add("Meeting mode...", null, (_, _) => OpenMeetingMode());
        menu.Items.Add("Add blocker...", null, (_, _) => OpenBlockerAdd());
        menu.Items.Add("View blockers...", null, (_, _) => OpenBlockerList());
        menu.Items.Add("Search notes...", null, (_, _) => new NoteSearchView().Show());
        menu.Items.Add("Generate standup...", null, (_, _) => new StandupView().Show());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Settings...", null, (_, _) => new SettingsView().ShowDialog());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => Application.Current.Shutdown());
        return menu;
    }

    private void ShowOverlay()
    {
        _overlay.Show();
        _overlay.WindowState = WindowState.Normal;
        _overlay.Activate();
    }

    private static void OpenProjects()
    {
        new ProjectsView().Show();
    }

    private static void OpenTasks()
    {
        new TasksView().Show();
    }

    private void OpenMeetingMode()
    {
        new MeetingModeWindow(_timerService).Show();
    }

    private void OpenBlockerAdd()
    {
        new BlockerAddView(_timerService).ShowDialog();
    }

    private static void OpenBlockerList()
    {
        new BlockerListView().Show();
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }
}
