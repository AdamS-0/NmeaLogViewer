/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 28.11.2026
 * Time: 13:44
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace NmeaLogViewer
{
    partial class SaveCsvFileDialog
    {
        /// <summary>
        /// Designer variable used to keep track of non-visual components.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpBxDataSelector;
        private System.Windows.Forms.TreeView trVwData;
        private System.Windows.Forms.Button btnSyncData;
        private System.Windows.Forms.GroupBox grpBxSaveOptions;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtBxOutputDir;
        private System.Windows.Forms.Label lblOutputDir;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtBxBaseFileName;
        private System.Windows.Forms.Label lblBaseFileName;
        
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
            this.grpBxDataSelector = new System.Windows.Forms.GroupBox();
            this.trVwData = new System.Windows.Forms.TreeView();
            this.btnSyncData = new System.Windows.Forms.Button();
            this.grpBxSaveOptions = new System.Windows.Forms.GroupBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtBxBaseFileName = new System.Windows.Forms.TextBox();
            this.lblBaseFileName = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnAbort = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtBxOutputDir = new System.Windows.Forms.TextBox();
            this.lblOutputDir = new System.Windows.Forms.Label();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.grpBxDataSelector.SuspendLayout();
            this.grpBxSaveOptions.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBxDataSelector
            // 
            this.grpBxDataSelector.Controls.Add(this.trVwData);
            this.grpBxDataSelector.Controls.Add(this.btnSyncData);
            this.grpBxDataSelector.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpBxDataSelector.Location = new System.Drawing.Point(0, 0);
            this.grpBxDataSelector.Name = "grpBxDataSelector";
            this.grpBxDataSelector.Size = new System.Drawing.Size(110, 261);
            this.grpBxDataSelector.TabIndex = 1;
            this.grpBxDataSelector.TabStop = false;
            this.grpBxDataSelector.Text = "Data Selector";
            // 
            // trVwData
            // 
            this.trVwData.CheckBoxes = true;
            this.trVwData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trVwData.Location = new System.Drawing.Point(3, 39);
            this.trVwData.Name = "trVwData";
            this.trVwData.Size = new System.Drawing.Size(104, 219);
            this.trVwData.TabIndex = 0;
            // 
            // btnSyncData
            // 
            this.btnSyncData.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSyncData.Location = new System.Drawing.Point(3, 16);
            this.btnSyncData.Name = "btnSyncData";
            this.btnSyncData.Size = new System.Drawing.Size(104, 23);
            this.btnSyncData.TabIndex = 6;
            this.btnSyncData.Text = "Sync data";
            this.btnSyncData.UseVisualStyleBackColor = false;
            this.btnSyncData.Click += new System.EventHandler(this.BtnSyncDataClick);
            // 
            // grpBxSaveOptions
            // 
            this.grpBxSaveOptions.Controls.Add(this.panel3);
            this.grpBxSaveOptions.Controls.Add(this.panel2);
            this.grpBxSaveOptions.Controls.Add(this.panel1);
            this.grpBxSaveOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBxSaveOptions.Location = new System.Drawing.Point(113, 0);
            this.grpBxSaveOptions.Name = "grpBxSaveOptions";
            this.grpBxSaveOptions.Size = new System.Drawing.Size(388, 261);
            this.grpBxSaveOptions.TabIndex = 2;
            this.grpBxSaveOptions.TabStop = false;
            this.grpBxSaveOptions.Text = "Save options";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.txtBxBaseFileName);
            this.panel3.Controls.Add(this.lblBaseFileName);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(3, 39);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(382, 23);
            this.panel3.TabIndex = 4;
            // 
            // txtBxBaseFileName
            // 
            this.txtBxBaseFileName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBxBaseFileName.Location = new System.Drawing.Point(94, 0);
            this.txtBxBaseFileName.Name = "txtBxBaseFileName";
            this.txtBxBaseFileName.Size = new System.Drawing.Size(288, 20);
            this.txtBxBaseFileName.TabIndex = 1;
            // 
            // lblBaseFileName
            // 
            this.lblBaseFileName.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblBaseFileName.Location = new System.Drawing.Point(0, 0);
            this.lblBaseFileName.Name = "lblBaseFileName";
            this.lblBaseFileName.Size = new System.Drawing.Size(94, 23);
            this.lblBaseFileName.TabIndex = 0;
            this.lblBaseFileName.Text = "Base filename:";
            this.lblBaseFileName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnAbort);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(3, 235);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(382, 23);
            this.panel2.TabIndex = 3;
            // 
            // btnAbort
            // 
            this.btnAbort.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnAbort.Location = new System.Drawing.Point(0, 0);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(75, 23);
            this.btnAbort.TabIndex = 2;
            this.btnAbort.Text = "Abort";
            this.btnAbort.UseVisualStyleBackColor = true;
            this.btnAbort.Click += new System.EventHandler(this.BtnAbortClick);
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSave.Location = new System.Drawing.Point(307, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSaveClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtBxOutputDir);
            this.panel1.Controls.Add(this.lblOutputDir);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 16);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(382, 23);
            this.panel1.TabIndex = 0;
            // 
            // txtBxOutputDir
            // 
            this.txtBxOutputDir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBxOutputDir.Location = new System.Drawing.Point(94, 0);
            this.txtBxOutputDir.Name = "txtBxOutputDir";
            this.txtBxOutputDir.Size = new System.Drawing.Size(288, 20);
            this.txtBxOutputDir.TabIndex = 1;
            this.txtBxOutputDir.DoubleClick += new System.EventHandler(this.txtBxOutputDir_DoubleClick);
            // 
            // lblOutputDir
            // 
            this.lblOutputDir.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblOutputDir.Location = new System.Drawing.Point(0, 0);
            this.lblOutputDir.Name = "lblOutputDir";
            this.lblOutputDir.Size = new System.Drawing.Size(94, 23);
            this.lblOutputDir.TabIndex = 0;
            this.lblOutputDir.Text = "Output directory:";
            this.lblOutputDir.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(110, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 261);
            this.splitter1.TabIndex = 3;
            this.splitter1.TabStop = false;
            // 
            // SaveCsvFileDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(501, 261);
            this.Controls.Add(this.grpBxSaveOptions);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.grpBxDataSelector);
            this.Icon = global::NmeaLogViewer.Resource1.icon1;
            this.Name = "SaveCsvFileDialog";
            this.Text = "Save as CSV files";
            this.grpBxDataSelector.ResumeLayout(false);
            this.grpBxSaveOptions.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
