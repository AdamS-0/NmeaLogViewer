/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 03.10.2026
 * Time: 18:30
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using VisBox;


namespace NmeaLogViewer {
    
    /// <summary>
    /// Description of LogView.
    /// </summary>
    public partial class LogView : Form {
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(System.Windows.Forms.Keys vKey);
        
        public delegate void RequestRegexesEvent(LogView sender);
        public event RequestRegexesEvent RequestRegexes;
        
        List<RegexOption> _rgxs = new List<RegexOption>();
        LineId2Timestamp _timestamps = new LineId2Timestamp();
            
        PlotCursor cursorVert = new PlotCursor( 0, PlotCursor.PlotCursorDirection.Vertical );
        
        VisBox.AxisLimits _axisLimitsX = new VisBox.AxisLimits();
        VisBox.Grid _gridX = new VisBox.Grid();
        VisBox.Grid _gridMinorX = new VisBox.Grid();
        
        int _linesNo = 0;
        
        Timer _timerRefresh = new Timer();
        
        enum GridXLabelType {
            LineId,
            Utc,
            UtcAligned,
        }
        
        private GridXLabelType _gridXLabelType {
            get { return (GridXLabelType)cmbBxGridXLabelType.SelectedIndex; }
        }
        
        public LogView(string fileName = "") {
            InitializeComponent();
            initCommonGridX();
            
            pCharts.Top = 0;
            pCharts.Left = 0;
            pCharts.MouseWheel += plot_MouseWheel;
            updatePChartsWidth();
            updateVScrlBrCharts();
            Text = "LogView: " + fileName;
            nudLineStart.Value = 0;
            nudLineStop.Value = 10;
            hScrlBrView.MouseWheel += hScrlBr_mouseWheel;
            vScrlBrCharts.MouseWheel += VScrlBrCharts_mouseWheel;
            InitCmbBxBoundCursorValues();
            InitCmbBxGridXLabelTypeValues();
        }
        
        private void initCommonGridX() {
            _gridX.Autoscale    = false;
            _gridX.ShowLables   = true;
            _gridX.GridOn       = true;
            _gridX.Format       = "0";
            
            _gridMinorX.GridOn      = true;
            _gridMinorX.ShowLables  = false;
            _gridMinorX.Autoscale   = false;
            _gridMinorX.ScaleFactor = 0.25f;
            
        }
        
        private void InitCmbBxBoundCursorValues() {
            cmbBxCursorBound.Items.Clear();
            cmbBxCursorBound.Items.AddRange( Enum.GetNames(typeof(Plot.PlotCursorBound)) );
            cmbBxCursorBound.SelectedIndex = (int)Plot.PlotCursorBound.TO_NEAREST_1D_X;
            int maxWidth = 0;
            foreach (var item in cmbBxCursorBound.Items) {
                int width = TextRenderer.MeasureText(
                    item.ToString(),
                    cmbBxCursorBound.Font
                ).Width;

                if (width > maxWidth) maxWidth = width;
            }
            cmbBxCursorBound.ComboBox.Width = maxWidth + 20;
        }
        
        private void InitCmbBxGridXLabelTypeValues() {
            cmbBxGridXLabelType.Items.Clear();
            cmbBxGridXLabelType.Items.AddRange( Enum.GetNames(typeof(GridXLabelType)) );
            cmbBxGridXLabelType.SelectedIndex = (int)GridXLabelType.LineId;
            int maxWidth = 0;
            foreach (var item in cmbBxGridXLabelType.Items) {
                int width = TextRenderer.MeasureText(
                    item.ToString(),
                    cmbBxGridXLabelType.Font
                ).Width;

                if (width > maxWidth) maxWidth = width;
            }
            cmbBxGridXLabelType.ComboBox.Width = maxWidth + 20;
        }
        
