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
        public event EventHandler<List<KeyValuePair<string, string>>> keyVauePairEvent;

        MxZCom _mxzComm;

        public PagePhase()
        {
            InitializeComponent();

            
        }

        public void KeyPairEvetnFunc(List<KeyValuePair<string, string>> data)
        {
            foreach (var pair in data)
            {
                if (pair.Key == "Phase")
                {
                    TbPhaseValue.AppendText(pair.Value+"\n");
                }
            }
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

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            MuxAutoConnect();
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
