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
using System.IO;
using System.IO.Ports;
using System.Diagnostics;
using System.Windows.Threading;
using System.ComponentModel;

using Mintech.EIS;
using Mintech.Device;
using SampleData = Mintech.EIS.SampleData;

using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics;
namespace MZ21_ADCTester
{
    /// <summary>
    /// PageTestADC.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageTestADC : UserControl
    {
        IMCZComm _mczComm;
        bool _isPossibleRefresh;
        public PageTestADC()
        {
            InitializeComponent();
            TBBaudRate.Text = "" + Properties.Settings.Default.BaudRate;
            CbWriteFile.IsChecked = Properties.Settings.Default.IsWriteFile;

            SetAxixLimitDefault();
            SetTBLimitsEnable(!(bool)CbAutoScale.IsChecked);

            DispatcherTimer timer = new DispatcherTimer();      //객체생성
            timer.Interval = TimeSpan.FromMilliseconds(500);    //시간간격 설정
            timer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
            timer.Start();
        }

        private void MainUITimerTick(object sender, EventArgs e)
        {
            if(_mczComm != null && _mczComm.VDCDataList != null && _mczComm.VDCDataList.Count > 0)
            {
                LBCurrIdx.Content = "IDX: " + _mczComm.VDCDataList.Last().Index;
            }
        }

        private void CBPorts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var idx = CBPorts.SelectedIndex;
        }

        private void CBPorts_DropDownOpened(object sender, EventArgs e)
        {
            CBPorts.Items.Clear();
            foreach (string s in SerialPort.GetPortNames())
            {
                CBPorts.Items.Add(s);
            }

            if (CBPorts.Items.Count == 0)
            {
                CBPorts.SelectedIndex = -1;
            }
        }

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            var idx = CBPorts.SelectedIndex;

            if (idx == -1)
                return;

            int baudRate;
            if (!int.TryParse(TBBaudRate.Text, out baudRate))
            {
                TBBaudRate.Text = "" + Properties.Settings.Default.BaudRate;
                return;
            }

