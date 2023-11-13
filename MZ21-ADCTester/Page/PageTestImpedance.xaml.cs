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

using Mintech.Device;
using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

using MZ21_ADCTester.Common;
using MZ21_ADCTester.ViewModel;
using MZ21_ADCTester.Panels;
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageTestImpedance.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageTestImpedance : UserControl
    {
        MxZCom _mxzComm;
        TestResult _testResult;

        bool _isPossibleRefresh;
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

        public ObservableCollection<ListItemZData> ZDataListItems { get; set; }
        public ObservableCollection<ListItemFreq> FreqListItems { get; set; }
        List<double> _freqList = new List<double>() { 4000.0f, 3162.28f, 2154.43f, 1467.80f, 1000.00f,
                                     681.29f,  464.16f,  316.23f,  215.44f,  146.78f,
                                     100.00f,   68.13f,   46.42f,   31.62f,   21.54f,
                                     14.68f,    10.00f,    6.81f,    4.64f,    3.16f,
                                      2.15f,     1.47f,    1.00f,    0.68f,    0.46f,
                                      0.32f,     0.22f,    0.15f,    0.10f };

        //var freqList = new float[] { 4000.0f, 3162.28f, 2154.43f, 1467.80f, 1000.00f,
        //                             681.29f,  464.16f,  316.23f,  215.44f,  146.78f,
        //                             100.00f,   68.13f,   46.42f,   31.62f,   21.54f,
        //                             14.68f,    10.00f,    6.81f,    4.64f,    3.16f,
        //                              2.15f,     1.47f,    1.00f };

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

            RefreshFreqList();
        }

        public void RefreshFreqList()
        {
            if(FreqListItems == null)
            {
                FreqListItems = new ObservableCollection<ListItemFreq>();
            }

            FreqListItems.Clear();
            for (int i = 0; i < _freqList.Count; i++)
            {
                FreqListItems.Add(new ListItemFreq(i + 1, _freqList[i], 0));
            }

            LvTestFreq.ItemsSource = FreqListItems;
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
                var status = new st_acia_status(0);
                _mxzComm.ReadData(ref status);
                var tStat = status.TestStatus;

                LbTestStepNum.Content = (status.TestLastFinStepIdx + 1) + "/" + status.TestStepCnt;

                TbTestType.Text = Util.GetEnumDescription((TestType)tStat.Type);

                TbTestStat.Text = Util.GetEnumDescription((State)tStat.Test);

                TbTestStep.Text = Util.GetEnumDescription((TestState)tStat.Step);

                if (_isTesting)
                {
                    Debug.WriteLine("{0}/{1} LastFinIdx:{2}", status.TestLastFinStepIdx, status.TestStepCnt, _lastFinStepIdx);
                    if (status.TestLastFinStepIdx > _lastFinStepIdx)
                    {
                        var testRes = new st_eis_test_procedure_result(0);
                        _mxzComm.ReadData(ref testRes);

                        _testResult.StTestResult = testRes;

                        ZDataListItems = new ObservableCollection<ListItemZData>();
                        for (int i = _lastFinStepIdx + 1; i <= status.TestLastFinStepIdx; i++)
                        {
                            Debug.WriteLine("_lastFinStepIdx:{0}, status.TestLastFinStepIdx: {1}, i:{2}", _lastFinStepIdx, status.TestLastFinStepIdx, i);
                            Thread.Sleep(100);
                            st_adc_raw_data adc_raw_data = new st_adc_raw_data(0);
                            if (_mxzComm.ReadData(ref adc_raw_data, 2 + i))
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

                        _lastFinStepIdx = status.TestLastFinStepIdx;

                        ZDataListItems?.Clear();
                        var zDatasList = new List<List<ZItem>>();
                        var zDatas = new List<ZItem>();
                        for (int i = 0; i <= _lastFinStepIdx; i++)
                        {
                            var stepRes = testRes.StepResult[i];
                            var listItem = new ListItemZData(i + 1, testRes.StepResult[i]);
                            ZDataListItems.Add(listItem);
                            zDatas.Add(new ZItem(stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary));
                        }
                        zDatasList.Add(zDatas);
                        LvZData.ItemsSource = ZDataListItems;
                        PnNyquistPlot.SetValues(zDatasList);

                        if (status.TestLastFinStepIdx + 1 == status.TestStepCnt)
                        {
                            WriteDataFile(_testResult);
                            WriteMBTDataFile(_testResult);
                            _isTesting = false;

                            BtnStartTest.Content = "START";
                            timer.Stop();
                            timer = null;
                            if(ChkbTestRangeNext.IsChecked == true)
                            {
                                CbTestRange.SelectedIndex = (CbTestRange.SelectedIndex + 1) % 4;
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }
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

        public void WriteDataFile(TestResult testResult)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}ImpedanceData_{1}.csv", targForderPath, DateTime.Now.ToString("yyyyMMddHHmmss"));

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

            //var sample = new SampleData(tResItems);
            //var sigInfo = new SignalInfo(sample.VAC, sample.PointsInCycle, sample.Frequency);
            //var sigInfo2 = new SignalInfo2(sample);
            var tRes = testResult.StTestResult;

            var stepResult = tRes.StepResult;
            var currentRange = tRes.Range == 1 ? 4
                : tRes.Range == 2 ? 2
                : tRes.Range == 3 ? 0.4 : 0.2;
            file.WriteLine("SampleRawData");
            for (int i = 0; i < tRes.StepCount; i ++)
            {
                var stepResItem = stepResult[i];
                var freq = stepResItem.Frequency.Frequency;
                var cycles = stepResItem.SamplingNumber / stepResItem.SamplingCount;
                var samplingRate = freq * stepResItem.SamplingCount;

                file.Write(0.0 + ","); // AuxTemperature
                file.Write(stepResItem.VDCRms + ","); // AuxVoltage
                file.Write(currentRange + ","); //CurrentRange
                file.Write(cycles + ",");
                file.Write(freq + ",");
                file.Write(stepResItem.ZReal + ",");
                file.Write(stepResItem.ZImaginary + ",");
                file.Write(samplingRate + ",");
                file.Write(stepResItem.StepDuration + ","); // Time

                var tResItems = testResult.RawData[i];
                foreach (VDCItem item in tResItems)
                {
                    file.Write(item.I + ",");
                }
                foreach (VDCItem item in tResItems)
                {
                    file.Write(item.V + ",");
                }
                file.WriteLine();
            }

            file.WriteLine();

            file.Flush();
            file.Close();
            file.Dispose();
        }

        private void WriteMBTDataFile(TestResult tRes)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}MBTImpedanceData_{1}.csv", targForderPath, DateTime.Now.ToString("yyyyMMddHHmmss"));

            string fullfilename;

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

            //meas option str 처리부
            file.WriteLine("Instrument Information,");
            file.WriteLine(",Model,Serial No.,");
            file.WriteLine(",MFZ,S/N,");
            file.WriteLine("");
            file.WriteLine("Measuring Time,");
            file.WriteLine(",Start,End,Duration(s),");
            //tRes.StTestResult.EndTimeStamp
            var startDt = tRes.StTestResult.StartTimeStamp.ToDateTime();
            var endDt = tRes.StTestResult.EndTimeStamp.ToDateTime();
            TimeSpan duration = endDt - startDt;
            file.WriteLine(",{0},{1},{2},", startDt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                endDt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"), duration.TotalSeconds.ToString("F3"));
            file.WriteLine();
            file.WriteLine("Measuring Condition,");
            file.WriteLine(",Alternating Current(A),Skip Cycles,Max Delay(s),Cable Type,");

            //Enum.GetName(ChStatus.ZParameters.IRange.GetType(), ChStatus.ZParameters.IRange);
            //ChStatus.ZParameters.IRange.ToString();

            file.WriteLine(",{0},0,{1},None,", Util.GetRange(tRes.StTestResult.Range), tRes.StTestResult.StartDelay);
            file.WriteLine("");
            file.WriteLine("Measurement Result,");
            file.WriteLine(",No.,Time(s),Freq(Hz),Z_re(mOhm),Z_im(mOhm),Z_mag(mOhm),Z_phase(degree),Vdc(V),Temp(C),");

            //데이터 출력부
            for (int i = 0; i < tRes.StTestResult.StepCount; i++)
            {
                var step = tRes.StTestResult.StepResult[i];
                file.WriteLine(",{0},{1},{2},{3},{4},{5},{6},{7},{8},",
                    (i + 1),
                    0,
                    step.Frequency.Frequency.ToString("F3"),
                    step.ZReal * 1000,
                    step.ZImaginary * 1000,
                    step.ZMagnitude * 1000,
                    step.ZPhase,
                    step.VDCRms,
                    9999);

                //freq.Add(ChStatus.BindingZData[i].Freq);
                //re.Add(ChStatus.BindingZData[i].Zreal);
                //im.Add(ChStatus.BindingZData[i].Zimag);
                //ChStatus.BindingZData[i].Temp = auxtempList[i];
            }

            //freq_list = freq.ToArray();
            //re_list = re.ToArray();
            //im_list = im.ToArray();



            file.WriteLine("");
            file.WriteLine("Values of Circuit Elements,");
            file.WriteLine(",Rs[mOhm],Rct[mOhm],Cdl[F],Approximation Start,Approximation End,");
            file.WriteLine(",{0:G6},{1:G6},{2:G6},{3},{4},", 0, 0, 0, 0, 0);
            //file.WriteLine(",{0:G6},{1:G6},{2:G6},{3},{4},", auto_result[0] * 1000, auto_result[1] * 1000, auto_result[2] / 1000, (start_index + 1), end_index + 1);

            //start_index = approximation_calc_starting(im);

            //if (start_index < 0 || start_index > im.Count)
            //{
            //    file.WriteLine(",Out of Range,Out of Range,Out of Range,,,");
            //    mf.Auto_result_msg = "Out of Range";
            //}
            //else if (start_index > im.Count - 3)
            //{
            //    file.WriteLine(",Out of Range,Out of Range,Out of Range,,,");
            //    auto_result[0] = re_list[start_index - 1];
            //    mf.Auto_result_msg = "Out of Range";
            //}
            //else
            //{
            //    end_index = approximation_calc_ending(start_index, re, im);
            //    if (end_index > im_list.Length || end_index <= 0)
            //    {
            //        file.WriteLine(",Out of Range,Out of Range,Out of Range,,,");
            //        mf.Auto_result_msg = "Out of Range";
            //    }
            //    else
            //    {
            //        Mintech.Devices.MBT1000.EisCals.calc_nyquist(freq_list.Length, start_index, end_index, freq_list, re_list, im_list, auto_result);
            //        if ((auto_result[0] < 0) || (auto_result[1] < 0) || (auto_result[2] < 0))
            //        {
            //            file.WriteLine(",Out of Range,Out of Range,Out of Range,,,");
            //            mf.Auto_result = auto_result;
            //            mf.Auto_result_msg = "Out of Range";
            //        }
            //        else
            //        {
            //            mf.Auto_result = auto_result;
            //            mf.Auto_result_msg = "OK";
            //            file.WriteLine("," + string.Format("{0:G6}", auto_result[0] * 1000) + "," + string.Format("{0:G6}", auto_result[1] * 1000) + "," + string.Format("{0:G6}", auto_result[2] / 1000) + "," + (start_index + 1) + "," + (end_index + 1) + ",");
            //        }
            //    }
            //}

            //데이터 출력끝

            file.Flush();
            file.Close();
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
            //ChartVdc.IsVisibleIAC = isChecked;
        }

        private void SetAxixLimitDefault()
        {
            //ChartVdc.AxisLimitXMax = 1024;
            //ChartVdc.AxisLimitXMin = 0;
            //ChartVdc.AxisLimitYMax = 0.004;
            //ChartVdc.AxisLimitYMin = -0.004;
            //ChartVdc.AxisLimitYMax2 = 0.4;
            //ChartVdc.AxisLimitYMin2 = -0.4;

            ApplyAxesLimit();
        }

        private void BtnAxixLimitsDefault_Click(object sender, RoutedEventArgs e)
        {
            SetAxixLimitDefault();
        }

        ObservableCollection<ListItemFreq> _freqItems;

        bool _isTesting;
        int _lastFinStepIdx;
        DispatcherTimer timer;
        private void BtnStartTest_Click(object sender, RoutedEventArgs e)
        {
            float startDelay;
            if (!float.TryParse(TbTestStartDelay.Text, out startDelay))
            {
                MessageBox.Show("올바른 Delay 값을 입력하세요.");
                return;
            }

            ZDataListItems?.Clear();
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

            _mxzComm.WriteData(cond);

            _isTesting = true;
            _lastFinStepIdx = -1;
            BtnStartTest.Content = "STOP";
            timer = new DispatcherTimer();                      //객체생성
            timer.Interval = TimeSpan.FromMilliseconds(500);    //시간간격 설정
            timer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
            timer.Start();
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
            _mxzComm?.Disconnect();
        }

        private void LvZData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LvZData.SelectedIndex >= 0)
            {
                // 선택된 행의 인덱스를 가져옵니다.
                int selectedIndex = LvZData.SelectedIndex;
                _sample = new SampleData(_testResult.RawData[selectedIndex]);
                try
                {
                    ChartVI.SampleData = _sample;

                    var sigInfo = new SignalInfo2(_sample);
                    PnSignalInfo.Values = sigInfo.ToKeyValuePairs();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    Debug.WriteLine(ex.StackTrace);
                }
            }
        }
    }
}
