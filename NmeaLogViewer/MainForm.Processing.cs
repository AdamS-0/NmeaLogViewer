/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 29.11.2026
 * Time: 09:04
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace NmeaLogViewer {
    partial class MainForm {
        
        private void trySaveLastFileName(string filePathLogInput) {
            if ( File.Exists(filePathLogInput) ) {
                if ( _filePathLastSave == "" ) {
                    FileInfo fileInfo = new FileInfo(filePathLogInput);
                    _filePathLastSave = fileInfo.Directory.FullName;
                    _fileNameLogLast = fileInfo.Name;
                }
            }
        }
        
        private static Dictionary<string, int> countUniqueNme(ref List<NmeaLine> lines) {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            int count = 0;
            foreach ( NmeaLine nmeaLine in lines ) {
                if ( counts.TryGetValue( nmeaLine.NmeId, out count ) ) {
                    counts[nmeaLine.NmeId] = count + 1;
                } else {
                    counts.Add(nmeaLine.NmeId, 1 );
                }
            }
            return counts;
        }
        
        private void loadlog( string filePathLogInput ) {
            if ( filePathLogInput.Length <= 0 ) {
                writeStatus( "Error", "Empty file path!\r\n", clear: false );
                return;
            }
            
            _cntrs = new NmeaCntr();
            btnParseLog.Enabled = false;
            tlNewView.Enabled = false;
            
            tlExportNmeaLog.Enabled = false;
            tlExportAsCsv.Enabled = false;
            
            if ( _lines != null ) { _lines.Clear(); }
            trySaveLastFileName(filePathLogInput);            
            _lines = parseLogFile(filePathLogInput, ref _cntrs);
            Dictionary<string, int> counts = countUniqueNme(ref _lines);
            
            btnParseLog.Enabled = true;
            tlExportNmeaLog.Enabled = true;
            
            string strStatus = "";
            foreach ( KeyValuePair<string, int> item in counts ) {
                strStatus += string.Format( "{0}: {1}\r\n", item.Key, item.Value );
            }
            writeStatus( "Log loaded successfully", "===== Nme counts =====\r\n" + strStatus, clear: false );
        }
        
        private List<RegexOption> ProcessRegexes(string strRgxs) {
            string[] rgxsLines = strRgxs.Split('\n');
            
            List<RegexOption> rgxs = new List<RegexOption>();
            foreach ( string line in rgxsLines ) {
                if ( line == null ) { continue; }
                if ( line.Length == 0 ) { continue; }
                RegexOption.RegexOptionParseStatus status;
                
                RegexOption rgo = RegexOption.parseLine( line, out status );
                if ( rgo == null ) {
                    /* Error during parsing */
                    string strErr = "Error during parsing regex: '" + line + "'.";
                    switch ( status ) {
                        case RegexOption.RegexOptionParseStatus.MissingName   : strErr += " Missing [Name]."; break;
                        case RegexOption.RegexOptionParseStatus.MissingPattern: strErr += " Missing [Pattern]."; break;
                        case RegexOption.RegexOptionParseStatus.ArrowNotFound : strErr += " \"<=\" not found."; break;
                        default: break;
                    }
                    strErr += "\r\n";
                    writeStatus( "Error during regex processing", strErr, clear: false );
                } else {
                    rgxs.Add( rgo );
                }
            }
            
            FillTreeViewWithRegexes( ref trVwData, ref rgxs );
            return rgxs;
        }
        
        public static void FillTreeViewWithRegexes( ref TreeView trvw, ref List<RegexOption> rgxs ) {
            trvw.Nodes.Clear();
            
            foreach ( RegexOption rgx in rgxs ) {
                TreeNode node = new TreeNode( rgx.NmeName );
                string[] grNames = rgx.rx.GetGroupNames();
                node.Tag = rgx.LineIds;
                for ( int idx = 1; idx < grNames.Length; idx++ ) {
                    TreeNode nodeI = node.Nodes.Add( grNames[idx] );
                    try {
                        List<float> dataY = rgx.Values[idx - 1];
                        nodeI.Text = grNames[idx] + " [" + dataY.Count + "]";
                        NodeSeries nodeSer = new NodeSeries( ref rgx.LineIds, ref dataY );
                        nodeI.Tag = nodeSer;
                    } catch {}
                }
                trvw.Nodes.Add( node );
                node.Expand();
            }
        }
        
        public static long CountLinesInFile(string filePath) {
            if ( filePath.Length == 0 ) { return 0; }
            byte[]  buffer          = new byte[4096];
            long    cntrLines       = 0;
            int     cntrReadBytes;

            using (FileStream fs = File.OpenRead(filePath)) {
                while ((cntrReadBytes = fs.Read(buffer, 0, buffer.Length)) > 0) {
                    for (int i = 0; i < cntrReadBytes; i++) {
                        if (buffer[i] == 10) {
                            cntrLines++;
                        }
                    }
                }
            }
            return cntrLines + 1;
        }
        
        private List<NmeaLine> parseLogFile(string filePath, ref NmeaCntr cntrs) {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            int cntrLines = (int)CountLinesInFile(filePath);
            writeStatus( "Log loaded successfully", "Found lines: " + cntrLines + ".\r\n" );
            rtbStatus.Update();
            
            List<NmeaLine> lines = new List<NmeaLine>(cntrLines);
            if ( !File.Exists( filePath ) ) {
                writeStatus( "Error", "File doe snot exists!\r\n" );
                return lines;
            }
            
            int idxLine = 0;
            int maxLineSize = 3*80;
            int cntrLineOverflow = 0;
            long numBytes = 0;
            
            byte[] buffer = new byte[128 * 1024];
            StringBuilder sbLine = new StringBuilder();
            int readBytes = -1;
            using ( FileStream fs = new FileStream( filePath, FileMode.Open, FileAccess.Read ) ) {
                numBytes = fs.Length;
                long cntrBytesRead = 0;
                long cntrBytesTotal = numBytes;
                long progressLast = 0;
                prgBr1.Value = prgBr1.Maximum;
                
                NmeaLine nmeaLine = null;
                while ((readBytes = fs.Read(buffer, 0, buffer.Length)) > 0) {
                    char c = ' ';
                    for ( int idx = 0; idx < readBytes; idx++ ) {
                        c = (char)(buffer[idx]);
                        sbLine.Append( c );
                        if ( c == '\n' ) {
                            idxLine += 1;
                            try {
                                if ( chkBxSkipNmeaCheck.Checked ) {
                                    nmeaLine = new NmeaLine();
                                    nmeaLine.Nmea = sbLine.ToString();
                                    nmeaLine.LineLength = nmeaLine.Nmea.Length;
                                    nmeaLine.LineId = idxLine;
                                } else {
                                    nmeaLine = new NmeaLine( idxLine, sbLine.ToString(), ref cntrs );
                                }
                                if ( nmeaLine != null ) {
                                    if ( nmeaLine.Nmea.Length > 10 ) {
                                        lines.Add( nmeaLine );
                                    }
                                }
                            } catch {  }
                            sbLine.Clear();
                        }
                        
                        if ( sbLine.Length >= maxLineSize ) {
                            cntrLineOverflow++;
                            string strRet = sbLine.ToString();
                            sbLine.Clear();
                            int idxLastDollar = strRet.LastIndexOf('$');
                            if ( idxLastDollar > 0 ) {
                                sbLine.Append( strRet.Substring( idxLastDollar ) );
                            }
                        }
                    }
                    
                    cntrBytesRead += readBytes;
                    long progress = ( (long)cntrBytesRead * (long)prgBr1.Maximum ) / (long)cntrBytesTotal;
    
                    if ( progress != progressLast ) {
                        progressLast = (int)progress;
                        prgBr1.Value = (int)progress;
                    }
                }
            }
            
            sw.Stop();
            _cntrLines = idxLine;
            
            TimeSpan ts = sw.Elapsed;
            string strTElapsed = string.Format("{0:00}:{1:00}:{2:00}.{3:000}",
                                (int)ts.TotalHours,
                                ts.Minutes,
                                ts.Seconds,
                                ts.Milliseconds);
            
            string strNumBytes = numBytes.ToString("#,##0", System.Globalization.CultureInfo.InvariantCulture).Replace(",", " ") + " B";
            
            string strStatus =
                "         Size: " + strNumBytes + ".\r\n" +
                "        Lines: " + idxLine + ".\r\n" +
                "Lines ovrflow: " + cntrLineOverflow + ".\r\n" +
                "       CHK ok: " + cntrs.ChkOk + ".\r\n" +
                "      CHK nok: " + cntrs.ChkNok + ".\r\n" +
                "Incorrect syntax: " + cntrs.IncorrectSyntax + ".\r\n" +
                "  Missing '$': " + cntrs.MissingDollar + ".\r\n" +
                "  Missing '*': " + cntrs.MissingAsterix + ".\r\n" +
                "  Missing CHK: " + cntrs.MissingChk + ".\r\n" +
                "    Read time: " + strTElapsed + ".\r\n";
            
            writeStatus( "Log loaded successfully", strStatus, clear: false );
            return lines;
        }
        
        
        private void processLogfileWithRegexs( ref List<NmeaLine> nmeaLines, ref List<RegexOption> rgxs ) {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            
            foreach ( RegexOption rgx in rgxs ) {
                
                if ( rgx.LineIds != null ) {
                    rgx.LineIds.Clear();
                } else {
                    rgx.LineIds = new List<float>();
                }
                
                int groupsNumber = rgx.rx.GetGroupNames().Length;
                if ( rgx.Values == null ) {
                    rgx.Values = new List<List<float>>( groupsNumber );
                } else {
                    for ( int idxListVal = 0; idxListVal < rgx.Values.Count; idxListVal++ ) {
                        if ( rgx.Values[idxListVal] == null ) { continue; }
                        rgx.Values[idxListVal].Clear();
                    }
                    rgx.Values.Clear();
                    rgx.Values.TrimExcess();
                }
                
                for ( int idx = 1; idx < groupsNumber; idx++ ) {
                    rgx.Values.Add( new List<float>() );
                }
            }
            
            int lienCntr = 0;
            int linesTotal = nmeaLines.Count;
            int progressLast = 0;
            string strVal = "";
            foreach ( NmeaLine nmeaLine in nmeaLines ) {
                if ( nmeaLine.LineLength == 0 ) { continue; }
                
                foreach ( RegexOption rgx in rgxs ) {
                    /* Look for regex name in nmeaLine */
                    if ( nmeaLine.Nmea.IndexOf( rgx.NmeName, StringComparison.Ordinal ) == -1 ) { continue; }
                    
                    Match m = rgx.rx.Match( nmeaLine.Nmea );
                    
                    if ( !m.Success ) { continue; }
                    /* Success! */
                    float valGrp = 0;
                    rgx.LineIds.Add( nmeaLine.LineId );
                    
                    for ( int idGrp = 1; ( idGrp < m.Groups.Count ) && ( ( idGrp - 1 ) < rgx.Values.Count ); idGrp++ ) {
                        valGrp = 0;
                        try {
                            strVal = m.Groups[idGrp].ToString();
                            strVal = strVal.Replace('.', ',');
                            valGrp = Convert.ToSingle( strVal );
                        } catch {}
                        rgx.Values[idGrp - 1].Add( valGrp );
                    }
                    
                    break;
                }
                
                lienCntr++;
                long progress = ( (long)lienCntr * (long)prgBr1.Maximum ) / (long)linesTotal;

                if ( progress != progressLast ) {
                    progressLast = (int)progress;
                    prgBr1.Value = (int)progress;
                }
                
            }
            prgBr1.Value = prgBr1.Maximum;
            sw.Stop();
            TimeSpan ts = sw.Elapsed;
            string strTElapsed = string.Format("{0:00}:{1:00}:{2:00}.{3:000}",
                                (int)ts.TotalHours,
                                ts.Minutes,
                                ts.Seconds,
                                ts.Milliseconds);
            writeStatus( "Log processed successfully", "Proceeded in time: " + strTElapsed + ".\r\n", clear: false );
            FillTreeViewWithRegexes( ref trVwData, ref rgxs );
            
            tlNewView.Enabled = true;
            tlExportAsCsv.Enabled = true;
            
            if ( NewDataAvailable != null ) {
                NewDataAvailable();
            }
        }
    }
}
