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
        MxZCom _mxzComm;
        bool bKeyCheck;
        string bKeyValue;
        public PagePhase()
        {
            InitializeComponent();
            bKeyCheck = false;
            bKeyValue = string.Empty;

        }

        public void KeyPairEvetnFunc(List<KeyValuePair<string, string>> data)
        {
            if (!bKeyCheck)
                return;

            if (bKeyValue == "")
                bKeyValue = data[36].Value;

            if (bKeyValue != data[36].Value)
            {
                bKeyValue = data[36].Value;
                TbPhaseValue.AppendText(bKeyValue + "\n");
                TbPhaseValue.ScrollToEnd();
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
                if (KiwoomCommon._mxzComm == null || !KiwoomCommon._mxzComm.IsConnected)
                    return;

                else if (KiwoomCommon._muxClient == null)
                {
                    KiwoomCommon._muxClient = new TcpClient("169.254.17.2", 54321);
                    KiwoomCommon._muxStream = KiwoomCommon._muxClient.GetStream();
                }

                if (KiwoomCommon._muxClient.Connected)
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
            if (KiwoomCommon._muxClient != null && KiwoomCommon._muxClient.Connected)
            {
                if (!string.IsNullOrEmpty(Messagge))
                {
                    byte[] data = Encoding.UTF8.GetBytes(Messagge);
                    KiwoomCommon._muxStream.Write(data, 0, data.Length);
                }
            }
        }


        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if((bool)e.NewValue)
            {
                MuxAutoConnect();
                TbPhaseValue.Clear();
                bKeyCheck = true;
            }
            else
            {
                bKeyCheck = false;
            }
           
        }

        //private void MuxAutoConnect()
        //{
        //    try
        //    {
        //        if (_mxzComm == null || !_mxzComm.IsConnected)
        //            return;

        //        else
        //        {
        //            _client = new TcpClient(MuxIpAddress, MuxPortNo);
        //            _stream = _client.GetStream();
        //        }

        //        if (_client.Connected)
        //        {
        //            DataSend($"TEST 0.1\n");
        //            Thread.Sleep(500);
        //            DataSend("MUX 2" + "\n");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Mux Connected Exception: " + ex);
        //    }
        //}
    }
}
