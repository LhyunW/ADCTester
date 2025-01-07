using System;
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

using Mintech.EIS;

using ScottPlot;
using ScottPlot.Plottable;
using System.Diagnostics;
using DevExpress.Data.Linq.Helpers;

namespace MZ21_ADCTester.Panel
{
    /// <summary>
    /// NyquistPlotFilePanel.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class NyquistPlotFilePanel : UserControl
    {
        [Description("그래프의 데이터 포인트 클릭시 발생합니다."), Category("작업")]
        public event EventHandler PointClick;

        public class FileInfo
        {
            public string FileName;
            public List<MZItem> ZItems = new List<MZItem>();
        }

        public const int MaxPointLen = 10000;

        private double[] _initFreqs = { 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 };
        private double[] _initReals = { 15.51686845, 15.49314648, 15.48688193, 15.50197374, 15.51271932, 15.54387998, 15.57872559, 15.61761801, 15.67133311, 15.72508323, 15.79607979, 15.87351135, 15.96731593, 16.07195257, 16.17907785, 16.29756129, 16.41785768, 16.53854928, 16.65196716, 16.75914852, 16.85775364, 16.93920584, 17.02375995, 17.08233922, 17.12933334, 17.16550143, 17.19423778, 17.21773935, 17.23802596, 17.25176752, 17.27277097 };
        private double[] _initImgs = { 1.722981832, 1.322396172, 0.99406344, 0.727350711, 0.505427961, 0.319734114, 0.159977832, 0.021301464, -0.095687433, -0.200975482, -0.298747451, -0.380014853, -0.451414917, -0.514132119, -0.558254595, -0.589496667, -0.605381771, -0.606048973, -0.592442209, -0.565222319, -0.53333215, -0.483276619, -0.431441875, -0.382629994, -0.332223595, -0.291251983, -0.252509012, -0.221124928, -0.193445543, -0.179490858, -0.15014028 };

        private const double _commonLineWidth = 1.5;
        private const float _commonMarkerSize = 4.0f;
        private const float _commonMarkerLineWidth = 1.5f;
        private MarkerShape _commonMarkerShape = MarkerShape.filledDiamond;
        private Color _commonSeriesColor = Color.Gray;

        private const double _selectedLineWidth = 1.5;
        private const float _selectedMarkerSize = 6.0f;
        private const float _selectedMarkerLineWidth = 1.5f;
        private MarkerShape _selectedMarkerShape = MarkerShape.filledDiamond;
        private Color _selectedSeriesColor = Color.Navy;

        private const double _shiftedLineWidth = 1.5;
        private const LineStyle _shiftedLineStyle = LineStyle.Dash;
        private const float _shiftedMarkerSize = 4.0f;
        private const float _shiftedMarkerLineWidth = 1.5f;
        private MarkerShape _shiftedMarkerShape = MarkerShape.openDiamond;
        private Color _shiftedSeriesColor = Color.Navy;

        private MarkerPlot _highlightedPoint;

        private List<ScatterPlot> plots = new List<ScatterPlot>();

        private List<FileInfo> _fileInfos = new List<FileInfo>();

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

        public int CurrPointIndex
        {
            get => _currPointIndex;
            set
            {
                if (value >= _fileInfos[_currSeriesIndex].ZItems.Count)
                {
                    return;
                }

                _currPointIndex = value;
                DrawPlot();
            }
        }

        public int CurrSeriesIndex
        {
            get => _currSeriesIndex;
            set
            {
                if(value >= _fileInfos.Count)
                {
                    return;
                }
                _currSeriesIndex = value;
                DrawPlot();
            }
        }

        public NyquistPlotFilePanel()
        {
            InitializeComponent();
            InitPlot();
        }

        public void InitPlot()
        {
            Plot.Plot.Title("");
            //Plot.Plot.AxisScaleLock(true, EqualScaleMode.PreserveSmallest);
            Plot.Plot.XAxis.Label("Z_re(mΩ)");

            Plot.Plot.YAxis.Label("-Z_im(mΩ)");

            if (DesignerProperties.GetIsInDesignMode(this))
            {
                SetInitValues();
            }
            IsAutoScale = (bool)CbAutoScale.IsChecked;
            Plot.IsEnabled = !(bool)CbAutoScale.IsChecked;
        }

        private void SetInitValues()
        {
            var initZDatas = new FileInfo();
            initZDatas.FileName = "C:\\path\\datafile1.csv";
            var initZDatas2 = new FileInfo();
            initZDatas2.FileName = "C:\\path\\datafile2.csv";
            var initZDatas3 = new FileInfo();
            initZDatas3.FileName = "C:\\path\\datafile3.csv";

            for (int i = 0; i < _initReals.Length; i++)
            {
                initZDatas.ZItems.Add(new MZItem(_initFreqs[i], _initReals[i], _initImgs[i]));
                initZDatas2.ZItems.Add(new MZItem(_initFreqs[i], _initReals[i] / 10, _initImgs[i] / 10));
                initZDatas3.ZItems.Add(new MZItem(_initFreqs[i], _initReals[i] - 3, _initImgs[i] - 3));
            }

            var zDatas = new List<FileInfo>();
            zDatas.Add(initZDatas);
            zDatas.Add(initZDatas2);
            zDatas.Add(initZDatas3);

            SetValues(zDatas);
        }

        private void DrawPlot()
        {
            // X축과 Y축의 현재 범위를 가져옵니다
            var axisLimits = Plot.Plot.GetAxisLimits();

            // X축의 최소값과 최대값을 가져옵니다
            double currentXMin = axisLimits.XMin;
            double currentXMax = axisLimits.XMax;

            // Y축의 최소값과 최대값을 가져옵니다
            double currentYMin = axisLimits.YMin;
            double currentYMax = axisLimits.YMax;

            Plot.Plot.Clear();
            plots.Clear();
            for (int i = 0; i < _fileInfos.Count; i++)
            {
                var curr = _fileInfos[i];
                var reals = new double[curr.ZItems.Count];
                var images = new double[curr.ZItems.Count];
                for (int j = 0; j < curr.ZItems.Count; j++)
                {
                    reals[j] = curr.ZItems[j].Real * 1000;
                    images[j] = -curr.ZItems[j].Imaginary * 1000;
                }

                var spltRaw = new ScatterPlot(reals, images);
                spltRaw.LineWidth = _isDrawLine ? _commonLineWidth : 0;
                if (i != _currSeriesIndex)
                {
                    spltRaw.Color = _commonSeriesColor;
                    spltRaw.MarkerSize = _commonMarkerSize;
                    spltRaw.MarkerLineWidth = _commonMarkerLineWidth;
                    spltRaw.MarkerShape = _commonMarkerShape;
                }
                else
                {
                    spltRaw.Color = _selectedSeriesColor;
                    spltRaw.MarkerSize = _selectedMarkerSize;
                    spltRaw.MarkerLineWidth = _selectedMarkerLineWidth;
                    spltRaw.MarkerShape = _selectedMarkerShape;
                }
                Plot.Plot.Add(spltRaw);
                plots.Add(spltRaw);
            }

            //lhw 2024.08.23 추가
            Plot.Plot.XAxis.Dims.SetAxis(currentXMin, currentXMax);
            Plot.Plot.YAxis.Dims.SetAxis(currentYMin, currentYMax);

            _highlightedPoint = Plot.Plot.AddPoint(0, 0);
            _highlightedPoint.Color = Color.Red;
            _highlightedPoint.MarkerSize = 10;
            _highlightedPoint.MarkerShape = MarkerShape.openCircle;
            _highlightedPoint.IsVisible = false;

            if (_currSeriesIndex >= 0 && _fileInfos.Count > _currSeriesIndex)
            {
                if (_currPointIndex >= 0 &&  _fileInfos[_currSeriesIndex].ZItems.Count > _currPointIndex)
                {
                    _highlightedPoint.X = _fileInfos[_currSeriesIndex].ZItems[_currPointIndex].Real * 1000;
                    _highlightedPoint.Y = -_fileInfos[_currSeriesIndex].ZItems[_currPointIndex].Imaginary * 1000;
                    _highlightedPoint.IsVisible = true;
                }
            }

            if (_isAutoScale)
            {
                AxisAuto();
            }

            Plot.Refresh();
        }

        public void SetValues(List<FileInfo> fileInfos)
        {
            if (fileInfos == null || fileInfos.Count == 0)
            {
                return;
            }

            this._fileInfos = fileInfos;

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

                Plot.Plot.YAxis.Dims.SetAxis(yMin, yMax);
                Plot.Plot.XAxis.Dims.SetAxis(newXMin, newXMax);
            }
            else
            {
                var yCenter = (yMax + yMin) / 2.0;
                var xLen = xMax - xMin;
                var newYMax = (2.0 * yCenter + xLen) / 2.0;
                var newYMin = (2.0 * yCenter - xLen) / 2.0;

                Plot.Plot.XAxis.Dims.SetAxis(xMin, xMax);
                Plot.Plot.YAxis.Dims.SetAxis(newYMin, newYMax);
            }
        }

