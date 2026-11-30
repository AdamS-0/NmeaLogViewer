/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 28.11.2026
 * Time: 13:44
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NmeaLogViewer {
    /// <summary>
    /// Description of SaveCsvFileDialog.
    /// </summary>
    public partial class SaveCsvFileDialog : Form {
        List<RegexOption> _rgxs = new List<RegexOption>();
        
        public delegate void RequestRegexesEvent(SaveCsvFileDialog sender);
        public event RequestRegexesEvent RequestRegexes;
        
        protected string StrOutputDir {
            get { return txtBxOutputDir.Text; }
            set { txtBxOutputDir.Text = value; }
        }
        
        protected string StrBaseFileName {
            get { return txtBxBaseFileName.Text; }
            set { txtBxBaseFileName.Text = value; }
        }
        
        public SaveCsvFileDialog(string fileName) {
            InitializeComponent();
            
            if ( fileName.Length <= 0 ) { fileName = "log.txt"; }
            
            int idxLastDot = Math.Min( fileName.LastIndexOf( '.' ), fileName.Length );
            StrBaseFileName = fileName.Substring( 0, idxLastDot );
            int idxLastDash = Math.Max( StrBaseFileName.LastIndexOf( '\\' ), 0 );
            StrBaseFileName = StrBaseFileName.Substring( idxLastDash + 1 );
            
            if ( File.Exists(fileName) ) {
                FileInfo fileInfo = new FileInfo( fileName );
                StrOutputDir = fileInfo.Directory.FullName;
            }
        }
        
        public void BindRegexes( ref List<RegexOption> rgxs, int linesNo ) {
            if ( _rgxs != null ) { _rgxs = null; }
            
            _rgxs = rgxs;
            MainForm.FillTreeViewWithRegexes( ref trVwData, ref _rgxs );
        }
        
        void txtBxOutputDir_DoubleClick(object sender, EventArgs e) {
            using ( OpenFileDialog ofd = new OpenFileDialog() ) {
                ofd.InitialDirectory = StrOutputDir;
                ofd.CheckFileExists = false;
                ofd.CheckPathExists = true;
                ofd.ValidateNames = false;
                ofd.Filter = "Directories |*.none";
                ofd.FileName = "Choose this directory";
                if ( ofd.ShowDialog() == DialogResult.OK ) {
                    txtBxOutputDir.Text = System.IO.Path.GetDirectoryName(ofd.FileName);
                }
            }
        }
        
        void BtnAbortClick(object sender, EventArgs e) {
            this.DialogResult = DialogResult.Abort;
        }
        
        void BtnSyncDataClick(object sender, EventArgs e) {
            if ( RequestRegexes != null ) { RequestRegexes(this); }
        }
        
        void BtnSaveClick(object sender, EventArgs e) {
            
            string filePathBase = StrOutputDir + "\\" + StrBaseFileName;
            TrySave(filePathBase);
            this.DialogResult = DialogResult.OK;
        }
        
        private void TrySave(string filePathBase, string separator = ";") {
            foreach ( TreeNode node in trVwData.Nodes ) {
                if ( node.Nodes.Count <= 0 ) { continue; }
                
                bool anyChecked = false;
                foreach ( TreeNode nodeSub in node.Nodes ) {
                    if ( nodeSub.Checked ) { anyChecked = true; break; }
                }
                if ( !anyChecked ) { continue; }
                
                string filePath = filePathBase + "_" + node.Text + ".csv";
                string lineCsv = "";
                using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8)) {
                    lineCsv = "LineId";
                    int maxCount = 0;
                    foreach ( TreeNode nodeSub in node.Nodes ) {
                        if ( !nodeSub.Checked ) { continue; }
                        if ( nodeSub.Tag == null ) { continue; }
                        
                        lineCsv += separator + nodeSub.Text;
                        
                        NodeSeries nodeSer = nodeSub.Tag as NodeSeries;
                        if ( maxCount < nodeSer.DataY.Count ) {
                            maxCount = nodeSer.DataY.Count;
                        }
                    }
                    sw.Write( lineCsv + "\r\n" );
                    lineCsv = "";
                    string lineId = "";
                    for ( int idx = 0; idx < maxCount; idx++ ) {
                        bool isFirstInRow = true;
                        foreach ( TreeNode nodeSub in node.Nodes ) {
                            if ( !nodeSub.Checked ) { continue; }
                            lineCsv += separator;
                            if ( nodeSub.Tag == null ) { continue; }
                            
                            NodeSeries nodeSer = nodeSub.Tag as NodeSeries;
                            if ( idx >= nodeSer.DataY.Count ) { continue; }
                            string val = nodeSer.DataY[idx].ToString();
                            lineCsv += val;
                            
                            if ( isFirstInRow ) {
                                lineId = nodeSer.DataX[idx].ToString();
                            }
                            isFirstInRow = false;
                        }
                        
                        sw.Write( lineId + lineCsv + "\r\n" );
                        lineCsv = "";
                        lineId = "";
                    }
                }
            }
        }
        
    }
}
