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
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageTestImpedance.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageTestImpedance : UserControl
    {
        MxZCom _mxzComm;
        bool _isPossibleRefresh;

        public PageTestImpedance()
        {
            InitializeComponent();

            SetAxixLimitDefault();
            SetTBLimitsEnable(!(bool)CbAutoScale.IsChecked);
        }

        public ObservableCollection<ListItemZData> ZDataListItems { get; set; }

        int cnt = 0;
        private void MainUITimerTick(object sender, EventArgs e)
        {
            try
            {
                var ccnt = cnt++;

                Debug.WriteLine("timer start {0}", ccnt);
                var status = new st_acia_status(0);
                _mxzComm.ReadData(ref status);
                var tStat = status.TestStatus;

                LbTestStepNum.Content = (status.TestLastFinStepIdx + 1) + "/" + status.TestStepCnt;

                LbTestType.Content = "TYPE:" + (tStat.Type == 0 ? "None"
                    : tStat.Type == 1 ? "Procedure"
                    : tStat.Type == 2 ? "Single" : "Other");

                LbTestStat.Content = "TEST:" + (tStat.Type == 0 ? "None" : "RUN");

                LbTestStep.Content = "STEP:" + (tStat.Type == 0 ? "None"
                    : tStat.Type == 11 ? "FIN" : "OTHER");

                int errCnt = 0;
                if (_isTesting)
                {
                    if (status.TestLastFinStepIdx > _lastFinStepIdx)
                    {
                        _lastFinStepIdx = status.TestLastFinStepIdx;

                        ZDataListItems?.Clear();
                        var testResult = new TestResult();
                        var testRes = new st_eis_test_procedure_result(0);
                        _mxzComm.ReadData(ref testRes);

                        testResult.StTestResult = testRes;

                        ZDataListItems = new ObservableCollection<ListItemZData>();
                        for (int i = 0; i <= _lastFinStepIdx; i++)
                        {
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
                                if (testResult.RawData == null)
                                    testResult.RawData = new List<List<VDCItem>>();
                                testResult.RawData.Add(vdcItems);
                                var listItem = new ListItemZData(i + 1, testRes.StepResult[i]);
                                ZDataListItems.Add(listItem);
                            }
                            else
                            {
                                errCnt++;
                            }
                        }

                        LvZData.ItemsSource = ZDataListItems;

                        if (status.TestLastFinStepIdx == 28)
                        {
                            WriteDataFile(testResult);
                            _isTesting = false;

                            BtnStartTest.Content = "START";
                            timer.Stop();
                            timer = null;
                        }
                    }
                }
                Debug.WriteLine("timer end {0}", ccnt);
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
                        //ChartVdc.ADC = _sample;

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

        bool _isTesting;
        int _lastFinStepIdx;
        DispatcherTimer timer;
        private void BtnStartTest_Click(object sender, RoutedEventArgs e)
        {
            //if ((bool)RBTestModeAuto.IsChecked)
            //{
            //    if (_isTesting)
            //    {
            //        _isTesting = false;
            //        BtnStartTest.Content = "START";
            //        timer.Stop();
            //        timer = null;
            //        RBTestModeSingle.IsEnabled = true;
            //        RBTestModeAuto.IsEnabled = true;
            //    }
            //    else
            //    {
            var freqList = new float[] { 4000.0f, 3162.28f, 2154.43f, 1467.80f, 1000.00f,
                                         681.29f,  464.16f,  316.23f,  215.44f,  146.78f,
                                         100.00f,   68.13f,   46.42f,   31.62f,   21.54f,
                                         14.68f,    10.00f,    6.81f,    4.64f,    3.16f,
                                          2.15f,     1.47f,    1.00f,    0.68f,    0.46f,
                                          0.32f,     0.22f,    0.15f,    0.10f };
            st_eis_test_procedure_condition cond = new st_eis_test_procedure_condition(0);
            cond.Type = 1;
            cond.EIS_Method = 1;
            cond.Range = 4;
            cond.Test_Repeat = 1;
            cond.Start_Delay = 12;
            cond.Start_Freq = freqList.First();
            cond.End_Freq = freqList.Last();
            cond.Density = 6;
            cond.Step_Count = (ushort)freqList.Length;
            cond.Freq_List = new st_freq_item[200];
            for (int i = 0; i < freqList.Length; i++)
            {
                var freqItem = new st_freq_item(0);
                freqItem.Skip = 0;
                freqItem.Frequency = freqList[i];
                cond.Freq_List[i] = freqItem;
            }

            _mxzComm.WriteData(cond);

            _isTesting = true;
            _lastFinStepIdx = -1;
            BtnStartTest.Content = "STOP";
            RBTestModeSingle.IsEnabled = false;
            RBTestModeAuto.IsEnabled = false;
            timer = new DispatcherTimer();      //객체생성
            timer.Interval = TimeSpan.FromMilliseconds(500);    //시간간격 설정
            timer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
            timer.Start();
            //    }
            //}
            //else
            //{
            //    ReadData();
            //}
        }

        CalibrationWindow _cbWindow;
        private void BtnCalibration_Click(object sender, RoutedEventArgs e)
        {
            if (_mxzComm != null && _mxzComm.IsConnected)
            {
                _cbWindow = new CalibrationWindow(_mxzComm);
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

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            _mxzComm?.Disconnect();
        }
    }
}
