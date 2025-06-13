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
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics;

using Mintech.EIS;
using Mintech.Device;

using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;
using SampleData = Mintech.EIS.SampleData;
using System.Threading;
using System.Drawing.Drawing2D;
using System.Net.Sockets;
using MZ21_ADCTester.Common;
namespace MZ21_ADCTester
{
    /// <summary>
    /// PageADCCalib.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageADCCalib : UserControl
    {
        public event EventHandler<List<KeyValuePair<string, string>>> keyVauePairEvent;
        public event EventHandler<bool> disConntectActionEvent;
        

        List<List<VDCItem>> VDCEisList = new List<List<VDCItem>>();
        List<SampleData> TestSampleData = new List<SampleData>();

        bool _isPossibleRefresh;
        bool _isChkErrStarted;

        Button[] BtnRange = new Button[4];

        public PageADCCalib()
        {
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                return; // 디자인 타임에서는 빠져나간다
            }

            InitializeComponent();
            CbWriteFile.IsChecked = Properties.Settings.Default.IsWriteFile;

            SetAxixLimitDefault();
            SetTBLimitsEnable(!(bool)CbAutoScale.IsChecked);

            IpAddress = "169.254.17.2";
            PortNo = 2000;

            MuxIpAddress = "169.254.17.2";
            MuxPortNo = 54321;

            BtnRange[0] = BtnRange4A;
            BtnRange[1] = BtnRange2A;
            BtnRange[2] = BtnRange04A;
            BtnRange[3] = BtnRange02A;

            InitConnect();
            RagneVisible();
        }

