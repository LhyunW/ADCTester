using System;
using System.Windows.Controls;
using System.Collections.Generic;

using ScottPlot;
using ScottPlot.Plottable;

using Mintech.EIS;
using SampleData = Mintech.EIS.SampleData;
namespace MZ21_ADCTester.Panel
{
    /// <summary>
    /// SignalTimeChart.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class SignalTimeChart : UserControl
    {
        List<ScatterPlot> _plots = new List<ScatterPlot>();
        ScatterPlot _plotADC;
        ScatterPlot _plotFFT;

        double _axisLimitXMax;
        double _axisLimitXMin;
        double _axisLimitYMax;
        double _axisLimitYMin;
        double _axisLimitYMax2;
        double _axisLimitYMin2;

        SampleData _sampleData;
        public SampleData SampleData
        {
            get
            {
                return _sampleData;
            }
            set
            {
                _sampleData = value;
                DrawPlot();
            }
        }

        bool _isAutoScale = true;
        public bool IsAutoScale
        {
            get => _isAutoScale;

            set
            {
                _isAutoScale = value;
                Chart.Plot.AxisAuto();
                Chart.Refresh();
            }
        }

        bool _isCurrentChart;
        public bool IsCurrentChart
        {
            get => _isCurrentChart;
            set
            {
                _isCurrentChart = value;
                DrawPlot();
            }
        }

        public void AxisAuto()
        {
            if (_plots == null || _plots.Count == 0)
            {
                return;
            }

            var lim = _plots[0].GetAxisLimits();
            var xMax = lim.XMax;
            var xMin = lim.XMin;
            var yMax = lim.YMax;
            var yMin = lim.YMin;

            for (int i = 1; i < _plots.Count; i++)
            {
                var plt = _plots[i];
                lim = plt.GetAxisLimits();
                xMax = xMax < lim.XMax ? lim.XMax : xMax;
                xMin = xMin > lim.XMin ? lim.XMin : xMin;
                yMax = yMax < lim.YMax ? lim.YMax : yMax;
                yMin = yMin > lim.YMin ? lim.YMin : yMin;
            }

            //if (Chart.ActualHeight > Chart.ActualWidth)
            //{
            //    Chart.Plot.AxisScaleLock(true, EqualScaleMode.PreserveSmallest);
            //}
            //else
            //{
            //    Chart.Plot.AxisScaleLock(true, EqualScaleMode.PreserveLargest);
            //}
            // 적용시 AxisAuto()가 잘 작동하지 않음
            if (yMax - yMin > xMax - xMin)
            {
                var xCenter = (xMax + xMin) / 2.0;
                var yLen = yMax - yMin;
                var newXMax = (2.0 * xCenter + yLen) / 2.0;
                var newXMin = (2.0 * xCenter - yLen) / 2.0;

                Chart.Plot.YAxis.Dims.SetAxis(yMin - ((yMax - yMin) * 0.02), yMax + ((yMax - yMin) * 0.02));
                //Chart.Plot.XAxis.Dims.SetAxis(newXMin - ((newXMax - newXMin) * 0.02), newXMax + ((newXMax - newXMin) * 0.02));
                Chart.Plot.XAxis.Dims.SetAxis(xMin - ((xMax - xMin) * 0.02), xMax + ((xMax - xMin) * 0.02));
            }
            else
            {
                var yCenter = (yMax + yMin) / 2.0;
                var xLen = xMax - xMin;
                var newYMax = (2.0 * yCenter + xLen) / 2.0;
                var newYMin = (2.0 * yCenter - xLen) / 2.0;

                Chart.Plot.XAxis.Dims.SetAxis(xMin - ((xMax - xMin) * 0.02), xMax + ((xMax - xMin) * 0.02));
                //Chart.Plot.YAxis.Dims.SetAxis(newYMin - ((newYMax - newYMin) * 0.02), newYMax + ((newYMax - newYMin) * 0.02));
                Chart.Plot.YAxis.Dims.SetAxis(yMin - ((yMax - yMin) * 0.02), yMax + ((yMax - yMin) * 0.02));
            }
        }

        public SignalTimeChart()
        {
            InitializeComponent();
            InitPlot();
        }

        public void InitPlot()
        {
            Chart.Plot.Title("");
            //Chart.Plot.AxisScaleLock(true, EqualScaleMode.PreserveSmallest);
            Chart.Plot.XAxis.Label("Time(s)");
            Chart.Plot.XAxis.LabelStyle(null, null, 12);
            Chart.Plot.YAxis.Label(IsCurrentChart ? "Current(A)" : "Voltage(V)");
            Chart.Plot.YAxis.LabelStyle(null, null, 12);
            Chart.IsEnabled = false;
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                SetInitValues();
            }
        }

        private double[] _initFreqs = { 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 };
        private double[] _initReals = { 15.51686845, 15.49314648, 15.48688193, 15.50197374, 15.51271932, 15.54387998, 15.57872559, 15.61761801, 15.67133311, 15.72508323, 15.79607979, 15.87351135, 15.96731593, 16.07195257, 16.17907785, 16.29756129, 16.41785768, 16.53854928, 16.65196716, 16.75914852, 16.85775364, 16.93920584, 17.02375995, 17.08233922, 17.12933334, 17.16550143, 17.19423778, 17.21773935, 17.23802596, 17.25176752, 17.27277097 };
        private double[] _initImgs = { 1.722981832, 1.322396172, 0.99406344, 0.727350711, 0.505427961, 0.319734114, 0.159977832, 0.021301464, -0.095687433, -0.200975482, -0.298747451, -0.380014853, -0.451414917, -0.514132119, -0.558254595, -0.589496667, -0.605381771, -0.606048973, -0.592442209, -0.565222319, -0.53333215, -0.483276619, -0.431441875, -0.382629994, -0.332223595, -0.291251983, -0.252509012, -0.221124928, -0.193445543, -0.179490858, -0.15014028 };

