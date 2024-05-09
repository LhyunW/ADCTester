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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ScottPlot;
using ScottPlot.Plottable;

using SampleData = Mintech.EIS.SampleData;
namespace MZ21_ADCTester.Panel
{
    /// <summary>
    /// WaveChart.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class WaveChart : UserControl
    {
        public event EventHandler AxesChanged;

        ScatterPlot _plotVAC;
        ScatterPlot _plotIAC;

        double _axisLimitXMax;
        double _axisLimitXMin;
        double _axisLimitYMax;
        double _axisLimitYMin;
        double _axisLimitYMax2;
        double _axisLimitYMin2;

        bool _autoScale;
        public bool AutoScale
        {
            get => _autoScale;

            set
            {
                _autoScale = value;
                ChartWave.Plot.AxisAuto();
                ChartWave.Refresh();
            }
        }

        bool _isVisibleVAC = true;
        public bool IsVisibleVAC
        {
            get => _isVisibleVAC;

            set
            {
                _isVisibleVAC = value;

                if (_plotVAC != null)
                    _plotVAC.IsVisible = value;
                ChartWave.Refresh();
            }
        }

        bool _isVisibleIAC = true;
        public bool IsVisibleIAC
        {
            get => _isVisibleIAC;

            set
            {
                _isVisibleIAC = value;

                if (_plotIAC != null)
                    _plotIAC.IsVisible = value;
                ChartWave.Refresh();
            }
        }

        public WaveChart()
        {
            InitializeComponent();

            ChartWave.Plot.YAxis.Label("V (V)");
            ChartWave.Plot.YAxis.LabelStyle(null, null, 12);
            ChartWave.Plot.YAxis.Color(System.Drawing.Color.FromArgb(255, 31, 119, 180));

            ChartWave.Plot.YAxis2.Ticks(true);
            ChartWave.Plot.YAxis2.Label("I (A)");
            ChartWave.Plot.YAxis2.LabelStyle(null, null, 12);
            ChartWave.Plot.YAxis2.Color(System.Drawing.Color.FromArgb(255, 255, 127, 14));
        }

        double[] _idxs;
        SampleData _ADC;
        public SampleData ADC
        {
            get => _ADC;
            set
            {
                var adc = value;
                _idxs = new double[adc.VAC.Length];
                for (int i = 0; i < adc.VAC.Length; i++)
                {
                    _idxs[i] = i;
                }

                ChartWave.Plot.Clear();
                var plt1 = ChartWave.Plot.AddScatter(_idxs, adc.VAC, null, 1, 0);
                var plt2 = ChartWave.Plot.AddScatter(_idxs, adc.IAC, null, 1, 0);
                plt2.YAxisIndex = 1;

                _ADC = adc;

                if (!_autoScale)
                {
                    ChartWave.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
                    ChartWave.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin2, _axisLimitYMax2), 0, 1);
                }

                if (!IsVisibleVAC)
                {
                    plt1.IsVisible = false;
                }

                if (!IsVisibleIAC)
                {
                    plt2.IsVisible = false;
                }

                ChartWave.Refresh();

                _plotVAC = plt1;
                _plotIAC = plt2;
            }
        }

        public double AxisLimitXMax {
            get => _axisLimitXMax;
            set
            {
                _axisLimitXMax = value;
                ChartWave.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
            }
        }

        public double AxisLimitXMin {
            get => _axisLimitXMin;
            set
            {
                _axisLimitXMin = value;
                ChartWave.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
            }
        }

        public double AxisLimitYMax {
            get => _axisLimitYMax;
            set
            {
                _axisLimitYMax = value;
                ChartWave.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
            }
        }

        public double AxisLimitYMin
        {
            get => _axisLimitYMin;
            set
            {
                _axisLimitYMin = value;
                ChartWave.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin, _axisLimitYMax));
            }
        }

        public double AxisLimitYMax2 {
            get => _axisLimitYMax2;
            set
            {
                _axisLimitYMax2 = value;
                ChartWave.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin2, _axisLimitYMax2), 0, 1);
            }
        }

        public double AxisLimitYMin2 {
            get => _axisLimitYMin2;
            set
            {
                _axisLimitYMin2 = value;
                ChartWave.Plot.SetAxisLimits(new AxisLimits(_axisLimitXMin, _axisLimitXMax, _axisLimitYMin2, _axisLimitYMax2), 0, 1);
            }
        }

        private void ChartWave_AxesChanged(object sender, EventArgs e)
        {
            var axisLimits = ChartWave.Plot.GetAxisLimits();
            var axisLimits2 = ChartWave.Plot.GetAxisLimits(0, 1);

            _axisLimitXMax = axisLimits.XMax;
            _axisLimitXMin = axisLimits.XMin;
            _axisLimitYMax = axisLimits.YMax;
            _axisLimitYMin = axisLimits.YMin;
            _axisLimitYMax2 = axisLimits2.YMax;
            _axisLimitYMin2 = axisLimits2.YMin;

            AxesChanged?.Invoke(this, null);
            //ApplyAxesLimit();
        }
    }
}
