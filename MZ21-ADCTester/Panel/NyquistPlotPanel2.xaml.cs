using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.ComponentModel;
using System.Drawing;
using System.Data;

using ScottPlot;
using ScottPlot.Plottable;

using Mintech.EIS;
using MZ21_ADCTester.Common;
namespace MZ21_ADCTester.Panel
{
    /// <summary>
    /// NyquistPlotPanel2.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class NyquistPlotPanel2 : UserControl
    {
        [Description("그래프의 데이터 포인트 클릭시 발생합니다."), Category("작업")]
        public event EventHandler PointClick;

        public List<List<MZItem>> _zDatas = new List<List<MZItem>>();

        public const int MaxPointLen = 10000;

        private double[] _initFreqs = { 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 };
        private double[] _initReals = { 15.51686845, 15.49314648, 15.48688193, 15.50197374, 15.51271932, 15.54387998, 15.57872559, 15.61761801, 15.67133311, 15.72508323, 15.79607979, 15.87351135, 15.96731593, 16.07195257, 16.17907785, 16.29756129, 16.41785768, 16.53854928, 16.65196716, 16.75914852, 16.85775364, 16.93920584, 17.02375995, 17.08233922, 17.12933334, 17.16550143, 17.19423778, 17.21773935, 17.23802596, 17.25176752, 17.27277097 };
        private double[] _initImgs = { 1.722981832, 1.322396172, 0.99406344, 0.727350711, 0.505427961, 0.319734114, 0.159977832, 0.021301464, -0.095687433, -0.200975482, -0.298747451, -0.380014853, -0.451414917, -0.514132119, -0.558254595, -0.589496667, -0.605381771, -0.606048973, -0.592442209, -0.565222319, -0.53333215, -0.483276619, -0.431441875, -0.382629994, -0.332223595, -0.291251983, -0.252509012, -0.221124928, -0.193445543, -0.179490858, -0.15014028 };

        private const double _gainLineWidth = 1.5;
        private const float _gainMarkerSize = 4.0f;
        private const float _gainMarkerLineWidth = 1.5f;
        private MarkerShape _gainMarkerShape = MarkerShape.filledDiamond;
        private Color _gainSeriesColor = Color.Gray;

        private const double _checkLineWidth = 1.5;
        private const float _checkMarkerSize = 4.0f;
        private const float _checkMarkerLineWidth = 1.5f;
        private MarkerShape _checkMarkerShape = MarkerShape.filledDiamond;
        private Color _checkSeriesColor = Color.Red;

        private const double _refLineWidth = 1.5;
        private const float _refMarkerSize = 4.0f;
        private const float _refMarkerLineWidth = 1.5f;
        private MarkerShape _refMarkerShape = MarkerShape.filledDiamond;
        private Color _refSeriesColor = Color.Blue;

        private const double _shiftedLineWidth = 1.5;
        private const LineStyle _shiftedLineStyle = LineStyle.Dash;
        private const float _shiftedMarkerSize = 4.0f;
        private const float _shiftedMarkerLineWidth = 1.5f;
        private MarkerShape _shiftedMarkerShape = MarkerShape.openDiamond;
        private Color _shiftedSeriesColor = Color.Navy;

        private MarkerPlot _highlightedPoint;

        private List<ScatterPlot> plots = new List<ScatterPlot>();

        private bool _isAutoScale;
        private bool _isDrawLine;
        private int _currPointIndex;
        private int _currSeriesIndex;
        private int _moverSeriesIndex = -1;
        private int _moverPointIndex = -1;

        public bool IsAutoScale
        {
            get
            {
                return _isAutoScale;
            }

            set
            {
                _isAutoScale = value;
                AxisAuto();
                Plot.Refresh();
            }
        }

        public bool IsDrawLine
        {
            get => _isDrawLine;
            set
            {
                _isDrawLine = value;
                DrawPlot();
            }
        }

        public int CurrPointIndex { get => _currPointIndex; set => _currPointIndex = value; }
        public int CurrSeriesIndex { get => _currSeriesIndex; set => _currSeriesIndex = value; }

        public NyquistPlotPanel2()
        {
            InitializeComponent();
            InitPlot();
        }

        public void InitPlot()
        {
            Plot.Plot.Title("");
            Plot.Plot.AxisScaleLock(true, EqualScaleMode.PreserveSmallest);
            Plot.Plot.XAxis.Label("Z_re(Ω)");
            Plot.Plot.XAxis.LabelStyle(null, null, 12);
            Plot.Plot.YAxis.Label("-Z_im(Ω)");
            Plot.Plot.YAxis.LabelStyle(null, null, 12);
            Plot.IsEnabled = false;
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                SetInitValues();
            }
        }

