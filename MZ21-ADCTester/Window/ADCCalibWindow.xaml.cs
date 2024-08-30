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
    /// SignalInfoWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ADCCalibWindow : Window
    {
        public ADCCalibWindow()
        {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.M && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Alt))
            {
                PageADCCalib.ButtonVisibility();
            }
        }
    }
}
