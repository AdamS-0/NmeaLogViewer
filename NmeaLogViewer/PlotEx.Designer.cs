/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 2.12.2026
 * Time: 17:10
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace NmeaLogViewer
{
    partial class PlotEx
    {
        /// <summary>
        /// Designer variable used to keep track of non-visual components.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        public System.Windows.Forms.Label _lblStatictics;
        private System.Windows.Forms.Splitter _splitterHistLblStat;
        
        /// <summary>
        /// Disposes resources used by the control.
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
            this._lblStatictics = new System.Windows.Forms.Label();
            this._splitterHistLblStat = new System.Windows.Forms.Splitter();
            this.SuspendLayout();
            // 
            // _lblStatictics
            // 
            this._lblStatictics.Dock = System.Windows.Forms.DockStyle.Right;
            this._lblStatictics.Location = new System.Drawing.Point(360, 0);
            this._lblStatictics.Name = "_lblStatictics";
            this._lblStatictics.Size = new System.Drawing.Size(100, 183);
            this._lblStatictics.TabIndex = 0;
            this._lblStatictics.Text = "label1";
            // 
            // _splitterHistLblStat
            // 
            this._splitterHistLblStat.Dock = System.Windows.Forms.DockStyle.Right;
            this._splitterHistLblStat.Location = new System.Drawing.Point(357, 0);
            this._splitterHistLblStat.MaximumSize = new System.Drawing.Size(3, 0);
            this._splitterHistLblStat.MinimumSize = new System.Drawing.Size(3, 0);
            this._splitterHistLblStat.Name = "_splitterHistLblStat";
            this._splitterHistLblStat.Size = new System.Drawing.Size(3, 183);
            this._splitterHistLblStat.TabIndex = 1;
            this._splitterHistLblStat.TabStop = false;
            // 
            // PlotEx
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._splitterHistLblStat);
            this.Controls.Add(this._lblStatictics);
            this.Name = "PlotEx";
            this.Size = new System.Drawing.Size(460, 183);
            this.ResumeLayout(false);

        }
    }
}