        private void SetInitValues()
        {
            var initZDatas = new List<MZItem>();
            var initZDatas2 = new List<MZItem>();
            var initZDatas3 = new List<MZItem>();

            for (int i = 0; i < _initReals.Length; i++)
            {
                initZDatas.Add(new MZItem(_initFreqs[i], _initReals[i], _initImgs[i]));
                initZDatas2.Add(new MZItem(_initFreqs[i], _initReals[i] / 10, _initImgs[i] / 10));
                initZDatas3.Add(new MZItem(_initFreqs[i], _initReals[i] - 3, _initImgs[i] - 3));
            }

            var zDatas = new List<List<MZItem>>();
            zDatas.Add(initZDatas);
            zDatas.Add(initZDatas2);
            zDatas.Add(initZDatas3);

            SetValues(zDatas);
        }

        private void DrawPlot()
        {
            Plot.Plot.Clear();
            plots.Clear();
            for (int i = 0; i < _zDatas.Count; i++)
            {
                var curr = _zDatas[i];
                if (curr.Count > 0)
                {
                    var reals = new double[curr.Count];
                    var images = new double[curr.Count];
                    for (int j = 0; j < curr.Count; j++)
                    {
                        reals[j] = curr[j].Real;
                        images[j] = -curr[j].Imaginary;
                    }

                    var spltRaw = new ScatterPlot(reals, images);
                    spltRaw.LineWidth = 0;
                    switch (i)
                    {
                        case 0:
                            spltRaw.Color =             _refSeriesColor;
                            spltRaw.MarkerSize =        _refMarkerSize;
                            spltRaw.MarkerLineWidth =   _refMarkerLineWidth;
                            spltRaw.MarkerShape =       _refMarkerShape;
                            break;
                        case 1:
                            spltRaw.Color =             _gainSeriesColor;
                            spltRaw.MarkerSize =        _gainMarkerSize;
                            spltRaw.MarkerLineWidth =   _gainMarkerLineWidth;
                            spltRaw.MarkerShape =       _gainMarkerShape;
                            break;
                        case 2:
                            spltRaw.Color =             _checkSeriesColor;
                            spltRaw.MarkerSize =        _checkMarkerSize;
                            spltRaw.MarkerLineWidth =   _checkMarkerLineWidth;
                            spltRaw.MarkerShape =       _checkMarkerShape;
                            break;

                    }

                    Plot.Plot.Add(spltRaw);
                    plots.Add(spltRaw);
                }
            }

            _highlightedPoint = Plot.Plot.AddPoint(0, 0);
            _highlightedPoint.Color = Color.Red;
            _highlightedPoint.MarkerSize = 8;
            _highlightedPoint.MarkerShape = MarkerShape.openCircle;
            _highlightedPoint.IsVisible = false;

            if (CurrSeriesIndex >= 0 && _zDatas.Count > CurrSeriesIndex)
            {
                if (_zDatas[CurrSeriesIndex].Count > CurrPointIndex
                    && CurrSeriesIndex >= 0 && CurrPointIndex >= 0)
                {
                    _highlightedPoint.X = _zDatas[CurrSeriesIndex][CurrPointIndex].Real;
                    _highlightedPoint.Y = -_zDatas[CurrSeriesIndex][CurrPointIndex].Imaginary;
                    _highlightedPoint.IsVisible = true;
                }
            }

            if (_isAutoScale)
            {
                AxisAuto();
            }
            Plot.Refresh();
        }

        public void SetValues(List<List<MZItem>> zDatas)
        {
            if (zDatas == null || zDatas.Count == 0)
            {
                return;
            }

            this._zDatas = zDatas;

            DrawPlot();
        }

