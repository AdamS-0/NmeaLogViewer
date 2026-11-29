/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 03.10.2026
 * Time: 08:50
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace NmeaLogViewer
{
    partial class MainForm
    {
        /// <summary>
        /// Designer variable used to keep track of non-visual components.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpBxInput;
        private System.Windows.Forms.GroupBox grpBxStats;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtBxLogFilename;
        private System.Windows.Forms.Label lblLogfile;
        private System.Windows.Forms.Button btnLoadlog;
        private System.Windows.Forms.GroupBox grpBxRgxs;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.GroupBox grpBxDataSelector;
        private System.Windows.Forms.TreeView trVwData;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Splitter splitter2;
        private System.Windows.Forms.RichTextBox rtbRegexes;
        private System.Windows.Forms.Button btnParseLog;
        private System.Windows.Forms.ToolStripProgressBar prgBr1;
        private System.Windows.Forms.RichTextBox rtbStatus;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.CheckBox chkBxSkipNmeaCheck;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripDropDownButton tlExport;
        private System.Windows.Forms.ToolStripDropDownButton tlView;
        private System.Windows.Forms.ToolStripMenuItem tlNewView;
        private System.Windows.Forms.ToolStripMenuItem tlExportNmeaLog;
        private System.Windows.Forms.ToolStripMenuItem tlExportAsCsv;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripStatusLabel tlLblStatus;
        private System.Windows.Forms.ToolStripStatusLabel tlStatusFiller;
        private System.Windows.Forms.CheckBox chkBxMultipleChecksWhenFound;
        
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.grpBxInput = new System.Windows.Forms.GroupBox();
            this.chkBxMultipleChecksWhenFound = new System.Windows.Forms.CheckBox();
            this.btnParseLog = new System.Windows.Forms.Button();
            this.btnLoadlog = new System.Windows.Forms.Button();
            this.chkBxSkipNmeaCheck = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtBxLogFilename = new System.Windows.Forms.TextBox();
            this.lblLogfile = new System.Windows.Forms.Label();
            this.grpBxStats = new System.Windows.Forms.GroupBox();
            this.rtbStatus = new System.Windows.Forms.RichTextBox();
            this.grpBxRgxs = new System.Windows.Forms.GroupBox();
            this.rtbRegexes = new System.Windows.Forms.RichTextBox();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.grpBxDataSelector = new System.Windows.Forms.GroupBox();
            this.trVwData = new System.Windows.Forms.TreeView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tlExport = new System.Windows.Forms.ToolStripDropDownButton();
            this.tlExportNmeaLog = new System.Windows.Forms.ToolStripMenuItem();
            this.tlExportAsCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.tlView = new System.Windows.Forms.ToolStripDropDownButton();
            this.tlNewView = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tlLblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tlStatusFiller = new System.Windows.Forms.ToolStripStatusLabel();
            this.prgBr1 = new System.Windows.Forms.ToolStripProgressBar();
            this.grpBxInput.SuspendLayout();
            this.panel1.SuspendLayout();
            this.grpBxStats.SuspendLayout();
            this.grpBxRgxs.SuspendLayout();
            this.grpBxDataSelector.SuspendLayout();
            this.panel2.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBxInput
            // 
            this.grpBxInput.Controls.Add(this.chkBxMultipleChecksWhenFound);
            this.grpBxInput.Controls.Add(this.btnParseLog);
            this.grpBxInput.Controls.Add(this.btnLoadlog);
            this.grpBxInput.Controls.Add(this.chkBxSkipNmeaCheck);
            this.grpBxInput.Controls.Add(this.panel1);
            this.grpBxInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBxInput.Location = new System.Drawing.Point(3, 28);
            this.grpBxInput.Name = "grpBxInput";
            this.grpBxInput.Size = new System.Drawing.Size(378, 69);
            this.grpBxInput.TabIndex = 0;
            this.grpBxInput.TabStop = false;
            this.grpBxInput.Text = "Log";
            // 
            // chkBxMultipleChecksWhenFound
            // 
            this.chkBxMultipleChecksWhenFound.AutoSize = true;
            this.chkBxMultipleChecksWhenFound.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxMultipleChecksWhenFound.Location = new System.Drawing.Point(236, 41);
            this.chkBxMultipleChecksWhenFound.Name = "chkBxMultipleChecksWhenFound";
            this.chkBxMultipleChecksWhenFound.Size = new System.Drawing.Size(100, 25);
            this.chkBxMultipleChecksWhenFound.TabIndex = 5;
            this.chkBxMultipleChecksWhenFound.Text = "Multiple checks";
            this.toolTip1.SetToolTip(this.chkBxMultipleChecksWhenFound, "Try other regexes when NMEA was recognized");
            this.chkBxMultipleChecksWhenFound.UseVisualStyleBackColor = true;
            // 
            // btnParseLog
            // 
            this.btnParseLog.AutoSize = true;
            this.btnParseLog.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnParseLog.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnParseLog.Enabled = false;
            this.btnParseLog.Location = new System.Drawing.Point(175, 41);
            this.btnParseLog.Name = "btnParseLog";
            this.btnParseLog.Size = new System.Drawing.Size(61, 25);
            this.btnParseLog.TabIndex = 3;
            this.btnParseLog.Text = "Parse log";
            this.toolTip1.SetToolTip(this.btnParseLog, "Process previously Loaded log file.\r\nWill use list of regexes");
            this.btnParseLog.UseVisualStyleBackColor = true;
            this.btnParseLog.Click += new System.EventHandler(this.BtnParseLogClick);
            // 
            // btnLoadlog
            // 
            this.btnLoadlog.AutoSize = true;
            this.btnLoadlog.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLoadlog.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnLoadlog.Location = new System.Drawing.Point(117, 41);
            this.btnLoadlog.Name = "btnLoadlog";
            this.btnLoadlog.Size = new System.Drawing.Size(58, 25);
            this.btnLoadlog.TabIndex = 1;
            this.btnLoadlog.Text = "Load log";
            this.toolTip1.SetToolTip(this.btnLoadlog, "Load log file and get only correct NMEA messages. Just a first step");
            this.btnLoadlog.UseVisualStyleBackColor = true;
            this.btnLoadlog.Click += new System.EventHandler(this.BtnLoadlogClick);
            // 
            // chkBxSkipNmeaCheck
            // 
            this.chkBxSkipNmeaCheck.AutoSize = true;
            this.chkBxSkipNmeaCheck.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkBxSkipNmeaCheck.Location = new System.Drawing.Point(3, 41);
            this.chkBxSkipNmeaCheck.Name = "chkBxSkipNmeaCheck";
            this.chkBxSkipNmeaCheck.Size = new System.Drawing.Size(114, 25);
            this.chkBxSkipNmeaCheck.TabIndex = 4;
            this.chkBxSkipNmeaCheck.Text = "Skip NMEA check";
            this.chkBxSkipNmeaCheck.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtBxLogFilename);
            this.panel1.Controls.Add(this.lblLogfile);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 16);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(3);
            this.panel1.Size = new System.Drawing.Size(372, 25);
            this.panel1.TabIndex = 0;
            // 
            // txtBxLogFilename
            // 
            this.txtBxLogFilename.AllowDrop = true;
            this.txtBxLogFilename.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBxLogFilename.Location = new System.Drawing.Point(47, 3);
            this.txtBxLogFilename.Name = "txtBxLogFilename";
            this.txtBxLogFilename.Size = new System.Drawing.Size(322, 20);
            this.txtBxLogFilename.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtBxLogFilename, "Path to a log file; drag&drop enabled");
            this.txtBxLogFilename.DragDrop += new System.Windows.Forms.DragEventHandler(this.TxtBxLogFilenameDragDrop);
            this.txtBxLogFilename.DragEnter += new System.Windows.Forms.DragEventHandler(this.TxtBxLogFilenameDragEnter);
            // 
            // lblLogfile
            // 
            this.lblLogfile.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblLogfile.Location = new System.Drawing.Point(3, 3);
            this.lblLogfile.Name = "lblLogfile";
            this.lblLogfile.Size = new System.Drawing.Size(44, 19);
            this.lblLogfile.TabIndex = 0;
            this.lblLogfile.Text = "Log file:";
            this.lblLogfile.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpBxStats
            // 
            this.grpBxStats.Controls.Add(this.rtbStatus);
            this.grpBxStats.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpBxStats.Location = new System.Drawing.Point(3, 278);
            this.grpBxStats.Name = "grpBxStats";
            this.grpBxStats.Size = new System.Drawing.Size(378, 126);
            this.grpBxStats.TabIndex = 1;
            this.grpBxStats.TabStop = false;
            this.grpBxStats.Text = "Status output";
            // 
            // rtbStatus
            // 
            this.rtbStatus.BackColor = System.Drawing.SystemColors.Control;
            this.rtbStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbStatus.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rtbStatus.Location = new System.Drawing.Point(3, 16);
            this.rtbStatus.Name = "rtbStatus";
            this.rtbStatus.Size = new System.Drawing.Size(372, 107);
            this.rtbStatus.TabIndex = 2;
            this.rtbStatus.Text = "";
            // 
            // grpBxRgxs
            // 
            this.grpBxRgxs.Controls.Add(this.rtbRegexes);
            this.grpBxRgxs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBxRgxs.Location = new System.Drawing.Point(136, 0);
            this.grpBxRgxs.Name = "grpBxRgxs";
            this.grpBxRgxs.Size = new System.Drawing.Size(242, 178);
            this.grpBxRgxs.TabIndex = 2;
            this.grpBxRgxs.TabStop = false;
            this.grpBxRgxs.Text = "Regexes";
            // 
            // rtbRegexes
            // 
            this.rtbRegexes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbRegexes.Location = new System.Drawing.Point(3, 16);
            this.rtbRegexes.Name = "rtbRegexes";
            this.rtbRegexes.Size = new System.Drawing.Size(236, 159);
            this.rtbRegexes.TabIndex = 0;
            this.rtbRegexes.Text = "GGA<=\\$G.GGA,(?<Utc>.*?),(?<Lat>.*?),N,(?<Lon>.*?),E,(?<Fix>.*?),(?<Sat>.*?),(?<D" +
    "op>.*?),(?<Height>.*?),M,(?<Geo>.*?),.*?\\*\n";
            this.toolTip1.SetToolTip(this.rtbRegexes, resources.GetString("rtbRegexes.ToolTip"));
            this.rtbRegexes.TextChanged += new System.EventHandler(this.RtbRegexesTextChanged);
            // 
            // splitter1
            // 
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitter1.Location = new System.Drawing.Point(3, 275);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(378, 3);
            this.splitter1.TabIndex = 3;
            this.splitter1.TabStop = false;
            // 
            // grpBxDataSelector
            // 
            this.grpBxDataSelector.Controls.Add(this.trVwData);
            this.grpBxDataSelector.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpBxDataSelector.Location = new System.Drawing.Point(0, 0);
            this.grpBxDataSelector.Name = "grpBxDataSelector";
            this.grpBxDataSelector.Size = new System.Drawing.Size(133, 178);
            this.grpBxDataSelector.TabIndex = 4;
            this.grpBxDataSelector.TabStop = false;
            this.grpBxDataSelector.Text = "Preview";
            // 
            // trVwData
            // 
            this.trVwData.CheckBoxes = true;
            this.trVwData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trVwData.Location = new System.Drawing.Point(3, 16);
            this.trVwData.Name = "trVwData";
            this.trVwData.Size = new System.Drawing.Size(127, 159);
            this.trVwData.TabIndex = 0;
            this.toolTip1.SetToolTip(this.trVwData, "Just a preview of correctly detected regexes, with fields");
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.grpBxRgxs);
            this.panel2.Controls.Add(this.splitter2);
            this.panel2.Controls.Add(this.grpBxDataSelector);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 97);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(378, 178);
            this.panel2.TabIndex = 5;
            // 
            // splitter2
            // 
            this.splitter2.Location = new System.Drawing.Point(133, 0);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(3, 178);
            this.splitter2.TabIndex = 5;
            this.splitter2.TabStop = false;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tlExport,
            this.tlView});
            this.toolStrip1.Location = new System.Drawing.Point(3, 3);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(378, 25);
            this.toolStrip1.TabIndex = 6;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tlExport
            // 
            this.tlExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tlExport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tlExportNmeaLog,
            this.tlExportAsCsv});
            this.tlExport.Image = ((System.Drawing.Image)(resources.GetObject("tlExport.Image")));
            this.tlExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlExport.Name = "tlExport";
            this.tlExport.Size = new System.Drawing.Size(53, 22);
            this.tlExport.Text = "Export";
            // 
            // tlExportNmeaLog
            // 
            this.tlExportNmeaLog.Enabled = false;
            this.tlExportNmeaLog.Name = "tlExportNmeaLog";
            this.tlExportNmeaLog.Size = new System.Drawing.Size(147, 22);
            this.tlExportNmeaLog.Text = "As NMEA Log";
            this.tlExportNmeaLog.ToolTipText = "Exports only correct NMEA sentences";
            this.tlExportNmeaLog.Click += new System.EventHandler(this.TlExportNmeaLogClick);
            // 
            // tlExportAsCsv
            // 
            this.tlExportAsCsv.Enabled = false;
            this.tlExportAsCsv.Name = "tlExportAsCsv";
            this.tlExportAsCsv.Size = new System.Drawing.Size(147, 22);
            this.tlExportAsCsv.Text = "As CSV";
            this.tlExportAsCsv.ToolTipText = "Export detected values as CSV file";
            this.tlExportAsCsv.Click += new System.EventHandler(this.TlExportAsCsvClick);
            // 
            // tlView
            // 
            this.tlView.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tlView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tlNewView,
            this.toolStripSeparator1});
            this.tlView.Image = ((System.Drawing.Image)(resources.GetObject("tlView.Image")));
            this.tlView.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlView.Name = "tlView";
            this.tlView.Size = new System.Drawing.Size(45, 22);
            this.tlView.Text = "View";
            // 
            // tlNewView
            // 
            this.tlNewView.Enabled = false;
            this.tlNewView.Name = "tlNewView";
            this.tlNewView.Size = new System.Drawing.Size(125, 22);
            this.tlNewView.Text = "New view";
            this.tlNewView.Click += new System.EventHandler(this.TlNewViewClick);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(122, 6);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tlLblStatus,
            this.tlStatusFiller,
            this.prgBr1});
            this.statusStrip1.Location = new System.Drawing.Point(3, 404);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(378, 22);
            this.statusStrip1.TabIndex = 7;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tlLblStatus
            // 
            this.tlLblStatus.Name = "tlLblStatus";
            this.tlLblStatus.Size = new System.Drawing.Size(39, 17);
            this.tlLblStatus.Text = "Ready";
            // 
            // tlStatusFiller
            // 
            this.tlStatusFiller.Name = "tlStatusFiller";
            this.tlStatusFiller.Size = new System.Drawing.Size(222, 17);
            this.tlStatusFiller.Spring = true;
            // 
            // prgBr1
            // 
            this.prgBr1.Name = "prgBr1";
            this.prgBr1.Size = new System.Drawing.Size(100, 16);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 429);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.grpBxStats);
            this.Controls.Add(this.grpBxInput);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Icon = global::NmeaLogViewer.Resource1.icon1;
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.Text = "NmeaLogViewer";
            this.grpBxInput.ResumeLayout(false);
            this.grpBxInput.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpBxStats.ResumeLayout(false);
            this.grpBxRgxs.ResumeLayout(false);
            this.grpBxDataSelector.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
