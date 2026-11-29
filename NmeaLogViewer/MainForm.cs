/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 03.10.2026
 * Time: 08:50
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Diagnostics;

namespace NmeaLogViewer {
    /// <summary>
    /// Description of MainForm.
    /// </summary>
    public partial class MainForm : Form {
        
        public delegate void NewDataAvailableEvent();
        public event NewDataAvailableEvent NewDataAvailable;
        
        private int _cntrLines = 0;
        List<NmeaLine> _lines = new List<NmeaLine>();
        NmeaCntr _cntrs = new NmeaCntr();
        List<RegexOption> _rgxs = new List<RegexOption>();
        
        private string _filePathLastSave = "";
        private string _fileNameLogLast = "";
        BackgroundWorker bgwrk1 = new BackgroundWorker();
        
        public MainForm() {
            InitializeComponent();
            prgBr1.Maximum = 10000;
            bgwrk1.DoWork += bgwrk1_DoWork;
            bgwrk1.ProgressChanged += bgwrk1_ProgressChanged;
            
            _rgxs = ProcessRegexes( rtbRegexes.Text );
        }
        
        private void writeStatus(string strStatusShort, string strStatus, bool clear = true) {
            if ( clear ) { rtbStatus.Text = ""; }
            
            rtbStatus.Text += strStatus;
            rtbStatus.SelectionStart = rtbStatus.Text.Length;
            rtbStatus.ScrollToCaret();
            tlLblStatus.Text = strStatusShort;
        }
        
        void BtnLoadlogClick ( object sender, EventArgs e ) {
            _cntrs = new NmeaCntr();
            btnParseLog.Enabled = false;
            tlNewView.Enabled = false;
            
            tlExportNmeaLog.Enabled = false;
            tlExportAsCsv.Enabled = false;
            
            if ( _lines != null ) { _lines.Clear(); }
            
            string filePathLogInput  =txtBxLogFilename.Text;
            if ( filePathLogInput.Length <= 0 ) {
                writeStatus( "Error", "Empty file path!\r\n", clear: false );
                return;
            }
            
            if ( File.Exists(filePathLogInput) ) {
                if ( _filePathLastSave == "" ) {
                    FileInfo fileInfo = new FileInfo(filePathLogInput);
                    _filePathLastSave = fileInfo.Directory.FullName;
                    _fileNameLogLast = fileInfo.Name;
                }
            }
            
            _lines = ParseLogFile(filePathLogInput, ref _cntrs);
            
            Dictionary<string, int> counts = new Dictionary<string, int>();
            int count = 0;
            foreach ( NmeaLine nmeaLine in _lines ) {
                if ( counts.TryGetValue( nmeaLine.NmeId, out count ) ) {
                    counts[nmeaLine.NmeId] = count + 1;
                } else {
                    counts.Add(nmeaLine.NmeId, 1 );
                }
            }
            
            btnParseLog.Enabled = true;
            tlExportNmeaLog.Enabled = true;
            
            string strStatus = "";
            foreach ( KeyValuePair<string, int> item in counts ) {
                strStatus += string.Format( "{0}: {1}\r\n", item.Key, item.Value );
            }
            writeStatus( "Log loaded successfully", "===== Nme counts =====\r\n" + strStatus, clear: false );
        }
        
        
        void TlExportNmeaLogClick(object sender, EventArgs e) {
            using( SaveFileDialog sfd = new SaveFileDialog() ) {
                sfd.Filter = "Log file|*.log|Text file|*.txt|All files|*.*";
                if ( _filePathLastSave != "" ) {
                    sfd.InitialDirectory = _filePathLastSave;
                }
                
                string suggestedFileName = "";
                if ( _fileNameLogLast.Length > 0 ) {
                    int idxDotExtension = Math.Min( _fileNameLogLast.LastIndexOf('.'), _fileNameLogLast.Length );
                    suggestedFileName = _fileNameLogLast.Substring( 0, idxDotExtension ) + "_correctNmea";
                    sfd.FileName = suggestedFileName;
                }
                
                if ( sfd.ShowDialog() == DialogResult.OK ) {
                    /* Save file */
                    string filePath = sfd.FileName;
                    try {
                        using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8)) {
                            foreach( NmeaLine line in _lines ) {
                                if ( !line.CorrectNmea ) { continue; }
                                sw.Write( line.Nmea );
                            }
                        }
                        writeStatus( "Saved to file NMEA successfully",
                                    "Saved to file NMEA successfully\r\nOutput file: " + filePath + "\r\n", clear: false );
                    } catch (Exception ex) {
                        writeStatus( "Save to file NMEA failed", "Error during saving to file:\n" + ex.Message, clear: false );
                    }
                }
            }
        }
        
        void TlExportAsCsvClick(object sender, EventArgs e) {
            try {
                SaveCsvFileDialog sfdCsv = new SaveCsvFileDialog(txtBxLogFilename.Text);
                sfdCsv.BindRegexes( ref _rgxs, _cntrLines );
                sfdCsv.RequestRegexes += saveCsvFileDialog_RequestRegexes;
                if ( sfdCsv.ShowDialog() == DialogResult.OK ) {
                    writeStatus( "Saved to file successfully",
                                "Saved to CSV file successfully\r\nOutput file: ..." + "\r\n", clear: false );
                }
            } catch (Exception ex) {
                writeStatus( "Save to CSV file failed", "Error during saving to file:\n" + ex.Message, clear: false );
            }
        }
        
        void TlNewViewClick(object sender, EventArgs e) {
            CreateNewView();
        }
        
        void CreateNewView() {
            LogView logViewWindow = new LogView(txtBxLogFilename.Text);
            logViewWindow.BindRegexes( ref _rgxs, _cntrLines );
            logViewWindow.Show();
            logViewWindow.RequestRegexes += logViewWindow_RequestRegexes;
            this.NewDataAvailable += logViewWindow.NewDataAvailable;
        }

        void saveCsvFileDialog_RequestRegexes(SaveCsvFileDialog sender) {
            if ( sender != null ) {
                sender.BindRegexes( ref _rgxs, _lines.Count );
            }
        }
        
        void logViewWindow_RequestRegexes(LogView sender) {
            if ( sender != null ) {
                sender.BindRegexes( ref _rgxs, _lines.Count );
            }
        }
        
        void RtbRegexesTextChanged ( object sender, EventArgs e ) {
            _rgxs = ProcessRegexes( rtbRegexes.Text );
        }
        
        void BtnParseLogClick ( object sender, EventArgs e ) {
            ProcessLogfileWithRegexs( ref _lines, ref _rgxs );
        }
        
        void TxtBxLogFilenameDragEnter ( object sender, DragEventArgs e ) {
            if ( e.Data.GetDataPresent( DataFormats.FileDrop ) ) { e.Effect = DragDropEffects.Copy; }
            else { e.Effect = DragDropEffects.None; }
        }
        
        void TxtBxLogFilenameDragDrop ( object sender, DragEventArgs e ) {
            string[] files = (string[])e.Data.GetData( DataFormats.FileDrop );
            if ( files.Length > 0 ) { txtBxLogFilename.Text = files [ 0 ]; }
        }
        
        private void bgwrk1_DoWork ( object sender, DoWorkEventArgs e ) {
            prgBr1.Value = 0;
        }
        
        private void bgwrk1_ProgressChanged ( object sender, ProgressChangedEventArgs e ) {
            prgBr1.Value = e.ProgressPercentage;
        }
        
    }
}
