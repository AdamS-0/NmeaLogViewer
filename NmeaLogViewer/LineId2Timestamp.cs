/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 13.12.2026
 * Time: 14:35
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NmeaLogViewer {
    public class LineId2Timestamp {
        private static Regex _rgxGga = new Regex( "\\$G.GGA,(?<Utc>.*?),", RegexOptions.Compiled );
        private static Regex _rgxZda = new Regex( "\\$G.ZDA,(?<Utc>.*?),(?<Day>.*?),(?<Month>.*?),(?<Year>.*?),", RegexOptions.Compiled );
        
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
        
        public bool FoundAnyTimestamps() {
            if ( _timestamps == null ) { return false; }
            return _timestamps.Count > 0;
        }
        
        public TimeSpan GetTimespan( out DateTime timestampLow, out DateTime timestampHigh ) {
            TimeSpan _span = new TimeSpan(0, 0, 0);
            timestampLow = new DateTime();
            timestampHigh = new DateTime();
            if ( _timestamps == null ) { return _span; }
            if ( _timestamps.Count < 2 ) { return _span; }
            timestampLow = _timestamps[0];
            timestampHigh = _timestamps[_timestamps.Count - 1];
            _span = timestampHigh - timestampLow;
            return _span;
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
            Clear();
            foreach( NmeaLine nmeaLine in nmeaLines ) {
                if ( nmeaLine.Nmea == null ) { continue; }
                if ( nmeaLine.Nmea.Length == 0 ) { continue; }
                
                if ( ( nmeaLine.Nmea.IndexOf("GGA", StringComparison.Ordinal) == -1 ) &&
                     ( nmeaLine.Nmea.IndexOf("ZDA", StringComparison.Ordinal) == -1 ) )
                { continue; }
                
                Match match;
                if ( ( match = _rgxGga.Match( nmeaLine.Nmea ) ).Success ) {
                    try {
                        double utc   = Convert.ToSingle( match.Groups["Utc" ].Value.ToString().Replace('.', ',') );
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
                        
                        double utc   = Convert.ToSingle( match.Groups["Utc" ].Value.ToString().Replace('.', ',') );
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