            if (_mczComm == null || !_mczComm.IsConnected)
            {
                _mczComm = new MCZComm();
                ((MCZComm)_mczComm).OnDataRead += OnDataRead;
                ((MCZComm)_mczComm).Connect(CBPorts.SelectedItem.ToString(), baudRate);
                Properties.Settings.Default.BaudRate = baudRate;
                Properties.Settings.Default.Save();

                DisableConUI(true);
                _isPossibleRefresh = true;
                //timerUpdateVolt.Start();
            }
            else
            {
                _mczComm.Disconnect();
                DisableConUI(false);
                //timerUpdateVolt.Stop();
            }
            //RefreshForm();
        }

        private void BtnConnectTCP_Click(object sender, RoutedEventArgs e)
        {
            int port;
            if (!int.TryParse(TBTcpPort.Text, out port))
            {
                TBTcpPort.Text = "" + Properties.Settings.Default.TCPPort;
                return;
            }

            if (_mczComm == null || !_mczComm.IsConnected)
            {
                _mczComm = new MCZCommTcp();
                ((MCZCommTcp)_mczComm).OnDataRead += OnDataRead;
                ((MCZCommTcp)_mczComm).Connect(TBHostName.Text, port);
                Properties.Settings.Default.TCPHostName = TBHostName.Text;
                Properties.Settings.Default.TCPPort = port;
                Properties.Settings.Default.Save();

                DisableConUI(true);
                _isPossibleRefresh = true;
                //timerUpdateVolt.Start();
            }
            else
            {
                DisableConUI(false);
                _mczComm.Disconnect();

                //timerUpdateVolt.Stop();
            }
        }

        private void DisableConUI(bool disable)
        {
            if(disable)
            {
                RbSerial.IsEnabled = false;
                RbTCP.IsEnabled = false;
                BtnConnect.Content = "Disconnect";
                CBPorts.IsEnabled = false;
                TBBaudRate.IsEnabled = false;
                BtnConnectTCP.Content = "Disconnect";
                TBHostName.IsEnabled = false;
                TBTcpPort.IsEnabled = false;
            }
            else
            {
                RbSerial.IsEnabled = true;
                RbTCP.IsEnabled = true;
                BtnConnect.Content = "Connect";
                CBPorts.IsEnabled = true;
                TBBaudRate.IsEnabled = true;
                BtnConnectTCP.Content = "Connect";
                TBHostName.IsEnabled = true;
                TBTcpPort.IsEnabled = true;
            }
        }

        double[] _idxs;
        double[] _vdc1s;
        double[] _vdc2s;
        SampleData _sample;

        int recvCnt = 0;
        int outCnt = 0;
        public void OnDataRead(List<VDCItem> vdcItems)
        {
            var idxs = new double[vdcItems.Count];
            var vdc1s = new double[vdcItems.Count];
            var vdc2s = new double[vdcItems.Count];
            int i = 0;

            foreach (var vdcItem in vdcItems)
            {
                idxs[i] = vdcItem.Index;
                vdc1s[i] = vdcItem.V;
                vdc2s[i] = vdcItem.I;
                i++;
            }

            this._idxs = idxs;
            this._vdc1s = vdc1s;
            this._vdc2s = vdc2s;

            _sample = new SampleData(vdcItems);

            if (Properties.Settings.Default.IsWriteFile)
            {
                WriteDataFile(vdcItems);
            }
            recvCnt = (recvCnt + 1) % (int.MaxValue - 1);
            if (_isPossibleRefresh)
            {
                _isPossibleRefresh = false;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    try
                    {
                        ChartVdc.ADC = _sample;

                         var sigInfo = new SignalInfo2(_sample);
                         PnSignalInfo.Values = sigInfo.ToKeyValuePairs();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message);
                        Debug.WriteLine(ex.StackTrace);
                    }
                outCnt = (outCnt + 1) % (int.MaxValue - 1);
                    tbOut.Text = "Out: " + outCnt;
                    tbRecv.Text = "Recv: " + recvCnt;
                    _isPossibleRefresh = true;
                }));
            }
        }

        public void WriteDataFile(List<VDCItem> vdcItems)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}ADCData_{1}.csv", targForderPath, DateTime.Now.ToString("yyyyMMddHHmmss"));

            var di = new DirectoryInfo(targForderPath);
            if(!di.Exists)
            {
                di.Create();
            }

            StreamWriter file;
            try
            {
                file = new StreamWriter(filePath, false);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
                return;
            }

            foreach (var vdcItem in vdcItems)
            {
                file.WriteLine("{0},{1},{2},", vdcItem.Index, vdcItem.V, vdcItem.I);
            }
            file.Flush();
            file.Close();
            file.Dispose();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //var vdcItems = new List<VDCItem>();

            //if(k == 0)
            //{
            //    for (int i = 0; i < 1000; i++)
            //    {
            //        vdcItems.Add(new VDCItem(i, Math.Tan(i/4), Math.Tan(i/2)));
            //    }
            //}
            //else if(k == 1)
            //{
            //    for (int i = 0; i < 1000; i++)
            //    {
            //        vdcItems.Add(new VDCItem(i, Math.Tan(i / 8) * 2, Math.Tan(i / 4) * 2));
            //    }
            //}
            //else
            //{
            //    for (int i = 0; i < 1000; i++)
            //    {
            //        vdcItems.Add(new VDCItem(i, Math.Tan(i / 16) * 4, Math.Tan(i / 8) * 4));
            //    }
            //}

            //k = ++k % 3;

            //OnDataRead(vdcItems);
        }

        private void CbWriteFile_Click(object sender, RoutedEventArgs e)
        {
            if(CbWriteFile.IsChecked == true)
            {
                Properties.Settings.Default.IsWriteFile = true;
            }
            else if(CbWriteFile.IsChecked == false)
            {
                Properties.Settings.Default.IsWriteFile = false;
            }
            else // null
            {
                Properties.Settings.Default.IsWriteFile = false;
            }
            Properties.Settings.Default.Save();
        }

        private void ChartVdc1_AxesChanged(object sender, EventArgs e)
        {
            ApplyAxesLimit();
        }

        private void ApplyAxesLimit()
        {
            RefrashLimitValues();
        }

        private void RefrashLimitValues()
        {
            TbAxisLimitXMax.Text = "" + ChartVdc.AxisLimitXMax;
            TbAxisLimitXMin.Text = "" + ChartVdc.AxisLimitXMin;
            TbAxisLimitYMax.Text = "" + ChartVdc.AxisLimitYMax;
            TbAxisLimitYMin.Text = "" + ChartVdc.AxisLimitYMin;
            TbAxisLimitYMax2.Text = "" + ChartVdc.AxisLimitYMax2;
            TbAxisLimitYMin2.Text = "" + ChartVdc.AxisLimitYMin2;
        }

        private void TbAxisLimit_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox)
            {
                var tbox = (TextBox)sender;
                var tbName = ((TextBox)sender).Name;
                double limit;
                if (!double.TryParse(tbox.Text, out limit))
                {
                    RefrashLimitValues();
                    return;
                }
                switch (tbName)
                {
                    case "TbAxisLimitXMax":
                        if (limit > ChartVdc.AxisLimitXMin)
                        {
                            ChartVdc.AxisLimitXMax = limit;
                        }
                        break;
                    case "TbAxisLimitXMin":
                        if (ChartVdc.AxisLimitXMax > limit)
                        {
                            ChartVdc.AxisLimitXMin = limit;
                        }
                        break;
                    case "TbAxisLimitYMax":
                        if (limit > ChartVdc.AxisLimitYMin)
                        {
                            ChartVdc.AxisLimitYMax = limit;
                        }
                        break;
                    case "TbAxisLimitYMin":
                        if (ChartVdc.AxisLimitYMax > limit)
                        {
                            ChartVdc.AxisLimitYMin = limit;
                        }
                        break;
                    case "TbAxisLimitYMax2":
                        if (limit > ChartVdc.AxisLimitYMin2)
                        {
                            ChartVdc.AxisLimitYMax2 = limit;
                        }
                        break;
                    case "TbAxisLimitYMin2":
                        if (ChartVdc.AxisLimitYMax2 > limit)
                        {
                            ChartVdc.AxisLimitYMin2 = limit;
                        }
                        break;
                    default:
                        return;
                }
            }

            RefrashLimitValues();
        }

        private void TbXMax_LostFocus(object sender, RoutedEventArgs e)
        {

        }

        private void CbAutoScale_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (bool)CbAutoScale.IsChecked;
            ChartVdc.AutoScale = isChecked;
            SetTBLimitsEnable(!isChecked);
        }

        private void SetTBLimitsEnable(bool isEnable)
        {
            TbAxisLimitXMax.IsEnabled = isEnable;
            TbAxisLimitXMin.IsEnabled = isEnable;
            TbAxisLimitYMax.IsEnabled = isEnable;
            TbAxisLimitYMin.IsEnabled = isEnable;
            TbAxisLimitYMax2.IsEnabled = isEnable;
            TbAxisLimitYMin2.IsEnabled = isEnable;
        }

        private void CbViewVAC_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (bool)CbViewVAC.IsChecked;
            ChartVdc.IsVisibleVAC = isChecked;
        }

        private void CbViewIAC_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (bool)CbViewIAC.IsChecked;
            ChartVdc.IsVisibleIAC = isChecked;
        }

        private void SetAxixLimitDefault()
        {
            //24.12.16 1024 -> 262144 변경 lhw
            ChartVdc.AxisLimitXMax = 262144;
            ChartVdc.AxisLimitXMin = 0;
            ChartVdc.AxisLimitYMax = 0.004;
            ChartVdc.AxisLimitYMin = -0.004;
            ChartVdc.AxisLimitYMax2 = 0.4;
            ChartVdc.AxisLimitYMin2 = -0.4;

            ApplyAxesLimit();
        }

        private void BtnAxixLimitsDefault_Click(object sender, RoutedEventArgs e)
        {
            SetAxixLimitDefault();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            var radioButton = (RadioButton)sender;

            string tag = radioButton.Tag as string;
            switch(tag)
            {
                case "Serial":
                    PNSerial.Visibility = Visibility.Visible;
                    PNTcp.Visibility = Visibility.Collapsed;
                    break;
                case "TCP":
                    PNSerial.Visibility = Visibility.Collapsed;
                    PNTcp.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            RbTCP.IsChecked = true;
        }
    }
}
