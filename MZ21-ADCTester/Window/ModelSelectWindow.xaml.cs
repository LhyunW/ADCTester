using MZ21_ADCTester.Common;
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
using System.Windows.Shapes;

namespace MZ21_ADCTester
{
    /// <summary>
    /// ModelSelectWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ModelSelectWindow : Window
    {
        public ModelSelectWindow()
        {
            InitializeComponent();
            KiwoomCommon.SelectModelIndex = -1;
            KiwoomCommon.SelectModelName = string.Empty;
        }

        private void BtnMFZ_Click(object sender, RoutedEventArgs e)
        {
            KiwoomCommon.SelectModelName = "MFZ";
            KiwoomCommon.SelectModelIndex = 0;
            KiwoomCommon.RangeMin = -0.4;
            KiwoomCommon.RangeMax = -0.2;

            this.Close();
        }

        private void BtnMCZ_Click(object sender, RoutedEventArgs e)
        {
            KiwoomCommon.SelectModelName = "MCZ";
            KiwoomCommon.SelectModelIndex = 1;
            KiwoomCommon.RangeMin = -0.1 ;
            KiwoomCommon.RangeMax = 0.1;

            this.Close();
        }

        private void BtnMUZ_Click(object sender, RoutedEventArgs e)
        {
            KiwoomCommon.SelectModelName = "MUZ";
            KiwoomCommon.SelectModelIndex = 2;
            KiwoomCommon.RangeMin = -0.4;
            KiwoomCommon.RangeMax = -0.2;

            this.Close();
        }
    }
}
