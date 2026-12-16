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
        
        #region PRIVATE
        private List<RegexOption> _rgxs = new List<RegexOption>();
        private LineId2Timestamp _timestamps = new LineId2Timestamp();            
        private PlotCursor cursorVert = new PlotCursor( 0, PlotCursor.PlotCursorDirection.Vertical );        
        private VisBox.AxisLimits _axisLimitsX = new VisBox.AxisLimits();
        private VisBox.Grid _gridX = new VisBox.Grid();
        private VisBox.Grid _gridMinorX = new VisBox.Grid();
        private int _linesNo = 0;
        private Timer _timerRefresh = new Timer();
        private bool _internalChange = false;
        private bool _cursorModifiedPreviously = false;
        private bool _requiredRefresh = false;
        private bool _requiredRefreshForce = false;
        private DateTime _requestRefreshStart = DateTime.Now;
        private TimeSpan _lastRefreshingTime = new TimeSpan( 0 );
        private TimeSpan _timeSpanMaxAllowed = new TimeSpan(0, 0, 0, 0, 500);
        private GridXLabelType _gridXLabelType {
            get { return (GridXLabelType)cmbBxGridXLabelType.SelectedIndex; }
        }
        private PointD _lastCursorData = null;
        private Point _mousePositionAtMouseDown = new Point();
        private bool _mouseDownNow = false;
        private bool _mouseDownMoved = false;
        private VisBox.Plot _mouseDownOnPlot = null;
        private VisBox.PointD _axisLimsMinsAtStart = null;
        private VisBox.PointD _axisLimsMaxsAtStart = null;
        #endregion
        
        enum GridXLabelType {
            LineId,
            Utc,
            UtcAligned,
        }
        
        #region PUBLIC
        public LogView(string fileName = "") {
            InitializeComponent();
            initCommonGridX();
            
            pCharts.Top = 0;
            pCharts.Left = 0;
            pCharts.MouseWheel += plot_MouseWheel;
            updatePChartsWidth();
            updateVScrlBrCharts();
            Text = "LogView: " + fileName;
            nudLineStart.Value = nudLineStart.Minimum;
            nudLineStop.Value = nudLineStop.Maximum;
            hScrlBrView.MouseWheel += hScrlBr_mouseWheel;
            vScrlBrCharts.MouseWheel += VScrlBrCharts_mouseWheel;
            initCmbBxBoundCursorValues();
            initCmbBxGridXLabelTypeValues();
        }
        
        public void NewDataAvailable() {
            btnSyncData.BackColor = Color.Yellow;
        }
        
        public void BindRegexes( ref LineId2Timestamp timestamps, ref List<RegexOption> rgxs, int linesNo ) {
            _rgxs = null; _timestamps = null;
            
            _timestamps = timestamps;
            _rgxs = rgxs;
            MainForm.FillTreeViewWithRegexes( ref trVwData, ref _rgxs );
            
            nudLineStart.Maximum = linesNo;
            nudLineStop.Maximum = linesNo;
            
            nudLineStart.Value = nudLineStart.Minimum;
            nudLineStop.Value = nudLineStop.Maximum;
            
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
            calculateTimeFormatter();
        }
        #endregion
        
        #region PRIVATE_GUI
        private void LogViewFormClosed(object sender, FormClosedEventArgs e) {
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
        
        private void BtnRefreshClick ( object sender, EventArgs e ) {
            whenCheckedChanged();
        }
        
        private void BtnSyncDataClick(object sender, EventArgs e) {
            if ( RequestRegexes != null ) { RequestRegexes(this); }
        }
        
        private void TrVwDataAfterCheck(object sender, TreeViewEventArgs e) {
            propagateCheck( e.Node, e.Node.Checked );
        }
        
        private void plot_MouseEnter(object sender, EventArgs e) {
            if ( sender.GetType() != typeof(VisBox.Plot) ) { return; }
            Plot plot = sender as Plot;
            if ( plot.Tag == null ) { return; }
            if ( plot.Tag.GetType() != typeof(PlotEx) ) { return; }
            ((PlotEx)(plot.Tag)).PlotCursorHor.Show = true;
        }
        
        private void plot_MouseLeave(object sender, EventArgs e) {
            if ( sender.GetType() != typeof(VisBox.Plot) ) { return; }
            Plot plot = sender as Plot;
            if ( plot.Tag == null ) { return; }
            if ( plot.Tag.GetType() != typeof(PlotEx) ) { return; }
            ((PlotEx)(plot.Tag)).PlotCursorHor.Show = false;
            _lastCursorData = null;
        }
        
        private void plot_MouseMove(object sender, MouseEventArgs e) {
            if ( sender.GetType() != typeof(VisBox.Plot) ) { return; }
            /* This is Plot! */
            Plot plot = sender as Plot;
            PointD cursorData = plot.GetCursorData(
                (Plot.PlotCursorBound)cmbBxCursorBound.SelectedIndex
               );
            cursorVert.Value = cursorData.X;
            requestRefresh();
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
            _lastCursorData = cursorData;
            _mouseDownMoved = true;
        }
        
        private void plot_MouseWheel(object sender, MouseEventArgs e) {
            OnScroll( sender, e.Delta );
        }
        
        void plot_MouseDown(object sender, MouseEventArgs e) {
            if ( sender == null ) { return; }
            if ( sender.GetType() != typeof( VisBox.Plot ) ) { return; }
            if ( _mouseDownNow ) { return; }
            
            _mousePositionAtMouseDown = MousePosition;
            _mouseDownNow = true;
            _mouseDownOnPlot = sender as VisBox.Plot;
            
            _axisLimsMinsAtStart = new PointD( _mouseDownOnPlot.AxisLimitsX.Min, _mouseDownOnPlot.AxisLimitsY.Min );
            _axisLimsMaxsAtStart = new PointD( _mouseDownOnPlot.AxisLimitsX.Max, _mouseDownOnPlot.AxisLimitsY.Max );
        }
        
        void plot_MouseUp(object sender, MouseEventArgs e) {
            _mouseDownNow = false;
            _mouseDownOnPlot = null;
        }
        
        private void HScrlBrViewValueChanged(object sender, EventArgs e) {
            if ( !_internalChange ) {
                _axisLimitsX.Min = (double)( hScrlBrView.Value );
                _axisLimitsX.Max = _axisLimitsX.Min + (double)( hScrlBrView.LargeChange );
                nudLineStart.Value = Math.Max( (int)_axisLimitsX.Min, nudLineStart  .Minimum );
                nudLineStop .Value = Math.Min( (int)_axisLimitsX.Max, nudLineStop   .Maximum );
                if ( !_internalChange ) { requestRefresh( forceRefresh: true); }
            }
        }
        
        private void hScrlBr_mouseWheel(object sender, MouseEventArgs e) {
            OnScroll( sender, e.Delta, false, scrollHorizontal: true );
        }
        
        private void OnScroll(object sender, int mouseWheelDelta, bool scrollVertical = false, bool scrollHorizontal = false) {
            bool LShiftPressed = false;
            
            if ( GetAsyncKeyState( Keys.LShiftKey ) != 0 ) { LShiftPressed = true; }
            LShiftPressed |= scrollHorizontal;
            
            if ( scrollVertical ) { LShiftPressed = false; }
            
            if ( LShiftPressed ) {
                /* MouseWheel operates on horizontal axis */
                OnScroll_horizontal( mouseWheelDelta );
            } else {
                /* MouseWheel operates on vertical axis */
                OnScroll_vertical( sender, mouseWheelDelta );
            }
            
        }
        
        private void OnScroll_horizontal(int mouseWheelDelta) {
            bool LCtrlPressed = false;
            if( GetAsyncKeyState( Keys.LControlKey  ) != 0 ) { LCtrlPressed = true; }
            
            int xMin = hScrlBrView .Value;
            int xDst = hScrlBrView .LargeChange;
            
            int xMax = xMin + xDst;
            int xZoomPoint = ( xMax + xMin ) / 2;
            double xZoomPointOffsetMin = 0.5f;
            
            if ( !double.IsNaN( cursorVert.Value ) ) {
                xZoomPoint = (int)(cursorVert.Value );
                xZoomPointOffsetMin = (double)( xZoomPoint - xMin ) / xDst;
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
            hScrlBrView .Value = Math.Max( (int)xMin, hScrlBrView .Minimum);
            hScrlBrView .LargeChange = (int)xDst;
            
            _axisLimitsX.Min = (double)( hScrlBrView.Value );
            _axisLimitsX.Max = _axisLimitsX.Min + (double)( hScrlBrView.LargeChange );
            nudLineStart.Value = Math.Max( (int)_axisLimitsX.Min, nudLineStart.Minimum );
            nudLineStop .Value = Math.Min( (int)_axisLimitsX.Max, nudLineStop.Maximum );
            _internalChange = false;
            requestRefresh( forceRefresh: true);
        }
        
        private void OnScroll_vertical(object sender, int mouseWheelDelta) {
            bool LCtrlPressed = false;
            if( GetAsyncKeyState( Keys.LControlKey  ) != 0 ) { LCtrlPressed = true; }
            
            if ( LCtrlPressed ) {
                /* Scroll on sneder's axisLimitsY */
                if ( sender == null ) { return; }
                if ( sender.GetType() != typeof(VisBox.Plot) ) { return; }
                VisBox.Plot plot = sender as VisBox.Plot;
                if ( plot.AxisLimitsY == null ) { return; }
                if ( _lastCursorData == null ) { return; }
                if ( double.IsNaN( _lastCursorData.Y ) ) { return; }
                if ( double.IsInfinity( _lastCursorData.Y ) ) { return; }
                
                double yDst = plot.AxisLimitsY.Max - plot.AxisLimitsY.Min;
                double yCursorMinOffset = ( _lastCursorData.Y - plot.AxisLimitsY.Min ) / yDst;
                
                /* Zoom in/out */
                if ( mouseWheelDelta < 0 )  { yDst = ( yDst * 11 ) / 10; }
                else                        { yDst = ( yDst *  9 ) / 10; }
                plot.AxisLimitsY.Min = _lastCursorData.Y - yDst * yCursorMinOffset;
                plot.AxisLimitsY.Max = plot.AxisLimitsY.Min + yDst;
                requestRefresh( forceRefresh: true);
            } else {
                int newVScrlValue = vScrlBrCharts.Value;
                int delta = mouseWheelDelta > 0 ? -1 : 1;
                newVScrlValue += ( delta * pChartsParent.Height )/6;
                
                int upperLimit = vScrlBrCharts.Maximum - pChartsParent.Height;
                if ( newVScrlValue >= upperLimit ) { newVScrlValue = upperLimit; }
                if ( newVScrlValue < 0 ) { newVScrlValue = 0; }
                vScrlBrCharts.Value = newVScrlValue;
            }
        }
        
        private void plotEx_lblStatictics_SizeChanged(object sender, EventArgs e) {
            Label lblSender = sender as Label;
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                if ( plotEx._lblStatictics == lblSender ) { continue; }
                plotEx._lblStatictics.Width = lblSender.Width;
            }
            requestRefresh( forceRefresh: true );
        }
        
        private void plotEx_plotHist_SizeChanged(object sender, EventArgs e) {
            Plot plotSender = sender as Plot;
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                if ( plotEx.plotHist == plotSender ) { continue; }
                plotEx.HistPlotWidth = plotSender.Width;
            }
            requestRefresh( forceRefresh: true );
        }
        
        private void PChartsSizeChanged ( object sender, EventArgs e ) {
            requestRefresh();
        }
        
        private void Plot_SizeChanged ( object sender, EventArgs e ) {
            if ( sender.GetType() != typeof( PlotEx ) ) { return; }
            requestRefresh();
            updatePChartsHeight();
        }
        
        private void ChkBxShowMarkerCheckedChanged(object sender, EventArgs e) {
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
            requestRefresh( forceRefresh: true );
        }
        
        private void ChkBxShowHistCheckedChanged(object sender, EventArgs e) {
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                plotEx.ShowHistogram = chkBxShowHist.Checked;
            }
            requestRefresh(true);
        }
        
        private void ChkBxPlotStatsCheckedChanged(object sender, EventArgs e) {
            foreach (Control control in pCharts.Controls) {
                if ( control.GetType() != typeof(PlotEx) ) { continue; }
                PlotEx plotEx = control as PlotEx;
                plotEx.ShowStatistic = chkBxPlotStats.Checked;
            }
            requestRefresh(true);
        }
        
        private void ChkBxPlotDiffCheckedChanged(object sender, EventArgs e) {
            whenCheckedChanged();
            requestRefresh(true);
        }
        
        private void PChartsParentResize(object sender, EventArgs e) {
            updatePChartsWidth();
            updateVScrlBrCharts();
        }
        
        private void VScrlBrCharts_mouseWheel(object sender, MouseEventArgs e) {
            OnScroll( sender, e.Delta, scrollVertical: true );
        }
        
        private void VScrlBrChartsValueChanged(object sender, EventArgs e) {
            pCharts.Top = -vScrlBrCharts.Value;
        }
        
        private void CmbBxGridXLabelTypeSelectedIndexChanged(object sender, EventArgs e) {
            txtBxUtcFormat.Enabled = _gridXLabelType != GridXLabelType.LineId;
            requestRefresh( true );
        }
        #endregion
        
        private void calculateTimeFormatter() {
            if ( _timestamps == null ) { return; }
            if ( _timestamps.FoundAnyTimestamps() ) {
                DateTime tLow, tHigh;
                
                TimeSpan span = _timestamps.GetTimespan(out tLow, out tHigh);
                if ( span.TotalSeconds <= 0 ) { return; }
                tLow = tLow.Subtract( new TimeSpan( tLow.Ticks % new TimeSpan(24,0,0).Ticks ) );
                if ( (tHigh - tLow).TotalHours >= 24 ) {
                    txtBxUtcFormat.Text = "yyyy.MM.dd HH:mm:ss.fff";
                }
            }
        }
        
        private void propagateCheck(TreeNode node, bool newState) {
            for ( int idxChild = 0; idxChild < node.Nodes.Count; idxChild++ ) {
                node.Nodes[idxChild].Checked = newState;
                if ( node.Nodes[idxChild].Nodes.Count > 0 ) {
                    propagateCheck(node.Nodes[idxChild], newState);
                }
            }
        }
        
        private void tryPlotMove() {
            if ( !_mouseDownNow ) { return; }
            if ( _mouseDownOnPlot == null ) { return; }
            Point deltaMouse = new Point(
                MousePosition.X - _mousePositionAtMouseDown.X,
                MousePosition.Y - _mousePositionAtMouseDown.Y );
            
            if ( !_mouseDownMoved ) { return; }
            _mouseDownMoved = false;
            
            Rectangle canvas = _mouseDownOnPlot.GetCanvasSizePx();
            double scaleX = (_mouseDownOnPlot.AxisLimitsX.Max - _mouseDownOnPlot.AxisLimitsX.Min) / (double)canvas.Width;
            double scaleY = (_mouseDownOnPlot.AxisLimitsY.Max - _mouseDownOnPlot.AxisLimitsY.Min) / (double)canvas.Height;
            
            double axDeltaX = deltaMouse.X * scaleX;
            double axDeltaY = deltaMouse.Y * scaleY;
            
            _mouseDownOnPlot.AxisLimitsX.Min = _axisLimsMinsAtStart.X - axDeltaX;
            _mouseDownOnPlot.AxisLimitsX.Max = _axisLimsMaxsAtStart.X - axDeltaX;
            
            _mouseDownOnPlot.AxisLimitsY.Min = _axisLimsMinsAtStart.Y + axDeltaY;
            _mouseDownOnPlot.AxisLimitsY.Max = _axisLimsMaxsAtStart.Y + axDeltaY;
            requestRefresh( forceRefresh: true );
        }
        
        private void updateCursor() {
            bool LCtrlPressed = false;
            bool LShiftPressed = false;
            
            if( GetAsyncKeyState( Keys.LShiftKey ) != 0 ) { LShiftPressed = true; }
            if ( GetAsyncKeyState( Keys.LControlKey  ) != 0 ) { LCtrlPressed = true; }
            
            if ( _mouseDownNow ) {
                Cursor = Cursors.NoMove2D;
                _cursorModifiedPreviously = true;
            } else if ( LShiftPressed ) {
                Cursor = LCtrlPressed ? Cursors.SizeWE : Cursors.NoMoveHoriz;
                _cursorModifiedPreviously = true;
            } else if ( LCtrlPressed ) {
                Cursor = Cursors.SizeNS;
                _cursorModifiedPreviously = true;
            } else if ( _cursorModifiedPreviously ) {
                Cursor = Cursors.Arrow;
                _cursorModifiedPreviously = false;
            }
        }
        
        private void updateGridX() {
            /* Calculate new labels for GridX! */
            if ( _gridX == null ) { return; }
            
            if ( _gridX.Dots == null ) { _gridX.Dots = new List<GridDot>(); }
            _gridX.Dots.Clear();
            
            checkGridXIfOk();
            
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
        
        private void checkGridXIfOk() {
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
        
        private int cmbBxGetMaxWidth(ComboBox cmbBx) {
            int maxWidth = 0;
            foreach (var item in cmbBx.Items) {
                int width = TextRenderer.MeasureText( item.ToString(), cmbBx.Font ).Width;
                if (width > maxWidth) { maxWidth = width; }
            }
            return maxWidth;
        }
        
        private void initCmbBxBoundCursorValues() {
            cmbBxCursorBound.Items.Clear();
            cmbBxCursorBound.Items.AddRange( Enum.GetNames(typeof(Plot.PlotCursorBound)) );
            cmbBxCursorBound.SelectedIndex = (int)Plot.PlotCursorBound.TO_NEAREST_1D_X;
            cmbBxCursorBound.ComboBox.Width = cmbBxGetMaxWidth(cmbBxCursorBound.ComboBox) + 20;
        }
        
        private void initCmbBxGridXLabelTypeValues() {
            cmbBxGridXLabelType.Items.Clear();
            cmbBxGridXLabelType.Items.AddRange( Enum.GetNames(typeof(GridXLabelType)) );
            cmbBxGridXLabelType.SelectedIndex = (int)GridXLabelType.LineId;
            cmbBxGridXLabelType.ComboBox.Width = cmbBxGetMaxWidth(cmbBxGridXLabelType.ComboBox) + 20;
        }
        
        private void tryAddDataWhenChecked( ref TreeNode node, ref bool isFirstPlot, string strDataTitle = "" ) {
            if ( node.Nodes.Count > 0 ) {
                for ( int idx = 0; idx < node.Nodes.Count; idx++ ) {
                    TreeNode nodeChild = node.Nodes[idx];
                    tryAddDataWhenChecked( ref nodeChild, ref isFirstPlot,
                                          strDataTitle + ( strDataTitle.Length == 0 ? "" : " - " ) + node.Text );
                }
            } else if ( node.Checked ) {
                if ( node.Tag != null ) {
                    NodeSeries nodeSer = node.Tag as NodeSeries;
                    VisBox.Plot plot = addNewPlot( ref nodeSer.DataX, ref nodeSer.DataY, ref isFirstPlot, strDataTitle + " - " + node.Text );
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
                        List<double> dataDiffY = new List<double>(nodeSer.DataY.Count);
                        dataDiffY.Add(0);
                        for ( int idx = 1; idx < nodeSer.DataY.Count; idx++ ) {
                            dataDiffY.Add( nodeSer.DataY[idx] - nodeSer.DataY[idx - 1] );
                        }
                            
                        VisBox.Plot plotDiff = addNewPlot( ref nodeSer.DataX, ref dataDiffY,
                                                          ref isFirstPlot, strDataTitle + " - " + node.Text + " - Diff" );

                    }
                    
                }
            }
        }
        
        private void whenCheckedChanged() {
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
                tryAddDataWhenChecked( ref nodeChild, ref isFirstPlot );
            }
            updatePChartsHeight();
            vScrlBrCharts.Value = 0;
            /* Resume layouts forces to RefreshPlots by changing its sizes */
            pCharts.ResumeLayout();
        }
        
        private void formatPlotMain( ref Plot plot ) {
            plot.gridY.Format       = "0.0000";
            plot.gridY.ShowLables   = true;
            plot.gridY.LabelColor   = Color.DarkMagenta;
            plot.gridY.LineColor    = Color.SlateGray;
            plot.gridY.Autoscale    = true;
        }
        
        private void formatPlotHist( ref Plot plotHist ) {
            plotHist.gridX.LineColor         = Color.SlateGray;
            plotHist.gridY.LineColor         = Color.SlateGray;
            plotHist.gridX.GridOn            = true;
            plotHist.gridX.ShowLables        = true;
            plotHist.gridX.Format            = "0";
            plotHist.gridXminor.GridOn       = true;
            plotHist.gridXminor.ShowLables   = false;
            plotHist.gridXminor.Autoscale    = true;
            plotHist.gridXminor.ScaleFactor  = 0.5f;
        }
        
        private void calculateAxisLimitsY( ref double yLimMin, ref double yLimMax, ref List<double> dataY ) {
            double fMin = 0.0f, fMax = 0.0f;
            
            if ( dataY.Count > 0 ) {
                fMin = dataY.Min();
                fMax = dataY.Max();
            }
            
            double deltaY = Math.Abs( fMax - fMin );
            if ( deltaY == 0.0 ) { deltaY = 1; }
            fMin -= 0.1f*deltaY;
            fMax += 0.1f*deltaY;
            
            yLimMin = fMin; yLimMax = fMax;
        }
        
        private VisBox.Plot addNewPlot( ref List<double> dataX, ref List<double> dataY, ref bool isFirstPlot, string plotTitle = "" ) {
            if ( dataX == null ) { return null; }
            if ( dataY == null ) { return null; }
            if ( dataX.Count != dataY.Count ) { return null; }
            if ( dataY.Count <= 0 ) { return null; }
            
            isFirstPlot = false;
            checkGridXIfOk();
            
            PlotEx plotEx = new PlotEx();
            plotEx.ShowHistogram = chkBxShowHist.Checked;
            plotEx.ShowStatistic = chkBxPlotStats.Checked;
            
            VisBox.Series s1 = new VisBox.Series( ref dataX, ref dataY, new VisBox.Marker(Color.MediumBlue, ' '), new Pen( Color.RoyalBlue ) );
            s1.Marker.Symbol = chkBxShowMarker.Checked ? '+' : ' ';
            
            VisBox.Plot plot = plotEx.plot;
            plot.Title = plotTitle;
            
            plot.AxisLimitsX= _axisLimitsX;
            plot.gridX      = _gridX;
            plot.gridXminor = _gridMinorX;
            
            formatPlotMain( ref plot );
            plot.RequiredRefresh += handleRequiredRefreshEvent;
            
            VisBox.Plot plotHist = plotEx.plotHist;
            formatPlotHist( ref plotHist );
            plotHist.SizeChanged += plotEx_plotHist_SizeChanged;
            plotEx._lblStatictics.SizeChanged += plotEx_lblStatictics_SizeChanged;
            
            /* Add cursors */
            plot.MouseMove += plot_MouseMove;
            plot.MouseEnter += plot_MouseEnter;
            plot.MouseLeave += plot_MouseLeave;
            plotEx.plot.Tag = plotEx;
            
            /* Add common vertical cursor */
            plot.Cursors.Add( cursorVert );
            
            double yLimMin = 0;
            double yLimMax = 0;
            calculateAxisLimitsY( ref yLimMin, ref yLimMax, ref dataY );
            plot.AxisLimitsY.Min = yLimMin;
            plot.AxisLimitsY.Max = yLimMax;
            
            plot.AddSeries( ref s1 );
            plotEx.Dock = DockStyle.Top;
            pCharts.Controls.Add( plotEx );
            plotEx.BringToFront();
            plotEx.Resize += Plot_SizeChanged;
            plot.MouseWheel += plot_MouseWheel;
            plot.MouseDown += plot_MouseDown;
            plot.MouseUp += plot_MouseUp;
            
            Splitter splitter = new Splitter();
            pCharts.Controls.Add( splitter );
            splitter.Dock = DockStyle.Top;
            splitter.Height = 5;
            splitter.BringToFront();
            
            requestRefresh( forceRefresh: true );
            return plot;
        }
        
        private void handleRequiredRefreshEvent(object sender) {
            requestRefresh( forceRefresh: true );
        }
        
        private void requestRefresh(bool forceRefresh = false) {
            _requestRefreshStart = DateTime.Now;
            _requiredRefresh = true;
            _requiredRefreshForce |= forceRefresh;
        }
        
        private void _timerRefresh_Tick(object sender, EventArgs e) {
            tryPlotMove();
            updateCursor();
            if ( !_requiredRefresh ) { return; }
            
            if ( _lastRefreshingTime.TotalMilliseconds > _timeSpanMaxAllowed.TotalMilliseconds ) {
                if ( ( DateTime.Now - _requestRefreshStart ).TotalMilliseconds < 500 ) { return; }
            }
            
            Stopwatch sw = new Stopwatch();
            sw.Start();
            updateGridX();
            refreshPlots();
            sw.Stop();
            _lastRefreshingTime = sw.Elapsed;
            lblRefreshTime.Text = _lastRefreshingTime.ToString();
            _requiredRefresh = false;
        }
        
        private void refreshPlots() {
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
                        plotEx.UpdateHist( (double)plotEx.plot.AxisLimitsX.Min, (double)plotEx.plot.AxisLimitsX.Max );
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
        
        
    }
    
}