        private void InitConnect()
        {
            bool isChecked = (bool)CbAutoScale.IsChecked;
            ChartVdc.AutoScale = isChecked;
            SetTBLimitsEnable(!isChecked);

            this.Cursor = Cursors.Wait;
            Dispatcher.BeginInvoke(new Action(async () =>
            {
                await Task.Delay(1000); // UI가 렌더링될 시간을 줌
                AutoConnect(); // UI가 표시된 후 실행

            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //bool isChecked = (bool)CbAutoScale.IsChecked;
            //ChartVdc.AutoScale = isChecked;
            //SetTBLimitsEnable(!isChecked);

            //this.Cursor = Cursors.Wait;
            //Dispatcher.BeginInvoke(new Action(async () =>
            //{
            //    await Task.Delay(1000); // UI가 렌더링될 시간을 줌
            //    AutoConnect(); // UI가 표시된 후 실행
                
            //}), System.Windows.Threading.DispatcherPriority.Background);

            //AutoConnect();

            //Thread.Sleep(1000);

            //StartTest();
        }

        private string _ipAddress;
        public string IpAddress
        {
            get { return _ipAddress; }
            set
            {
                _ipAddress = value;
            }
        }
        private int _portNo;
        public int PortNo
        {
            get { return _portNo; }
            set
            {
                _portNo = value;
            }
        }

        private string _muxipAddress;
        public string MuxIpAddress
        {
            get { return _muxipAddress; }
            set
            {
                _muxipAddress = value;
            }
        }
        private int _muxportNo;
        public int MuxPortNo
        {
            get { return _muxportNo; }
            set
            {
                _muxportNo = value;
            }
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

            if (CbSample4byte.IsChecked == true) ReadData2(true);
            else ReadData2();
            //ReadData();
        }

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            int port;
            if (!int.TryParse(TBTcpPort.Text, out port))
            {
                TBTcpPort.Text = "" + Properties.Settings.Default.TCPPort;
                return;
            }

            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                KiwoomCommon.MxzComm = new MxZCom();
                if (KiwoomCommon.MxzComm.Connect(TBHostName.Text, port))
                {
                    Properties.Settings.Default.TCPHostName = TBHostName.Text;
                    Properties.Settings.Default.TCPPort = port;
                    Properties.Settings.Default.Save();

                    DisableConUI(true);
                    _isPossibleRefresh = true;
                    KiwoomCommon.MxzComm.WriteData(st_rtc_t.Now);
                }
            }
            else
            {
                DisableConUI(false);
                KiwoomCommon.MxzComm.Disconnect();
            }
        }

        //private void AutoConnect()
        //{
        //    try
        //    {
        //        if (_mxzComm == null || !_mxzComm.IsConnected)
        //        {
        //            _mxzComm = new MxZCom();

        //            if (_mxzComm.Connect(IpAddress, PortNo))
        //            {
        //                Properties.Settings.Default.TCPHostName = IpAddress;
        //                Properties.Settings.Default.TCPPort = PortNo;
        //                Properties.Settings.Default.Save();

        //                DisableConUI(true);
        //                _isPossibleRefresh = true;
        //                _mxzComm.WriteData(st_rtc_t.Now);

        //                RBTestModeAuto.IsChecked = true;

        //                TestImg.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/smile.png"));

        //                BtnRefresh.IsEnabled = false;
        //                MuxAutoConnect();
        //                Thread.Sleep(500);
        //                StartTest();

        //                this.Cursor = Cursors.Arrow;
        //            }
        //            else
        //            {
        //                this.Cursor = Cursors.Wait;
        //                Thread.Sleep(500);
        //                AutoConnect();
        //            }
        //        }
        //        else
        //        {
        //            DisableConUI(false);
        //            _mxzComm.Disconnect();
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //        MessageBox.Show("연결 실패");
        //    }

        //}

        private async void AutoConnect()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                const int retryDelay = 1000; // 1초 대기

                while ((KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected))
                {
                    KiwoomCommon.MxzComm = new MxZCom();
                    if (KiwoomCommon.MxzComm.Connect(IpAddress, PortNo))
                    {
                        Properties.Settings.Default.TCPHostName = IpAddress;
                        Properties.Settings.Default.TCPPort = PortNo;
                        Properties.Settings.Default.Save();

                        DisableConUI(true);
                        _isPossibleRefresh = true;
                        KiwoomCommon.MxzComm.WriteData(st_rtc_t.Now);

                        RBTestModeAuto.IsChecked = true;
                        TestImg.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/smile.png"));
                        disConntectActionEvent.Invoke(this, true);
                        BtnRefresh.IsEnabled = false;

                        ModelRangeSet();

                        MuxAutoConnect();
                        await Task.Delay(500);
                        StartTest();

                        this.Cursor = Cursors.Arrow;
                        return;
                    }

                    await Task.Delay(retryDelay);
                }

                MessageBox.Show("연결 실패");
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                MessageBox.Show("예외 발생: " + ex.Message);
                this.Cursor = Cursors.Arrow;
            }
        }

        private void DisableConUI(bool disable)
        {
            if (disable)
            {
                BtnConnect.Content = "Disconnect";
                TBHostName.IsEnabled = false;
                TBTcpPort.IsEnabled = false;
                BtnStartTest.IsEnabled = true;
                BtnCalibration.IsEnabled = true;
                BtnConfiguration.IsEnabled = true;
            }
            else
            {
                BtnConnect.Content = "Connect";
                TBHostName.IsEnabled = true;
                TBTcpPort.IsEnabled = true;
                BtnStartTest.IsEnabled = false;
                BtnCalibration.IsEnabled = false;
                BtnConfiguration.IsEnabled = false;
            }
        }

        double[] _idxs;
        double[] _vdc1s;
        double[] _vdc2s;
        SampleData _sample;

        public void ReadData()
        {
            if (KiwoomCommon.MxzComm != null && KiwoomCommon.MxzComm.IsConnected)
            {
                st_adc_raw_data adc_raw_data = new st_adc_raw_data(0);
                if (KiwoomCommon.MxzComm.ReadData(ref adc_raw_data, 0))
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
        public async void ReadData2(bool byteFlag = false)
        {
            if (KiwoomCommon.MxzComm != null && KiwoomCommon.MxzComm.IsConnected)
            {
                if (!byteFlag)
                {
                    st_adc_raw_data adc_raw_data = new st_adc_raw_data(0);

                    if (KiwoomCommon.MxzComm.ReadData(ref adc_raw_data, 0))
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
                else
                {
                    st_adc_raw_data2 adc_raw_data = new st_adc_raw_data2(0);

                    if (KiwoomCommon.MxzComm.ReadData2(ref adc_raw_data, 0))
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
            else
            {
                
                _isTesting = false;
                BtnStartTest.Content = "START";
                timer.Stop();
                timer = null;
                RBTestModeSingle.IsEnabled = true;
                RBTestModeAuto.IsEnabled = true;

                if (VDCEisList.Count >= 1)
                {
                    WriteDataFile4(VDCEisList);
                    VDCEisList.Clear();
                    ListCount = -1;
                }
                TestImg.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/angry.png"));
                disConntectActionEvent.Invoke(this, false);

                await Task.Delay(500);

                this.Cursor = Cursors.Wait;
                KiwoomCommon.MuxClient.Close();
                AutoConnect();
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
                WriteDataFile5(vdcItems);
            }


            //2024.09.03 lhw WrtieFile 체크 시 
            if ((VDCEisList.Count >= 200) || (!Properties.Settings.Default.IsWriteFile && VDCEisList.Count >= 1))
            {
                WriteDataFile4(VDCEisList);
                VDCEisList.Clear();
                ListCount = -1;
            }

            if (_isChkErrStarted)
            {
                var vp = (_errChkLimitVMax - _errChkLimitVMin) * (_errChkThresholdVPer / 100.0);
                var ip = (_errChkLimitIMax - _errChkLimitIMin) * (_errChkThresholdIPer / 100.0);
                var outterVMax = _errChkLimitVMax + vp;
                var innerVMax = _errChkLimitVMax - vp;
                var outterVMin = _errChkLimitVMin - vp;
                var innerVMin = _errChkLimitVMin + vp;

                var outterIMax = _errChkLimitIMax + ip;
                var innerIMax = _errChkLimitIMax - ip;
                var outterIMin = _errChkLimitIMin - ip;
                var innerIMin = _errChkLimitIMin + ip;

                if (vdc1s.Max() > outterVMax || vdc1s.Max() < innerVMax
                    || vdc1s.Min() < outterVMin || vdc1s.Min() > innerVMin
                    || vdc2s.Max() > outterIMax || vdc2s.Max() < innerIMax
                    || vdc2s.Min() < outterIMin || vdc2s.Min() > innerIMin)
                {
                    WriteDataFile3(vdcItems);
                }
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
                        keyVauePairEvent.Invoke(this, sigInfo.ToKeyValuePairs());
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

            foreach (var vdcItem in vdcItems)
            {
                file.WriteLine("{0},{1},{2},", vdcItem.Index, vdcItem.V, vdcItem.I);
            }
            file.Flush();
            file.Close();
            file.Dispose();
        }

        int ListCount = -1;

        public void WriteDataFile2(List<VDCItem> vdcItems)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}ADCData_[{1}]_{2}.csv", targForderPath, KiwoomCommon.MxzComm.HostName.Replace('.', '_'), DateTime.Now.ToString("yyyyMMddHHmmss"));

            var di = new DirectoryInfo(targForderPath);

            if (!File.Exists(filePath))
            {
                VDCEisList.Add(vdcItems);
                TestSampleData.Add(new SampleData(vdcItems));
                ListCount++;
            }
            else
            {
                VDCEisList[ListCount] = vdcItems;
                TestSampleData[ListCount] = new SampleData(vdcItems);
            }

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
                Debug.WriteLine(e.Message);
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

        public void WriteDataFile3(List<VDCItem> vdcItems)
        {
            var targForderPath = string.Format("{0}Data\\{1}\\", AppDomain.CurrentDomain.BaseDirectory, _chkErrDirName);
            var filePath = string.Format("{0}ADCData_[{1}]_{2}.csv", targForderPath, KiwoomCommon.MxzComm.HostName.Replace('.', '_'), DateTime.Now.ToString("yyyyMMddHHmmss"));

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

            foreach (var vdcItem in vdcItems)
            {
                file.WriteLine("{0},{1},{2},", vdcItem.Index, vdcItem.V, vdcItem.I);
            }
            file.Flush();
            file.Close();
            file.Dispose();
        }

        public void WriteDataFile4(List<List<VDCItem>> vdcItems)
        {
            var targForderPath = string.Format("{0}Data\\EisTest\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}EISData_[{1}]_{2}.csv", targForderPath, KiwoomCommon.MxzComm.HostName.Replace('.', '_'), DateTime.Now.ToString("yyyyMMddHHmmss"));

            var di = new DirectoryInfo(targForderPath);
            if (!di.Exists)
            {
                di.Create();
            }

            StreamWriter file;
            try
            {
                file = new StreamWriter(filePath, false, Encoding.UTF8);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
                Debug.WriteLine(e.Message);
                return;
            }

            file.WriteLine("Measurement Result,");
            file.WriteLine(",No.,Time(s),Freq(Hz),Z_re(mΩ),Z_im(mΩ),Z_mag(mΩ),Z_phase(°),Vdc(V),Temp(℃),");

            for (int i = 0; i < TestSampleData.Count; i++)
            {
                var sigInfo = new SignalInfo2(TestSampleData[i]);
                file.WriteLine(",{0},{1},{2},{3},{4},{5},{6},{7},{8},",
                    (i + 1),
                    0,
                    sigInfo.SampleData.Frequency.ToString("F3"),
                    sigInfo.Impedance.Real,
                    sigInfo.Impedance.Imaginary,
                    sigInfo.Impedance.Magnitude,
                    sigInfo.Impedance.Phase,
                    "000",
                    "9999");
            }

            file.WriteLine("");
            file.WriteLine("Values of Circuit Elements,");
            file.WriteLine(",Rs[mΩ],Rct[mΩ],Cdl[F],Approximation Start,Approximation End,");
            file.WriteLine(",{0:G6},{1:G6},{2:G6},{3},{4},", 0, 0, 0, 0, 0);

            file.WriteLine("SampleRawData");

            for (int i = 0; i < vdcItems.Count; i++)
            {
                var sample = new SampleData(vdcItems[i]);
                var sigInfo = new SignalInfo(sample.VAC, sample.PointsInCycle, sample.Frequency);
                var sigInfo2 = new SignalInfo2(sample);


                file.Write(0.0 + ","); // AuxTemperature
                file.Write(0.0 + ","); // AuxVoltage
                file.Write(0.0 + ","); //CurrentRange
                file.Write(sigInfo.Cycles + ",");
                file.Write(sigInfo.Frequency + ",");
                file.Write(sigInfo2.Impedance.Real + ",");
                file.Write(sigInfo2.Impedance.Imaginary + ",");
                file.Write(sigInfo.SamplingRate.ToString() + ",");
                file.Write(0.0 + ","); // Time

                foreach (VDCItem item in vdcItems[i])
                {
                    file.Write(item.I + ",");
                }
                foreach (VDCItem item in vdcItems[i])
                {
                    file.Write(item.V + ",");
                }
                file.WriteLine();
            }

            file.Flush();
            file.Close();
            file.Dispose();
        }

        public void WriteDataFile5(List<VDCItem> vdcItems)  //Write File Check 시 저장 형시 변경 -> 팀장님 요청 25.01.03 lhw
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}ADCData_[{1}]_{2}.csv", targForderPath, KiwoomCommon.MxzComm.HostName.Replace('.', '_'), DateTime.Now.ToString("yyyyMMddHHmmss"));

            var di = new DirectoryInfo(targForderPath);

            if (!File.Exists(filePath))
            {
                VDCEisList.Add(vdcItems);
                TestSampleData.Add(new SampleData(vdcItems));
                ListCount++;
            }
            else
            {
                VDCEisList[ListCount] = vdcItems;
                TestSampleData[ListCount] = new SampleData(vdcItems);
            }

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
                Debug.WriteLine(e.Message);
                return;
            }

            var sample = new SampleData(vdcItems);
            var sigInfo = new SignalInfo(sample.VAC, sample.PointsInCycle, sample.Frequency);
            var sigInfo2 = new SignalInfo2(sample);

            file.WriteLine("SampleRawData");

            file.WriteLine("Number" + "," + "V" + "," + "I");

            for (int i = 0; i < vdcItems.Count; i++)
            {
                file.WriteLine(i + "," + vdcItems[i].V + "," + vdcItems[i].I);
            }

            //file.Write(0.0 + ","); // AuxTemperature
            //file.Write(0.0 + ","); // AuxVoltage
            //file.Write(0.0 + ","); //CurrentRange
            //file.Write(sigInfo.Cycles + ",");
            //file.Write(sigInfo.Frequency + ",");
            //file.Write(sigInfo2.Impedance.Real + ",");
            //file.Write(sigInfo2.Impedance.Imaginary + ",");
            //file.Write(sigInfo.SamplingRate.ToString() + ",");
            //file.Write(0.0 + ","); // Time

            //foreach (VDCItem item in vdcItems)
            //{
            //    file.Write(item.I + ",");
            //}
            //foreach (VDCItem item in vdcItems)
            //{
            //    file.Write(item.V + ",");
            //}
            file.WriteLine();

            file.Flush();
            file.Close();
            file.Dispose();
        }

        private void CbWriteFile_Click(object sender, RoutedEventArgs e)
        {
            if (CbWriteFile.IsChecked == true)
            {
                Properties.Settings.Default.IsWriteFile = true;
            }
            else if (CbWriteFile.IsChecked == false)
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

        bool _isTesting;
        DispatcherTimer timer;
        private void BtnStartTest_Click(object sender, RoutedEventArgs e)
        {
            if ((bool)RBTestModeAuto.IsChecked)
            {
                if (_isTesting)
                {
                    _isTesting = false;
                    BtnStartTest.Content = "START";
                    timer.Stop();
                    timer = null;
                    RBTestModeSingle.IsEnabled = true;
                    RBTestModeAuto.IsEnabled = true;

                    if (VDCEisList.Count >= 1)
                    {
                        WriteDataFile4(VDCEisList);
                        VDCEisList.Clear();
                        ListCount = -1;
                    }
                }
                else
                {
                    _isTesting = true;
                    BtnStartTest.Content = "STOP";
                    RBTestModeSingle.IsEnabled = false;
                    RBTestModeAuto.IsEnabled = false;
                    timer = new DispatcherTimer();      //객체생성
                    timer.Interval = TimeSpan.FromMilliseconds(100);    //시간간격 설정
                    timer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
                    timer.Start();
                }
            }
            else
            {
                if (CbSample4byte.IsChecked == true) ReadData2(true);
                else ReadData2();
            }
        }

        private void StartTest()
        {
            if ((bool)RBTestModeAuto.IsChecked)
            {
                if (_isTesting)
                {
                    _isTesting = false;
                    BtnStartTest.Content = "START";
                    timer.Stop();
                    timer = null;
                    RBTestModeSingle.IsEnabled = true;
                    RBTestModeAuto.IsEnabled = true;

                    if (VDCEisList.Count >= 1)
                    {
                        WriteDataFile4(VDCEisList);
                        VDCEisList.Clear();
                        ListCount = -1;
                    }
                }
                else
                {
                    _isTesting = true;
                    BtnStartTest.Content = "STOP";
                    RBTestModeSingle.IsEnabled = false;
                    RBTestModeAuto.IsEnabled = false;
                    timer = new DispatcherTimer();      //객체생성
                    timer.Interval = TimeSpan.FromMilliseconds(100);    //시간간격 설정
                    timer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
                    timer.Start();
                }
            }
            else
            {
                if (CbSample4byte.IsChecked == true) ReadData2(true);
                else ReadData2();
            }
        }

        CalibrationFactorWindow _cbWindow;
        private void BtnCalibration_Click(object sender, RoutedEventArgs e)
        {
            if (KiwoomCommon.MxzComm != null && KiwoomCommon.MxzComm.IsConnected)
            {
                _cbWindow = new CalibrationFactorWindow(KiwoomCommon.MxzComm);
                _cbWindow.Show();
            }
        }

        ConfigurationWindow _cfgWindow;
        private void BtnConfiguration_Click(object sender, RoutedEventArgs e)
        {
            if (KiwoomCommon.MxzComm != null && KiwoomCommon.MxzComm.IsConnected)
            {
                _cfgWindow = new ConfigurationWindow(KiwoomCommon.MxzComm);
                _cfgWindow.Show();
            }
        }

        private void BtnXMaxDoubling_Click(object sender, RoutedEventArgs e)
        {
            ChartVdc.AxisLimitXMax *= 2.0;
            ChartVdc.AxisLimitXMin *= 2.0;
            RefrashLimitValues();
        }

        private void BtnXMaxHalving_Click(object sender, RoutedEventArgs e)
        {
            ChartVdc.AxisLimitXMax /= 2.0;
            ChartVdc.AxisLimitXMin /= 2.0;
            RefrashLimitValues();
        }

        double _errChkLimitVMax;
        double _errChkLimitVMin;
        double _errChkLimitIMax;
        double _errChkLimitIMin;
        double _errChkThresholdVPer;
        double _errChkThresholdIPer;
        string _chkErrDirName;
        private void BtnStartLogErr_Click(object sender, RoutedEventArgs e)
        {
            if (_isChkErrStarted)
            {
                _isChkErrStarted = false;
                BtnStartLogErr.Content = "Logging\nSTART";
                TbChkErrLimitVMax.IsEnabled = true;
                TbChkErrLimitVMin.IsEnabled = true;
                TbChkErrLimitIMax.IsEnabled = true;
                TbChkErrLimitIMin.IsEnabled = true;
                TbChkErrThresholdVolt.IsEnabled = true;
                TbChkErrThresholdCurr.IsEnabled = true;
            }
            else
            {
                double limit;
                if (!double.TryParse(TbChkErrLimitVMax.Text, out limit))
                {
                    MessageBox.Show("올바른 V Max 값을 입력하세요.");
                    return;
                }
                _errChkLimitVMax = limit;

                if (!double.TryParse(TbChkErrLimitVMin.Text, out limit))
                {
                    MessageBox.Show("올바른 V Min 값을 입력하세요.");
                    return;
                }
                _errChkLimitVMin = limit;

                if (!double.TryParse(TbChkErrLimitIMax.Text, out limit))
                {
                    MessageBox.Show("올바른 I Max 값을 입력하세요.");
                    return;
                }
                _errChkLimitIMax = limit;

                if (!double.TryParse(TbChkErrLimitIMin.Text, out limit))
                {
                    MessageBox.Show("올바른 I Min 값을 입력하세요.");
                    return;
                }
                _errChkLimitIMin = limit;

                if (_errChkLimitVMin >= _errChkLimitVMax
                    || _errChkLimitIMin >= _errChkLimitIMax)
                {
                    MessageBox.Show("Max값은 Min값보다 커야합니다.");
                    return;
                }

                if (!double.TryParse(TbChkErrThresholdVolt.Text, out limit)
                    || limit > 100.0 || limit < 0.0)
                {
                    MessageBox.Show("올바른 전압범위(0~100)를 입력하세요.");
                    return;
                }
                _errChkThresholdVPer = limit;

                if (!double.TryParse(TbChkErrThresholdCurr.Text, out limit)
                    || limit > 100.0 || limit < 0.0)
                {
                    MessageBox.Show("올바른 전류범위(0 ~ 100)를 입력하세요.");
                    return;
                }
                _errChkThresholdIPer = limit;

                _chkErrDirName = "CheckErrerLog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                _isChkErrStarted = true;
                BtnStartLogErr.Content = "Logging\nSTOP";
                TbChkErrLimitVMax.IsEnabled = false;
                TbChkErrLimitVMin.IsEnabled = false;
                TbChkErrLimitIMax.IsEnabled = false;
                TbChkErrLimitIMin.IsEnabled = false;
                TbChkErrThresholdVolt.IsEnabled = false;
                TbChkErrThresholdCurr.IsEnabled = false;
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            //_mxzComm?.Disconnect();
        }

        double _ddsFrequency;
        double _ddsPhase;
        double _adcFrequency;
        private void TbDDSFreq_LostFocus(object sender, RoutedEventArgs e)
        {
            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            float res;
            if (!float.TryParse(TbDDSFreq.Text, out res)
                || res < DeviceConstants.DDS_FREQ_MIN || res > DeviceConstants.DDS_FREQ_MAX)
            {
                TbDDSFreq.Text = _ddsFrequency.ToString("F4");
                return;
            }

            _ddsFrequency = res;

            var ddsCond = new st_dds_cond(0);
            ddsCond.DDSMode = 2;
            ddsCond.DDSFrequency = (float)_ddsFrequency;
            ddsCond.DDSPhase = (float)_ddsPhase;
            KiwoomCommon.MxzComm.WriteData(ddsCond);

            TbDDSFreq.Text = _ddsFrequency.ToString("F4");
        }

        private void TbDDSPhase_LostFocus(object sender, RoutedEventArgs e)
        {
            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            float res;
            if (!float.TryParse(TbDDSPhase.Text, out res)
                || res < DeviceConstants.DDS_PHASE_MIN || res > DeviceConstants.DDS_PHASE_MAX)
            {
                TbDDSPhase.Text = _ddsPhase.ToString("F4");
                return;
            }

            _ddsPhase = res;

            var ddsCond = new st_dds_cond(0);
            ddsCond.DDSMode = 2;
            ddsCond.DDSFrequency = (float)_ddsFrequency;
            ddsCond.DDSPhase = (float)_ddsPhase;
            KiwoomCommon.MxzComm.WriteData(ddsCond);

            TbDDSPhase.Text = _ddsPhase.ToString("F4");
        }

        private void TbADCFreq_LostFocus(object sender, RoutedEventArgs e)
        {
            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            float res;
            if (!float.TryParse(TbADCFreq.Text, out res)
                || res < DeviceConstants.ADC_FREQ_MIN || res > DeviceConstants.ADC_FREQ_MAX)
            {
                TbADCFreq.Text = _adcFrequency.ToString("F4");
                return;
            }

            _adcFrequency = res;

            var adcCond = new st_adc_cond(0);
            adcCond.ADCFrequency = (float)_adcFrequency;
            KiwoomCommon.MxzComm.WriteData(adcCond);

            TbADCFreq.Text = _adcFrequency.ToString("F4");
        }

        private void RBTestRange_Checked(object sender, RoutedEventArgs e)
        {
            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            var rdBtn = (RadioButton)sender;
            var rangeNum = (byte)(rdBtn.Name == "RBTestRange4A" ? 1
                : rdBtn.Name == "RBTestRange2A" ? 2
                : rdBtn.Name == "RBTestRange04A" ? 3 : 4);

            var rangeCond = new st_range_cond(0);
            rangeCond.Range = rangeNum;
            KiwoomCommon.MxzComm.WriteData(rangeCond);
        }

        private void BtnMux_Click(object sender, RoutedEventArgs e)
        {
            BtnMux.IsEnabled = false;
            var ParentWindow = System.Windows.Window.GetWindow(this);

            MuxConnectWindow mcw = new MuxConnectWindow()
            {
                Owner = ParentWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            mcw.Show();

            // 대화상자 닫힐 때 버튼을 다시 활성화하는 이벤트 핸들러 추가
            mcw.Closed += (s, args) =>
            {
                BtnMux.IsEnabled = true;
            };
        }

        public void ButtonVisibility()
        {
            if (BtnCalibration.IsVisible == true) BtnCalibration.Visibility = Visibility.Hidden;
            else BtnCalibration.Visibility = Visibility.Visible;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            AutoConnect();

        }

        private void RBSettingRange_Click(object sender, RoutedEventArgs e)
        {
            
            
            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            if (KiwoomCommon.MxzComm.IsConnected)
            {
                var name = ((Button)sender).Name;
                int range = name == "BtnSettingRange4A"  ? 1
                          : name == "BtnSettingRange2A"  ? 2
                          : name == "BtnSettingRange04A" ? 3 : 4;

                var ddsCond = new st_range_cond(0);
            }

            
        }

        private void RBSettingRange_Checked(object sender, RoutedEventArgs e)
        {

            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm .IsConnected)
            {
                return;
            }

            if (KiwoomCommon.MxzComm.IsConnected)
            {
                var name = ((RadioButton)sender).Name;
                int range = name == "RBSettingRange4A" ? 1
                          : name == "RBSettingRange2A" ? 2
                          : name == "RBSettingRange04A" ? 3 : 4;

                var ddsCond = new st_range_cond(0);
                //ddsCond.Range = range;
                //_mxzComm.WriteData( DDSMode)
            }
        }

        private void CbSettingRange_Click(object sender, RoutedEventArgs e)
        {
            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            CheckBox Cb = sender as CheckBox;

            for (int i = 0; i < BtnRange.Length; i++)
            {
                if (BtnRange[i].Name == Cb.Name) BtnRange[i].Background = Brushes.LightGray;
                else BtnRange[i].Background = Brushes.Transparent;
            }

            //var Cb = (CheckBox)sender;
            var rangeNum = (byte)(Cb.Name == "CbRange4A" ? 1
                                : Cb.Name == "CbRange2A" ? 2
                                : Cb.Name == "CbRange04A" ? 3 : 4);

            var rangeCond = new st_range_cond(0);
            rangeCond.Range = rangeNum;
            KiwoomCommon.MxzComm.WriteData(rangeCond);

        }

        //---
        private void MuxAutoConnect()
        {
            try
            {
                if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
                    return;

                else if(KiwoomCommon.MuxClient == null || !KiwoomCommon.MuxClient.Connected)
                {
                    KiwoomCommon.MuxClient = new TcpClient(MuxIpAddress, MuxPortNo);
                    KiwoomCommon.MuxStream = KiwoomCommon.MuxClient.GetStream();
                }

                if(KiwoomCommon.MuxClient.Connected)
                {
                    DataSend($"TEST 10\n");
                    Thread.Sleep(500);
                    DataSend("MUX 1" + "\n");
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

        private void BtnSettingRange_Click(object sender, RoutedEventArgs e)
        {
            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            Button Btn = sender as Button;

            for (int i = 0; i < BtnRange.Length; i++)
            {
                if (BtnRange[i].Name == Btn.Name) BtnRange[i].Background = Brushes.LightGray;
                else BtnRange[i].Background = Brushes.Transparent;
            }

            if(KiwoomCommon.SelectModelIndex == 0)
            {
                var rangeNum = (byte)(Btn.Name == "BtnRange4A" ? 1
                                    : Btn.Name == "BtnRange2A" ? 2
                                    : Btn.Name == "BtnRange04A" ? 3 : 4);

                var rangeCond = new st_range_cond(0);
                rangeCond.Range = rangeNum;
                KiwoomCommon.MxzComm.WriteData(rangeCond);
            }

            else if (KiwoomCommon.SelectModelIndex == 1 || KiwoomCommon.SelectModelIndex == 2)
            {
                var rangeNum = (byte)(Btn.Name == "BtnRange04A" ? 1
                                    : Btn.Name == "BtnRange02A" ? 2
                                    : Btn.Name == "BtnRange004A" ? 3 : 4);

                var rangeCond = new st_range_cond(0);
                rangeCond.Range = rangeNum;
                KiwoomCommon.MxzComm.WriteData(rangeCond);
            }

            
        }

        private void ModelRangeSet()
        {
            int RangeSet = -1;

            if (KiwoomCommon.SelectModelName == "MFZ")
            {
                RangeSet = 1;
            }
            else if (KiwoomCommon.SelectModelName == "MCZ" || KiwoomCommon.SelectModelName == "MUZ")
            {
                RangeSet = 3;
            }
            else RangeSet = 0;

            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            for (int i = 0; i < BtnRange.Length; i++)
            {
                if (RangeSet == i) BtnRange[i].Background = Brushes.LightGray;
                else BtnRange[i].Background = Brushes.Transparent;
            }

            var rangeNum = (byte)(RangeSet + 1);

            var rangeCond = new st_range_cond(0);
            rangeCond.Range = rangeNum;
            KiwoomCommon.MxzComm.WriteData(rangeCond);
        }

        private void RagneVisible()
        {
            if (KiwoomCommon.SelectModelName.Equals("MFZ"))
            {
                BtnRange4A.Visibility = Visibility.Visible;
                BtnRange2A.Visibility = Visibility.Visible;
                BtnRange04A.Visibility = Visibility.Visible;
                BtnRange02A.Visibility = Visibility.Visible;

                Grid.SetColumn(BtnRange4A, 0);

                Grid.SetColumn(BtnRange2A, 1);
                BtnRange2A.Margin = new Thickness(10, 0, 0, 0);

                Grid.SetColumn(BtnRange04A, 2);
                BtnRange04A.Margin = new Thickness(10, 0, 0, 0);

                Grid.SetColumn(BtnRange02A, 3);
                BtnRange02A.Margin = new Thickness(10, 0, 0, 0);
            }


            else if (KiwoomCommon.SelectModelName.Equals("MCZ") || KiwoomCommon.SelectModelName.Equals("MUZ"))
            {
                BtnRange04A.Visibility = Visibility.Visible;
                BtnRange02A.Visibility = Visibility.Visible;
                BtnRange004A.Visibility = Visibility.Visible;
                BtnRange002A.Visibility = Visibility.Visible;

                Grid.SetColumn(BtnRange04A, 0);

                Grid.SetColumn(BtnRange02A, 1);
                BtnRange02A.Margin = new Thickness(10, 0, 0, 0);

                Grid.SetColumn(BtnRange004A, 2);
                BtnRange004A.Margin = new Thickness(10, 0, 0, 0);

                Grid.SetColumn(BtnRange002A, 3);
                BtnRange002A.Margin = new Thickness(10, 0, 0, 0);
            }
        }
    }
}