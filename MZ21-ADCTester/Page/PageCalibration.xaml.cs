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
using System.Windows.Threading;
using System.Diagnostics;
using System.Threading;
using System.ComponentModel;
using System.IO;

using MathNet.Numerics;
using MathNet.Numerics.LinearAlgebra;

using Mintech.Device;
using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

using MZ21_ADCTester.Common;

using Complex = System.Numerics.Complex;
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageCalibration.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageCalibration : UserControl
    {
        enum CalibState
        {
            [Description("None")]
            None,
            [Description("Start")]
            Start,
            [Description("Testing")]
            Measure,
            [Description("CalcGain")]
            CalcGain,
            [Description("ApplyGain")]
            ApplyGain,
            [Description("CalcFactor")]
            CalcFactor,
            [Description("CheckMeasure")]
            CheckMeasure,
            [Description("Checking")]
            Checking
        }

        MxZCom _mxzComm;
        CalibResult _calibResult;
        CurrentRange _currRange = CurrentRange.I4A;
        CalibState _calibState = CalibState.None;
        List<ZItem> _loadedReference;
        st_calib_ac_adc_data _calibGain;
        st_calib_eis_data _calibEis;

        double _startDelay = 18;
        DispatcherTimer _calibTimer;

        //List<float> MeasureFreq = new List<float> { 1000f, 790f, 630f, 500f, 400f, 320f, 250f, 200f, 160f, 130f,
        //    100f, 79f, 63f, 50f, 40f, 32f, 25f, 20f, 16f, 13f,
        //    10f, 7.9f, 6.3f, 5f, 4f, 3.2f, 2.5f, 2f, 1.6f, 1.3f,
        //    1f};
        List<float> _measureFreq = new List<float> { 1000f, 790f, 630f, 500f, 400f, 320f, 250f, 200f, 160f, 130f,
            100f, 79f, 63f, 50f, 40f, 32f, 25f, 20f, 16f, 13f,
            10f, 7.9f, 6.3f, 5f, 4f, 3.2f, 2.5f, 2f, 1.6f, 1.3f,
            1f, 0.79f, 0.63f, 0.5f, 0.4f, 0.32f, 0.25f, 0.2f, 0.16f, 0.13f, 0.1f};

        List<float> _checkFreq = new List<float> { 4000.0f, 3162.28f, 2154.43f, 1467.80f, 1000.00f,
                                     681.29f,  464.16f,  316.23f,  215.44f,  146.78f,
                                     100.00f,   68.13f,   46.42f,   31.62f,   21.54f,
                                     14.68f,    10.00f,    6.81f,    4.64f,    3.16f,
                                      2.15f,     1.47f,    1.00f,    0.68f,    0.46f,
                                      0.32f,     0.22f,    0.15f,    0.10f };

        public PageCalibration()
        {
            InitializeComponent();
            BindEnumToComboBox(CbTestRange);
            var cnt = CbTestRange.Items.Count;
            CbTestRange.SelectedIndex = 0;

            _calibTimer = new DispatcherTimer();                      //객체생성
            _calibTimer.Interval = TimeSpan.FromMilliseconds(500);    //시간간격 설정
            _calibTimer.Tick += new EventHandler(CalibTimerTick);    //이벤트 추가
            _calibTimer.Start();
        }

        private void ResetFactors(CurrentRange range)
        {
            _calibGain = new st_calib_ac_adc_data(0);
            _calibEis = new st_calib_eis_data(0);

            _mxzComm.ReadData(ref _calibGain);
            _mxzComm.ReadData(ref _calibEis);

            switch (_currRange)
            {
                case CurrentRange.I4A:
                    _calibGain.VAC1GainFactor.Factor = (float)1.0;
                    _calibGain.IAC1GainFactor.Factor = (float)1.0;
                    break;
                case CurrentRange.I2A:
                    _calibGain.VAC2GainFactor.Factor = (float)1.0;
                    _calibGain.IAC2GainFactor.Factor = (float)1.0;
                    break;
                case CurrentRange.I400mA:
                    _calibGain.VAC3GainFactor.Factor = (float)1.0;
                    _calibGain.IAC3GainFactor.Factor = (float)1.0;
                    break;
                case CurrentRange.I200mA:
                    _calibGain.VAC4GainFactor.Factor = (float)1.0;
                    _calibGain.IAC4GainFactor.Factor = (float)1.0;
                    break;
            }

            for (int i = 0; i < 3; i++)
            {
                var idx = (int)(range - 1) * 3 + i;
                _calibEis.EisFactors[idx].N1 = 1.0f;
                _calibEis.EisFactors[idx].N2 = 1.0f;
                _calibEis.EisFactors[idx].N3 = 1.0f;
                _calibEis.EisFactors[idx].D1 = 1.0f;
                _calibEis.EisFactors[idx].D2 = 1.0f;
                _calibEis.EisFactors[idx].D3 = 1.0f;
            }

            _mxzComm.WriteData(_calibGain);
            _mxzComm.WriteData(_calibEis);
        }

        // ComboBox에 enum 멤버를 바인딩하는 함수
        public void BindEnumToComboBox(ComboBox comboBox)
        {
            foreach (CurrentRange currentRange in Enum.GetValues(typeof(CurrentRange)))
            {
                comboBox.Items.Add(Util.GetEnumDescription(currentRange));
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
                //nStartTest.IsEnabled = true;
            }
            else
            {
                BtnConnect.Content = "Connect";
                TBHostName.IsEnabled = true;
                TBTcpPort.IsEnabled = true;
                //BtnStartTest.IsEnabled = false;
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            _mxzComm?.Disconnect();
        }

        private void BtnStartCalibration_Click(object sender, RoutedEventArgs e)
        {
            double resist;
            if(!double.TryParse(TbRefResist.Text, out resist))
            {
                MessageBox.Show(@"올바른 저항값을 입력하세요.");
                return;
            }

            _calibResult = new CalibResult();

            if (ChkbUseFile.IsChecked == true)
            {
                if (_loadedReference == null || _loadedReference.Count == 0)
                {
                    MessageBox.Show(@"먼저 레퍼런스 파일을 불러와야합니다.");
                    return;
                }
                _calibResult.Referens = _loadedReference;
            }
            else
            {
                var reference = new List<ZItem>();
                for (int i = 0; i < _measureFreq.Count; i++)
                {
                    reference.Add(new ZItem(_measureFreq[i], resist, 0));
                }

                _calibResult.Referens = reference;
            }

            _calibResult.TestResist = resist;

            _calibGain = new st_calib_ac_adc_data(0);
            _calibEis = new st_calib_eis_data(0);

            _currRange = CbTestRange.SelectedIndex == 0 ? CurrentRange.I4A
            : CbTestRange.SelectedIndex == 1 ? CurrentRange.I2A
            : CbTestRange.SelectedIndex == 2 ? CurrentRange.I400mA
            : CurrentRange.I200mA;

            _calibState = CalibState.Start;
            BtnStartCalibration.Content = "STOP";
        }

        private void CalibTimerTick(object sender, EventArgs e)
        {
            TbCalibStat.Text = Util.GetEnumDescription(_calibState);
            TbRange.Text = Util.GetEnumDescription(_currRange);
            switch (_calibState)
            {
                case CalibState.Start:
                    ResetFactors(_currRange);
                    SendStart(_currRange, _calibResult.Referens);
                    _testResult = new TestResult();
                    _isTesting = true;
                    _calibState = CalibState.Measure;
                    break;
                case CalibState.Measure:
                    DoMeasure();
                    if(!_isTesting)
                    {
                        _calibResult.MeasureResult = _testResult;
                        _calibState = CalibState.CalcGain;
                    }
                    break;
                case CalibState.CalcGain:
                    CalcGain();
                    switch (_currRange)
                    {
                        case CurrentRange.I4A:
                            _calibGain.VAC1GainFactor.Factor = (float)_calibResult.GainVac;
                            _calibGain.IAC1GainFactor.Factor = (float)_calibResult.GainIac;
                            break;
                        case CurrentRange.I2A:
                            _calibGain.VAC2GainFactor.Factor = (float)_calibResult.GainVac;
                            _calibGain.IAC2GainFactor.Factor = (float)_calibResult.GainIac;
                            break;
                        case CurrentRange.I400mA:
                            _calibGain.VAC3GainFactor.Factor = (float)_calibResult.GainVac;
                            _calibGain.IAC3GainFactor.Factor = (float)_calibResult.GainIac;
                            break;
                        case CurrentRange.I200mA:
                            _calibGain.VAC4GainFactor.Factor = (float)_calibResult.GainVac;
                            _calibGain.IAC4GainFactor.Factor = (float)_calibResult.GainIac;
                            break;
                    }
                    _mxzComm.WriteData(_calibGain);

                    SendStart(_currRange, _calibResult.Referens);
                    _testResult = new TestResult();
                    _isTesting = true;
                    _calibState = CalibState.ApplyGain;
                    break;
                case CalibState.ApplyGain:
                    DoMeasure();
                    if (!_isTesting)
                    {
                        _calibResult.ApplyGainResult = _testResult;

                        var zDatas = new List<st_eis_test_procedure_result2>();
                        for(int i = 0; i < _testResult.StTestResult.StepCount; i++)
                        {
                            zDatas.Add(_testResult.StTestResult.StepResult[i]);
                        }
                        _calibResult.Factor = SolveLinearEquations(zDatas, _calibResult.Referens);
                        _calibState = CalibState.CalcFactor;
                    }
                    break;
                case CalibState.CalcFactor:
                    WriteEISFactor(_currRange, _calibResult.Factor);
                    SendStart(_currRange, _checkFreq);
                    _testResult = new TestResult();
                    _isTesting = true;
                    _calibState = CalibState.CheckMeasure;
                    break;
                case CalibState.CheckMeasure:
                    DoMeasure();
                    if (!_isTesting)
                    {
                        _calibResult.CheckResult = _testResult;
                        WriteCalibData(_calibResult);
                        BtnStartCalibration.Content = "START";
                        _calibState = CalibState.None;
                    }

                    //if (_currRange == CurrentRange.I200mA)
                    //{
                    //    _calibState = CalibState.None;
                    //    _calibTimer.Stop();
                    //}
                    //else
                    //{
                    //    _currRange = _currRange == CurrentRange.I4A ? CurrentRange.I2A
                    //        : _currRange == CurrentRange.I2A ? CurrentRange.I400mA : CurrentRange.I200mA;
                    //    _calibState = CalibState.Start;
                    //}
                    break;
            }
        }

        static double ConvertDegreeToRadian(double degree)
        {
            return (Math.PI / 180) * degree;
        }

        bool _isTesting;
        int _lastFinStepIdx;
        TestResult _testResult;
        private void DoMeasure()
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

                    //ZDataListItems = new ObservableCollection<ListItemZData>();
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

                    //ZDataListItems?.Clear();
                    //var zDatasList = new List<List<NyquistPlotPanel.ZData>>();
                    //var zDatas = new List<NyquistPlotPanel.ZData>();
                    for (int i = 0; i <= _lastFinStepIdx; i++)
                    {
                        var stepRes = testRes.StepResult[i];
                        //var listItem = new ListItemZData(i + 1, testRes.StepResult[i]);
                        //ZDataListItems.Add(listItem);
                        //zDatas.Add(new NyquistPlotPanel.ZData(stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary));
                    }
                    //zDatasList.Add(zDatas);
                    //LvZData.ItemsSource = ZDataListItems;
                    //PnNyquistPlot.SetValues(zDatasList);

                    if (status.TestLastFinStepIdx + 1 == status.TestStepCnt)
                    {
                      //  WriteDataFile(_testResult);
                        _isTesting = false;

//                        BtnStartTest.Content = "START";
                        //timer.Stop();
                        //timer = null;
                        //if (ChkbTestRangeNext.IsChecked == true)
                        //{
                        //    CbTestRange.SelectedIndex = (CbTestRange.SelectedIndex + 1) % 4;
                        //}
                    }
                }
            }
        }
        private double phaseThreashold = 0.5;
        private void CalcGain()
        {
            List<st_eis_test_procedure_result2> InPhases = new List<st_eis_test_procedure_result2>();
            for (int i = 0; i <= _calibResult.MeasureResult.StTestResult.FinStepIdx; i++)
            {
                var stepResult = _calibResult.MeasureResult.StTestResult.StepResult[i];
                var zPhase = ConvertDegreeToRadian(stepResult.ZPhase);

                if (zPhase <= phaseThreashold
                    && zPhase >= -phaseThreashold
                    && stepResult.Frequency.Frequency <= 100.0
                    && stepResult.Frequency.Frequency >= 1.0)
                {
                    InPhases.Add(stepResult);
                }
            }

            _calibResult.FiltMeasureResult = InPhases;

            double sumIAC = 0;
            for (int i = 0; i < InPhases.Count; i++)
            {
                sumIAC += InPhases[i].IACPlusPeak - InPhases[i].IACMinusPeak;
            }
            var range = _calibResult.MeasureResult.StTestResult.Range == 1 ? 4
                : _calibResult.MeasureResult.StTestResult.Range == 2 ? 2
                : _calibResult.MeasureResult.StTestResult.Range == 3 ? 0.4 : 0.2;

            _calibResult.AvgIac = sumIAC / InPhases.Count;
            _calibResult.GainIac = range / _calibResult.AvgIac;

            double sumVAC = 0;
            for (int i = 0; i < InPhases.Count; i++)
            {
                sumVAC += InPhases[i].VACPlusPeak - InPhases[i].VACMinusPeak;
            }
            _calibResult.AvgVac = sumVAC / InPhases.Count;
            _calibResult.GainVac = range * _calibResult.TestResist / _calibResult.AvgVac;

            //for (int i = 0; i <= _calibResult.MeasureResult.StTestResult.FinStepIdx; i++)
            //{
            //    var agRes = new st_eis_test_procedure_result2(0);
            //    var currRes = _calibResult.MeasureResult.StTestResult.StepResult[i];
            //    agRes.TestStatus = currRes.TestStatus; // uint32_t	4	HEX 시험 상태 정보
            //    agRes.StepDuration = currRes.StepDuration; // ms
            //    agRes.Frequency = currRes.Frequency; // Array Freq List[1]
            //    agRes.SamplingNumber = currRes.SamplingNumber; // Step 계산을 위한 ADC 샘플링 개수
            //    agRes.SamplingCount = currRes.SamplingCount; // 1 Cycle 샘플링 개수
            //    agRes.VACOffset = currRes.VACOffset; // mV
            //    agRes.VACRMS = currRes.VACRMS; // mVrms
            //    agRes.VACPlusPeak = currRes.VACPlusPeak; // mV
            //    agRes.VACMinusPeak = currRes.VACMinusPeak; // mV
            //    agRes.IACOffset = currRes.IACOffset; // mV
            //    agRes.IACRMS = currRes.IACRMS; // mVrms
            //    agRes.IACPlusPeak = currRes.IACPlusPeak; // mV
            //    agRes.IACMinusPeak = currRes.IACMinusPeak; // mV
            //    agRes.ZReal = currRes.ZReal;
            //    agRes.ZImaginary = currRes.ZImaginary;
            //    agRes.ZMagnitude = currRes.ZMagnitude;
            //    agRes.ZPhase = currRes.ZPhase;
            //    agRes.VDCBegin = currRes.VDCBegin;
            //    agRes.VDCEnd = currRes.VDCEnd;
            //    agRes.VDCMax = currRes.VDCMax;
            //    agRes.VDCMin = currRes.VDCMin;
            //    agRes.VDCRms = currRes.VDCRms;

            //    //agRes.
            //    //_calibResult.ApplyGainResult.Add()
            //}
        }

        private void SendStart(CurrentRange range, List<ZItem> freqs)
        {
            var f = new List<float>();
            foreach (var freq in freqs)
            {
                f.Add((float)freq.Frequency);
            }
            SendStart(range, f);
        }

        private void SendStart(CurrentRange range, List<float> freqs)
        {
            _lastFinStepIdx = -1;

            st_eis_test_procedure_condition cond = new st_eis_test_procedure_condition(0);
            cond.Type = 1;
            cond.EIS_Method = 1;
            cond.Range = (byte)range;
            cond.Test_Repeat = 1;
            cond.Start_Delay = (float)_startDelay;
            cond.Start_Freq = freqs.First();
            cond.End_Freq = freqs.Last();
            cond.Density = 10;
            cond.Step_Count = (ushort)freqs.Count;
            cond.Freq_List = new st_freq_item[200];
            for (int i = 0; i < freqs.Count; i++)
            {
                var freqItem = new st_freq_item(0);
                freqItem.Skip = 0;
                freqItem.Frequency = freqs[i];
                cond.Freq_List[i] = freqItem;
            }

            _mxzComm.WriteData(cond);
        }

        private void WriteCalibData(CalibResult res)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}Calibration{1}.csv", targForderPath, DateTime.Now.ToString("yyyyMMddHHmmss"));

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

            var range = _calibResult.MeasureResult.StTestResult.Range == 1 ? 4
                : _calibResult.MeasureResult.StTestResult.Range == 2 ? 2
                : _calibResult.MeasureResult.StTestResult.Range == 3 ? 0.4 : 0.2;
            file.WriteLine("Test Resist(Ohm), Test Range(A),");
            file.WriteLine("{0},{1}", _calibResult.TestResist, range);
            file.WriteLine();

            file.WriteLine("Avg Vac,Gain Vac,Avg Iac,Gain Iac,N1,N2,N3,D1,D2,D3,");
            file.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},", _calibResult.AvgVac, _calibResult.GainVac, _calibResult.AvgIac, _calibResult.GainIac,
                _calibResult.Factor.N1, _calibResult.Factor.N2, _calibResult.Factor.N3,
                _calibResult.Factor.D1, _calibResult.Factor.D2, _calibResult.Factor.D3
                );

            file.WriteLine();

            file.WriteLine("Initial Result,,,,,,,,,Filt Raws,,,,Gain Applied,,,,,,,,,Reference,,,,,Calibration Result,");
            file.WriteLine("Frequency(Hz),Zreal,Zimag,Magnitude,Phase,Phase(Dgree),Vac p-p(mV),Iac p-p(mA),,Freq(Hz),Vac(mV),Iac(mA),," +
                "Frequency(Hz),Zreal,Zimag,Magnitude,Phase,Phase(Dgree),Vac p-p(mV),Iac p-p(mA),," +
                "Frequency(Hz),Zreal,Zimag,," +
                "Frequency(Hz),Zreal,Zimag,Magnitude,Phase,Phase(Dgree),Vac p-p(mV),Iac p-p(mA),");

            // 가장 긴 결과 찾기
            var cnt = res.MeasureResult.StTestResult.StepCount > res.FiltMeasureResult.Count
                ? res.MeasureResult.StTestResult.StepCount : res.FiltMeasureResult.Count;
            cnt = res.ApplyGainResult.StTestResult.StepCount > cnt ? res.ApplyGainResult.StTestResult.StepCount : cnt;
            cnt = res.CheckResult.StTestResult.StepCount > cnt ? res.CheckResult.StTestResult.StepCount : cnt;
            for (int i = 0; i < cnt; i++)
            {
                if (i < res.MeasureResult.StTestResult.StepCount)
                {
                    var stepRes = res.MeasureResult.StTestResult.StepResult[i];
                    var zPhase = ConvertDegreeToRadian(stepRes.ZPhase);
                    file.Write("{0:F4},{1},{2},{3:F8},{4:F4},{5:F4},{6:F4},{7:F4},",
                        stepRes.Frequency.Frequency,
                        stepRes.ZReal,
                        stepRes.ZImaginary,
                        stepRes.ZMagnitude,
                        zPhase,
                        stepRes.ZPhase,
                        (stepRes.VACPlusPeak - stepRes.VACMinusPeak) * 1000,
                        (stepRes.IACPlusPeak - stepRes.IACMinusPeak) * 1000
                        );
                }
                else
                {
                    file.Write(",,,,,,,,,");
                }

                if (i < res.FiltMeasureResult.Count)
                {
                    var fitRes = res.FiltMeasureResult[i];
                    file.Write(",{0:F4},{1:F4},{2:F4},",
                        fitRes.Frequency.Frequency,
                        (fitRes.VACPlusPeak - fitRes.VACMinusPeak) * 1000,
                        (fitRes.IACPlusPeak - fitRes.IACMinusPeak) * 1000);
                }
                else
                {
                    file.Write(",,,,");
                }

                if (i < res.ApplyGainResult.StTestResult.StepCount)
                {
                    var agRes = res.ApplyGainResult.StTestResult.StepResult[i];
                    file.Write(",{0:F4},{1},{2},{3:F8},{4:F4},{5:F4},{6:F4},{7:F4},",
                        agRes.Frequency.Frequency,
                        agRes.ZReal,
                        agRes.ZImaginary,
                        agRes.ZMagnitude,
                        ConvertDegreeToRadian(agRes.ZPhase),
                        agRes.ZPhase,
                        (agRes.VACPlusPeak - agRes.VACMinusPeak) * 1000,
                        (agRes.IACPlusPeak - agRes.IACMinusPeak) * 1000
                    );
                }
                else
                {
                    file.Write(",,,,,,,,,");
                }

                if (i < res.Referens.Count)
                {
                    var chkRes = res.Referens[i];
                    file.Write(",{0:F4},{1},{2},",
                        chkRes.Frequency,
                        chkRes.Real,
                        chkRes.Imaginary
                    );
                }
                else
                {
                    file.Write(",,,,,,,,,");
                }

                if (i < res.CheckResult.StTestResult.StepCount)
                {
                    var chkRes = res.CheckResult.StTestResult.StepResult[i];
                    file.Write(",{0:F4},{1},{2},{3:F8},{4:F4},{5:F4},{6:F4},{7:F4},",
                        chkRes.Frequency.Frequency,
                        chkRes.ZReal,
                        chkRes.ZImaginary,
                        chkRes.ZMagnitude,
                        ConvertDegreeToRadian(chkRes.ZPhase),
                        chkRes.ZPhase,
                        (chkRes.VACPlusPeak - chkRes.VACMinusPeak) * 1000,
                        (chkRes.IACPlusPeak - chkRes.IACMinusPeak) * 1000
                    );
                }
                else
                {
                    file.Write(",,,,,,,,,");
                }
                file.WriteLine();
            }

            file.Flush();
            file.Close();
            file.Dispose();
        }

        //public class ZCalibration
        //{
        //    public List<ZData> ZData;

        //    public double RTrue;
        //    public double LTrue;

        //    public CalibCoefficient Coefficients1 = new CalibCoefficient(); // { N1, N2, N3, D1, D2, D3 }
        //                                                                    //public List<double> Coefficients2 = new List<double>(6); // { N1, N2, N3, D1, D2, D3 }

        //public ZCalibration(List<ZData> zDatas, double R = 0.0, double L = 0.0)
        //{
        //    RTrue = R;
        //    LTrue = L;
        //    if (R == 0)
        //    {
        //        //RTrue = GetAvgMagnitude(fitZDatas);
        //    }
        //    if (RTrue == 0.0)
        //    {
        //        return;
        //    }


        //    //Array.Copy(packet, fitpacket, packet.Length);
        //    Coefficients1 = SolveLinearEquations(zDatas, R);
        //    //Coefficients2 = SolveLinearEquations(zDatas,RTrue, LTrue).ToList();

        //}

        private CalibCoefficient SolveLinearEquations(List<st_eis_test_procedure_result2> zDatas, double trueR)
        {
            var count = zDatas.Count();
            // Ztrue = Rtrue = Zmeas * (1 + j*1/f*N1 + j*f*N2 + f*f*N3) / (1 + j*1/f*D1 + j*f*D2 + f*f*D3)
            Matrix<double> A = Matrix<double>.Build.Dense(count * 2, 6);
            Vector<double> y = Vector<double>.Build.Dense(count * 2);

            for (int i = 0; i < count; i++)
            {
                double f = zDatas[i].Frequency.Frequency;
                double fsq = f * f;
                double z1 = zDatas[i].ZReal;
                double z2 = zDatas[i].ZImaginary;

                A[2 * i, 0] = -z2 / f;
                A[2 * i, 1] = -z2 * f;
                A[2 * i, 2] = z1 * fsq;
                A[2 * i, 3] = 0;
                A[2 * i, 4] = 0;
                A[2 * i, 5] = -trueR * fsq;
                A[2 * i + 1, 0] = z1 / f;
                A[2 * i + 1, 1] = z1 * f;
                A[2 * i + 1, 2] = z2 * fsq;
                A[2 * i + 1, 3] = -trueR / f;
                A[2 * i + 1, 4] = -trueR * f;
                A[2 * i + 1, 5] = 0;
                y[2 * i] = trueR - z1;
                y[2 * i + 1] = -z2;
            }

            Vector<double> result = Vector<double>.Build.Dense(6);
            try
            {
                result = A.Solve(y);
                var resList = result.ToList();
                var res = new CalibCoefficient(resList[0], resList[1], resList[2], resList[3], resList[4], resList[5]);
                return res;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        private CalibCoefficient SolveLinearEquations(List<st_eis_test_procedure_result2> zDatas, List<ZItem> reference)
        {
            var count = zDatas.Count();
            // Ztrue = Rtrue = Zmeas * (1 + j*1/f*N1 + j*f*N2 + f*f*N3) / (1 + j*1/f*D1 + j*f*D2 + f*f*D3)
            Matrix<double> A = Matrix<double>.Build.Dense(count * 2, 6);
            Vector<double> y = Vector<double>.Build.Dense(count * 2);

            for (int i = 0; i < count; i++)
            {
                double f = zDatas[i].Frequency.Frequency;
                double fsq = f * f;
                double real = zDatas[i].ZReal;
                double img = zDatas[i].ZImaginary;

                double tReal = reference[i].Real;
                double tImag = reference[i].Imaginary;

                A[2 * i, 0] = -img / f;
                A[2 * i, 1] = -img * f;
                A[2 * i, 2] = real * fsq;
                A[2 * i, 3] = tImag / f;
                A[2 * i, 4] = tImag * f;
                A[2 * i, 5] = -tReal * fsq;
                A[2 * i + 1, 0] = real / f;
                A[2 * i + 1, 1] = real * f;
                A[2 * i + 1, 2] = img * fsq;
                A[2 * i + 1, 3] = -tReal / f;
                A[2 * i + 1, 4] = -tReal * f;
                A[2 * i + 1, 5] = -tImag * fsq;
                y[2 * i] = tReal - real;
                y[2 * i + 1] = tImag - img;
            }

            Vector<double> result = Vector<double>.Build.Dense(6);
            try
            {
                result = A.Solve(y);
                var resList = result.ToList();
                var res = new CalibCoefficient(resList[0], resList[1], resList[2], resList[3], resList[4], resList[5]);
                return res;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        //public static List<ZData> ApplyBestFitted(List<ZData> zDatas, CalibCoefficient coefficient)
        //{
        //    var fitZDatas = new List<ZData>();
        //    var count = zDatas.Count();
        //    for (int i = 0; i < count; i++)
        //    {
        //        var zFit = ApplyFittingVar(zDatas[i].Frequency, zDatas[i].Impedance, coefficient);
        //        fitZDatas.Add(new ZData(zDatas[i].Frequency, zFit));
        //    }

        //    return fitZDatas;
        //}

        //public static Complex ApplyFittingVar(double freq, Complex source, CalibCoefficient coefficient)
        //{
        //    var N1 = coefficient.N1;
        //    var N2 = coefficient.N2;
        //    var N3 = coefficient.N3;
        //    var D1 = coefficient.D1;
        //    var D2 = coefficient.D2;
        //    var D3 = coefficient.D3;
        //    double fsq = freq * freq;

        //    var numerator = new Complex(1 + N3 * fsq, N1 / freq + N2 * freq);
        //    var denominator = new Complex(1 + D3 * fsq, D1 / freq + D2 * freq);
        //    var zfit = source * numerator / denominator;
        //    return zfit;
        //}
        //}

        private void WriteEISFactor(CurrentRange range, CalibCoefficient factor)
        {
            var idx = (int)(range - 1) * 3;
            _calibEis.EisFactors[idx].N1 = (float)factor.N1;
            _calibEis.EisFactors[idx].N2 = (float)factor.N2;
            _calibEis.EisFactors[idx].N3 = (float)factor.N3;
            _calibEis.EisFactors[idx].D1 = (float)factor.D1;
            _calibEis.EisFactors[idx].D2 = (float)factor.D2;
            _calibEis.EisFactors[idx].D3 = (float)factor.D3;
            _mxzComm.WriteData(_calibEis);
        }

        private void BtnOpenRef_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.CheckFileExists = true;
            dlg.Filter = "CSV 파일|*.csv";
            dlg.Multiselect = false;

            Nullable<bool> result = dlg.ShowDialog();
            if (result == true)
            {
                string fileName = dlg.FileNames[0];
                _loadedReference = Util.ParseData(fileName);
                if (_loadedReference == null)
                {
                    MessageBox.Show(@"파일에 문제가있어 불러오지 못했습니다.");
                    return;
                }

                LbIsRefOpened.Content = "Opened";
            }
        }
    }
}