        public void RemoveList(int idx)
        {

        }

        public void Clear()
        {
            _fileInfos.Clear();
            DrawPlot();
        }

        public void AddLIst()
        {

        }

        private void Plot_MouseMove(object sender, MouseEventArgs e)
        {
            // determine point nearest the cursor
            for (int i = 0; i < plots.Count; i++)
            {
                var currPlot = plots[i];
                (double mouseCoordX, double mouseCoordY) = Plot.GetMouseCoordinates();
                double xyRatio = Plot.Plot.XAxis.Dims.PxPerUnit / Plot.Plot.YAxis.Dims.PxPerUnit;

                try
                {
                    (double x, double y, int pointIdx) = currPlot.GetPointNearest(mouseCoordX, mouseCoordY, xyRatio);

                    var px = (x - Plot.Plot.GetAxisLimits().XMin) * Plot.Plot.XAxis.Dims.PxPerUnit + Plot.Plot.XAxis.Dims.DataOffsetPx;
                    var py = (Plot.Plot.GetAxisLimits().YMax - y) * Plot.Plot.YAxis.Dims.PxPerUnit + Plot.Plot.YAxis.Dims.DataOffsetPx;

                    var position = e.GetPosition(sender as UIElement);

                    if ((px - position.X) * (px - position.X) + (py - position.Y) * (py - position.Y) < 16)
                    {
                        _moverSeriesIndex = i;
                        _moverPointIndex = pointIdx;
                        // place the highlight over the point of interest
                        //_highlightedPoint.X = x;
                        //_highlightedPoint.Y = y;
                        //_highlightedPoint.IsVisible = true;

                        //update the GUI to describe the highlighted point
                        //labelValue.Location = new Point((int)HighlightedPoint.X + 10, (int)HighlightedPoint.Y - 20);
                        //labelValue.Location = new Point((int)HighlightedPoint.X + 10, (int)HighlightedPoint.Y - 20);
                        //labelValue.Text = $"{nearestPlot.[(int)nearestPoint?.index]}, {-Images[(int)nearestPoint?.index]}";

                        LbMouse.Margin = new Thickness(position.X + 5, position.Y - 30, 0, 0);
                        //LbMouse.Location = new Point((int)px + 10, (int)py + 10);
                        LbMouse.Content = string.Format("[{0:F3}Hz] {1:F3}Ω, {2:F3}Ω\n{3}", _fileInfos[i].ZItems[pointIdx].Frequency, _fileInfos[i].ZItems[pointIdx].Real, _fileInfos[i].ZItems[pointIdx].Imaginary, _fileInfos[i].FileName);
                        LbMouse.Visibility = Visibility.Visible;
                        Plot.Refresh();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.StackTrace);
                    Debug.WriteLine(ex.Message);
                }
            }

            _moverSeriesIndex = -1;
            _moverPointIndex = -1;

            if (LbMouse.IsVisible)
            {
                LbMouse.Visibility = Visibility.Collapsed;
                //_highlightedPoint.IsVisible = false;
                Plot.Refresh();
            }
        }

        private void Plot_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void Plot_LeftClicked(object sender, EventArgs e)
        {
            if (_moverSeriesIndex >= 0 && _moverPointIndex >= 0)
            {
                _currSeriesIndex = _moverSeriesIndex >= 0 ? _moverSeriesIndex : _currSeriesIndex;
                _currPointIndex = _moverPointIndex >= 0 ? _moverPointIndex : _currPointIndex;

                DrawPlot();

                if (PointClick != null)
                {
                    PointClick?.Invoke(this, null);
                }
            }
        }

        private void CbLine_Click(object sender, RoutedEventArgs e)
        {
            IsDrawLine = (bool)CbLine.IsChecked;
        }

        private void CbAutoScale_Click(object sender, RoutedEventArgs e)
        {
            IsAutoScale = (bool)CbAutoScale.IsChecked;
            Plot.IsEnabled = !(bool)CbAutoScale.IsChecked;
        }
    }
}
