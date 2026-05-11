using TaskManager.Enums;
using TaskManager.Properties;
using TaskManager.ViewModels;

namespace TaskManager
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            MainViewModelBindingSource = new BindingSource(components);
            BackgroundWorker = new System.ComponentModel.BackgroundWorker();
            Counter = new Label();
            MainMenuStrip = new MenuStrip();
            FileToolStripMenuItem = new ToolStripMenuItem();
            StartToolStripMenuItem = new ToolStripMenuItem();
            ExitToolStripMenuItem = new ToolStripMenuItem();
            ShowToolStripMenuItem = new ToolStripMenuItem();
            RefreshNowToolStripMenuItem = new ToolStripMenuItem();
            RefreshSpeedToolStripMenuItem = new ToolStripMenuItem();
            HighToolStripMenuItem = new ToolStripMenuItem();
            StandartToolStripMenuItem = new ToolStripMenuItem();
            LowToolStripMenuItem = new ToolStripMenuItem();
            StopToolStripMenuItem = new ToolStripMenuItem();
            ProcessPanel = new Panel();
            ProcesView = new ListView();
            NameHeader = new ColumnHeader();
            PIBHeader = new ColumnHeader();
            StatusHeader = new ColumnHeader();
            MemoryHeader = new ColumnHeader();
            BottonPanel = new Panel();
            EndTaskButton = new Button();
            ((System.ComponentModel.ISupportInitialize)MainViewModelBindingSource).BeginInit();
            MainMenuStrip.SuspendLayout();
            ProcessPanel.SuspendLayout();
            BottonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // BackgroundWorker
            // 
            BackgroundWorker.WorkerSupportsCancellation = true;
            BackgroundWorker.DoWork += BackgroundWorker_DoWork;
            // 
            // Counter
            // 
            resources.ApplyResources(Counter, "Counter");
            Counter.Name = "Counter";
            // 
            // MainMenuStrip
            // 
            MainMenuStrip.Items.AddRange(new ToolStripItem[] { FileToolStripMenuItem, ShowToolStripMenuItem });
            MainMenuStrip.LayoutStyle = ToolStripLayoutStyle.Flow;
            resources.ApplyResources(MainMenuStrip, "MainMenuStrip");
            MainMenuStrip.Name = "MainMenuStrip";
            MainMenuStrip.Stretch = false;
            // 
            // FileToolStripMenuItem
            // 
            FileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { StartToolStripMenuItem, ExitToolStripMenuItem });
            FileToolStripMenuItem.Name = "FileToolStripMenuItem";
            resources.ApplyResources(FileToolStripMenuItem, "FileToolStripMenuItem");
            // 
            // StartToolStripMenuItem
            // 
            StartToolStripMenuItem.Name = "StartToolStripMenuItem";
            resources.ApplyResources(StartToolStripMenuItem, "StartToolStripMenuItem");
            StartToolStripMenuItem.Click += StartToolStripMenuItem_Click;
            // 
            // ExitToolStripMenuItem
            // 
            ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
            resources.ApplyResources(ExitToolStripMenuItem, "ExitToolStripMenuItem");
            ExitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;
            // 
            // ShowToolStripMenuItem
            // 
            ShowToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { RefreshNowToolStripMenuItem, RefreshSpeedToolStripMenuItem });
            ShowToolStripMenuItem.Name = "ShowToolStripMenuItem";
            resources.ApplyResources(ShowToolStripMenuItem, "ShowToolStripMenuItem");
            // 
            // RefreshNowToolStripMenuItem
            // 
            RefreshNowToolStripMenuItem.Name = "RefreshNowToolStripMenuItem";
            resources.ApplyResources(RefreshNowToolStripMenuItem, "RefreshNowToolStripMenuItem");
            RefreshNowToolStripMenuItem.Click += RefreshNowToolStripMenuItem_Click;
            // 
            // RefreshSpeedToolStripMenuItem
            // 
            RefreshSpeedToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { HighToolStripMenuItem, StandartToolStripMenuItem, LowToolStripMenuItem, StopToolStripMenuItem });
            RefreshSpeedToolStripMenuItem.Name = "RefreshSpeedToolStripMenuItem";
            resources.ApplyResources(RefreshSpeedToolStripMenuItem, "RefreshSpeedToolStripMenuItem");
            // 
            // HighToolStripMenuItem
            // 
            HighToolStripMenuItem.CheckOnClick = true;
            HighToolStripMenuItem.Name = "HighToolStripMenuItem";
            resources.ApplyResources(HighToolStripMenuItem, "HighToolStripMenuItem");
            HighToolStripMenuItem.Tag = RefreshSpeed.High;
            HighToolStripMenuItem.Click += RefreshSpeedMenuItem_Click;
            // 
            // StandartToolStripMenuItem
            // 
            StandartToolStripMenuItem.CheckOnClick = true;
            StandartToolStripMenuItem.Name = "StandartToolStripMenuItem";
            resources.ApplyResources(StandartToolStripMenuItem, "StandartToolStripMenuItem");
            StandartToolStripMenuItem.Tag = RefreshSpeed.Standard;
            StandartToolStripMenuItem.Click += RefreshSpeedMenuItem_Click;
            // 
            // LowToolStripMenuItem
            // 
            LowToolStripMenuItem.CheckOnClick = true;
            LowToolStripMenuItem.Name = "LowToolStripMenuItem";
            resources.ApplyResources(LowToolStripMenuItem, "LowToolStripMenuItem");
            LowToolStripMenuItem.Tag = RefreshSpeed.Low;
            LowToolStripMenuItem.Click += RefreshSpeedMenuItem_Click;
            // 
            // StopToolStripMenuItem
            // 
            StopToolStripMenuItem.CheckOnClick = true;
            StopToolStripMenuItem.Name = "StopToolStripMenuItem";
            resources.ApplyResources(StopToolStripMenuItem, "StopToolStripMenuItem");
            StopToolStripMenuItem.Tag = RefreshSpeed.Stop;
            StopToolStripMenuItem.Click += RefreshSpeedMenuItem_Click;
            // 
            // ProcessPanel
            // 
            ProcessPanel.Controls.Add(ProcesView);
            resources.ApplyResources(ProcessPanel, "ProcessPanel");
            ProcessPanel.Name = "ProcessPanel";
            // 
            // ProcesView
            // 
            ProcesView.AllowColumnReorder = true;
            ProcesView.Columns.AddRange(new ColumnHeader[] { NameHeader, PIBHeader, StatusHeader, MemoryHeader });
            resources.ApplyResources(ProcesView, "ProcesView");
            ProcesView.FullRowSelect = true;
            ProcesView.GridLines = true;
            ProcesView.HideSelection = true;
            ProcesView.MultiSelect = false;
            ProcesView.Name = "ProcesView";
            ProcesView.TabStop = false;
            ProcesView.UseCompatibleStateImageBehavior = false;
            ProcesView.View = View.Details;
            ProcesView.VirtualMode = true;
            ProcesView.RetrieveVirtualItem += ProcesView_RetrieveVirtualItem;
            ProcesView.SearchForVirtualItem += ProcesView_SearchForVirtualItem;
            ProcesView.SelectedIndexChanged += ProcesView_SelectedIndexChanged;
            // 
            // NameHeader
            // 
            resources.ApplyResources(NameHeader, "NameHeader");
            // 
            // PIBHeader
            // 
            resources.ApplyResources(PIBHeader, "PIBHeader");
            // 
            // StatusHeader
            // 
            resources.ApplyResources(StatusHeader, "StatusHeader");
            // 
            // MemoryHeader
            // 
            resources.ApplyResources(MemoryHeader, "MemoryHeader");
            // 
            // BottonPanel
            // 
            BottonPanel.Controls.Add(EndTaskButton);
            BottonPanel.Controls.Add(Counter);
            resources.ApplyResources(BottonPanel, "BottonPanel");
            BottonPanel.Name = "BottonPanel";
            // 
            // EndTaskButton
            // 
            resources.ApplyResources(EndTaskButton, "EndTaskButton");
            EndTaskButton.Name = "EndTaskButton";
            EndTaskButton.UseVisualStyleBackColor = true;
            EndTaskButton.Click += EndTaskButton_Click;
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ProcessPanel);
            Controls.Add(BottonPanel);
            Controls.Add(MainMenuStrip);
            Name = "MainForm";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)MainViewModelBindingSource).EndInit();
            MainMenuStrip.ResumeLayout(false);
            MainMenuStrip.PerformLayout();
            ProcessPanel.ResumeLayout(false);
            BottonPanel.ResumeLayout(false);
            BottonPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion
        private BindingSource MainViewModelBindingSource;
        private System.ComponentModel.BackgroundWorker BackgroundWorker;
        private Label Counter;
        private MenuStrip MainMenuStrip;
        private ToolStripMenuItem FileToolStripMenuItem;
        private ToolStripMenuItem ShowToolStripMenuItem;
        private ToolStripMenuItem StartToolStripMenuItem;
        private ToolStripMenuItem ExitToolStripMenuItem;
        private ToolStripMenuItem RefreshNowToolStripMenuItem;
        private ToolStripMenuItem RefreshSpeedToolStripMenuItem;
        private ToolStripMenuItem HighToolStripMenuItem;
        private ToolStripMenuItem StandartToolStripMenuItem;
        private ToolStripMenuItem LowToolStripMenuItem;
        private ToolStripMenuItem StopToolStripMenuItem;
        private Panel ProcessPanel;
        private Panel BottonPanel;
        private Button EndTaskButton;
        private ListView ProcesView;
        private ColumnHeader NameHeader;
        private ColumnHeader PIBHeader;
        private ColumnHeader StatusHeader;
        private ColumnHeader MemoryHeader;
    }
}