        public void BindRegexes( ref LineId2Timestamp timestamps, ref List<RegexOption> rgxs, int linesNo ) {
            _rgxs = null; _timestamps = null;
            
            _timestamps = timestamps;
            _rgxs = rgxs;
            MainForm.FillTreeViewWithRegexes( ref trVwData, ref _rgxs );
            
            nudLineStart.Maximum = linesNo;
            nudLineStop.Maximum = linesNo;
            
            nudLineStart.Value = 0;
            nudLineStop.Value = linesNo;
            
            _linesNo = linesNo;
            
            hScrlBrView.Minimum = 0;
            hScrlBrView.Maximum = linesNo;
            hScrlBrView.LargeChange = linesNo;
            _axisLimitsX.Min = hScrlBrView.Minimum;
            _axisLimitsX.Max = hScrlBrView.Maximum;
            btnSyncData.BackColor = SystemColors.Control;
            
            _timerRefresh.Interval = 50;
            _timerRefresh.Tick += _timerRefresh_Tick;
            _timerRefresh.Start();
        }
        
        
        void LogViewFormClosing(object sender, FormClosingEventArgs e) {
              
        }
        
        void LogViewFormClosed(object sender, FormClosedEventArgs e) {
            _rgxs = null;
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) {
                    control.Dispose();
                    continue;
                }
                PlotEx plotEx = control as PlotEx;
                try {
                    plotEx.plot.Dispose();
                    plotEx.plotHist.Dispose();
                } catch {}
            }
            
