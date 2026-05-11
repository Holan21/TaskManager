using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using TaskManager.Data;
using TaskManager.Enums;
using TaskManager.Extensions;
using TaskManager.Models;
using TaskManager.Properties;
using TaskManager.Services;
using TaskManager.ViewModels;

namespace TaskManager;

public partial class MainForm : Form
{
    private readonly MainViewModel _mainViewModel = new();
    private readonly Settings _settings;

    private ProcessInfo[] _currentSnapshot = Array.Empty<ProcessInfo>();

    public MainForm()
    {
        InitializeComponent();
        _settings = Settings.Default;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        _mainViewModel.RefreshSpeed = (RefreshSpeed)_settings.RefreshSpeed;

        UpdateRefreshMenu();
        ProcessView.EnableDoubleBuffering();
        if (!BackgroundWorker.IsBusy)
            BackgroundWorker.RunWorkerAsync();

        UpdateProcessView(_mainViewModel.GetProcessInfo());
    }

    private void ProcessView_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
    {
        if (e.ItemIndex >= _currentSnapshot.Length)
        {
            e.Item = new ListViewItem("..."); 
            return;
        }

        var process = _currentSnapshot[e.ItemIndex];

        e.Item = ProcessViewAddItem(process);
    }

    private ListViewItem ProcessViewAddItem(ProcessInfo process)
    {
        var item = new ListViewItem(process.Name);

        item.Tag = process.Id;
        item.SubItems.Add(process.Id.ToString());
        item.SubItems.Add(process.Status);
        item.SubItems.Add($"{(process.MemoryBytes / 1024.0 / 1024.0):0.0}");
        return item;
    }

    private void UpdateRefreshMenu()
    {
        var parent = HighToolStripMenuItem.GetCurrentParent();
        if (parent == null) return;

        foreach (ToolStripMenuItem item in parent.Items.OfType<ToolStripMenuItem>())
            item.Checked = false;

        switch (_mainViewModel.RefreshSpeed)
        {
            case RefreshSpeed.High: HighToolStripMenuItem.Checked = true; break;
            case RefreshSpeed.Standard: StandartToolStripMenuItem.Checked = true; break;
            case RefreshSpeed.Low: LowToolStripMenuItem.Checked = true; break;
            case RefreshSpeed.Stop: StopToolStripMenuItem.Checked = true; break;
            default: StandartToolStripMenuItem.Checked = true; break;
        }
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (BackgroundWorker.IsBusy)
        {
            BackgroundWorker.CancelAsync();
            var sw = Stopwatch.StartNew();
            while (BackgroundWorker.IsBusy && sw.ElapsedMilliseconds < 2000)
                Application.DoEvents();
        }

        Settings.Default.RefreshSpeed = (int)_mainViewModel.RefreshSpeed;
        Settings.Default.Save();
    }

    private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
    {
        if (sender is not BackgroundWorker worker) return;

        while (!worker.CancellationPending)
        {
            if (_mainViewModel.RefreshSpeed == RefreshSpeed.Stop)
            {
                Thread.Sleep(250);
                continue;
            }

            UpdateProcessView(_mainViewModel.GetProcessInfo());
            Thread.Sleep((int)_mainViewModel.RefreshSpeed);
        }
        e.Cancel = true;
    }

    private void UpdateProcessView(ProcessInfo[] snapshot)
    {
        if (snapshot == null || ProcessView.IsDisposed || ProcessView.Disposing) return;

        if (ProcessView.InvokeRequired)
        {
            Invoke(new Action(() => UpdateProcessView(snapshot)));
            return;
        }

        int? selectedPid = null;
        if (ProcessView.SelectedIndices.Count > 0)
        {
            int idx = ProcessView.SelectedIndices[0];
            if (idx < _currentSnapshot.Length)
                selectedPid = _currentSnapshot[idx].Id;
        }

        int? topItemPid = null;
        if (ProcessView.TopItem != null && ProcessView.TopItem.Index < _currentSnapshot.Length)
            topItemPid = _currentSnapshot[ProcessView.TopItem.Index].Id;

        int topIndex = ProcessView.TopItem?.Index ?? 0;

        _currentSnapshot = snapshot ?? Array.Empty<ProcessInfo>();

        ProcessView.VirtualListSize = _currentSnapshot.Length;
        ProcessView.Invalidate();

        Counter.Text = _currentSnapshot.Length.ToString(CultureInfo.InvariantCulture);

    }

    private void RefreshSpeedMenuItem_Click(object sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem item || item.Tag is not RefreshSpeed speed) return;

        _mainViewModel.RefreshSpeed = speed;
        UpdateRefreshMenu();
    } 

    private void ExitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();

    private void StartToolStripMenuItem_Click(object sender, EventArgs e)
    { 
        Process.Start(new ProcessStartInfo(_settings.StartNewProcessName)
        {
            UseShellExecute = _settings.StartNewProcessShellExecute,
            Arguments = _settings.StartNewProcessArguments
        });
    }

    private void RefreshNowToolStripMenuItem_Click(object sender, EventArgs e) => UpdateProcessView(_mainViewModel.GetProcessInfo());

    private void EndTaskButton_Click(object sender, EventArgs e)
    {
        if (ProcessView.SelectedIndices.Count == 0) return;

        int selectedIndex = ProcessView.SelectedIndices[0];

        if (selectedIndex >= 0 && selectedIndex < _currentSnapshot.Length)
        {
            var processInfo = _currentSnapshot[selectedIndex];
            int pid = processInfo.Id;

            if (MessageBox.Show(
                string.Format(ResourceProvider.GetString("KillProcessText"), processInfo.Name,pid),
                ResourceProvider.GetString("KillProcessCaption"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using var proc = Process.GetProcessById(pid);
                    if (!proc.HasExited) proc.Kill();
                }
                catch
                {
                    MessageBox.Show(
                        string.Format(ResourceProvider.GetString("KillProcessErrorText"),processInfo.Name,pid),
                        ResourceProvider.GetString("KillPorcessErrorCaption"),
                        MessageBoxButtons.OK, MessageBoxIcon.Error
                        );
                }
            }
        }
    }



    private void ProcesView_SelectedIndexChanged(object sender, EventArgs e)
    {
        var view = sender as ListView;

        EndTaskButton.Enabled = view.SelectedIndices.Count > 0;
    }
}