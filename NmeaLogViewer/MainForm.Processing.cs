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
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace NmeaLogViewer {
    partial class MainForm {
        
        enum ProcessingStage {
            NO_FILE,
            FILE_LOADED,
            FILE_PROCESSED,
        }
        
        private void setControlsStage( ProcessingStage stage ) {
            switch ( stage ) {
                case ProcessingStage.NO_FILE:
                    btnParseLog     .Enabled = false;
                    tlExportNmeaLog .Enabled = false;
                    tlNewView       .Enabled = false;
                    tlExportAsCsv   .Enabled = false;
                    break;
                    
                case ProcessingStage.FILE_LOADED:
                    btnParseLog     .Enabled = true;
                    tlExportNmeaLog .Enabled = true;
                    tlNewView       .Enabled = false;
                    tlExportAsCsv   .Enabled = false;
                    break;
                    
                case ProcessingStage.FILE_PROCESSED:
                    btnParseLog     .Enabled = true;
                    tlExportNmeaLog .Enabled = true;
                    tlNewView       .Enabled = true;
                    tlExportAsCsv   .Enabled = true;
                    break;
            }
        }
        
        private void trySaveLastFileName(string filePathLogInput) {
            if ( File.Exists(filePathLogInput) ) {
                if ( _filePathLastSave == "" ) {
                    FileInfo fileInfo = new FileInfo(filePathLogInput);
                    _filePathLastSave = fileInfo.Directory.FullName;
                    _fileNameLogLast = fileInfo.Name;
                }
            }
        }
        
        private void loadlog( string filePathLogInput ) {
            if ( filePathLogInput.Length <= 0 ) {
                writeStatus( "Error", "Empty file path!\r\n", clear: false );
                return;
            }
            
            _cntrs = new NmeaCntr();
            setControlsStage( ProcessingStage.NO_FILE );
            
            if ( _lines != null ) { _lines.Clear(); }
            trySaveLastFileName(filePathLogInput);            
            _lines = parseLogFile(filePathLogInput, ref _cntrs);
            Dictionary<string, int> counts = countUniqueNme(ref _lines);
            
            setControlsStage( ProcessingStage.FILE_LOADED );
            
            string strStatus = "";
            foreach ( KeyValuePair<string, int> item in counts ) {
                strStatus += string.Format( "{0}: {1}\r\n", item.Key, item.Value.ToString("### ###") );
            }
            writeStatus( "Log loaded successfully", "===== Nme counts =====\r\n" + strStatus, clear: false );
        }
        
        private List<RegexOption> processRegexes(string strRgxs) {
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
        
        private List<NmeaLine> parseLogFile(string filePath, ref NmeaCntr cntrs) {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            int cntrLines = (int)CountLinesInFile(filePath);
            writeStatus( "Log loaded successfully", "Found lines: " + cntrLines + ".\r\n" );
            rtbStatus.Update();
            
            List<NmeaLine> lines = new List<NmeaLine>(cntrLines);
            if ( !File.Exists( filePath ) ) {
                writeStatus( "Error", "File does not exists!\r\n" );
                return lines;
            }
            
            int idxLine = 0;
            const int maxLineSize = 3 * 80;
            int cntrLineOverflow = 0;
            long numBytes = 0;
            
            byte[] buffer = new byte[512 * 1024];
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
                            } catch (Exception ex) {
                                writeStatus( "Error during loading log file", "Error during loading: :" + ex.Message, clear: false );
                            }
                            sbLine.Clear();
                        } else if ( c == '$' ) {
                            /* quick escape when there was another $ in the line! */
                            sbLine.Clear();
                            sbLine.Append( c );
                        } else if ( sbLine.Length >= maxLineSize ) {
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
            writeStatusAfterFileLoading( numBytes, idxLine, cntrLineOverflow, ref cntrs, ref sw );
            return lines;
        }
        
        private void writeStatusAfterFileLoading(
            long numBytes, int idxLine,
            int cntrLineOverflow, ref NmeaCntr cntrs,
            ref Stopwatch sw )
        {
            string strNumBytes = numBytes.ToString( "#,##0",
                System.Globalization.CultureInfo.InvariantCulture).Replace(",", " ") + " B";
            
            string strStatus =
                "            Size: " + strNumBytes + ".\r\n" +
                "           Lines: " + idxLine.ToString("### ##0") + ".\r\n" +
                "   Lines ovrflow: " + cntrLineOverflow.ToString("### ##0") + ".\r\n" +
                "          CHK ok: " + cntrs.ChkOk.ToString("### ##0") + ".\r\n" +
                "         CHK nok: " + cntrs.ChkNok.ToString("### ##0") + ".\r\n" +
                "Incorrect syntax: " + cntrs.IncorrectSyntax.ToString("### ##0") + ".\r\n" +
                "     Missing '$': " + cntrs.MissingDollar.ToString("### ##0") + ".\r\n" +
                "     Missing '*': " + cntrs.MissingAsterix.ToString("### ##0") + ".\r\n" +
                "     Missing CHK: " + cntrs.MissingChk.ToString("### ##0") + ".\r\n" +
                "       Read time: " + TimeSpanToHHMMSSmmm( sw.Elapsed ) + ".\r\n";
            
            writeStatus( "Log loaded successfully", strStatus, clear: false );
        }
        
        private void clearRgxDataSets( ref List<RegexOption> rgxs ) {
            foreach ( RegexOption rgx in rgxs ) {
                if ( rgx.LineIds != null )  { rgx.LineIds.Clear(); }
                else                        { rgx.LineIds = new List<float>(); }
                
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
                
                if ( rgx.Dictionary == null ) {
                    rgx.Dictionary = new List<DictionaryLite>();
                } else {
                    for ( int idxListVal = 0; idxListVal < rgx.Dictionary.Count; idxListVal++ ) {
                        if ( rgx.Dictionary[idxListVal] == null ) { continue; }
                        rgx.Dictionary[idxListVal].Name.Clear();
                        rgx.Dictionary[idxListVal].Key.Clear();
                    }
                    rgx.Dictionary.Clear();
                    rgx.Dictionary.TrimExcess();
                }
                
                for ( int idx = 1; idx < groupsNumber; idx++ ) {
                    rgx.Values.Add( new List<float>() );
                    rgx.Dictionary.Add( new DictionaryLite() );
                }
            }
        }
        
        
        private void decodeValuesAfterRegexOk(ref Match m, ref RegexOption rgx ) {
            for ( int idGrp = 1, idVal = 0;
                 ( idGrp < m.Groups.Count ) && ( ( idGrp - 1 ) < rgx.Values.Count );
                 idGrp++, idVal++ )
            {
                float valGrp = 0;
                string strVal = m.Groups[idGrp].ToString();
                
                if ( rgx.Dictionary[idVal].Name.Count > 0 ) {
                    /* Early check if this value was not a number */
                    rgx.Dictionary[idVal].FindKeyOrCreate( strVal, out valGrp );
                } else {
                    try {
                        valGrp = Convert.ToSingle( strVal.Replace('.', ',') );
                    } catch {
                        /* Probably this is first not a number */
                        float maxValYet = 0;
                        if ( rgx.Values[idVal].Count > 2 ) {
                            maxValYet = rgx.Values[idVal].Max();
                        }
                        rgx.Dictionary[idVal].FindKeyOrCreate( strVal, out valGrp, maxValYet );
                    }
                }
                
                rgx.Values[idVal].Add( valGrp );
            }
        }
        
        private void processLogfileWithRegexs( ref List<NmeaLine> nmeaLines, ref List<RegexOption> rgxs ) {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            clearRgxDataSets( ref rgxs );
            
            int lienCntr = 0, progressLast = 0;
            int linesTotal = nmeaLines.Count;
            
            if ( chkBxMultipleChecksWhenFound.Checked ) {
                foreach ( NmeaLine nmeaLine in nmeaLines ) {
                    if ( nmeaLine.LineLength == 0 ) { continue; }
                    
                    for ( int idRgx = 0; idRgx < rgxs.Count; idRgx++ ) {
                        RegexOption rgx = _rgxs[idRgx];
                        /* Look for regex name in nmeaLine */
                        if ( nmeaLine.Nmea.IndexOf( rgx.NmeName, StringComparison.Ordinal ) == -1 ) { continue; }
                        Match m = rgx.rx.Match( nmeaLine.Nmea );
                        if ( !m.Success ) { continue; }
                        
                        rgx.LineIds.Add( nmeaLine.LineId );
                        decodeValuesAfterRegexOk( ref m, ref rgx );
                        /* break; */ /* Do not! Quit when found correct regex in this line */
                    }
                    lienCntr++;
                    long progress = ( (long)lienCntr * (long)prgBr1.Maximum ) / (long)linesTotal;
                    
                    if ( progress != progressLast ) {
                        progressLast = (int)progress;
                        prgBr1.Value = (int)progress;
                    }
                }
            } else {
                foreach ( NmeaLine nmeaLine in nmeaLines ) {
                    if ( nmeaLine.LineLength == 0 ) { continue; }
                    
                    for ( int idRgx = 0; idRgx < rgxs.Count; idRgx++ ) {
                        RegexOption rgx = _rgxs[idRgx];
                        /* Look for regex name in nmeaLine */
                        if ( nmeaLine.Nmea.IndexOf( rgx.NmeName, StringComparison.Ordinal ) == -1 ) { continue; }
                        Match m = rgx.rx.Match( nmeaLine.Nmea );
                        if ( !m.Success ) { continue; }
                        
                        rgx.LineIds.Add( nmeaLine.LineId );
                        decodeValuesAfterRegexOk( ref m, ref rgx );
                        break; /* Quit when found correct regex in this line */
                    }
                    lienCntr++;
                    long progress = ( (long)lienCntr * (long)prgBr1.Maximum ) / (long)linesTotal;
                    
                    if ( progress != progressLast ) {
                        progressLast = (int)progress;
                        prgBr1.Value = (int)progress;
                    }
                }
            }
            
            _timestamps.TryProcessNmeaLines( ref nmeaLines );
            
            prgBr1.Value = prgBr1.Maximum;
            sw.Stop();
            writeStatus( "Log processed successfully", "Proceeded in time: " +
                        TimeSpanToHHMMSSmmm( sw.Elapsed ) + ".\r\n", clear: false );
            FillTreeViewWithRegexes( ref trVwData, ref rgxs );
            setControlsStage( ProcessingStage.FILE_PROCESSED );
            
            if ( NewDataAvailable != null ) { NewDataAvailable(); }
        }
    }
    
    public class LineId2Timestamp {
        private static Regex _rgxGga = new Regex( "\\$G.GGA,(?<Utc>.*?),", RegexOptions.Compiled );
        private static Regex _rgxZda = new Regex( "\\$G.ZDA,(?<Utc>.*?),", RegexOptions.Compiled );
        
        private List<DateTime> _timestamps = new List<DateTime>();
        private List<int> _lineIds = new List<int>();
        
        private int _lastYear   = 1;
        private int _lastMonth  = 1;
        private int _lastDay    = 1;
        private int _lastHour   = 0;
        private int _lastMinute = 0;
        private int _lastSecond = 0;
        private int _lastMillis = 0;
        
        public LineId2Timestamp() { }
        
        public void AddNewTimestamp(int lineId, DateTime timestamp) {
            _timestamps .Add( timestamp );
            _lineIds    .Add( lineId    );
        }
        
        public void Clear(int numberOfSamples = -1) {
            if ( numberOfSamples > 0 ) {
                if ( _timestamps    != null ) { _timestamps .TrimExcess(); }
                if ( _lineIds       != null ) { _lineIds    .TrimExcess(); }
                
                _timestamps = new List<DateTime>( numberOfSamples );
                _lineIds    = new List<int>( numberOfSamples );
            } else {
                if ( _timestamps    == null ) { _timestamps = new List<DateTime>(); }
                if ( _lineIds       == null ) { _lineIds    = new List<int>(); }
                _timestamps .Clear();
                _lineIds    .Clear();
            }
            
            _lastYear   = 1;
            _lastMonth  = 1;
            _lastDay    = 1;
            _lastHour   = 0;
            _lastMinute = 0;
            _lastSecond = 0;
            _lastMillis = 0;
        }
        
        public DateTime GetTimestampFromLineId(int lineId) {
            DateTime timestamp = new DateTime();
            for ( int idx = 0; idx < _lineIds.Count; idx++ ) {
                if ( lineId < _lineIds[idx] ) { continue; }
                timestamp = _timestamps[idx];
            }
            return timestamp;
        }
        
        public string GetTimestampFromLineId(int lineId, string timestampFormat) {
            DateTime timestampLeft = new DateTime();
            DateTime timestampRight = new DateTime();
            int idx = 1, idxLeft = 0, idxRight = 0;
            for ( idx = 1; idx < _lineIds.Count; idx++ ) {
                if ( _lineIds[idx] < lineId ) { continue; }
                idxLeft = idx - 1;
                timestampLeft = _timestamps[idxLeft];
                break;
            }
            
            if ( ( idx + 1 ) < _lineIds.Count ) {
                timestampRight = _timestamps[idx + 1];
                idxRight = idx + 1;
            }
            
            DateTime timestamp = timestampLeft;
            if ( idxLeft < idxRight ) {
                TimeSpan deltaT = timestampRight - timestampLeft;
                int lineIdLeft = _lineIds[idxLeft];
                int lineIdRight = _lineIds[idxRight];
                
                int deltaIdx = lineIdRight - lineIdLeft;
                double deltaKIdx = (double)( lineId - lineIdLeft ) / deltaIdx;
                if ( deltaKIdx < 0 ) { deltaKIdx = 0; }
                if ( deltaKIdx > 1 ) { deltaKIdx = 1; }
                
                TimeSpan ts = new TimeSpan( (long)(deltaT.Ticks * deltaKIdx) );
                timestamp = timestamp.Add( ts );
            }
            
            return timestamp.ToString(timestampFormat);
        }
        
        public void GetTimestampsForGridDots( ref VisBox.Grid grid, ref VisBox.Grid gridMinor, string timestampFormat, VisBox.AxisLimits axLimX ) {
            if ( ( axLimX == null ) || ( gridMinor == null ) ) {
                GetTimestampsForGridDots( ref grid, timestampFormat );
                return;
            }
            
            grid.Dots.Clear(); gridMinor.Dots.Clear();
            int idxLeft = (int)( ( _lineIds.Count > 1 ) ? Math.Max( axLimX.Min, _lineIds[0] ) : axLimX.Min );
            
            DateTime timestampLeft  = GetTimestampFromLineId( idxLeft );
            DateTime timestampRight = GetTimestampFromLineId( (int)( axLimX.Max ) );
            TimeSpan deltaTime      = getTimeSpanForAlignedTimestamp(timestampRight - timestampLeft);
            const int maxNumDots = 100;
            
            int idxAxLimMin = _lineIds.FindIndex( e => e >= axLimX.Min );
            int idxAxLimMax = _lineIds.FindLastIndex( e => e < axLimX.Max );
            long deltaLineIdsVisible = _lineIds[idxAxLimMax] - _lineIds[idxAxLimMin];
            
            int noMinorDots = (int)( 1.0 / gridMinor.ScaleFactor );
            int idDot = 0;
            TimeSpan modDay = new TimeSpan(24, 0, 0);
            int idxClockStart = idxAxLimMin, idxClockStop = 0;
            for ( int idx = idxAxLimMin; idx < ( idxAxLimMax - 1 ); idx++ ) {
                DateTime dtNow = _timestamps[idx];
                DateTime dtNext = _timestamps[idx + 1];
                TimeSpan deltaT = new TimeSpan( (dtNext.Ticks % modDay.Ticks) - (dtNow.Ticks % modDay.Ticks) );
                
                if ( ( deltaT.Ticks >= 0 ) && ( idx < ( idxAxLimMax - 2 ) )) {
                    continue;
                }
                
                /* Clock return/overflow detected */
                idxClockStop = idx;                
                int idDotInCycle = 0;
                
                /* Proceed grid calculation for this part of correct clock timeline */
                int lineIdClocklen = _lineIds[idxClockStop] - _lineIds[idxClockStart];
                double deltaClockLineIds = (double)lineIdClocklen / (double)deltaLineIdsVisible;
                timestampLeft   = _timestamps[idxClockStart ];
                timestampRight  = _timestamps[idxClockStop  ];
                TimeSpan deltaClockTime = timestampRight - timestampLeft;
                TimeSpan dotDeltaTime = getTimeSpanForAlignedTimestamp(deltaClockTime, deltaClockLineIds);
                noMinorDots = CorrectMinorDotsNumber( dotDeltaTime );
                
                /* Calculate first dotGrid for this correct clock cycle (should be before axLimX.min) */
                DateTime dotTimestampBase = new DateTime( (long)( timestampLeft.Ticks / dotDeltaTime.Ticks ) * dotDeltaTime.Ticks );
                
                /* Correct first dot */
                if ( ( dotTimestampBase < timestampLeft ) && ( dotTimestampBase + dotDeltaTime ) > timestampRight ) {
                    CorrectFirstDot( ref dotTimestampBase, dotDeltaTime, timestampLeft, timestampRight );
                }
                int idxTabLineIdMajor = idxClockStart;
                double scaleDeltaTimeToGoLeftToBase = (double)(timestampLeft - dotTimestampBase).Ticks / deltaClockTime.Ticks;
                int lineIdClockAlignedStart = (int)(_lineIds[idxClockStart] - scaleDeltaTimeToGoLeftToBase * lineIdClocklen);
                
                double deltaLineIdPerDot = (double)( lineIdClocklen * dotDeltaTime.Ticks ) / deltaClockTime.Ticks;
                
                for ( ; idDot < maxNumDots; idDot++, idDotInCycle++ ) {
                    /* Prepare new dot */
                    DateTime dotDateTime = dotTimestampBase.Add( new TimeSpan( idDotInCycle * dotDeltaTime.Ticks ) );
                    int idxTabLineIdMinor = idxTabLineIdMajor;
                    
                    /* Add gridMinor here */
                    for ( int idDotMinor = 1; idDotMinor < noMinorDots; idDotMinor++ ) {
                        DateTime dotDateTimeMinor = dotDateTime.Add(
                            new TimeSpan( (long)( ( (double)idDotMinor/noMinorDots ) * dotDeltaTime.Ticks ) )
                           );
                        if ( dotDateTimeMinor < timestampLeft ) { continue; }
                        /* Break when gridMinor run out of right edge */
                        if ( dotDateTimeMinor > timestampRight ) { break; }
                        
                        /* Found correct timestamp, so now look for corresponding lineId */
                        idxTabLineIdMinor = _timestamps.FindIndex( idxTabLineIdMinor, e => e >= dotDateTimeMinor );
                        
                        /* Minor grid dot is visible */
                        gridMinor.Dots.Add( new VisBox.GridDot(
                            _lineIds[idxTabLineIdMinor],
                            dotDateTimeMinor.ToString( timestampFormat )
                           ) );
                    }
                    
                    if ( dotDateTime < timestampLeft ) { continue; }
                    /* Backup break when grid dot run out of right edge */
                    if ( dotDateTime > timestampRight ) { break; }
                    /* Major grid dot is visible */
                    
                    /* Found correct timestamp, so now look for corresponding lineId */
                    idxTabLineIdMajor = _timestamps.FindIndex( idxTabLineIdMajor, e => e >= dotDateTime );
                    
                    grid.Dots.Add( new VisBox.GridDot(
                            _lineIds[idxTabLineIdMajor],
                            dotDateTime.ToString( timestampFormat )
                           ) );
                }
                
                idxClockStart = idx + 1;
                idx++;
            }
            
            if ( gridMinor.Dots.Count == 0 ) {
                gridMinor.Dots.Add( new VisBox.GridDot( 0, "Default" ) );
            }
        }
        
        private TimeSpan getTimeSpanForAlignedTimestamp(TimeSpan axLimTimeSpan, double numerGridDots = 1) {
            long[] timesSeconds = {
                10*24*60*60, // 10 d
                 5*24*60*60, //  5 d
                 2*24*60*60, //  2 d
                   24*60*60, //  1 2
                   12*60*60, // 12 h
                    6*60*60, //  6 h
                    3*60*60, //  3 h
                    2*60*60, //  2 h
                    1*60*60, //  1 h
                      30*60, // 30 min
                      15*60, // 15 min
                      10*60, // 10 min
                       5*60, //  5 min
                       2*60, //  2 min
                       1*60, //  1 min
                         30, // 30 s
                         15, // 15 s
                         10, // 10 s
                          5, //  5 s
                          2, //  2 s
                          1, //  1 s
            };
            
            /* Scale to max number of gridDots on visible part (default 4) */
            numerGridDots *= 4.0;
            
            TimeSpan deltaTime = new TimeSpan(0, 0, 0);
            double minRes = double.MaxValue;
            int minResIdx = 0;
            
            for ( int idSec = 0; idSec < timesSeconds.Length; idSec++ ) {
                double noDots = axLimTimeSpan.TotalSeconds / (double)timesSeconds[idSec];
                double currRes = Math.Abs( noDots - numerGridDots );
                if ( minRes > currRes ) {
                    minRes = currRes;
                    minResIdx = idSec;
                }
            }
            
            if ( ( minResIdx >= 0 ) && ( minResIdx < timesSeconds.Length ) ) {
                deltaTime = new TimeSpan(0, 0, 1);
                deltaTime = new TimeSpan( deltaTime.Ticks * timesSeconds[minResIdx] );
            }
            return deltaTime;
        }
        
        public void GetTimestampsForGridDots( ref VisBox.Grid grid, string timestampFormat ) {
            DateTime timestampLeft = new DateTime();
            DateTime timestampRight = new DateTime();
            int idx = 1;
            
            foreach ( VisBox.GridDot dot in grid.Dots ) {
                int idxLeft = 0, idxRight = 0;
                int lineId = (int)(dot.Value);
                
                for ( ; idx < _lineIds.Count; idx++ ) {
                    if ( _lineIds[idx] < lineId ) { continue; }
                    idxLeft = idx - 1;
                    timestampLeft = _timestamps[idxLeft];
                    break;
                }
                
                if ( ( idx + 1 ) < _lineIds.Count ) {
                    timestampRight = _timestamps[idx + 1];
                    idxRight = idx + 1;
                }
                
                DateTime timestamp = timestampLeft;
                if ( idxLeft < idxRight ) {
                    TimeSpan deltaT = timestampRight - timestampLeft;
                    int lineIdLeft = _lineIds[idxLeft];
                    int lineIdRight = _lineIds[idxRight];
                    
                    int deltaIdx = lineIdRight - lineIdLeft;
                    double deltaKIdx = (double)( lineId - lineIdLeft ) / deltaIdx;
                    if ( deltaKIdx < 0 ) { deltaKIdx = 0; }
                    if ( deltaKIdx > 1 ) { deltaKIdx = 1; }
                    
                    TimeSpan ts = new TimeSpan( (long)(deltaT.Ticks * deltaKIdx) );
                    timestamp = timestamp.Add( ts );
                }
                dot.Name = timestamp.ToString( timestampFormat );
            }
        }
        
        
        public void TryProcessNmeaLines( ref List<NmeaLine> nmeaLines ) {
            foreach( NmeaLine nmeaLine in nmeaLines ) {
                if ( nmeaLine.Nmea == null ) { continue; }
                if ( nmeaLine.Nmea.Length == 0 ) { continue; }
                
                if ( ( nmeaLine.Nmea.IndexOf("GGA", StringComparison.Ordinal) == -1 ) &&
                     ( nmeaLine.Nmea.IndexOf("ZDA", StringComparison.Ordinal) == -1 ) )
                { continue; }
                
                Match match;
                if ( ( match = _rgxGga.Match( nmeaLine.Nmea ) ).Success ) {
                    try {
                        float utc   = Convert.ToSingle( match.Groups["Utc" ].Value.ToString().Replace('.', ',') );
                        int utcInt  = (int)utc;
                        _lastHour   = ( ( utcInt ) / 10000 ) % 100;
                        _lastMinute = ( ( utcInt ) / 100 ) % 100;
                        _lastSecond = ( ( utcInt ) ) % 100;
                        _lastMillis = (int)(utc % 1.0f);
                        
                        AddNewTimestamp( nmeaLine.LineId, new DateTime(
                            _lastYear, _lastMonth, _lastDay,
                            _lastHour, _lastMinute, _lastSecond, _lastMillis ) );
                    } catch {}
                } else if ( ( match = _rgxZda.Match( nmeaLine.Nmea ) ).Success ) {
                    try {
                        int year    = Convert.ToInt32(match.Groups["Year"   ].Value);
                        int month   = Convert.ToInt32(match.Groups["Month"  ].Value);
                        int day     = Convert.ToInt32(match.Groups["Day"    ].Value);
                        
                        float utc   = Convert.ToSingle( match.Groups["Utc" ].Value.ToString().Replace('.', ',') );
                        int utcInt  = (int)utc;
                        _lastHour   = ( ( utcInt ) / 10000 ) % 100;
                        _lastMinute = ( ( utcInt ) / 100 ) % 100;
                        _lastSecond = ( ( utcInt ) ) % 100;
                        _lastMillis = (int)(utc % 1.0f);
                        
                        _lastYear   = year;
                        _lastMonth  = month;
                        _lastDay    = day;
                        
                        AddNewTimestamp( nmeaLine.LineId, new DateTime(
                            _lastYear, _lastMonth, _lastDay,
                            _lastHour, _lastMinute, _lastSecond, _lastMillis ) );
                    } catch {}
                }
            }
        }
        
        public static void CorrectFirstDot(
            ref DateTime dotTimestampBase,
            TimeSpan dotDeltaTime,
            DateTime timestampLeft,
            DateTime timestampRight)
        {
            try {
                if ( ( timestampLeft - dotTimestampBase ).Ticks < dotDeltaTime.Ticks/2 ) {
                    while ( dotTimestampBase < timestampLeft ) {
                        dotTimestampBase += new TimeSpan( dotDeltaTime.Ticks / 2 );
                    }
                    dotTimestampBase -= dotDeltaTime;
                }
            } catch {}
        }
        
        public static int CorrectMinorDotsNumber(TimeSpan dotDeltaTime) {
            int numberGridMinorDots = 2;
            long[] timebaseStepsSeconds = {
                24*60*60, //! d h,
                   60*60, //! 1 h,
                    1*60, //! 2 min,
                       1, //! 1 s
            };
            
            int idx = 0;
            for ( idx = 0; idx < timebaseStepsSeconds.Length; idx++ ) {
                if ( dotDeltaTime.TotalSeconds < timebaseStepsSeconds[idx] ) { continue; }
                break;
            }
            TimeSpan scaleBaseStep = new TimeSpan(0, 0, 1); // 1 [s]
            scaleBaseStep = new TimeSpan( scaleBaseStep.Ticks * timebaseStepsSeconds[idx] );
            int numOfBaseStepsInStep = (int)( dotDeltaTime.Ticks / scaleBaseStep.Ticks );
            
            for ( numberGridMinorDots = 3; numberGridMinorDots < 6; numberGridMinorDots++ ) {
                if ( ( numOfBaseStepsInStep % numberGridMinorDots ) == 0 ) { break; }
            }
            
            return numberGridMinorDots;
        }
        
    }
}
