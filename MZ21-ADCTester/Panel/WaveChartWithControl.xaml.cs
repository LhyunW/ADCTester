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

using Mintech.EIS;
namespace MZ21_ADCTester.Panel
{
    /// <summary>
    /// WaveChartWithControl.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class WaveChartWithControl : UserControl
    {
        public event EventHandler TbMoveAvgChanged;
        public event RoutedEventHandler BtnCsvCreateClick;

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
                Chart.ADC = _sampleData;
            }
        }

        public WaveChartWithControl()
        {
            InitializeComponent();

            TbMoveAvg.TextChanged += TbMoveAvg_TextChanged;
            BtnCsvCreate.Click += BtnCsvCreate_Click;
        }

        private void TbMoveAvg_TextChanged(object sender, TextChangedEventArgs e)
        {
            TbMoveAvgChanged?.Invoke(TbMoveAvg, EventArgs.Empty);
        }

        private void BtnCsvCreate_Click(object sender, RoutedEventArgs e)
        {
            BtnCsvCreateClick?.Invoke(this, e);
        }

        private void CbAutoScale_Click(object sender, RoutedEventArgs e)
        {
            Chart.AutoScale = (bool)CbAutoScale.IsChecked;
        }

        private void CbViewVAC_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (bool)CbViewVAC.IsChecked;
            Chart.IsVisibleVAC = isChecked;
        }

        private void CbViewIAC_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (bool)CbViewIAC.IsChecked;
            Chart.IsVisibleIAC = isChecked;
        }


    }
}