        public void AxisAuto()
        {
            if (plots == null || plots.Count == 0)
            {
                return;
            }

            var lim = plots[0].GetAxisLimits();
            var xMax = lim.XMax;
            var xMin = lim.XMin;
            var yMax = lim.YMax;
            var yMin = lim.YMin;

            for (int i = 1; i < plots.Count; i++)
            {
                var plt = plots[i];
                lim = plt.GetAxisLimits();
                xMax = xMax < lim.XMax ? lim.XMax : xMax;
                xMin = xMin > lim.XMin ? lim.XMin : xMin;
                yMax = yMax < lim.YMax ? lim.YMax : yMax;
                yMin = yMin > lim.YMin ? lim.YMin : yMin;
            }

            // plot.Plot.AxisScaleLock(true, EqualScaleMode.PreserveSmallest);
            // 적용시 AxisAuto()가 잘 작동하지 않음
            if (yMax - yMin > xMax - xMin)
            {
                var xCenter = (xMax + xMin) / 2.0;
                var yLen = yMax - yMin;
                var newXMax = (2.0 * xCenter + yLen) / 2.0;
                var newXMin = (2.0 * xCenter - yLen) / 2.0;

                Plot.Plot.YAxis.Dims.SetAxis(yMin - ((yMax - yMin) * 0.02), yMax + ((yMax - yMin) * 0.02));
                Plot.Plot.XAxis.Dims.SetAxis(newXMin - ((newXMax - newXMin) * 0.02), newXMax + ((newXMax - newXMin) * 0.02));
            }
            else
            {
                var yCenter = (yMax + yMin) / 2.0;
                var xLen = xMax - xMin;
                var newYMax = (2.0 * yCenter + xLen) / 2.0;
                var newYMin = (2.0 * yCenter - xLen) / 2.0;

                Plot.Plot.XAxis.Dims.SetAxis(xMin - ((xMax - xMin) * 0.02), xMax + ((xMax - xMin) * 0.02));
                Plot.Plot.YAxis.Dims.SetAxis(newYMin - ((newYMax - newYMin) * 0.02), newYMax + ((newYMax - newYMin) * 0.02));
            }
        }

        public void RemoveList(int idx)
        {

        }

        public void Clear()
        {
            _zDatas.Clear();
            DrawPlot();
        }

        public void AddLIst()
        {

        }

        private void plot_MouseMove(object sender, MouseEventArgs e)
        {
            // determine point nearest the cursor
            for (int i = 0; i < plots.Count; i++)
            {
                var currPlot = plots[i];
                (double mouseCoordX, double mouseCoordY) = Plot.GetMouseCoordinates();
                double xyRatio = Plot.Plot.XAxis.Dims.PxPerUnit / Plot.Plot.YAxis.Dims.PxPerUnit;

                (double x, double y, int pointIdx) = currPlot.GetPointNearest(mouseCoordX, mouseCoordY, xyRatio);
                var px = (x - Plot.Plot.GetAxisLimits().XMin) * Plot.Plot.XAxis.Dims.PxPerUnit + Plot.Plot.XAxis.Dims.DataOffsetPx;
                var py = (Plot.Plot.GetAxisLimits().YMax - y) * Plot.Plot.YAxis.Dims.PxPerUnit + Plot.Plot.YAxis.Dims.DataOffsetPx;

                //if ((px - e.X) * (px - e.X) + (py - e.Y) * (py - e.Y) < 16)
                //{
                //    _moverSeriesIndex = i;
                //    _moverPointIndex = pointIdx;
                //    // place the highlight over the point of interest
                //    //_highlightedPoint.X = x;
                //    //_highlightedPoint.Y = y;
                //    //_highlightedPoint.IsVisible = true;

                //    //update the GUI to describe the highlighted point
                //    //labelValue.Location = new Point((int)HighlightedPoint.X + 10, (int)HighlightedPoint.Y - 20);
                //    //labelValue.Location = new Point((int)HighlightedPoint.X + 10, (int)HighlightedPoint.Y - 20);
                //    //labelValue.Text = $"{nearestPlot.[(int)nearestPoint?.index]}, {-Images[(int)nearestPoint?.index]}";

                //    lbMouse.Location = new Point((int)px + 10, (int)py + 10);
                //    lbMouse.Text = string.Format("[{0:F3}] {1:F3}, {2:F3}", _zDatas[i][pointIdx].Freq, _zDatas[i][pointIdx].ZReal, _zDatas[i][pointIdx].ZImg);
                //    lbMouse.Visible = true;
                //    plot.Refresh();
                //    return;
                //}
            }

            _moverSeriesIndex = -1;
            _moverPointIndex = -1;

            //if (lbMouse.Visible)
            //{
            //    lbMouse.Visible = false;
            //    //_highlightedPoint.IsVisible = false;
            //    Plot.Refresh();
            //}
        }

        private void plot_LeftClicked(object sender, EventArgs e)
        {
            _currSeriesIndex = _moverSeriesIndex >= 0 ? _moverSeriesIndex : _currSeriesIndex;
            _currPointIndex = _moverPointIndex >= 0 ? _moverPointIndex : _currPointIndex;

            DrawPlot();

            //if (PointClick != null)
            //{
            //    Invoke(PointClick, null);
            //}
        }
    }
}
