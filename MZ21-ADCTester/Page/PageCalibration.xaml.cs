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

using Mintech.Device;
using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

using MZ21_ADCTester.Common;
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageCalibration.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageCalibration : UserControl
    {
        enum CalibState
        {
            None,
            Measure,
            CalcFactor,
            CheckMeasure,
            Checking
        }


        MxZCom _mxzComm;
        CurrentRange _currRange = CurrentRange.I4A;
        CalibState _calibState = CalibState.None;

        bool _isCalibrating = false;
        double _refR = 3.0;

        float[] CheckFreq = { 1000f, 790f, 630f, 500f, 400f, 320f, 250f, 200f, 160f, 130f,
            100f, 79f, 63f, 50f, 40f, 32f, 25f, 20f, 16f, 13f,
            10f, 7.9f, 6.3f, 5f, 4f, 3.2f, 2.5f, 2f, 1.6f, 1.3f,
            1f, 0.79f, 0.63f, 0.5f, 0.4f, 0.32f, 0.25f, 0.2f, 0.16f, 0.13f, 0.1f};

        public PageCalibration()
        {
            InitializeComponent();
        }

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            int port;
            if (!int.TryParse(TBTcpPort.Text, out port))
            {
                TBTcpPort.Text = "" + Properties.Settings.Default.TCPPort;
                return;
            }

            if (_mxzComm == null || !_mxzComm.IsConnected)
            {
                _mxzComm = new MxZCom();
                if (_mxzComm.Connect(TBHostName.Text, port))
                {
                    Properties.Settings.Default.TCPHostName = TBHostName.Text;
                    Properties.Settings.Default.TCPPort = port;
                    Properties.Settings.Default.Save();

                    DisableConUI(true);
                    _mxzComm.WriteData(st_rtc_t.Now);
                }
            }
            else
            {
                DisableConUI(false);
                _mxzComm.Disconnect();
            }
        }

        private void DisableConUI(bool disable)
        {
            if (disable)
            {
                BtnConnect.Content = "Disconnect";
                TBHostName.IsEnabled = false;
                TBTcpPort.IsEnabled = false;
                //nStartTest.IsEnabled = true;
            }
            else
            {
                BtnConnect.Content = "Connect";
                TBHostName.IsEnabled = true;
                TBTcpPort.IsEnabled = true;
                //BtnStartTest.IsEnabled = false;
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            _mxzComm?.Disconnect();
        }

        private void BtnStartCalibration_Click(object sender, RoutedEventArgs e)
        {
            double resist;
            if(!double.TryParse(TbRefResist.Text, out resist))
            {
                return;
            }
            _refR = resist;

            //_calibTimer = new DispatcherTimer();                      //객체생성
            //_calibTimer.Interval = TimeSpan.FromMilliseconds(500);    //시간간격 설정
            //_calibTimer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
            //_calibTimer.Start();
        }
    }
}