            this.Dispose();
        }
        
        private bool _requiredRefresh = false;
        private bool _requiredRefreshForce = false;
        private DateTime _requestRefreshStart = DateTime.Now;
        private TimeSpan _lastRefreshingTime = new TimeSpan( 0 );
        private TimeSpan _timeSpanMaxAllowed = new TimeSpan(0, 0, 0, 0, 500);
        private void RequestRefresh(bool forceRefresh = false) {
            _requestRefreshStart = DateTime.Now;
            _requiredRefresh = true;
            _requiredRefreshForce |= forceRefresh;
        }
        
        void _timerRefresh_Tick(object sender, EventArgs e) {
            updateCursor();
            if ( !_requiredRefresh ) { return; }
            
            if ( _lastRefreshingTime.TotalMilliseconds > _timeSpanMaxAllowed.TotalMilliseconds ) {
                if ( ( DateTime.Now - _requestRefreshStart ).TotalMilliseconds < 500 ) { return; }
            }
            
            Stopwatch sw = new Stopwatch();
            sw.Start();
            updateGridX();
            this.RefreshPlots();
            sw.Stop();
            _lastRefreshingTime = sw.Elapsed;
            lblRefreshTime.Text = _lastRefreshingTime.ToString();
            _requiredRefresh = false;
        }
        
        private bool _lastPressedLShift = false;
        private void updateCursor() {
            bool LCtrlPressed = false;
            bool LShiftPressed = false;
            
            if( GetAsyncKeyState( Keys.LShiftKey ) != 0 ) { LShiftPressed = true; }
            
            if ( LShiftPressed ) {
                if ( GetAsyncKeyState( Keys.LControlKey  ) != 0 ) { LCtrlPressed = true; }
                Cursor = LCtrlPressed ? Cursors.SizeWE : Cursors.NoMoveHoriz;
            } else {
                if ( _lastPressedLShift ) { Cursor = Cursors.Arrow; }
            }
            _lastPressedLShift = LShiftPressed;
        }
        
        private void updateGridX() {
            /* Calculate new labels for GridX! */
            if ( _gridX == null ) { return; }
            
            if ( _gridX.Dots == null ) { _gridX.Dots = new List<GridDot>(); }
            _gridX.Dots.Clear();
            
            if ( _gridX == null ) {
                _gridX = new Grid();
                initCommonGridX();
            } else if ( _gridX.Pen == null ) {
                _gridX = new Grid();
                initCommonGridX();
            }
            
            if ( _gridMinorX == null ) {
                _gridMinorX = new Grid();
                initCommonGridX();
            } else if ( _gridMinorX.Pen == null ) {
                _gridMinorX = new Grid();
                initCommonGridX();
            }
            
            _gridX.ReCalculateGrid(_axisLimitsX.Min, _axisLimitsX.Max);
            
            if ( _gridMinorX == null ) { _gridMinorX = new Grid(); }
            if ( _gridMinorX.Dots == null ) { _gridMinorX.Dots = new List<GridDot>(); }
            _gridMinorX.Dots.Clear();
            _gridMinorX.ReCalculateGrid(_axisLimitsX.Min, _axisLimitsX.Max, _gridMinorX.ScaleFactor);
            
            if ( _gridXLabelType == GridXLabelType.LineId ) { return; }
            /* User requested to use UTC tiem tag instead of LineId, so we need to
             * replace currently existing with UTC in format "DD HH:MM:ss.fff" */
            
            if ( _timestamps == null ) { return; }
            
            if ( _gridXLabelType == GridXLabelType.UtcAligned ) {
                _timestamps.GetTimestampsForGridDots( ref _gridX, ref _gridMinorX, txtBxUtcFormat.Text, _axisLimitsX );
            } else {
                _timestamps.GetTimestampsForGridDots( ref _gridX, txtBxUtcFormat.Text );
            }
            
        }
        
        bool _internalChange = false;
        private void hScrlBr_mouseWheel(object sender, MouseEventArgs e) {
            OnScroll( e.Delta, false, scrollHorizontal: true );
        }

        void plot_MouseWheel(object sender, MouseEventArgs e) {
            OnScroll( e.Delta );
        }
        
        private void OnScroll(int mouseWheelDelta, bool scrollVertical = false, bool scrollHorizontal = false) {
            bool LShiftPressed = false;
            
            if ( GetAsyncKeyState( Keys.LShiftKey ) != 0 ) { LShiftPressed = true; }
            LShiftPressed |= scrollHorizontal;
            
            if ( scrollVertical ) { LShiftPressed = false; }
            
            if ( LShiftPressed ) {
                /* MouseWheel operates on horizontal axis */
                OnScroll_horizontal( mouseWheelDelta );
            } else {
                /* MouseWheel operates on vertical axis */
                OnScroll_vertical( mouseWheelDelta );
            }
            
        }
        
        private void OnScroll_horizontal(int mouseWheelDelta) {
            bool LCtrlPressed = false;
            if( GetAsyncKeyState( Keys.LControlKey  ) != 0 ) { LCtrlPressed = true; }
            
            int xMin = hScrlBrView .Value;
            int xDst = hScrlBrView .LargeChange;
            
            int xMax = xMin + xDst;
            int xZoomPoint = ( xMax + xMin ) / 2;
            float xZoomPointOffsetMin = 0.5f;
            
            if ( !float.IsNaN( cursorVert.Value ) ) {
                xZoomPoint = (int)(cursorVert.Value );
                xZoomPointOffsetMin = (float)( xZoomPoint - xMin ) / xDst;
            }
            
            if ( LCtrlPressed ) {
                /* Zoom in/out */
                if ( mouseWheelDelta < 0 )  { xDst = ( xDst * 11 ) / 10; }
                else                        { xDst = ( xDst *  9 ) / 10; }
                if ( xDst < 10 ) { xDst = 10; }
            } else {
                /* Move */
                xZoomPoint += ( ( mouseWheelDelta > 0 ? -1 : 1 ) * hScrlBrView.LargeChange / 8 );
            }
            
            if ( xDst >= _linesNo ) { xDst = _linesNo - 1; }
            
            xMin = (int)(xZoomPoint - xDst * xZoomPointOffsetMin);
            if ( xMin < 0 ) { xMin = 0; }
            xMax = xMin + xDst;
            if ( xMax >= _linesNo ) {
                xMax = _linesNo;
                xMin = xMax - xDst;
            }
            
            _internalChange = true;
            hScrlBrView .Value = (int)xMin;
            hScrlBrView .LargeChange = (int)xDst;
            
            _axisLimitsX.Min = (float)( hScrlBrView.Value );
            _axisLimitsX.Max = _axisLimitsX.Min + (float)( hScrlBrView.LargeChange );
            nudLineStart.Value = (int)_axisLimitsX.Min;
            nudLineStop .Value = (int)_axisLimitsX.Max;
            _internalChange = false;
            RequestRefresh( forceRefresh: true);
        }
        
        private void OnScroll_vertical(int mouseWheelDelta) {
            int newVScrlValue = vScrlBrCharts.Value;
            int delta = mouseWheelDelta > 0 ? -1 : 1;
            newVScrlValue += ( delta * pChartsParent.Height )/6;
            
            int upperLimit = vScrlBrCharts.Maximum - pChartsParent.Height;
            if ( newVScrlValue >= upperLimit ) { newVScrlValue = upperLimit; }
            if ( newVScrlValue < 0 ) { newVScrlValue = 0; }
            vScrlBrCharts.Value = newVScrlValue;
            
        }
        
        void NudLineStartValueChanged ( object sender, EventArgs e ) {
//            if ( !_internalChange ) {
//                _internalChange = true;
//                _axisLimitsX.Min = (float)(nudLineStart.Value);
//                hScrlBrView.Value = (int)_axisLimitsX.Min;
//                hScrlBrView.LargeChange = (int)_axisLimitsX.Max - (int)_axisLimitsX.Min;
//                RefreshPlots();
//                _internalChange = false;
//            }
        }
        
        void NudLineStopValueChanged ( object sender, EventArgs e ) {
//            if ( !_internalChange ) {
//                _internalChange = true;
//                _axisLimitsX.Max = (float)(nudLineStop.Value);
//                hScrlBrView.Value = (int)_axisLimitsX.Min;
//                hScrlBrView.LargeChange = (int)_axisLimitsX.Max - (int)_axisLimitsX.Min;
//                RefreshPlots();
//                _internalChange = false;
//            }
        }
        
        void HScrlBrViewValueChanged(object sender, EventArgs e) {
            if ( !_internalChange ) {
                _axisLimitsX.Min = (float)( hScrlBrView.Value );
                _axisLimitsX.Max = _axisLimitsX.Min + (float)( hScrlBrView.LargeChange );
                try { nudLineStart.Value = (int)_axisLimitsX.Min; } catch {}
                try { nudLineStop .Value = (int)_axisLimitsX.Max; } catch {}
                if ( !_internalChange ) { RequestRefresh( forceRefresh: true); }
            }
        }
        
        void PropagateCheck(TreeNode node, bool newState) {
            for ( int idxChild = 0; idxChild < node.Nodes.Count; idxChild++ ) {
                node.Nodes[idxChild].Checked = newState;
                if ( node.Nodes[idxChild].Nodes.Count > 0 ) {
                    PropagateCheck(node.Nodes[idxChild], newState);
                }
            }
        }
        
        bool nowFirstCheck = false;
        void TrVwDataAfterCheck(object sender, TreeViewEventArgs e) {
            PropagateCheck( e.Node, e.Node.Checked );
            if ( !nowFirstCheck ) {
//                nowFirstCheck = true;
//                WhenCheckedChanged();
//                nowFirstCheck = false;
            }
        }
        
        void TrVwDataAfterSelect ( object sender, TreeViewEventArgs e ) {
            
        }
        
        private void TryAddDataWhenChecked( ref TreeNode node, ref bool isFirstPlot, string strDataTitle = "" ) {
            if ( node.Nodes.Count > 0 ) {
                for ( int idx = 0; idx < node.Nodes.Count; idx++ ) {
                    TreeNode nodeChild = node.Nodes[idx];
                    TryAddDataWhenChecked( ref nodeChild, ref isFirstPlot,
                                          strDataTitle + ( strDataTitle.Length == 0 ? "" : " - " ) + node.Text );
                }
            } else if ( node.Checked ) {
                if ( node.Tag != null ) {
                    NodeSeries nodeSer = node.Tag as NodeSeries;
                    VisBox.Plot plot = AddNewPlot( ref nodeSer.DataX, ref nodeSer.DataY, ref isFirstPlot, strDataTitle + " - " + node.Text );
                    if ( ( plot != null ) && ( nodeSer.Dict.Key.Count > 0 ) ) {
                        plot.gridY.Autoscale = false;
                        plot.AxisLimitsY.Autoscale = false;
                        plot.gridY.Dots.Clear();
                        
                        for( int idx = 0; idx < nodeSer.Dict.Key.Count; idx++ ) {
                            plot.gridY.Dots.Add(
                                new VisBox.GridDot( nodeSer.Dict.Key[idx],
                                                    nodeSer.Dict.Name[idx] ) );
                        }
                    }
                    
                    if ( chkBxPlotDiff.Checked ) {
                        List<float> dataDiffY = new List<float>(nodeSer.DataY.Count);
                        dataDiffY.Add(0);
                        for ( int idx = 1; idx < nodeSer.DataY.Count; idx++ ) {
                            dataDiffY.Add( nodeSer.DataY[idx] - nodeSer.DataY[idx - 1] );
                        }
                            
                        VisBox.Plot plotDiff = AddNewPlot( ref nodeSer.DataX, ref dataDiffY,
                                                          ref isFirstPlot, strDataTitle + " - " + node.Text + " - Diff" );

                    }
                    
                }
            }
        }
        
        private void WhenCheckedChanged() {
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                try {
                    plotEx.Dispose();
                } catch {}
            }
            
            pCharts.Controls.Clear();
            bool isFirstPlot = true;
            
            pCharts.SuspendLayout();
            
            for ( int idx = 0; idx < trVwData.Nodes.Count; idx++ ) {
                TreeNode nodeChild = trVwData.Nodes[idx];
                TryAddDataWhenChecked( ref nodeChild, ref isFirstPlot );
            }
            updatePChartsHeight();
            vScrlBrCharts.Value = 0;
            /* Resume layouts forces to RefreshPlots by changing its sizes */
            pCharts.ResumeLayout();
        }
        
        
        void plot_MouseEnter(object sender, EventArgs e) {
            if ( sender.GetType() != typeof(VisBox.Plot) ) { return; }
            Plot plot = sender as Plot;
            if ( plot.Tag == null ) { return; }
            if ( plot.Tag.GetType() != typeof(PlotEx) ) { return; }
            ((PlotEx)(plot.Tag)).PlotCursorHor.Show = true;
        }
        
        void plot_MouseLeave(object sender, EventArgs e) {
            if ( sender.GetType() != typeof(VisBox.Plot) ) { return; }
            Plot plot = sender as Plot;
            if ( plot.Tag == null ) { return; }
            if ( plot.Tag.GetType() != typeof(PlotEx) ) { return; }
            ((PlotEx)(plot.Tag)).PlotCursorHor.Show = false;
        }
        
        void plot_MouseMove(object sender, MouseEventArgs e) {
            if ( sender.GetType() != typeof(VisBox.Plot) ) { return; }
            /* This is Plot! */
            Plot plot = sender as Plot;
            PointF cursorData = plot.GetCursorData(
                (Plot.PlotCursorBound)cmbBxCursorBound.SelectedIndex
               );
            cursorVert.Value = cursorData.X;
            RequestRefresh();
            if ( ( ( _gridXLabelType == GridXLabelType.Utc ) ||
                   ( _gridXLabelType == GridXLabelType.UtcAligned ) ) &&
                 !double.IsNaN( cursorData.X ) && !double.IsNaN( cursorData.Y ) )
            {
                lblCursorData.Text = "Cursor: {X=" + cursorData.X + "(" +
                    _timestamps.GetTimestampFromLineId( (int)cursorData.X, txtBxUtcFormat.Text ) +
                    "), Y=" + cursorData.Y + "}";
            } else {
                lblCursorData.Text = "Cursor: {X=" + cursorData.X + ", Y=" + cursorData.Y + "}";
            }
            
            if ( plot.Tag == null ) { return; }
            if ( plot.Tag.GetType() != typeof(PlotEx) ) { return; }
            ((PlotEx)(plot.Tag)).PlotCursorHor.Value = cursorData.Y;
        }

        void HandleRequiredRefreshEvent(object sender) {
            _requiredRefreshForce = true;
            RequestRefresh();
        }
        
        private VisBox.Plot AddNewPlot( ref List<float> dataX, ref List<float> dataY, ref bool isFirstPlot, string plotTitle = "" ) {
            if ( dataX == null ) { return null; }
            if ( dataY == null ) { return null; }
            
            if ( dataX.Count != dataY.Count ) { return null; }
            if ( dataY.Count <= 0 ) { return null; }
            
            PlotEx plotEx = new PlotEx();
            plotEx.ShowHistogram = chkBxShowHist.Checked;
            plotEx.ShowStatistic = chkBxPlotStats.Checked;
            
            VisBox.Series s1 = new VisBox.Series( ref dataX, ref dataY, new VisBox.Marker(Color.MediumBlue, ' '), new Pen( Color.RoyalBlue ) );
            s1.Marker.Symbol = chkBxShowMarker.Checked ? '+' : ' ';
            
            VisBox.Plot plot = plotEx.plot;
            plot.Title = plotTitle;
            
            plot.AxisLimitsX        = _axisLimitsX;
            
            if ( _gridX == null ) {
                _gridX = new Grid();
                initCommonGridX();
            } else if ( _gridX.Pen == null ) {
                _gridX = new Grid();
                initCommonGridX();
            }
            
            if ( _gridMinorX == null ) {
                _gridMinorX = new Grid();
                initCommonGridX();
            } else if ( _gridMinorX.Pen == null ) {
                _gridMinorX = new Grid();
                initCommonGridX();
            }
            
            
            plot.gridX = _gridX;
            plot.gridXminor = _gridMinorX;
            
            plot.gridY.Format       = "0.0000";
            plot.gridY.ShowLables   = true;
            plot.gridY.LabelColor   = Color.DarkMagenta;
            plot.gridY.LineColor    = Color.SlateGray;
            plot.gridY.Autoscale    = true;
            isFirstPlot = false;
            
            plot.RequiredRefresh += HandleRequiredRefreshEvent;
            
            plotEx.plotHist.gridX.LineColor         = Color.SlateGray;
            plotEx.plotHist.gridY.LineColor         = Color.SlateGray;
            plotEx.plotHist.gridX.GridOn            = true;
            plotEx.plotHist.gridX.ShowLables        = true;
            plotEx.plotHist.gridX.Format            = "0";
            plotEx.plotHist.gridXminor.GridOn       = true;
            plotEx.plotHist.gridXminor.ShowLables   = false;
            plotEx.plotHist.gridXminor.Autoscale    = true;
            plotEx.plotHist.gridXminor.ScaleFactor  = 0.5f;
            plotEx.plotHist.SizeChanged += plotEx_plotHist_SizeChanged;
            plotEx._lblStatictics.SizeChanged += plotEx_lblStatictics_SizeChanged;;
            
            /* Add cursors */
            plot.MouseMove += plot_MouseMove;
            plot.MouseEnter += plot_MouseEnter;
            plot.MouseLeave += plot_MouseLeave;
            plotEx.plot.Tag = plotEx;
            
            /* Add common vertical cursor */
            plot.Cursors.Add( cursorVert );
            
            double fMin = 0.0f;
            double fMax = 0.0f;
            
            if ( dataY.Count > 0 ) {
                fMin = dataY.Min();
                fMax = dataY.Max();
            }
            
            double deltaY = Math.Abs( fMax - fMin );
            if ( deltaY == 0.0 ) {
                deltaY = 1;
            }
            
            fMin -= 0.1f*deltaY;
            fMax += 0.1f*deltaY;
            
            plot.AxisLimitsY.Min = fMin;
            plot.AxisLimitsY.Max = fMax;
            
            plot.AddSeries( ref s1 );
            plotEx.Dock = DockStyle.Top;
            pCharts.Controls.Add( plotEx );
            plotEx.BringToFront();
            plotEx.Resize += Plot_SizeChanged;
            plot.MouseWheel += plot_MouseWheel;;
            
            Splitter splitter = new Splitter();
            pCharts.Controls.Add( splitter );
            splitter.Dock = DockStyle.Top;
            splitter.Height = 5;
            splitter.BringToFront();
            
            _requiredRefreshForce = true;
            
            return plot;
        }
        
        private void RefreshPlots() {
            pCharts.SuspendLayout();
            
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                control.SuspendLayout();
            }
            
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                try {
                    plotEx.plot.Draw(chkBxRequiredRefreshEverytime.Checked | _requiredRefreshForce);
                    if ( _requiredRefreshForce ) {
                        plotEx.UpdateHist( (float)plotEx.plot.AxisLimitsX.Min, (float)plotEx.plot.AxisLimitsX.Max );
                    }
                    plotEx.plotHist.Draw(chkBxRequiredRefreshEverytime.Checked | _requiredRefreshForce);
                } catch {}
            }
            _requiredRefreshForce = false;
            
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                control.ResumeLayout();
            }
            
            pCharts.ResumeLayout();
        }
        
        void plotEx_lblStatictics_SizeChanged(object sender, EventArgs e) {
            Label lblSender = sender as Label;
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                if ( plotEx._lblStatictics == lblSender ) { continue; }
                plotEx._lblStatictics.Width = lblSender.Width;
            }
            _requiredRefreshForce = true;
            RequestRefresh();
        }
        
        void plotEx_plotHist_SizeChanged(object sender, EventArgs e) {
            Plot plotSender = sender as Plot;
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                if ( plotEx.plotHist == plotSender ) { continue; }
                plotEx.HistPlotWidth = plotSender.Width;
            }
            _requiredRefreshForce = true;
            RequestRefresh();
        }
        
        void BtnRefreshClick ( object sender, EventArgs e ) {
            WhenCheckedChanged();
        }
        
        void PChartsSizeChanged ( object sender, EventArgs e ) {
            RequestRefresh();
        }
        
        void Plot_SizeChanged ( object sender, EventArgs e ) {
            if ( sender.GetType() != typeof( PlotEx ) ) { return; }
            RequestRefresh();
            updatePChartsHeight();
        }
        
        void BtnSyncDataClick(object sender, EventArgs e) {
            if ( RequestRegexes != null ) { RequestRegexes(this); }
        }
        
        
        void ChkBxShowMarkerCheckedChanged(object sender, EventArgs e) {
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                try {
                    if ( plotEx.plot.Series == null ) { continue; }
                    foreach( VisBox.Series ser in plotEx.plot.Series ) {
                        ser.Marker.Symbol = chkBxShowMarker.Checked ? '+' : ' ';
                    }
                } catch {}
            }
            RequestRefresh( forceRefresh: true );
        }
        
        void ChkBxShowHistCheckedChanged(object sender, EventArgs e) {
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                plotEx.ShowHistogram = chkBxShowHist.Checked;
            }
            RequestRefresh(true);
        }
        
        void ChkBxPlotStatsCheckedChanged(object sender, EventArgs e) {
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                plotEx.ShowStatistic = chkBxPlotStats.Checked;
            }
            RequestRefresh(true);
        }
        
        void ChkBxPlotDiffCheckedChanged(object sender, EventArgs e) {
            _requiredRefreshForce = true;
            WhenCheckedChanged();
        }
        
        public void NewDataAvailable() {
            btnSyncData.BackColor = Color.Yellow;
        }
        
        
        void PChartsParentResize(object sender, EventArgs e) {
            updatePChartsWidth();
            updateVScrlBrCharts();
        }
        
        void VScrlBrCharts_mouseWheel(object sender, MouseEventArgs e) {
            OnScroll( e.Delta, scrollVertical: true );
        }
        
        private void updatePChartsWidth() {
            pCharts.Width = pChartsParent.Width;
        }
        
        private void updatePChartsHeight() {
            int totalHeight = 0;
            foreach( Control ctrl in pCharts.Controls ) {
                totalHeight += ctrl.Height;
            }
            pCharts.Height = totalHeight + 200;
            updateVScrlBrCharts();
        }
        
        private void updateVScrlBrCharts() {
            vScrlBrCharts.Minimum = 0;
            vScrlBrCharts.Maximum = pCharts.Height;
            vScrlBrCharts.LargeChange = pChartsParent.Height;
            vScrlBrCharts.Value = -pCharts.Top;
        }
        
        void VScrlBrChartsValueChanged(object sender, EventArgs e) {
            pCharts.Top = -vScrlBrCharts.Value;
        }
        
        void CmbBxGridXLabelTypeSelectedIndexChanged(object sender, EventArgs e) {
            txtBxUtcFormat.Enabled = _gridXLabelType != GridXLabelType.LineId;
            RequestRefresh( true );
        }
        
    }
    
    public class NodeSeries {
        public List<float> DataX;
        public List<float> DataY;
        
        public DictionaryLite Dict = new DictionaryLite();
        
        public NodeSeries( ref List<float> dataX, ref List<float> dataY ) {
            this.DataX = dataX;
            this.DataY = dataY;
        }
        
        public NodeSeries( ref List<float> dataX, ref List<float> dataY, ref DictionaryLite dict ) {
            this.DataX = dataX;
            this.DataY = dataY;
            this.Dict = dict;
        }
    }
    
}