        private void SetInitValues()
        {
            //var initZDatas = new List<MZItem>();
            //var initZDatas2 = new List<MZItem>();
            //var initZDatas3 = new List<MZItem>();

            //for (int i = 0; i < _initReals.Length; i++)
            //{
            //    initZDatas.Add(new MZItem(_initFreqs[i], _initReals[i], _initImgs[i]));
            //    initZDatas2.Add(new MZItem(_initFreqs[i], _initReals[i] / 10, _initImgs[i] / 10));
            //    initZDatas3.Add(new MZItem(_initFreqs[i], _initReals[i] - 3, _initImgs[i] - 3));
            //}

            //var zDatas = new List<List<MZItem>>();
            //zDatas.Add(initZDatas);
            //zDatas.Add(initZDatas2);
            //zDatas.Add(initZDatas3);

            //SetValues(zDatas);
        }

        private void DrawPlot()
        {
            Chart.Plot.Clear();
            _plots.Clear();

            Chart.Plot.YAxis.Label(IsCurrentChart ? "Current(A)" : "Voltage(V)");

            if (_sampleData == null)
                return;

            var sigInfoV = new SignalInfo(_sampleData.VAC, _sampleData.PointsInCycle, _sampleData.Frequency);
            var sigInfoI = new SignalInfo(_sampleData.IAC, _sampleData.PointsInCycle, _sampleData.Frequency);

            var sampleData = IsCurrentChart ? _sampleData.IAC : _sampleData.VAC;
            var timeData = new double[sampleData.Length];
            for(int i = 0; i < timeData.Length; i++)
            {
                timeData[i] = sigInfoV.TimeInterval * i;
            }
            var baseSignalData = IsCurrentChart ? sigInfoI.BaseSignal : sigInfoV.BaseSignal;

            var plt1 = Chart.Plot.AddScatter(timeData, sampleData, null, 3, 0);
            var plt2 = Chart.Plot.AddScatter(timeData, baseSignalData, null, 2, 0);

            _plotADC = plt1;
            _plotFFT = plt2;
            _plots.Add(plt1);
            _plots.Add(plt2);

            if (!_isAutoScale)
            {
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin2, _axisLimitYMax2), 0, 1);
            }
            else
            {
                AxisAuto();
            }

            if (_isAutoScale)
            {
                AxisAuto();
            }

            Chart.Refresh();
        }

       

        public double AxisLimitXMax
        {
            get => _axisLimitXMax;
            set
            {
                _axisLimitXMax = value;
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
            }
        }

        public double AxisLimitXMin
        {
            get => _axisLimitXMin;
            set
            {
                _axisLimitXMin = value;
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
            }
        }

        public double AxisLimitYMax
        {
            get => _axisLimitYMax;
            set
            {
                _axisLimitYMax = value;
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
            }
        }

        public double AxisLimitYMin
        {
            get => _axisLimitYMin;
            set
            {
                _axisLimitYMin = value;
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
            }
        }

        public double AxisLimitYMax2
        {
            get => _axisLimitYMax2;
            set
            {
                _axisLimitYMax2 = value;
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin2, _axisLimitYMax2), 0, 1);
            }
        }

        public double AxisLimitYMin2
        {
            get => _axisLimitYMin2;
            set
            {
                _axisLimitYMin2 = value;
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin2, _axisLimitYMax2), 0, 1);
            }
        }

        private void Chart_SizeChanged(object sender, System.Windows.SizeChangedEventArgs e)
        {
            AxisAuto();
        }

        private void CbSample_Checked(object sender, System.Windows.RoutedEventArgs e)
        {
            
        }

        private void DrawPlot(bool bFlag)
        {
            Chart.Plot.Clear();
            _plots.Clear();

            Chart.Plot.YAxis.Label(IsCurrentChart ? "Current(A)" : "Voltage(V)");

            if (_sampleData == null)
                return;

            var sigInfoV = new SignalInfo(_sampleData.VAC, _sampleData.PointsInCycle, _sampleData.Frequency);
            var sigInfoI = new SignalInfo(_sampleData.IAC, _sampleData.PointsInCycle, _sampleData.Frequency);

            var sampleData = IsCurrentChart ? _sampleData.IAC : _sampleData.VAC;
            var timeData = new double[sampleData.Length];

            for (int i = 0; i < timeData.Length; i++)
            {
                timeData[i] = sigInfoV.TimeInterval * i;
            }

            var baseSignalData = IsCurrentChart ? sigInfoI.BaseSignal : sigInfoV.BaseSignal;

            if(bFlag)
            {
                var plt1 = Chart.Plot.AddScatter(timeData, sampleData, null, 3, 0);
                _plotADC = plt1;
                _plots.Add(plt1);
            }
            
            var plt2 = Chart.Plot.AddScatter(timeData, baseSignalData, null, 2, 0);

            
            _plotFFT = plt2;
           
            _plots.Add(plt2);

            if (!_isAutoScale)
            {
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
                Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin2, _axisLimitYMax2), 0, 1);
            }
            else
            {
                AxisAuto();
            }

            if (_isAutoScale)
            {
                AxisAuto();
            }

            Chart.Refresh();
        }

        private void CbSample_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            DrawPlot(CbSample.IsChecked ?? false);
        }
    }
}
