using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Diagnostics;
using System.Windows.Threading;
using System.Threading;

using Mintech.EIS;
using Mintech.Device;
using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;
using SampleData = Mintech.EIS.SampleData;

using MZ21_ADCTester.Common;
using MZ21_ADCTester.ViewModel;
using MZ21_ADCTester.Panel;
using DevExpress.Pdf.ContentGeneration.Interop;
using Mintech.Device.MxZ.LegacyPackets;
using ScottPlot.Drawing.Colormaps;
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageTestImpedance.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageTestImpedance : UserControl
    {
        //lhw
        DateTime LogTime;

        Stopwatch TimeWatch; 
        Stopwatch AllTimeWatch;
        string LogFilePath;

        MxZCom _mxzComm;
        TestResult _testResult;

        bool _isPossibleRefresh;
        bool bStopFlag;

        //List<double> _freqList = new List<double>() {
        //        4000.0000, 3981.0700, 3162.2800, 2511.8880, 1995.2600,
        //        1584.8900, 1258.9300, 1000.0000,  794.3280,  630.9569,
        //         501.1870,  398.1069,  316.2279,  251.1889,  199.5260,
        //         158.4889,  125.8928,  100.0000,   79.4328,   63.0956,
        //          50.1186,   39.8106,   31.6228,   25.1189,   19.9526,
        //          15.8488,   12.5893,   10.0000,    7.9432,    6.3095,
        //           5.0118,    3.9810,    3.1622,    2.5118,    1.9952,
        //           1.5848,    1.2589,    1.0000,    0.7943,    0.6309,
        //           0.5011,    0.3981,    0.3162,    0.2511,    0.1995,
        //           0.1584,    0.1258,    0.1000 };

        ObservableCollection<ListItemZData> _zDataListItems { get; set; }
        ObservableCollection<ListItemFreq> _freqListItems { get; set; }
        List<double> _freqList = new List<double>() { 4000, 
            3162.2776601683795, 
            2154.4346900318847,
            1467.799267622069, 
            1000,
            681.2920690579615,
            464.15888336127773,316.22776601683796,215.44346900318845,146.77992676220691,100,
            68.12920690579611,46.4158883361278,31.622776601683793,21.544346900318832,14.677992676220699,10,
            6.8129206905796131,4.6415888336127784,3.1622776601683795,2.1544346900318838,1.4677992676220695,1,
            0.68129206905796125,0.46415888336127792,0.31622776601683794,0.21544346900318839,0.14677992676220694,0.1 };

        //List<double> _freqList = new List<double>() { 4000.0f, 3162.28f, 2154.43f, 1467.80f, 1000.00f,
        //                             681.29f,  464.16f,  316.23f,  215.44f,  146.78f,
        //                             100.00f,   68.13f,   46.42f,   31.62f,   21.54f,
        //                             14.68f,    10.00f,    6.81f,    4.64f,    3.16f,
        //                              2.15f,     1.47f,    1.00f,    0.68f,    0.46f,
        //                              0.32f,     0.22f,    0.15f,    0.10f };

        //var freqList = new float[] { 4000.0f, 3162.28f, 2154.43f, 1467.80f, 1000.00f,
        //                             681.29f,  464.16f,  316.23f,  215.44f,  146.78f,
        //                             100.00f,   68.13f,   46.42f,   31.62f,   21.54f,
        //                             14.68f,    10.00f,    6.81f,    4.64f,    3.16f,
        //                              2.15f,     1.47f,    1.00f };
        int _selectedFreqIdx = -1;
        int SelectedFreqIdx
        {
            get => _selectedFreqIdx;
            set
            {
                try
                {
                    int finStepIdx = -1;
                    if (_testResult != null)
                    {
                        finStepIdx = _testResult.StTestResult.FinStepIdx;
                    }

                    if (finStepIdx < 0)
                    {
                        _selectedFreqIdx = -1;
                    }
                    else if (value < 0)
                    {
                        _selectedFreqIdx = 0;
                    }
                    else if (value > finStepIdx)
                    {
                        _selectedFreqIdx = finStepIdx;
                    }
                    else
                    {
                        _selectedFreqIdx = value;
                    }

                    LbSelectedFreq.Content = (_selectedFreqIdx + 1) + "/" + (finStepIdx + 1);

                    if (_selectedFreqIdx < 0)
                    {
                        LbSelectedFreqInfo.Content = "";
                        //PnSignalInfo.Values.Clear();
                    }
                    else
                    {
                        var stepRes = _testResult.StTestResult.StepResult[_selectedFreqIdx];
                        _sample = new SampleData(_testResult.RawData[_selectedFreqIdx]);
                        try
                        {
                            ChartVI.SampleData = _sample;
                            ChartLissajous.SampleData = _sample;
                            ChartSampleTimeI.SampleData = _sample;
                            ChartSampleTimeV.SampleData = _sample;
                            ChartSamplePowerI.SampleData = _sample;
                            ChartSamplePowerV.SampleData = _sample;
                            ChartSampleErrorI.SampleData = _sample;
                            ChartSampleErrorV.SampleData = _sample;

                            var sigInfo = new SignalInfo2(_sample);
                            PnSignalInfo.Values = sigInfo.ToKeyValuePairs();
                            LbSelectedFreqInfo.Content = string.Format("{0:F3}Hz, {1}Ω, {2}Ω, {3}Ω, {4:F3}°",
                                stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary, stepRes.ZMagnitude, stepRes.ZPhaseDegree);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message);
                            Debug.WriteLine(ex.StackTrace);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    Debug.WriteLine(ex.StackTrace);
                }
            }
        }

        public PageTestImpedance()
        {
            InitializeComponent();

            SetAxixLimitDefault();
            SetTBLimitsEnable(!(bool)CbAutoScale.IsChecked);
            BindEnumToComboBox(CbTestRange);
            var cnt = CbTestRange.Items.Count;
            if(cnt >= 4)
            {
                CbTestRange.SelectedIndex = 3;
            }

            SelectedFreqIdx = -1;
            RefreshFreqList();

            _timer = new DispatcherTimer();                      //객체생성
            _timer.Interval = TimeSpan.FromMilliseconds(500);    //시간간격 설정
            _timer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
            _timer.Start();

            _StartTimer = new DispatcherTimer();                      //검사 시간 Time 생성 lhw
            _StartTimer.Interval = TimeSpan.FromMilliseconds(1000);   //시간간격 설정
            _StartTimer.Tick += new EventHandler(TimeViewTimerTick);  //이벤트 추가

        }

        public void RefreshFreqList()
        {
            if(_freqListItems == null)
            {
                _freqListItems = new ObservableCollection<ListItemFreq>();
            }

            _freqListItems.Clear();
            for (int i = 0; i < _freqList.Count; i++)
            {
                _freqListItems.Add(new ListItemFreq(i + 1, _freqList[i], 0));
            }

            LvTestFreq.ItemsSource = _freqListItems;
        }

        // ComboBox에 enum 멤버를 바인딩하는 함수
        public void BindEnumToComboBox(ComboBox comboBox)
        {
            foreach (CurrentRange currentRange in Enum.GetValues(typeof(CurrentRange)))
            {
                comboBox.Items.Add(Util.GetEnumDescription(currentRange));
            }
        }

        private void MainUITimerTick(object sender, EventArgs e)
        {
            try
            {
                if (_mxzComm == null) return;

                var status = new st_acia_status(0);
                _mxzComm.ReadData(ref status);
                var tStat = status.TestStatus;

                var instData = new st_instantaneous_data(0);
                _mxzComm.ReadData(ref instData);
                TbAuxVdc.Text = string.Format("{0:F6}", instData.VDCRMS);
                TbAuxTemp.Text = string.Format("{0:F2}", instData.Temperature);

                LbTestStepNum.Content = (status.TestLastFinStepIdx + 1) + "/" + status.TestStepCnt;

                TbTestType.Text = Util.GetEnumDescription((TestType)tStat.Type);
                TbTestStat.Text = Util.GetEnumDescription((State)tStat.Test);

                //Stop / Start 임시 주석 처리 - lhw
                //if(TbTestStat.Text.Equals("Ready") && BtnStartTest.Content.Equals("START") ||
                //   TbTestStat.Text.Equals("Testing") && BtnStartTest.Content.Equals("STOP"))
                //{
                //    BtnStartTest.IsEnabled = true;
                //}
                //else BtnStartTest.IsEnabled = false;

                TbTestStep.Text = Util.GetEnumDescription((TestState)tStat.Step);

                if (_isTesting)
                {
                    Debug.WriteLine("{0}/{1} LastFinIdx:{2}", status.TestLastFinStepIdx, status.TestStepCnt, _lastFinStepIdx);

                    var testRes = new st_eis_test_procedure_result(0);
                    _mxzComm.ReadData(ref testRes);

                    LogTime = DateTime.Now;
                    string msg = string.Format("StatusIdx: {0}, StatusCnt : {1}, ResultIdx : {2}, ResultCnt : {3}", status.TestLastFinStepIdx
                                                                                                                  , status.TestStepCnt
                                                                                                                  , testRes.FinStepIdx
                                                                                                                  , testRes.StepCount
                                                                                                                  );
                    WriteLogFile(msg, LogFilePath, LogTime);

                    //if (status.TestLastFinStepIdx > _lastFinStepIdx)
                    if (testRes.FinStepIdx > _lastFinStepIdx)
                    {
                        //var testRes = new st_eis_test_procedure_result(0);
                        //_mxzComm.ReadData(ref testRes);
                        Debug.WriteLine("Stat:{0}/{1}, TRes:{2}/{3}", status.TestLastFinStepIdx, status.TestStepCnt, testRes.FinStepIdx, testRes.StepCount);
                        _zDataListItems = new ObservableCollection<ListItemZData>();
                        
                        for (int i = _lastFinStepIdx + 1; i <= testRes.FinStepIdx; i++)
                        {
                            Debug.WriteLine("_lastFinStepIdx:{0}, status.TestLastFinStepIdx: {1}, i:{2}", _lastFinStepIdx, testRes.FinStepIdx, i);

                            LogTime = DateTime.Now;
                            msg = string.Format("_lastFinStepIdx:{0}, status.TestLastFinStepIdx: {1}, i:{2}", _lastFinStepIdx, testRes.FinStepIdx, i);
                            WriteLogFile(msg, LogFilePath, LogTime);

                            Thread.Sleep(100);


                            //st_adc_raw_data adc_raw_data = new st_adc_raw_data(0);
                            //if (_mxzComm.ReadData(ref adc_raw_data, 2 + i))
                            //{
                            //    var vdcItems = new List<VDCItem>();
                            //    for (int j = 0; j < adc_raw_data.SamplingCount; j++)
                            //    {
                            //        var vac = adc_raw_data.VACSamples[j];
                            //        var iac = adc_raw_data.IACSamples[j];
                            //        vdcItems.Add(new VDCItem(j, vac, iac, adc_raw_data.PointInCycle, adc_raw_data.DDSFrequency));
                            //    }
                            //    if (_testResult.RawData == null)
                            //        _testResult.RawData = new List<List<VDCItem>>();
                            //    _testResult.RawData.Add(vdcItems);
                            //}

                            st_adc_raw_data2 adc_raw_data = new st_adc_raw_data2(0);
                            if (_mxzComm.ReadData2(ref adc_raw_data, 2 + i))
                            {
                                var vdcItems = new List<VDCItem>();
                                for (int j = 0; j < adc_raw_data.SamplingCount; j++)
                                {
                                    var vac = adc_raw_data.VACSamples[j];
                                    var iac = adc_raw_data.IACSamples[j];
                                    vdcItems.Add(new VDCItem(j, vac, iac, adc_raw_data.PointInCycle, adc_raw_data.DDSFrequency));
                                }
                                if (_testResult.RawData == null)
                                    _testResult.RawData = new List<List<VDCItem>>();
                                _testResult.RawData.Add(vdcItems);
                            }
                        }
                        _testResult.StTestResult = testRes;
                        try
                        {
                            SelectedFreqIdx = testRes.FinStepIdx;
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.StackTrace);
                            Debug.WriteLine(ex.Message);
                        }

                        _lastFinStepIdx = testRes.FinStepIdx;

                        _zDataListItems?.Clear();
                        var zDatasList = new List<List<MZItem>>();
                        var zDatas = new List<MZItem>();
                        for (int i = 0; i <= _lastFinStepIdx; i++)
                        {
                            var stepRes = testRes.StepResult[i];
                            var listItem = new ListItemZData(i + 1, testRes.StepResult[i]);
                            _zDataListItems.Add(listItem);
                            zDatas.Add(new MZItem(stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary));
                        }
                        zDatasList.Add(zDatas);
                        LvZData.ItemsSource = _zDataListItems;
                        PnNyquistPlot.SetValues(zDatasList);
                    }

                    //if (status.TestLastFinStepIdx + 1 == status.TestStepCnt || bStopFlag)
                    if (testRes.FinStepIdx + 1 == status.TestStepCnt || bStopFlag)
                    {
                        

                        _mxzComm.CmdStopMeasurement();
                        Console.WriteLine(string.Format("lhw!!!:  Stop!!! / Current: {0} / Loop : {1} / StopFlag: {2}", LoopCount, TbLoop.Text, bStopFlag));

                        //lhw
                        //저장 안되게 막음 24.08.08 - H/W 이승준 대리요청
                        //Util.WriteEisDataFile(_testResult, _mxzComm.HostName); 
                        Util.WriteMBTEisDataFile(_testResult, _mxzComm.HostName, TbAuxTemp.Text);

                        Console.WriteLine(string.Format("lhw!!!: Excel Create"));

                        //Time Stop Watch Stop - lhw
                        TimeWatch.Stop();

                        Console.WriteLine(string.Format("lhw!!!: Excel Create"));

                        WriteLogFile($"LoopCount : {LoopCount} / bStopFlag : {bStopFlag} / TbLoop.Text : {TbLoop.Text}", LogFilePath, LogTime);

                        //Loop Cnt 만큼 반복 횟수 확인. lhw
                        if (LoopCount != Convert.ToInt16(TbLoop.Text) && !bStopFlag)
                        {
                            _isTesting = false;
                            StartLoopFunc();
                            Console.WriteLine(string.Format("lhw!!!: Start!!! / {0}", LoopCount));
                            return;
                        }

                        WriteLogFile($"LoopCount : {LoopCount} / bStopFlag : {bStopFlag} / TbLoop.Text : {TbLoop.Text}", LogFilePath, LogTime);

                        bStopFlag = false;
                        AllTimeWatch.Stop();

                        _isTesting = false;
                        BtnStartTest.Content = "START";

                        if (ChkbTestRangeNext.IsChecked == true)
                        {
                            CbTestRange.SelectedIndex = (CbTestRange.SelectedIndex + 1) % 4;
                        }
                        TbLoop.IsEnabled = true;

                        //Test 정지
                        LogTime = DateTime.Now;
                        WriteLogFile($"Test End / isTesting : {_isTesting} / testRes.FinStepIdx : {testRes.FinStepIdx} / status.TestStepCnt : {status.TestStepCnt} / bStopFlag : {bStopFlag} / _isTesting : {_isTesting} ", LogFilePath, LogTime);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }
        }

        private void TimeViewTimerTick(object sender, EventArgs e)
        {
            //lhw
            try
            {
                LbTime.Content = TimeWatch.Elapsed.ToString(@"hh\:mm\:ss");
                LbAllTime.Content = AllTimeWatch.Elapsed.ToString(@"hh\:mm\:ss");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        //private void TimeViewTimerTick()
        //{
        //    //lhw
        //    try
        //    {
        //        while(bTimeThread)
        //        {
        //            this.Dispatcher.Invoke(new Action(() =>
        //            {
        //                LbTime.Content = TimeWatch.Elapsed.ToString(@"hh\:mm\:ss");
        //                LbAllTime.Content = AllTimeWatch.Elapsed.ToString();
        //                Thread.Sleep(1000);
        //            }));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine(ex.Message);
        //    }
        //}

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
                    _mxzComm.WriteData(st_rtc_t.Now);
                }
            }
            else
            {
                DisableConUI(false);
                //_mxzComm.CmdStopMeasurement();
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

            recvCnt = (recvCnt + 1) % (int.MaxValue - 1);
            if (_isPossibleRefresh)
            {
                _isPossibleRefresh = false;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    try
                    {
                        var sigInfo = new SignalInfo2(_sample);
                        PnSignalInfo.Values = sigInfo.ToKeyValuePairs();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message);
                        Debug.WriteLine(ex.StackTrace);
                    }
                    outCnt = (outCnt + 1) % (int.MaxValue - 1);
                    _isPossibleRefresh = true;
                }));
            }
        }

        private void ChartVdc1_AxesChanged(object sender, EventArgs e)
        {
            ApplyAxesLimit();
        }

        private void ApplyAxesLimit()
        {
            //RefrashLimitValues();
        }

        private void RefrashLimitValues()
        {
            //TbAxisLimitXMax.Text = "" + ChartVdc.AxisLimitXMax;
            //TbAxisLimitXMin.Text = "" + ChartVdc.AxisLimitXMin;
            //TbAxisLimitYMax.Text = "" + ChartVdc.AxisLimitYMax;
            //TbAxisLimitYMin.Text = "" + ChartVdc.AxisLimitYMin;
            //TbAxisLimitYMax2.Text = "" + ChartVdc.AxisLimitYMax2;
            //TbAxisLimitYMin2.Text = "" + ChartVdc.AxisLimitYMin2;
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
                //switch (tbName)
                //{
                //    case "TbAxisLimitXMax":
                //        if (limit > ChartVdc.AxisLimitXMin)
                //        {
                //            ChartVdc.AxisLimitXMax = limit;
                //        }
                //        break;
                //    case "TbAxisLimitXMin":
                //        if (ChartVdc.AxisLimitXMax > limit)
                //        {
                //            ChartVdc.AxisLimitXMin = limit;
                //        }
                //        break;
                //    case "TbAxisLimitYMax":
                //        if (limit > ChartVdc.AxisLimitYMin)
                //        {
                //            ChartVdc.AxisLimitYMax = limit;
                //        }
                //        break;
                //    case "TbAxisLimitYMin":
                //        if (ChartVdc.AxisLimitYMax > limit)
                //        {
                //            ChartVdc.AxisLimitYMin = limit;
                //        }
                //        break;
                //    case "TbAxisLimitYMax2":
                //        if (limit > ChartVdc.AxisLimitYMin2)
                //        {
                //            ChartVdc.AxisLimitYMax2 = limit;
                //        }
                //        break;
                //    case "TbAxisLimitYMin2":
                //        if (ChartVdc.AxisLimitYMax2 > limit)
                //        {
                //            ChartVdc.AxisLimitYMin2 = limit;
                //        }
                //        break;
                //    default:
                //        return;
                //}
            }

            RefrashLimitValues();
        }

        private void TbXMax_LostFocus(object sender, RoutedEventArgs e)
        {

        }

        private void CbAutoScale_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (bool)CbAutoScale.IsChecked;
            //ChartVdc.AutoScale = isChecked;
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
            //ChartVdc.IsVisibleVAC = isChecked;
        }

        private void CbViewIAC_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (bool)CbViewIAC.IsChecked;
        }

        private void SetAxixLimitDefault()
        {
            ApplyAxesLimit();
        }

        private void BtnAxixLimitsDefault_Click(object sender, RoutedEventArgs e)
        {
            SetAxixLimitDefault();
        }

        bool _isTesting;
        int _lastFinStepIdx;
        DispatcherTimer _timer;
        DispatcherTimer _StartTimer;    //검사 소요 시간 Timer - lhw

        private void BtnStartTest_Click(object sender, RoutedEventArgs e)
        {
            float startDelay;
            if (!float.TryParse(TbTestStartDelay.Text, out startDelay))
            {
                MessageBox.Show("올바른 Delay 값을 입력하세요.");
                return;
            }

            if(BtnStartTest.Content.Equals("STOP"))
            {
                bStopFlag = true;
                return;
            }

            _zDataListItems?.Clear();
            _testResult = new TestResult();

            st_eis_test_procedure_condition cond = new st_eis_test_procedure_condition(0);
            cond.Type = 1;
            cond.EIS_Method = 1;
            cond.Range = (byte)(CbTestRange.SelectedIndex == 0 ? CurrentRange.I4A
                : CbTestRange.SelectedIndex == 1 ? CurrentRange.I2A
                : CbTestRange.SelectedIndex == 2 ? CurrentRange.I400mA
                : CurrentRange.I200mA);
            cond.Test_Repeat = 1;
            cond.Start_Delay = startDelay;
            cond.Start_Freq = (float)_freqList.First();
            cond.End_Freq = (float)_freqList.Last();
            cond.Density = 6;
            cond.Step_Count = (ushort)_freqList.Count;
            cond.Freq_List = new st_freq_item[200];
            for (int i = 0; i < _freqList.Count; i++)
            {
                var freqItem = new st_freq_item(0);
                freqItem.Skip = 0;
                freqItem.Frequency = (float)_freqList[i];
                cond.Freq_List[i] = freqItem;
            }

            //lhw
            LoopCount = 1;
            LbLoop.Content = string.Format("{0}/{1}", LoopCount, TbLoop.Text);

            TimeWatch = Stopwatch.StartNew();
            AllTimeWatch = Stopwatch.StartNew();
            _StartTimer.Start();
            LogTime = DateTime.Now;
            //TimeThread = new Thread(TimeViewTimerTick);
            //bTimeThread = true;
            //TimeThread.Start(); 

            _mxzComm.WriteData(cond);
            Thread.Sleep(3000);
            TbLoop.IsEnabled = false;

            if (_mxzComm.IsConnected)
            {
                TimeWatch = Stopwatch.StartNew();
                LogFilePath = CreateLogFile(_mxzComm.HostName, LogTime);
                WriteLogFile("StartClick", LogFilePath, LogTime);
                while (true)
                {
                    LogTime = DateTime.Now;
                    var status = new st_acia_status(0);
                    _mxzComm.ReadData(ref status);
                    var tStat = status.TestStatus;
                    WriteLogFile(Util.GetEnumDescription((State)tStat.Test), LogFilePath, LogTime);
                    if (Util.GetEnumDescription((State)tStat.Test).Equals("Testing"))
                    {
                        _isTesting = true;
                        
                        WriteLogFile("Test Start", LogFilePath, LogTime);
                        break;
                    }
                    else if (TimeWatch.Elapsed.TotalSeconds > 30)
                    {
                        TimeWatch.Stop();

                        WriteLogFile("Test 시작 실패", LogFilePath, LogTime);
                        return;
                    }
                    Console.WriteLine($"{TimeWatch.Elapsed.TotalSeconds} / {Util.GetEnumDescription((State)tStat.Test)}");
                    Thread.Sleep(1000);
                }
            }
            TimeWatch = Stopwatch.StartNew();

            _lastFinStepIdx = -1;
            BtnStartTest.Content = "STOP";
        }

        //Loop 반복용 Start Func
        int LoopCount = 0;
        private void StartLoopFunc()
        {
            //lhw
            float startDelay;
            if (!float.TryParse(TbTestStartDelay.Text, out startDelay))
            {
                MessageBox.Show("올바른 Delay 값을 입력하세요.");
                return;
            }

            _zDataListItems?.Clear();
            _testResult = new TestResult();

            st_eis_test_procedure_condition cond = new st_eis_test_procedure_condition(0);
            cond.Type = 1;
            cond.EIS_Method = 1;
            cond.Range = (byte)(CbTestRange.SelectedIndex == 0 ? CurrentRange.I4A
                              : CbTestRange.SelectedIndex == 1 ? CurrentRange.I2A
                              : CbTestRange.SelectedIndex == 2 ? CurrentRange.I400mA
                              : CurrentRange.I200mA);
            cond.Test_Repeat = 1;
            cond.Start_Delay = startDelay;
            cond.Start_Freq = (float)_freqList.First();
            cond.End_Freq = (float)_freqList.Last();
            cond.Density = 6;
            cond.Step_Count = (ushort)_freqList.Count;
            cond.Freq_List = new st_freq_item[200];
            for (int i = 0; i < _freqList.Count; i++)
            {
                var freqItem = new st_freq_item(0);
                freqItem.Skip = 0;
                freqItem.Frequency = (float)_freqList[i];
                cond.Freq_List[i] = freqItem;
            }

            LoopCount++;
            LbLoop.Content = string.Format("{0}/{1}", LoopCount, TbLoop.Text);

            //Time Watch 재측정 시작
            TimeWatch = Stopwatch.StartNew();

            _mxzComm.WriteData(cond);

            _isTesting = true;
            _lastFinStepIdx = -1;
        }

        CalibrationFactorWindow _cbWindow;
        private void BtnCalibration_Click(object sender, RoutedEventArgs e)
        {
            if (_mxzComm != null && _mxzComm.IsConnected)
            {
                _cbWindow = new CalibrationFactorWindow(_mxzComm);
                _cbWindow.Show();
            }
        }

        private void BtnXMaxDoubling_Click(object sender, RoutedEventArgs e)
        {
            //ChartVdc.AxisLimitXMax *= 2.0;
            //ChartVdc.AxisLimitXMin *= 2.0;
            RefrashLimitValues();
        }

        private void BtnXMaxHalving_Click(object sender, RoutedEventArgs e)
        {
            //ChartVdc.AxisLimitXMax /= 2.0;
            //ChartVdc.AxisLimitXMin /= 2.0;
            RefrashLimitValues();
        }

        private void RBSettingRange_Checked(object sender, RoutedEventArgs e)
        {
            if (_mxzComm.IsConnected)
            {
                var name = ((RadioButton)sender).Name;
                int range = name == "RBSettingRange4A" ? 1
                    : name == "RBSettingRange2A" ? 2
                    : name == "RBSettingRange02A" ? 3 : 4;

                var ddsCond = new st_range_cond(0);
                //ddsCond.Range = range;
                //_mxzComm.WriteData( DDSMode)
            }
        }

        private void BtnSettingFreq_Click(object sender, RoutedEventArgs e)
        {
            var freqWindow = new SetFreqListWindow();
            freqWindow.FreqList = _freqList;
            bool? dialogResult = freqWindow.ShowDialog();
            if (dialogResult == true)
            {
                _freqList = freqWindow.FreqList;
                RefreshFreqList();
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            //Test 정지
            //if(_mxzComm!= null)
            //    _mxzComm.CmdStopMeasurement();

            _mxzComm?.Disconnect();
            _timer.Stop();
        }

        private void LvZData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LvZData.SelectedIndex >= 0)
            {
                // 선택된 행의 인덱스를 가져옵니다.
                int selectedIndex = LvZData.SelectedIndex;
                try
                {
                    SelectedFreqIdx = selectedIndex;
                }
                catch(Exception ex)
                {
                    Debug.WriteLine(ex.StackTrace);
                    Debug.WriteLine(ex.Message);
                }
            }
        }

        private void BtnPrevZData_Click(object sender, RoutedEventArgs e)
        {
            SelectedFreqIdx--;
        }

        private void BtnNextZData_Click(object sender, RoutedEventArgs e)
        {
            SelectedFreqIdx++;
        }

        public string CreateLogFile(string hostName, DateTime fileName)
        {
            var targForderPath = string.Format("{0}Data\\Log\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}MBTEIS_[{1}]_{2}.txt", targForderPath, hostName.Replace('.', '_'), fileName.ToString("yyyyMMddHHmmss"));

            if (!Directory.Exists(targForderPath))
            {
                Directory.CreateDirectory(targForderPath);
            }

            StreamWriter file;
            try
            {
                file = new StreamWriter(filePath, false, Encoding.UTF8);

                file.Flush();
                file.Close();
                return filePath;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
                return null;
            }
        }

        public static void WriteLogFile(string Msg, string filePath, DateTime logTime)
        {
            StreamWriter file;

            Console.WriteLine(Msg);
            try
            {
                if (File.Exists(filePath))
                {
                    file = new StreamWriter(filePath, true, Encoding.UTF8);

                    file.WriteLine(logTime.ToString("[HH:mm:ss]") + Msg);

                    file.Flush();
                    file.Close();
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
                return;
            }
        }
    }
}
