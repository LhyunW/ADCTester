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

using ScottPlot;
using Mintech.Devices;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics;

using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

namespace MZ21_ADCTester
{
    /// <summary>
    /// PageADCCalib.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageADCCalib : UserControl
    {
        MxZCom _mxzComm;
        bool _isPossibleRefresh;
        public PageADCCalib()
        {
            InitializeComponent();
            CbWriteFile.IsChecked = Properties.Settings.Default.IsWriteFile;

            SetAxixLimitDefault();
            SetTBLimitsEnable(!(bool)CbAutoScale.IsChecked);
        }


        //private async void MainUITimerTick(object sender, EventArgs e)
        //{
        //    //if(_mxzComm != null && _mxzComm.VDCDataList != null && _mxzComm.VDCDataList.Count > 0)
        //    //{
        //    //    LBCurrIdx.Content = "IDX: " + _mxzComm.VDCDataList.Last().Index;
        //    //}
        //    if (_mxzComm != null && _mxzComm.IsConnected)
        //    {
        //        st_adc_raw_data adc_raw_data = new st_adc_raw_data(0);
        //        await Task.Run(() => _mxzComm.ReadData(ref adc_raw_data, 0));

        //        //if (adc_raw_data != null)
        //        //{
        //        var vdcItems = new List<VDCItem>();
        //        for (int i = 0; i < adc_raw_data.SamplingCount; i++)
        //        {
        //            var vac = adc_raw_data.VACSamples[i];
        //            var iac = adc_raw_data.IACSamples[i];
        //            vdcItems.Add(new VDCItem(i, vac, iac, adc_raw_data.PointInCycle, adc_raw_data.DDSFrequency));
        //        }
        //        OnDataRead(vdcItems);
        //        //}
        //    }
        //}
        private void MainUITimerTick(object sender, EventArgs e)
        {
            //if(_mxzComm != null && _mxzComm.VDCDataList != null && _mxzComm.VDCDataList.Count > 0)
            //{
            //    LBCurrIdx.Content = "IDX: " + _mxzComm.VDCDataList.Last().Index;
            //}
            ReadData();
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
                    _isPossibleRefresh = true;
                }
                //timerUpdateVolt.Start();
            }
            else
            {
                DisableConUI(false);
                _mxzComm.Disconnect();

                //timerUpdateVolt.Stop();
            }
        }

        private void DisableConUI(bool disable)
        {
            if(disable)
            {
                BtnConnect.Content = "Disconnect";
                TBHostName.IsEnabled = false;
                TBTcpPort.IsEnabled = false;
                BtnStartTest.IsEnabled = true;
            }
            else
            {
                BtnConnect.Content = "Connect";
                TBHostName.IsEnabled = true;
                TBTcpPort.IsEnabled = true;
                BtnStartTest.IsEnabled = false;
            }
        }

        double[] _idxs;
        double[] _vdc1s;
        double[] _vdc2s;
        SampleData _sample;

        public void ReadData()
        {
            if (_mxzComm != null && _mxzComm.IsConnected)
            {
                st_adc_raw_data adc_raw_data = new st_adc_raw_data(0);
                if (_mxzComm.ReadData(ref adc_raw_data, 0))
                {
                    var vdcItems = new List<VDCItem>();
                    for (int i = 0; i < adc_raw_data.SamplingCount; i++)
                    {
                        var vac = adc_raw_data.VACSamples[i];
                        var iac = adc_raw_data.IACSamples[i];
                        vdcItems.Add(new VDCItem(i, vac, iac, adc_raw_data.PointInCycle, adc_raw_data.DDSFrequency));
                    }
                    OnDataRead(vdcItems);
                }
            }
        }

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
                WriteDataFile2(vdcItems);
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

        public void WriteDataFile2(List<VDCItem> vdcItems)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}ADCData_{1}.csv", targForderPath, DateTime.Now.ToString("yyyyMMddHHmmss"));

            var di = new DirectoryInfo(targForderPath);
            if (!di.Exists)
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

            var sample = new SampleData(vdcItems);
            var sigInfo = new SignalInfo(sample.VAC, sample.PointsInCycle, sample.Frequency);
            var sigInfo2 = new SignalInfo2(sample);

            file.WriteLine("SampleRawData");
            file.Write(0.0 + ","); // AuxTemperature
            file.Write(0.0 + ","); // AuxVoltage
            file.Write(0.0 + ","); //CurrentRange
            file.Write(sigInfo.Cycles + ",");
            file.Write(sigInfo.Frequency + ",");
            file.Write(sigInfo2.Impedance.Real + ",");
            file.Write(sigInfo2.Impedance.Imaginary + ",");
            file.Write(sigInfo.SamplingRate.ToString() + ",");
            file.Write(0.0 + ","); // Time

            foreach (VDCItem item in vdcItems)
            {
                file.Write(item.I + ",");
            }
            foreach (VDCItem item in vdcItems)
            {
                file.Write(item.V + ",");
            }
            file.WriteLine();

            file.Flush();
            file.Close();
            file.Dispose();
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
            ChartVdc.AxisLimitXMax = 1024;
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

        bool _isTesting;
        DispatcherTimer timer;
        private void BtnStartTest_Click(object sender, RoutedEventArgs e)
        {
            if((bool)RBTestModeAuto.IsChecked)
            {
                if (_isTesting)
                {
                    _isTesting = false;
                    BtnStartTest.Content = "START";
                    timer.Stop();
                    timer = null;
                }
                else
                {
                    _isTesting = true;
                    BtnStartTest.Content = "STOP";

                    timer = new DispatcherTimer();      //객체생성
                    timer.Interval = TimeSpan.FromMilliseconds(100);    //시간간격 설정
                    timer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
                    timer.Start();
                }
            }
            else
            {
                ReadData();
            }
        }

        CalibrationWindow _cbWindow;
        private void BtnCalibration_Click(object sender, RoutedEventArgs e)
        {
            if(_mxzComm != null && _mxzComm.IsConnected)
            {
                _cbWindow = new CalibrationWindow(_mxzComm);
                _cbWindow.Show();
            }
        }
    }
}
