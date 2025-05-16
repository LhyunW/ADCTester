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
        double _phaseValue;
        public PagePhase()
        {
            InitializeComponent();
            LbTitle.Content = string.Format("Result ({0})\n {1} ~ {2}",KiwoomCommon.SelectModelName, KiwoomCommon.RangeMin, KiwoomCommon.RangeMax);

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

                RangeCalFunc(_bKeyValue);
                TbPhaseValue.AppendText(_bKeyValue + "\n");
                TbPhaseValue.ScrollToEnd();
            }
        }

        private void RangeCalFunc(string val)
        {
            double rangeMin = KiwoomCommon.RangeMin;
            double rangeMax = KiwoomCommon.RangeMax;

            _phaseValue = double.Parse(val.Substring(0, val.Length-1));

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

                if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 10) TbRangeLv.Text = "Lv1";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 20) TbRangeLv.Text = "Lv2";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 30) TbRangeLv.Text = "Lv3";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 40) TbRangeLv.Text = "Lv4";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMin) < 50) TbRangeLv.Text = "Lv5";

                TestImg.Source = new BitmapImage(new Uri("Pack://application:,,,/Resources/RightKnob.png"));
            }
            else if (_phaseValue > rangeMax)
            {
                TbJudgment.Text = "High";
                TbJudgment.Foreground = new SolidColorBrush(Colors.Red);

                if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 10) TbRangeLv.Text = "Lv1";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 20) TbRangeLv.Text = "Lv2";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 30) TbRangeLv.Text = "Lv3";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 40) TbRangeLv.Text = "Lv4";
                else if (Math.Abs(_phaseValue) - Math.Abs(rangeMax) < 50) TbRangeLv.Text = "Lv5";

                TestImg.Source = new BitmapImage(new Uri("Pack://application:,,,/Resources/LeftKnob.png"));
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
                TbJudgment.Text = string.Empty;
                TbRangeLv.Text = string.Empty;
                _bKeyCheck = true;
            }
            else
            {
                _bKeyCheck = false;
            }
           
        }
    }
}
