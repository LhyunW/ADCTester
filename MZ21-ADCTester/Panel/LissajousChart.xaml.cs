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
    /// LissajousChart.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class LissajousChart : UserControl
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
                var adc = value;
                var sigInfoV = new SignalInfo(adc.VAC, adc.PointsInCycle, adc.Frequency);
                var sigInfoI = new SignalInfo(adc.IAC, adc.PointsInCycle, adc.Frequency);

                Chart.Plot.Clear();
                _plots.Clear();
                var plt1 = Chart.Plot.AddScatter(adc.IAC, adc.VAC, null, 3, 0);
                var plt2 = Chart.Plot.AddScatter(sigInfoI.BaseSignal, sigInfoV.BaseSignal, null, 2, 0);

                _plotADC = plt1;
                _plotFFT = plt2;
                _plots.Add(plt1);
                _plots.Add(plt2);
                _sampleData = adc;

                if (!_autoScale)
                {
                    Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
                    Chart.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin2, _axisLimitYMax2), 0, 1);
                }
                else
                {
                    AxisAuto();
                }

                //if (!IsVisibleVAC)
                //{
                //    plt1.IsVisible = false;
                //}

                //if (!IsVisibleIAC)
                //{
                //    plt2.IsVisible = false;
                //}

                Chart.Refresh();

            }
        }

        bool _autoScale = true;
        public bool AutoScale
        {
            get => _autoScale;

            set
            {
                _autoScale = value;
                Chart.Plot.AxisAuto();
                Chart.Refresh();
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

        public LissajousChart()
        {
            InitializeComponent();
            InitPlot();
        }

        public void InitPlot()
        {
            Chart.Plot.Title("");
            //Chart.Plot.AxisScaleLock(true, EqualScaleMode.PreserveSmallest);
            Chart.Plot.XAxis.Label("Voltage(V)");
            Chart.Plot.XAxis.LabelStyle(null, null, 12);
            Chart.Plot.YAxis.Label("Current(A)");
            Chart.Plot.YAxis.LabelStyle(null, null, 12);
            Chart.IsEnabled = false;
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                //SetInitValues();
            }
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
    }
}
