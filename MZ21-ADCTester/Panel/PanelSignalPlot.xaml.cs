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
using System.Diagnostics;

using Mintech.EIS;
using MZ21_ADCTester.ViewModel;

namespace MZ21_ADCTester.Panel
{
    /// <summary>
    /// PanelSignalPlot.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PanelSignalPlot : UserControl
    {
        SampleData _sample;

        public WaveChartWithControl WaveChartControl
        {
            get { return ChartVI; }
        }

        public SampleData SampleData
        {
            get => _sample;

            set
            {
                _sample = value;
                ChartVI.SampleData = _sample;
                ChartLissajous.SampleData = _sample;
                ChartSampleTimeI.SampleData = _sample;
                ChartSampleTimeV.SampleData = _sample;
                ChartSamplePowerI.SampleData = _sample;
                ChartSamplePowerV.SampleData = _sample;
                ChartSampleErrorI.SampleData = _sample;
                ChartSampleErrorV.SampleData = _sample;
            }
        }

        public MoveAvgValueResult ViewModel { get; set; }

        public PanelSignalPlot()
        {
            InitializeComponent();

            ViewModel = new MoveAvgValueResult();
            this.DataContext = ViewModel;
        }
    }
}
