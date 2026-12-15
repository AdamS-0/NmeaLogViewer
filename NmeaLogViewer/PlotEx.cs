/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 2.12.2026
 * Time: 17:10
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NmeaLogViewer {
    /// <summary>
    /// Description of PlotEx.
    /// </summary>
    public partial class PlotEx : UserControl {
        double _valMin = double.MaxValue;
        double _valMax = double.MinValue;
        double _mean = 0;
        double _stdDev = 0;
        int _noSamples = 0;
        
        VisBox.PlotCursor _plotCursorMean       = new VisBox.PlotCursor(0, VisBox.PlotCursor.PlotCursorDirection.Horizontal);
        public VisBox.PlotCursor PlotCursorHor  = new VisBox.PlotCursor(0, VisBox.PlotCursor.PlotCursorDirection.Horizontal);
        
        Splitter _splitterMainHist = new Splitter();
        VisBox.Plot plotMain = new VisBox.Plot();
        public VisBox.Plot plotHist = new VisBox.Plot();
        
        public VisBox.Plot plot {
            get { return plotMain; }
            set { plotMain = value; }
        }
        
        private List<double> _histX = new List<double>();
        private List<double> _histY = new List<double>();
        VisBox.Series _seriesHist;
        
        private bool _showHist = false;
        public bool ShowHistogram {
            get { return _showHist; }
            set {
                _showHist = value;
                plotHist.Visible = _showHist;
            }
        }
        
        private bool _showStats = false;
        public bool ShowStatistic {
            get { return _showHist; }
            set {
                _showStats = value;
                _lblStatictics.Visible = _showStats;
                UpdateStats( (double)plotMain.AxisLimitsX.Min, (double)plotMain.AxisLimitsX.Max );
                _plotCursorMean.Show = _showStats;
            }
        }
        
        private static int _histPlotWidth = 100;
        public int HistPlotWidth {
            get { return _histPlotWidth; }
            set {
                _histPlotWidth = value;
                plotHist.Width = _histPlotWidth;
            }
        }
        
        
        private int _histGroupNo = 100;
        public int GroupNo {
            get { return _histGroupNo; }
            set {
                _histGroupNo = value;
                if ( _histGroupNo < 1 ) { _histGroupNo = 1; }
            }
        }
        
        public PlotEx() {
            InitializeComponent();
            _seriesHist = new VisBox.Series( ref _histX, ref _histY, new VisBox.Marker(Color.Red, ' '), new Pen( Color.Indigo ) );
            plotMain.Dock = DockStyle.Fill;
            plotHist.Dock = DockStyle.Right;
            
            plotHist.AxisLimitsY = plotMain.AxisLimitsY;
            plotHist.AxisLimitsX.Autoscale = true;
            plotHist.AxisLimitsX.AutoscaleMargin = 0.1f;
            
            plotHist.gridX.Autoscale = true;
            plotHist.gridY.Autoscale = true;
            plotHist.gridY.ShowLables= false;
            
            plotHist.Width = _histPlotWidth;
            
            plotHist.AddSeries( ref _seriesHist );
            
            _splitterMainHist.Dock = DockStyle.Right;
            _splitterHistLblStat.Dock = DockStyle.Right;
            
            _lblStatictics.Dock = DockStyle.Right;
            
            Controls.Add( plotMain );
            Controls.Add( _splitterMainHist );
            Controls.Add( plotHist );
            Controls.Add( _splitterHistLblStat );
            Controls.Add( _lblStatictics );
            
            plotMain.BringToFront();
            
            _plotCursorMean.LineColor = Color.Fuchsia;
            plotHist.Cursors.Add( _plotCursorMean );
            plotMain.Cursors.Add( _plotCursorMean );
            
            /* Add unique horizontal cursor */
            PlotCursorHor.LineColor = Color.OrangeRed;
            PlotCursorHor.Show = false;
            plot.Cursors.Add( PlotCursorHor );            
            plotHist.Cursors.Add( PlotCursorHor );

        }
        
        private void UpdateLblStats() {
            _lblStatictics.Text = "Statistic:\n" +
                "Samples: " + _noSamples + "\n" +
                "Min: " + _valMin + "\n" +
                "Max: " + _valMax + "\n" +
                "Mean: " + _mean + "\n" +
                "StdDev: " + _stdDev + "\n";
        }
        
        public void UpdateHist(double tagXMin, double tagXMax) {
            if ( _histGroupNo < 1 ) { _histGroupNo = 1; }
            
            if ( _histX == null )   { _histX = new List<double>( _histGroupNo ); }
            else                    { _histX.Clear(); }
            if ( _histY == null )   { _histY = new List<double>( _histGroupNo ); }
            else                    { _histY.Clear(); }
            
            for ( int idx = 0; idx < _histGroupNo; idx++ ) { _histX.Add( 0 ); }
            
            double histGroupLength = (double)( ( plotMain.AxisLimitsY.Max - plotMain.AxisLimitsY.Min ) / ( _histGroupNo ) );
            for ( int idx = 0; idx < _histGroupNo; idx++ ) {
                _histY.Add( (double)( plotMain.AxisLimitsY.Min + histGroupLength*( idx + 0.5f ) ) );
            }
            
            plotHist.Title = " Hist [" + _histGroupNo + "]";
            
            if ( plotMain.Series == null ) { return; }
            if ( plotMain.Series.Count == 0 ) { return; }
            if ( plotMain.Series[0].dataX.Count != plotMain.Series[0].dataY.Count ) { return; }
            
            if ( _showHist ) {
                double dataXi = 0.0f, dataYi = 0.0f;
                for ( int idx = 0; idx < plotMain.Series[0].dataX.Count; idx++ ) {
                    dataXi = plotMain.Series[0].dataX[idx];
                    if ( dataXi < tagXMin ) { continue; }
                    if ( dataXi > tagXMax ) { continue; }
                    dataYi = plotMain.Series[0].dataY[idx];
                    if ( dataYi < plotMain.AxisLimitsY.Min ) { continue; }
                    if ( dataYi > plotMain.AxisLimitsY.Max ) { continue; }
                    /* This data point is currently on a plot */
                    double dY = (double)( plotMain.Series[0].dataY[idx] - plotMain.AxisLimitsY.Min );
                    int grpId = (int)( dY / histGroupLength );
                    if ( grpId >= _histGroupNo  ) { grpId = _histGroupNo - 1; }
                    if ( grpId < 0              ) { grpId = 0; }
                    _histX[grpId]++;
                }
                plotHist.Refresh();
                
                int totalNumberOfDrawnDots = 0;
                for ( int idx = 0; idx < _histX.Count; idx++ ) {
                    totalNumberOfDrawnDots += (int)_histX[idx];
                }
                plotHist.Title += " |" + totalNumberOfDrawnDots + "|";
            }
            
            if ( _showStats ) { UpdateStats( tagXMin, tagXMax ); }
        }
        
        public void UpdateStats(double tagXMin, double tagXMax) {
            if ( plotMain.Series == null ) { return; }
            if ( plotMain.Series.Count == 0 ) { return; }
            if ( plotMain.Series[0].dataX.Count != plotMain.Series[0].dataY.Count ) { return; }
            
            _valMin = double.MaxValue;
            _valMax = double.MinValue;
            _mean = 0;
            _stdDev = 0;
            _noSamples = 0;
            double dataXi = 0.0f, dataYi = 0.0f;
            double valI = 0;
            for ( int idx = 0; idx < plotMain.Series[0].dataX.Count; idx++ ) {
                dataXi = plotMain.Series[0].dataX[idx];
                if ( dataXi < tagXMin ) { continue; }
                if ( dataXi > tagXMax ) { continue; }
                dataYi = plotMain.Series[0].dataY[idx];
                if ( dataYi < plotMain.AxisLimitsY.Min ) { continue; }
                if ( dataYi > plotMain.AxisLimitsY.Max ) { continue; }
                /* This data point is currently on a plot */
                _noSamples++;
                if ( _valMin > dataYi ) { _valMin = dataYi; }
                if ( _valMax < dataYi ) { _valMax = dataYi; }
                _mean += dataYi;
                valI = dataYi;
                _stdDev += valI * valI;
            }
            _mean /= _noSamples;
            _stdDev = Math.Sqrt( _stdDev/_noSamples - ( _mean * _mean ));
            
            _plotCursorMean.Value = (double)_mean;
            UpdateLblStats();
        }
    }
}
