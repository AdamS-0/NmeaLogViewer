/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 03.10.2026
 * Time: 18:30
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace NmeaLogViewer
{
    partial class LogView
    {
        /// <summary>
        /// Designer variable used to keep track of non-visual components.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpBxDataSelector;
        private System.Windows.Forms.GroupBox grpBxOptions;
        private System.Windows.Forms.GroupBox grpBxCharts;
        private System.Windows.Forms.HScrollBar hScrlBrView;
        private System.Windows.Forms.NumericUpDown nudLineStop;
        private System.Windows.Forms.Label lblLogStop;
        private System.Windows.Forms.Label lblLogStart;
        private System.Windows.Forms.NumericUpDown nudLineStart;
        private System.Windows.Forms.TreeView trVwData;
        private System.Windows.Forms.Panel pCharts;
        private System.Windows.Forms.Button btnShowData;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.Button btnSyncData;
        private System.Windows.Forms.CheckBox chkBxShowMarker;
        private System.Windows.Forms.ToolStripLabel lblCursorData;
        private System.Windows.Forms.ToolStripComboBox cmbBxCursorBound;
        private System.Windows.Forms.ToolStripLabel lblCursorBound;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.CheckBox chkBxShowHist;
        private System.Windows.Forms.CheckBox chkBxPlotStats;
        private System.Windows.Forms.CheckBox chkBxPlotDiff;
        private System.Windows.Forms.ToolStripLabel lblRefreshTime;
        private System.Windows.Forms.CheckBox chkBxRequiredRefreshEverytime;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.VScrollBar vScrlBrCharts;
        private System.Windows.Forms.Panel pChartsParent;
        private System.Windows.Forms.CheckBox chkBxUseUtcInsteadOfLineId;
        private System.Windows.Forms.ToolStripLabel lblUtcFormat;
        private System.Windows.Forms.ToolStripTextBox txtBxUtcFormat;
        private System.Windows.Forms.CheckBox chkBxUtcAligned;
        
        /// <summary>
        /// Disposes resources used by the form.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing) {
                if (components != null) {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }
        
        /// <summary>
        /// This method is required for Windows Forms designer support.
        /// Do not change the method contents inside the source code editor. The Forms designer might
        /// not be able to load this method if it was changed manually.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpBxDataSelector = new System.Windows.Forms.GroupBox();
            this.trVwData = new System.Windows.Forms.TreeView();
            this.btnShowData = new System.Windows.Forms.Button();
            this.btnSyncData = new System.Windows.Forms.Button();
            this.grpBxOptions = new System.Windows.Forms.GroupBox();
            this.hScrlBrView = new System.Windows.Forms.HScrollBar();
            this.panel3 = new System.Windows.Forms.Panel();
            this.chkBxUtcAligned = new System.Windows.Forms.CheckBox();
            this.chkBxUseUtcInsteadOfLineId = new System.Windows.Forms.CheckBox();
            this.chkBxRequiredRefreshEverytime = new System.Windows.Forms.CheckBox();
            this.chkBxPlotDiff = new System.Windows.Forms.CheckBox();
            this.chkBxPlotStats = new System.Windows.Forms.CheckBox();
            this.chkBxShowHist = new System.Windows.Forms.CheckBox();
            this.chkBxShowMarker = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblLogStop = new System.Windows.Forms.Label();
            this.nudLineStop = new System.Windows.Forms.NumericUpDown();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblLogStart = new System.Windows.Forms.Label();
            this.nudLineStart = new System.Windows.Forms.NumericUpDown();
            this.grpBxCharts = new System.Windows.Forms.GroupBox();
            this.pChartsParent = new System.Windows.Forms.Panel();
            this.pCharts = new System.Windows.Forms.Panel();
            this.vScrlBrCharts = new System.Windows.Forms.VScrollBar();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.lblCursorBound = new System.Windows.Forms.ToolStripLabel();
            this.cmbBxCursorBound = new System.Windows.Forms.ToolStripComboBox();
            this.lblCursorData = new System.Windows.Forms.ToolStripLabel();
            this.lblRefreshTime = new System.Windows.Forms.ToolStripLabel();
            this.lblUtcFormat = new System.Windows.Forms.ToolStripLabel();
            this.txtBxUtcFormat = new System.Windows.Forms.ToolStripTextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.grpBxDataSelector.SuspendLayout();
            this.grpBxOptions.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLineStop)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLineStart)).BeginInit();
            this.grpBxCharts.SuspendLayout();
            this.pChartsParent.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBxDataSelector
            // 
            this.grpBxDataSelector.Controls.Add(this.trVwData);
            this.grpBxDataSelector.Controls.Add(this.btnShowData);
            this.grpBxDataSelector.Controls.Add(this.btnSyncData);
            this.grpBxDataSelector.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpBxDataSelector.Location = new System.Drawing.Point(3, 3);
            this.grpBxDataSelector.Name = "grpBxDataSelector";
            this.grpBxDataSelector.Size = new System.Drawing.Size(110, 355);
            this.grpBxDataSelector.TabIndex = 0;
            this.grpBxDataSelector.TabStop = false;
            this.grpBxDataSelector.Text = "Data Selector";
            // 
            // trVwData
            // 
            this.trVwData.CheckBoxes = true;
            this.trVwData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trVwData.Location = new System.Drawing.Point(3, 62);
            this.trVwData.Name = "trVwData";
            this.trVwData.Size = new System.Drawing.Size(104, 290);
            this.trVwData.TabIndex = 0;
            this.trVwData.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.TrVwDataAfterCheck);
            this.trVwData.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TrVwDataAfterSelect);
            // 
            // btnShowData
            // 
            this.btnShowData.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnShowData.Location = new System.Drawing.Point(3, 39);
            this.btnShowData.Name = "btnShowData";
            this.btnShowData.Size = new System.Drawing.Size(104, 23);
            this.btnShowData.TabIndex = 5;
            this.btnShowData.Text = "Show data";
            this.toolTip1.SetToolTip(this.btnShowData, "Show plots with current selection");
            this.btnShowData.UseVisualStyleBackColor = true;
            this.btnShowData.Click += new System.EventHandler(this.BtnRefreshClick);
            // 
            // btnSyncData
            // 
            this.btnSyncData.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSyncData.Location = new System.Drawing.Point(3, 16);
            this.btnSyncData.Name = "btnSyncData";
            this.btnSyncData.Size = new System.Drawing.Size(104, 23);
            this.btnSyncData.TabIndex = 6;
            this.btnSyncData.Text = "Sync data";
            this.toolTip1.SetToolTip(this.btnSyncData, "Synchronize data set with main data from window.\r\nRequired when new regexes or ne" +
        "w log file was proceeded.\r\nWill swicth to yellow, when main window reports new d" +
        "ata to show");
            this.btnSyncData.UseVisualStyleBackColor = false;
            this.btnSyncData.Click += new System.EventHandler(this.BtnSyncDataClick);
            // 
            // grpBxOptions
            // 
            this.grpBxOptions.Controls.Add(this.hScrlBrView);
            this.grpBxOptions.Controls.Add(this.panel3);
            this.grpBxOptions.Controls.Add(this.panel2);
            this.grpBxOptions.Controls.Add(this.panel1);
            this.grpBxOptions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpBxOptions.Location = new System.Drawing.Point(116, 270);
            this.grpBxOptions.Name = "grpBxOptions";
            this.grpBxOptions.Size = new System.Drawing.Size(650, 63);
            this.grpBxOptions.TabIndex = 1;
            this.grpBxOptions.TabStop = false;
            this.grpBxOptions.Text = "Options";
            // 
            // hScrlBrView
            // 
            this.hScrlBrView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hScrlBrView.Location = new System.Drawing.Point(71, 39);
            this.hScrlBrView.Name = "hScrlBrView";
            this.hScrlBrView.Size = new System.Drawing.Size(508, 21);
            this.hScrlBrView.TabIndex = 0;
            this.hScrlBrView.ValueChanged += new System.EventHandler(this.HScrlBrViewValueChanged);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.chkBxUtcAligned);
            this.panel3.Controls.Add(this.chkBxUseUtcInsteadOfLineId);
            this.panel3.Controls.Add(this.chkBxRequiredRefreshEverytime);
            this.panel3.Controls.Add(this.chkBxPlotDiff);
            this.panel3.Controls.Add(this.chkBxPlotStats);
            this.panel3.Controls.Add(this.chkBxShowHist);
            this.panel3.Controls.Add(this.chkBxShowMarker);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(71, 16);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(508, 23);
            this.panel3.TabIndex = 8;
            // 
            // chkBxUtcAligned
            // 
            this.chkBxUtcAligned.AutoSize = true;
            this.chkBxUtcAligned.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxUtcAligned.Location = new System.Drawing.Point(423, 0);
            this.chkBxUtcAligned.Name = "chkBxUtcAligned";
            this.chkBxUtcAligned.Size = new System.Drawing.Size(80, 23);
            this.chkBxUtcAligned.TabIndex = 13;
            this.chkBxUtcAligned.Text = "Utc aligned";
            this.toolTip1.SetToolTip(this.chkBxUtcAligned, "Use UTC instead of LineId on GridX");
            this.chkBxUtcAligned.UseVisualStyleBackColor = true;
            this.chkBxUtcAligned.CheckedChanged += new System.EventHandler(this.ChkBxUtcAlignedCheckedChanged);
            // 
            // chkBxUseUtcInsteadOfLineId
            // 
            this.chkBxUseUtcInsteadOfLineId.AutoSize = true;
            this.chkBxUseUtcInsteadOfLineId.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxUseUtcInsteadOfLineId.Location = new System.Drawing.Point(375, 0);
            this.chkBxUseUtcInsteadOfLineId.Name = "chkBxUseUtcInsteadOfLineId";
            this.chkBxUseUtcInsteadOfLineId.Size = new System.Drawing.Size(48, 23);
            this.chkBxUseUtcInsteadOfLineId.TabIndex = 12;
            this.chkBxUseUtcInsteadOfLineId.Text = "UTC";
            this.toolTip1.SetToolTip(this.chkBxUseUtcInsteadOfLineId, "Use UTC instead of LineId on GridX");
            this.chkBxUseUtcInsteadOfLineId.UseVisualStyleBackColor = true;
            this.chkBxUseUtcInsteadOfLineId.CheckedChanged += new System.EventHandler(this.ChkBxUseUtcInsteadOfLineIdCheckedChanged);
            // 
            // chkBxRequiredRefreshEverytime
            // 
            this.chkBxRequiredRefreshEverytime.AutoSize = true;
            this.chkBxRequiredRefreshEverytime.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxRequiredRefreshEverytime.Location = new System.Drawing.Point(267, 0);
            this.chkBxRequiredRefreshEverytime.Name = "chkBxRequiredRefreshEverytime";
            this.chkBxRequiredRefreshEverytime.Size = new System.Drawing.Size(108, 23);
            this.chkBxRequiredRefreshEverytime.TabIndex = 11;
            this.chkBxRequiredRefreshEverytime.Text = "Continous refresh";
            this.toolTip1.SetToolTip(this.chkBxRequiredRefreshEverytime, "Proceed continous full refresh.\r\nWhen checked all charts will be re-rendered each" +
        " time when cursor was moved.\r\nMay required more time to render each chart");
            this.chkBxRequiredRefreshEverytime.UseVisualStyleBackColor = true;
            // 
            // chkBxPlotDiff
            // 
            this.chkBxPlotDiff.AutoSize = true;
            this.chkBxPlotDiff.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxPlotDiff.Location = new System.Drawing.Point(205, 0);
            this.chkBxPlotDiff.Name = "chkBxPlotDiff";
            this.chkBxPlotDiff.Size = new System.Drawing.Size(62, 23);
            this.chkBxPlotDiff.TabIndex = 10;
            this.chkBxPlotDiff.Text = "Diff [i-1]";
            this.toolTip1.SetToolTip(this.chkBxPlotDiff, "Show chart of difference in value between i\'th and i-1\'th sample for each chart");
            this.chkBxPlotDiff.UseVisualStyleBackColor = true;
            this.chkBxPlotDiff.CheckedChanged += new System.EventHandler(this.ChkBxPlotDiffCheckedChanged);
            // 
            // chkBxPlotStats
            // 
            this.chkBxPlotStats.AutoSize = true;
            this.chkBxPlotStats.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxPlotStats.Location = new System.Drawing.Point(137, 0);
            this.chkBxPlotStats.Name = "chkBxPlotStats";
            this.chkBxPlotStats.Size = new System.Drawing.Size(68, 23);
            this.chkBxPlotStats.TabIndex = 9;
            this.chkBxPlotStats.Text = "Statistics";
            this.toolTip1.SetToolTip(this.chkBxPlotStats, "Show basic statistics for each chart");
            this.chkBxPlotStats.UseVisualStyleBackColor = true;
            this.chkBxPlotStats.CheckedChanged += new System.EventHandler(this.ChkBxPlotStatsCheckedChanged);
            // 
            // chkBxShowHist
            // 
            this.chkBxShowHist.AutoSize = true;
            this.chkBxShowHist.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxShowHist.Location = new System.Drawing.Point(64, 0);
            this.chkBxShowHist.Name = "chkBxShowHist";
            this.chkBxShowHist.Size = new System.Drawing.Size(73, 23);
            this.chkBxShowHist.TabIndex = 8;
            this.chkBxShowHist.Text = "Histogram";
            this.toolTip1.SetToolTip(this.chkBxShowHist, "Show autogenerated histogram for each chart");
            this.chkBxShowHist.UseVisualStyleBackColor = true;
            this.chkBxShowHist.CheckedChanged += new System.EventHandler(this.ChkBxShowHistCheckedChanged);
            // 
            // chkBxShowMarker
            // 
            this.chkBxShowMarker.AutoSize = true;
            this.chkBxShowMarker.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxShowMarker.Location = new System.Drawing.Point(0, 0);
            this.chkBxShowMarker.Name = "chkBxShowMarker";
            this.chkBxShowMarker.Size = new System.Drawing.Size(64, 23);
            this.chkBxShowMarker.TabIndex = 7;
            this.chkBxShowMarker.Text = "Markers";
            this.toolTip1.SetToolTip(this.chkBxShowMarker, "Show/hide markers for each chart");
            this.chkBxShowMarker.UseVisualStyleBackColor = true;
            this.chkBxShowMarker.CheckedChanged += new System.EventHandler(this.ChkBxShowMarkerCheckedChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblLogStop);
            this.panel2.Controls.Add(this.nudLineStop);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(579, 16);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(68, 44);
            this.panel2.TabIndex = 7;
            // 
            // lblLogStop
            // 
            this.lblLogStop.Location = new System.Drawing.Point(0, 0);
            this.lblLogStop.Name = "lblLogStop";
            this.lblLogStop.Size = new System.Drawing.Size(65, 23);
            this.lblLogStop.TabIndex = 3;
            this.lblLogStop.Text = "Stop line:";
            this.lblLogStop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudLineStop
            // 
            this.nudLineStop.Enabled = false;
            this.nudLineStop.Location = new System.Drawing.Point(0, 23);
            this.nudLineStop.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.nudLineStop.Name = "nudLineStop";
            this.nudLineStop.Size = new System.Drawing.Size(65, 20);
            this.nudLineStop.TabIndex = 4;
            this.nudLineStop.Value = new decimal(new int[] {
            1234567,
            0,
            0,
            0});
            this.nudLineStop.ValueChanged += new System.EventHandler(this.NudLineStopValueChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblLogStart);
            this.panel1.Controls.Add(this.nudLineStart);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(3, 16);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(68, 44);
            this.panel1.TabIndex = 6;
            // 
            // lblLogStart
            // 
            this.lblLogStart.Location = new System.Drawing.Point(0, 0);
            this.lblLogStart.Name = "lblLogStart";
            this.lblLogStart.Size = new System.Drawing.Size(65, 23);
            this.lblLogStart.TabIndex = 2;
            this.lblLogStart.Text = "Start line:";
            this.lblLogStart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudLineStart
            // 
            this.nudLineStart.Enabled = false;
            this.nudLineStart.Location = new System.Drawing.Point(0, 23);
            this.nudLineStart.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.nudLineStart.Name = "nudLineStart";
            this.nudLineStart.Size = new System.Drawing.Size(65, 20);
            this.nudLineStart.TabIndex = 1;
            this.nudLineStart.Value = new decimal(new int[] {
            1234567,
            0,
            0,
            0});
            this.nudLineStart.ValueChanged += new System.EventHandler(this.NudLineStartValueChanged);
            // 
            // grpBxCharts
            // 
            this.grpBxCharts.Controls.Add(this.pChartsParent);
            this.grpBxCharts.Controls.Add(this.vScrlBrCharts);
            this.grpBxCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBxCharts.Location = new System.Drawing.Point(116, 3);
            this.grpBxCharts.Name = "grpBxCharts";
            this.grpBxCharts.Size = new System.Drawing.Size(650, 267);
            this.grpBxCharts.TabIndex = 2;
            this.grpBxCharts.TabStop = false;
            this.grpBxCharts.Text = "Chart";
            // 
            // pChartsParent
            // 
            this.pChartsParent.Controls.Add(this.pCharts);
            this.pChartsParent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pChartsParent.Location = new System.Drawing.Point(3, 16);
            this.pChartsParent.Name = "pChartsParent";
            this.pChartsParent.Size = new System.Drawing.Size(627, 248);
            this.pChartsParent.TabIndex = 2;
            this.pChartsParent.Resize += new System.EventHandler(this.PChartsParentResize);
            // 
            // pCharts
            // 
            this.pCharts.Location = new System.Drawing.Point(20, 14);
            this.pCharts.Name = "pCharts";
            this.pCharts.Size = new System.Drawing.Size(215, 153);
            this.pCharts.TabIndex = 0;
            this.pCharts.SizeChanged += new System.EventHandler(this.PChartsSizeChanged);
            // 
            // vScrlBrCharts
            // 
            this.vScrlBrCharts.Dock = System.Windows.Forms.DockStyle.Right;
            this.vScrlBrCharts.Location = new System.Drawing.Point(630, 16);
            this.vScrlBrCharts.Name = "vScrlBrCharts";
            this.vScrlBrCharts.Size = new System.Drawing.Size(17, 248);
            this.vScrlBrCharts.TabIndex = 1;
            this.vScrlBrCharts.ValueChanged += new System.EventHandler(this.VScrlBrChartsValueChanged);
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(113, 3);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 355);
            this.splitter1.TabIndex = 3;
            this.splitter1.TabStop = false;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCursorBound,
            this.cmbBxCursorBound,
            this.lblCursorData,
            this.lblRefreshTime,
            this.lblUtcFormat,
            this.txtBxUtcFormat});
            this.toolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.toolStrip1.Location = new System.Drawing.Point(116, 333);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(650, 25);
            this.toolStrip1.TabIndex = 11;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // lblCursorBound
            // 
            this.lblCursorBound.Name = "lblCursorBound";
            this.lblCursorBound.Size = new System.Drawing.Size(95, 22);
            this.lblCursorBound.Text = "Bound cursor to:";
            // 
            // cmbBxCursorBound
            // 
            this.cmbBxCursorBound.Name = "cmbBxCursorBound";
            this.cmbBxCursorBound.Size = new System.Drawing.Size(121, 25);
            this.cmbBxCursorBound.ToolTipText = "Bounding settings";
            // 
            // lblCursorData
            // 
            this.lblCursorData.Name = "lblCursorData";
            this.lblCursorData.Size = new System.Drawing.Size(74, 22);
            this.lblCursorData.Text = "Cursor : {0;0}";
            this.lblCursorData.ToolTipText = "Cursor position of pointed chart.\r\nAccording to the bounding settings, can shows " +
    "raw data value or pointed values on charts";
            // 
            // lblRefreshTime
            // 
            this.lblRefreshTime.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.lblRefreshTime.Name = "lblRefreshTime";
            this.lblRefreshTime.Size = new System.Drawing.Size(64, 22);
            this.lblRefreshTime.Text = "0:00:00.160";
            this.lblRefreshTime.ToolTipText = "Rendering time of last char sets, format \"HH:MM:ss.fff\"";
            // 
            // lblUtcFormat
            // 
            this.lblUtcFormat.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.lblUtcFormat.Enabled = false;
            this.lblUtcFormat.Name = "lblUtcFormat";
            this.lblUtcFormat.Size = new System.Drawing.Size(67, 22);
            this.lblUtcFormat.Text = "Utc format:";
            // 
            // txtBxUtcFormat
            // 
            this.txtBxUtcFormat.Enabled = false;
            this.txtBxUtcFormat.Name = "txtBxUtcFormat";
            this.txtBxUtcFormat.Size = new System.Drawing.Size(100, 25);
            this.txtBxUtcFormat.Text = "HH:mm:ss.fff";
            this.txtBxUtcFormat.ToolTipText = "Utc format:\r\ndefault: HH:mm:ss.fff -> 12:34:56.789\r\nyyyy.MM.dd HH:mm:ss.fff";
            // 
            // LogView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(769, 361);
            this.Controls.Add(this.grpBxCharts);
            this.Controls.Add(this.grpBxOptions);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.grpBxDataSelector);
            this.Icon = global::NmeaLogViewer.Resource1.icon1;
            this.Name = "LogView";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.Text = "LogView";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LogViewFormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.LogViewFormClosed);
            this.grpBxDataSelector.ResumeLayout(false);
            this.grpBxOptions.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudLineStop)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudLineStart)).EndInit();
            this.grpBxCharts.ResumeLayout(false);
            this.pChartsParent.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
