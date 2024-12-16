using Mintech.Device.MxZ.Packets;
using Mintech.Device.MxZ;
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
using System.Net.Sockets;
using System.Threading;

namespace MZ21_ADCTester
{
    /// <summary>
    /// MuxConnectWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MuxConnectWindow : Window
    {
        MxZCom _mxzComm;

        private TcpClient _client;
        private NetworkStream _stream;
        private Thread _receiveThread;
        private bool _breceiveThread;

        public MuxConnectWindow()
        {
            InitializeComponent();
        }

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BtnConnect.Content is string content && content.Equals("Connect", StringComparison.OrdinalIgnoreCase))
                {
                    _client = new TcpClient(TBHostName.Text, Convert.ToInt32(TBTcpPort.Text));
                    _stream = _client.GetStream();
                    _receiveThread = new Thread(ReceiveMessages);
                    _breceiveThread = true;
                    _receiveThread.Start();
                    BtnConnect.Content = "DisConnect";
                }
                else
                {
                    if (_client != null)
                    {
                        // 연결 종료 시도
                        _breceiveThread = false;
                        _receiveThread.Join();
                        if (!_receiveThread.IsAlive)
                        {
                            _stream.Close();
                        }
                        
                        BtnConnect.Content = "Connect";
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"BtnConnect_Click Exception: " + ex);
            }
        }

        private void DisableConUI(bool disable)
        {
            if (disable)
            {
                BtnConnect.Content = "Disconnect";
                TBHostName.IsEnabled = false;
                TBTcpPort.IsEnabled = false;
            }
            else
            {
                BtnConnect.Content = "Connect";
                TBHostName.IsEnabled = true;
                TBTcpPort.IsEnabled = true;
            }
        }

        private void ReceiveMessages()
        {
            //24.12.16 1024 -> 262144 변경 lhw
            byte[] buffer = new byte[262144];
            while (_breceiveThread)
            {
                try
                {
                    if (_stream.DataAvailable) // 데이터가 있는 경우에만 읽기
                    {
                        int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            Dispatcher.Invoke(() => TbReceive.AppendText(response));
                            Dispatcher.Invoke(() => TbReceive.ScrollToEnd());
                        }
                        Console.Write("Thread Alive");
                    }

                    Thread.Sleep(200);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"ReceiveMessages Exception: "+ ex);
                    break;
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DataSend(TbSend.Text + "\n");
        }

        private void DataSend(string Messagge)
        {
            if (_client != null && _client.Connected)
            {
                if (!string.IsNullOrEmpty(Messagge))
                {
                    byte[] data = Encoding.UTF8.GetBytes(Messagge);
                    _stream.Write(data, 0, data.Length);
                    TbSend.Clear();
                }
            }
        }

        private void BtnHzSend_Click(object sender, RoutedEventArgs e)
        {
            DataSend($"TEST {TbHz.Text}\n");
            TbHz.Text = "";
        }

        private void BtnMux_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button btn)) return;

            int nTag = Convert.ToInt16(btn.Tag);

            if (nTag == 0)      DataSend("MUX 1" + "\n");
            else if (nTag == 1) DataSend("MUX 2" + "\n");
            else if (nTag == 2) DataSend("MUX 3" + "\n");
            else if (nTag == 3) DataSend("MUX 4" + "\n");
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            _breceiveThread = false;
        }
    }
}
