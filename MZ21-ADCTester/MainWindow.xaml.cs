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

using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.IO.Ports;
using System.Diagnostics;

namespace MZ21_ADCTester
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PageTestADC_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void BtnTestADC_Click(object sender, RoutedEventArgs e)
        {
            new ADCCalibWindow().ShowDialog();
        }

        private void BtnTestImpedance_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new TestImpedanceWindow().ShowDialog();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
        }

        private void BtnAnalyzeImpedance_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new AnalyzeImpedanceWindow().ShowDialog();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
        }

        private void BtnCalibration_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new CalibrationWindow().ShowDialog();
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
        }

        private void BtnFWUpdate_Click(object sender, RoutedEventArgs e)
        {
            new FirmwareUpdateWindow().ShowDialog();
        }

        private void BtnCalibration2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new Calibration2Window().ShowDialog();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
        }

        private void BtnAnalyzeError_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //new AnalyzeErrorWindow().ShowDialog();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.M && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Alt))
            {
                if (BtnCalibration.IsVisible == true)
                {
                    BtnCalibration.Visibility = Visibility.Hidden;
                    BtnFWUpdate.Visibility = Visibility.Hidden;
                    BtnCalibration2.Visibility = Visibility.Hidden;
                    
                }
                else
                {
                    BtnCalibration.Visibility = Visibility.Visible;
                    BtnFWUpdate.Visibility = Visibility.Visible;
                    BtnCalibration2.Visibility = Visibility.Visible;
                }
            }
        }
    }
}
