using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using TaskManager.Data;
using TaskManager.Enums;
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
        EnableDoubleBuffering(ProcesView);
        _settings = Settings.Default;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        _mainViewModel.RefreshSpeed = (RefreshSpeed)_settings.RefreshSpeed;
        UpdateRefreshMenu();
        if (!BackgroundWorker.IsBusy)
            BackgroundWorker.RunWorkerAsync();

        UpdateProcessView(_mainViewModel.GetProcessInfo());
    }

    private void ProcesView_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
    {
        if (e.ItemIndex >= _currentSnapshot.Length)
        {
            e.Item = new ListViewItem("..."); 
            return;
        }

        var p = _currentSnapshot[e.ItemIndex];

        var item = new ListViewItem(p.Name);
        
        item.Tag = p.Id;
        item.SubItems.Add(p.Id.ToString());
        item.SubItems.Add(p.Status);
        item.SubItems.Add($"{(p.MemoryBytes / 1024.0 / 1024.0):0.0}");

        e.Item = item;
    }

    private void ProcesView_SearchForVirtualItem(object sender, SearchForVirtualItemEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.Text))
        {
            e.Index = -1;
            return;
        }

        int index = Array.FindIndex(_currentSnapshot, p =>
            p.Name.IndexOf(e.Text, StringComparison.OrdinalIgnoreCase) >= 0);

        e.Index = index;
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
        if (snapshot == null || ProcesView.IsDisposed || ProcesView.Disposing) return;

        if (ProcesView.InvokeRequired)
        {
            Invoke(new Action(() => UpdateProcessView(snapshot)));
            return;
        }

        int? selectedPid = null;
        if (ProcesView.SelectedIndices.Count > 0)
        {
            int idx = ProcesView.SelectedIndices[0];
            if (idx < _currentSnapshot.Length)
                selectedPid = _currentSnapshot[idx].Id;
        }

        int? topItemPid = null;
        if (ProcesView.TopItem != null && ProcesView.TopItem.Index < _currentSnapshot.Length)
            topItemPid = _currentSnapshot[ProcesView.TopItem.Index].Id;

        int topIndex = ProcesView.TopItem?.Index ?? 0;

        _currentSnapshot = snapshot ?? Array.Empty<ProcessInfo>();

        ProcesView.VirtualListSize = _currentSnapshot.Length;
        ProcesView.Invalidate();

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
        if (ProcesView.SelectedIndices.Count == 0) return;

        int selectedIndex = ProcesView.SelectedIndices[0];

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

    private static void EnableDoubleBuffering(Control control)
    {
        try
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            prop?.SetValue(control, true);
        }
        catch { }
    }

    private void ProcesView_SelectedIndexChanged(object sender, EventArgs e)
    {
        var view = sender as ListView;

        EndTaskButton.Enabled = view.SelectedIndices.Count > 0;
    }
}