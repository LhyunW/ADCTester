using Mintech.Device.MxZ;
using MZ21_ADCTester.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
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

namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PagePhase.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PagePhase : UserControl
    {
        bool _bKeyCheck;
        string _bKeyValue;
        int _phaseValue;
        public PagePhase()
        {
            InitializeComponent();
            _bKeyCheck = false;
            _bKeyValue = string.Empty;
            _phaseValue = 0;

        }

        public void KeyPairEvetnFunc(List<KeyValuePair<string, string>> data)
        {
            _phaseValue = 0;

            if (!_bKeyCheck)
                return;

            if (_bKeyValue == "")
                _bKeyValue = data[36].Value; //Impedance에 Phase 값 가져옴.

            if (_bKeyValue != data[36].Value)
            {
                _bKeyValue = data[36].Value;
                

                TbPhaseValue.AppendText(_bKeyValue + "\n");
                TbPhaseValue.ScrollToEnd();
            }
        }

        private void RangeCalFunc(string val)
        {
            int rangeMin = KiwoomCommon.RangeMin;
            int rangeMax = KiwoomCommon.RangeMax;

            _phaseValue = int.Parse(val);

            if (rangeMin < _phaseValue && _phaseValue < rangeMax)
            {
                TbJudgment.Text = "Pass";
                TbJudgment.Foreground = new SolidColorBrush(Colors.Blue);
                TbRangeLv.Text = string.Empty;

                TestImg.Source = null;
            }
            else if (_phaseValue < rangeMin)
            {
                TbJudgment.Text = "Low";
                TbJudgment.Foreground = new SolidColorBrush(Colors.Green);

                if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 10) TbPhaseValue.Text = "Lv1";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 20) TbPhaseValue.Text = "Lv2";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 30) TbPhaseValue.Text = "Lv3";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 40) TbPhaseValue.Text = "Lv4";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 50) TbPhaseValue.Text = "Lv5";

                TestImg.Source = new BitmapImage(new Uri("Pack://application:,,,/Resources/RightKnob.png.png"));
            }
            else if (_phaseValue > rangeMax)
            {
                TbJudgment.Text = "High";
                TbJudgment.Foreground = new SolidColorBrush(Colors.Red);

                if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 10) TbPhaseValue.Text = "Lv1";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 20) TbPhaseValue.Text = "Lv2";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 30) TbPhaseValue.Text = "Lv3";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 40) TbPhaseValue.Text = "Lv4";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 50) TbPhaseValue.Text = "Lv5";

                TestImg.Source = new BitmapImage(new Uri("Pack://application:,,,/Resources/LeftKnob.png.png"));
            }
        }

        public void DisConnectActionFunc(bool conntectFlag)
        {
            if(conntectFlag)   ImConnectState.Source = new BitmapImage(new Uri("Pack://application:,,,/Resources/Smile.png"));
            else ImConnectState.Source = new BitmapImage(new Uri("Pack://application:,,,/Resources/angry.png"));
        }

        private void MuxAutoConnect()
        {
            try
            {
                if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
                    return;

                else if (KiwoomCommon.MuxClient == null)
                {
                    KiwoomCommon.MuxClient = new TcpClient("169.254.17.2", 54321);
                    KiwoomCommon.MuxStream = KiwoomCommon.MuxClient.GetStream();
                }

                if (KiwoomCommon.MuxClient.Connected)
                {
                    DataSend($"TEST 0.1\n");
                    Thread.Sleep(500);
                    DataSend("MUX 2" + "\n");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Mux Connected Exception: " + ex);
            }
        }

        private void DataSend(string Messagge)
        {
            if (KiwoomCommon.MuxClient != null && KiwoomCommon.MuxClient.Connected)
            {
                if (!string.IsNullOrEmpty(Messagge))
                {
                    byte[] data = Encoding.UTF8.GetBytes(Messagge);
                    KiwoomCommon.MuxStream.Write(data, 0, data.Length);
                }
            }
        }


        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if((bool)e.NewValue)
            {
                MuxAutoConnect();
                TbPhaseValue.Clear();
                TbJudgment.Clear();
                TbRangeLv.Clear();
                _bKeyCheck = true;
            }
            else
            {
                _bKeyCheck = false;
            }
           
        }
    }
}
