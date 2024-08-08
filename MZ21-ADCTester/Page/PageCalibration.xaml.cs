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
using System.IO;

using MathNet.Numerics;
using MathNet.Numerics.LinearAlgebra;

using Mintech.EIS;
using Mintech.Device;
using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

using MZ21_ADCTester.Common;
using MZ21_ADCTester.Panel;

using Complex = System.Numerics.Complex;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageCalibration.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageCalibration : UserControl
    {
        MxZCom _mxzComm;
        double _resist;
        double _inductance;
        CalibResult _calibResult;
        CurrentRange _currRange = CurrentRange.I4A;
        CalibMode _calibMode = CalibMode.All;
        CalibState _calibState = CalibState.None;
        double _calibGainFreqMax;
        double _calibGainFreqMin;
        double _calibPhaseThreashold;
        double _calibResultThreashold;
        string _ipAddress;

        List<MZItem> _loadedReference;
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
            BindEnumToComboBox(CbTestRange, typeof(CurrentRange));
            BindEnumToComboBox(CbCalibMode, typeof(CalibMode));

            LbCalibResPass.Visibility = Visibility.Collapsed;
            LbCalibResFail.Visibility = Visibility.Collapsed;

            LoadSetting();

            _calibTimer = new DispatcherTimer();                    //객체생성
            _calibTimer.Interval = TimeSpan.FromMilliseconds(500);  //시간간격 설정
            _calibTimer.Tick += new EventHandler(CalibTimerTick);   //이벤트 추가
            _calibTimer.Start();
        }

        private void LoadSetting()
        {
            var setting = Properties.Calibration.Default;

            TbPhaseThreashold.Text = "" + setting.GainCalcPhaseThreshold;

            TbRefResist.Text = "" + setting.TestResist;
            TbInputL.Text = "" + setting.InputInduct;

            if (setting.RangeIdx >= 0
                && CbTestRange.Items.Count > setting.RangeIdx)
            {
                CbTestRange.SelectedIndex = setting.RangeIdx;
            }
            else
            {
                CbTestRange.SelectedIndex = 0;
            }

            ChkbUseFile.IsChecked = setting.IsUseRefFile;
            TbGainFreqMax.Text = "" + setting.GainCalcFreqMax;
            TbGainFreqMin.Text = "" + setting.GainCalcFreqMin;
            TbResultThreashold.Text = "" + setting.ResultThreshold;

            if (setting.ModeIdx >= 0
                && CbCalibMode.Items.Count > setting.ModeIdx)
            {
                CbCalibMode.SelectedIndex = setting.ModeIdx;
            }
            else
            {
                CbCalibMode.SelectedIndex = 0;
            }

            ChkbChangeIP.IsChecked = setting.IsChangeIP;
            TbIPAddress.Text = setting.IPAddress;
        }

        private void SaveSetting()
        {
            var setting = Properties.Calibration.Default;

            setting.RangeIdx = CbTestRange.SelectedIndex;
            setting.GainCalcPhaseThreshold = _calibPhaseThreashold;
            setting.TestResist = _resist;
            setting.InputInduct = _inductance;
            setting.IsUseRefFile = (bool)ChkbUseFile.IsChecked;

            setting.GainCalcFreqMax = _calibGainFreqMax;
            setting.GainCalcFreqMin = _calibGainFreqMin;
            setting.ResultThreshold = _calibResultThreashold;
            setting.ModeIdx = CbCalibMode.SelectedIndex;

            setting.IsChangeIP = (bool)ChkbChangeIP.IsChecked;
            setting.IPAddress = _ipAddress;
            setting.Save();
        }

        private void ResetFactors(CurrentRange range, bool isEISOnly)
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
                if (!isEISOnly)
                {
                    _calibEis.EisFactors[idx].ZImaginaryCoeff = 0.0f;
                }
            }
            if (!isEISOnly)
            {
                _mxzComm.WriteData(_calibGain);
            }
            _mxzComm.WriteData(_calibEis);
        }

        // ComboBox에 enum 멤버를 바인딩하는 함수
        public void BindEnumToComboBox(ComboBox comboBox, Type enumType)
        {
            if (enumType.IsEnum)
            {
                foreach (object enumValue in Enum.GetValues(enumType))
                {
                    comboBox.Items.Add(Util.GetEnumDescription((Enum)enumValue));
                }
            }
            else
            {
                throw new ArgumentException("The provided type is not an Enum.");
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
                    _mxzComm.ReadData(ref _calibGain);
                    _mxzComm.ReadData(ref _calibEis);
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
                BtnStartCalibration.IsEnabled = true;
            }
            else
            {
                BtnConnect.Content = "Connect";
                TBHostName.IsEnabled = true;
                TBTcpPort.IsEnabled = true;
                BtnStartCalibration.IsEnabled = false;
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            _mxzComm?.Disconnect();
            _calibTimer?.Stop();
        }

        private void BtnStartCalibration_Click(object sender, RoutedEventArgs e)
        {
            if(!double.TryParse(TbRefResist.Text, out _resist))
            {
                MessageBox.Show(@"올바른 Test R값을 입력하세요. (Test R > 0)");
                return;
            }

            if (!double.TryParse(TbInputL.Text, out _inductance))
            {
                MessageBox.Show(@"올바른 Test L값을 입력하세요. (Test L > 0)");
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
                _calibResult.Reference = _loadedReference;
            }
            else
            {
                var reference = new List<MZItem>();
                for (int i = 0; i < _measureFreq.Count; i++)
                {
                    reference.Add(new MZItem(_measureFreq[i], _resist, 0));
                }

                _calibResult.Reference = reference;
            }

            if (!double.TryParse(TbGainFreqMax.Text, out _calibGainFreqMax))
            {
                MessageBox.Show(@"올바른 Gain Max값을 입력하세요. (10000 ~ 0)");
                return;
            }

            if (!double.TryParse(TbGainFreqMin.Text, out _calibGainFreqMin))
            {
                MessageBox.Show(@"올바른 Gain Min값을 입력하세요. (10000 ~ 0)");
                return;
            }

            if (_calibGainFreqMax <= _calibGainFreqMin)
            {
                MessageBox.Show(@"Gain Max 값은 Gain Min값보다 작을 수 없습니다.");
                return;
            }

            if (!double.TryParse(TbPhaseThreashold.Text, out _calibPhaseThreashold))
            {
                MessageBox.Show(@"올바른 Phase Th값을 입력하세요.(100 ~ 0)");
                return;
            }

            if (!double.TryParse(TbResultThreashold.Text, out _calibResultThreashold))
            {
                MessageBox.Show(@"올바른 Result Th값을 입력하세요.(100 ~ 0)");
                return;
            }

            if (!int.TryParse(TbRepeatCalib.Text, out _repeat))
            {
                MessageBox.Show(@"올바른 Repeat값을 입력하세요.(Repeat > 0)");
                return;
            }

            var ip = new byte[4];
            if (!Util.IpAddrToByteArray(TbIPAddress.Text, out ip))
            {
                MessageBox.Show(@"올바른 IP Address를 입력해야합니다.");
                return;
            }
            _ipAddress = TbIPAddress.Text;

            //if (CbCalibMode.SelectedIndex > 1)
            //{
            //    MessageBox.Show(@"지원하지않는 교정 모드입니다.");
            //    return;
            //}

            SaveSetting();

            _calibResult.PhaseThreshold = _calibPhaseThreashold;
            _calibResult.ResultThreshold = _calibResultThreashold;
            _calibResult.Repeat = _repeat;

            _calibResult.TestResist = _resist;
            _calibResult.InputInduct = _inductance;
            _currRange = (CurrentRange)(CbTestRange.SelectedIndex + 1);
            _calibResult.Range = _currRange;

            _calibMode = (CalibMode)(CbCalibMode.SelectedIndex);
            _calibResult.Mode = _calibMode;

            _currRepeatIdx = -1;
            switch (_calibResult.Mode)
            {
                case CalibMode.All:
                case CalibMode.GainOnly:
                case CalibMode.GainOnlyLApply:
                    _calibState = CalibState.Start;
                    break;
                case CalibMode.EISOnly:
                    _calibState = CalibState.StartGainApplied;
                    break;

            }
            BtnStartCalibration.Content = "STOP";
            PnNyquistPlot.Clear();
            PnNyquistPlotFitted.Clear();
            LbCalibResPass.Visibility = Visibility.Collapsed;
            LbCalibResFail.Visibility = Visibility.Collapsed;
        }

        private void RefreshNyquist()
        {
            try
            {
                if (_calibResult != null)
                {
                    var zDatasList = new List<List<DisplayZItem>>();
                    var zDatasListFitted = new List<List<DisplayZItem>>();

                    if (_calibResult.FiltMeasureResult != null)
                    {
                        var filtResult = new List<DisplayZItem>();
                        for (int i = 0; i < _calibResult.FiltMeasureResult.Count; i++)
                        {
                            var stepRes = _calibResult.FiltMeasureResult[i];
                            filtResult.Add(new DisplayZItem(i + 1, stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary, 0, ""));
                        }
                        LvGainFilt.ItemsSource = filtResult;
                    }

                    if (_calibResult.Reference != null)
                    {
                        var reference = new List<DisplayZItem>();
                        for (int i = 0; i < _calibResult.Reference.Count; i++)
                        {
                            var stepRes = _calibResult.Reference[i];
                            reference.Add(new DisplayZItem(i + 1, stepRes.Frequency, stepRes.Real, stepRes.Imaginary, 0, ""));
                        }
                        zDatasListFitted.Add(reference);
                        LvReference.ItemsSource = reference;
                    }

                    if(_calibMode == CalibMode.EISOnly)
                    {
                        if (_calibResult.ApplyGainResult != null)
                        {
                            var gainAppliedDatas = new List<DisplayZItem>();
                            for (int i = 0; i < _calibResult.ApplyGainResult.StTestResult.StepCount; i++)
                            {
                                var stepRes = _calibResult.ApplyGainResult.StTestResult.StepResult[i];
                                var errorReal = string.Format("{0:F2}%", (stepRes.ZReal - _calibResult.Reference[i].Real) / _calibResult.Reference[i].Real * 100.0);
                                var errorImag = string.Format("{0:F2}%", (stepRes.ZImaginary - _calibResult.Reference[i].Imaginary) / _calibResult.Reference[i].Imaginary * 100.0);
                                gainAppliedDatas.Add(new DisplayZItem(i + 1, stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary, errorReal, errorImag));
                            }
                            zDatasListFitted.Add(gainAppliedDatas);
                            LvGainApplied.ItemsSource = gainAppliedDatas;
                        }

                        if (_calibResult.CheckResult != null)
                        {
                            var checkResult = new List<DisplayZItem>();
                            for (int i = 0; i < _calibResult.CheckResult.StTestResult.StepCount; i++)
                            {
                                var stepRes = _calibResult.CheckResult.StTestResult.StepResult[i];
                                checkResult.Add(new DisplayZItem(stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary));
                            }
                            zDatasListFitted.Add(checkResult);
                            LvFactorApplied.ItemsSource = checkResult;
                        }

                        if (_calibResult.ApplyGainResult == null || _calibResult.CheckResult == null)
                        {
                            if (_isTesting)
                            {
                                var testingResult = new List<DisplayZItem>();
                                for (int i = 0; i <= _lastFinStepIdx; i++)
                                {
                                    var stepRes = _testResult.StTestResult.StepResult[i];
                                    testingResult.Add(new DisplayZItem(stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary));
                                }
                                zDatasListFitted.Add(testingResult);
                            }
                        }
                    }
                    else if (_calibResult.MeasureResult != null)
                    {
                        var initDatas = new List<DisplayZItem>();
                        for (int i = 0; i < _calibResult.MeasureResult.StTestResult.StepCount; i++)
                        {
                            var stepRes = _calibResult.MeasureResult.StTestResult.StepResult[i];
                            var phase = ConvertDegreeToRadian(stepRes.ZPhaseDegree);
                            var error = phase > _calibPhaseThreashold || phase < -_calibPhaseThreashold ? "Fault" : "";
                            initDatas.Add(new DisplayZItem(i + 1, stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary, 0, error));
                        }
                        zDatasList.Add(initDatas);
                        LvInitialData.ItemsSource = initDatas;

                        if (_calibResult.ApplyGainResult != null)
                        {
                            var gainAppliedDatas = new List<DisplayZItem>();
                            for (int i = 0; i < _calibResult.ApplyGainResult.StTestResult.StepCount; i++)
                            {
                                var stepRes = _calibResult.ApplyGainResult.StTestResult.StepResult[i];
                                var errorReal = string.Format("{0:F2}%",(stepRes.ZReal - _calibResult.Reference[i].Real) / _calibResult.Reference[i].Real * 100.0);
                                var errorImag = string.Format("{0:F2}%", (stepRes.ZImaginary - _calibResult.Reference[i].Imaginary) / _calibResult.Reference[i].Imaginary * 100.0);
                                gainAppliedDatas.Add(new DisplayZItem(i + 1, stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary, errorReal, errorImag));
                            }
                            zDatasListFitted.Add(gainAppliedDatas);
                            LvGainApplied.ItemsSource = gainAppliedDatas;
                        }

                        if (_calibResult.CheckResult != null)
                        {
                            var checkResult = new List<DisplayZItem>();
                            for (int i = 0; i < _calibResult.CheckResult.StTestResult.StepCount; i++)
                            {
                                var stepRes = _calibResult.CheckResult.StTestResult.StepResult[i];
                                checkResult.Add(new DisplayZItem(stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary));
                            }
                            zDatasListFitted.Add(checkResult);
                            LvFactorApplied.ItemsSource = checkResult;
                        }

                        if (_calibResult.ApplyGainResult == null || _calibResult.CheckResult == null)
                        {
                            if (_isTesting)
                            {
                                var testingResult = new List<DisplayZItem>();
                                for (int i = 0; i <= _lastFinStepIdx; i++)
                                {
                                    var stepRes = _testResult.StTestResult.StepResult[i];
                                    testingResult.Add(new DisplayZItem(stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary));
                                }
                                zDatasListFitted.Add(testingResult);
                            }
                        }
                    }
                    else
                    {
                        if (_isTesting)
                        {
                            var testingResult = new List<DisplayZItem>();
                            for (int i = 0; i <= _lastFinStepIdx; i++)
                            {
                                var stepRes = _testResult.StTestResult.StepResult[i];
                                testingResult.Add(new DisplayZItem(stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary));
                            }
                            zDatasList.Add(testingResult);
                        }
                    }

                    if (zDatasList.Count > 0 && zDatasList[0].Count > 0)
                    {
                        PnNyquistPlot.CurrSeriesIndex = 0;
                        PnNyquistPlot.CurrPointIndex = zDatasList[0].Count - 1;
                        PnNyquistPlot.SetValues(Convert(zDatasList));
                    }

                    if (zDatasListFitted.Count > 0)
                    {
                        if (zDatasListFitted.Count > 1 && zDatasListFitted.Count > 0)
                        {
                            PnNyquistPlotFitted.CurrSeriesIndex = zDatasListFitted.Count - 1;
                            PnNyquistPlotFitted.CurrPointIndex = zDatasListFitted.Last().Count - 1;
                        }
                        else
                        {
                            PnNyquistPlotFitted.CurrSeriesIndex = -1;
                        }

                        PnNyquistPlotFitted.SetValues(Convert(zDatasListFitted));
                    }
                }
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
        }

        private void ResetListview()
        {
            LvInitialData.ItemsSource = null;
            LvReference.ItemsSource = null;
            LvGainFilt.ItemsSource = null;
            LvGainApplied.ItemsSource = null;
            LvFactorApplied.ItemsSource = null;
        }

        public List<List<MZItem>> Convert(List<List<DisplayZItem>> zDatasList)
        {
            var listList = new List<List<MZItem>>();

            foreach (var zDatas in zDatasList)
            {
                var list = new List<MZItem>();
                foreach (var zItem in zDatas)
                {
                    list.Add(((MZItem)zItem));
                }
                listList.Add(list);
            }
            return listList;
        }

        int _repeat = 1;
        int _currRepeatIdx = -1;
        private void CalibTimerTick(object sender, EventArgs e)
        {
            try
            {
                TbCalibStat.Text = Util.GetEnumDescription(_calibState);
                TbRange.Text = Util.GetEnumDescription(_currRange);
                RefreshNyquist();

                switch (_calibState)
                {
                    case CalibState.Start:
                        ResetListview();
                        _currRepeatIdx++;
                        ResetFactors(_currRange, false);
                        SendStart(_currRange, _calibResult.Reference);
                        _testResult = new TestResult();
                        _isTesting = true;
                        _calibState = CalibState.MeasInitData;
                        break;
                    case CalibState.MeasInitData:
                        DoMeasure();
                        if (!_isTesting)
                        {
                            _calibResult.MeasureResult = _testResult;
                            _calibState = CalibState.ApplyGain;
                        }
                        break;
                    case CalibState.ApplyGain:
                        CalcGain();
                       ApplyGain();
                        if(_calibMode == CalibMode.GainOnlyLApply)
                        {
                            ApplyL(_inductance);
                        }
                        _calibState = CalibState.StartGainApplied;
                        break;
                    case CalibState.StartGainApplied:
                        ResetFactors(_currRange, true);
                        SendStart(_currRange, _calibResult.Reference);
                        _testResult = new TestResult();
                        _isTesting = true;
                        _calibState = CalibState.MeasGainApplied;
                        break;
                    case CalibState.MeasGainApplied:
                        DoMeasure();
                        if (!_isTesting)
                        {
                            _calibResult.ApplyGainResult = _testResult;
                            var zDatas = new List<st_eis_test_procedure_result2>();
                            for (int i = 0; i < _testResult.StTestResult.StepCount; i++)
                            {
                                zDatas.Add(_testResult.StTestResult.StepResult[i]);
                            }

                            _calibResult.Factor1 = Util.SolveLinearEquations(zDatas, _calibResult.Reference);

                            var rReal = new List<MZItem>();
                            var iReal = new List<MZItem>();
                            for (int i = 0; i < _calibResult.Reference.Count; i++)
                            {
                                var refer = _calibResult.Reference[i];
                                var real = _calibResult.ApplyGainResult.StTestResult.StepResult[i];
                                var errPer = (real.ZReal - refer.Real) / refer.Real * 100.0;
                                if (double.IsNaN(real.ZReal) || double.IsNaN(real.ZImaginary)
                                    || Math.Abs(errPer) > _calibResultThreashold)
                                {
                                    _calibResult.IsPass = false;
                                }
                                rReal.Add(new MZItem(refer.Frequency, real.ZReal, refer.Imaginary));
                                iReal.Add(new MZItem(refer.Frequency, refer.Real, real.ZImaginary));
                            }

                            _calibResult.Factor2 = Util.SolveLinearEquations(rReal, _calibResult.Reference);
                            _calibResult.Factor3 = Util.SolveLinearEquations(iReal, _calibResult.Reference);
                            if (_calibMode == CalibMode.GainOnly
                                || _calibMode == CalibMode.GainOnlyLApply)
                            {
                                WriteCalibData(_calibResult);
                                _calibState = CalibState.Finishing;
                            }
                            else
                            {
                                _calibState = CalibState.ApplyEISFactor;
                            }
                        }
                        break;
                    case CalibState.ApplyEISFactor:
                        WriteEISFactor(_currRange, 0, _calibResult.Factor1);
                        WriteEISFactor(_currRange, 1, _calibResult.Factor2);
                        WriteEISFactor(_currRange, 2, _calibResult.Factor3);
                        _calibState = CalibState.StartFactorApplied;
                        break;
                    case CalibState.StartFactorApplied:
                        SendStart(_currRange, _calibResult.Reference);
                        _testResult = new TestResult();
                        _isTesting = true;
                        _calibState = CalibState.MeasFactorApplied;
                        break;
                    case CalibState.MeasFactorApplied:
                        DoMeasure();
                        if (!_isTesting)
                        {
                            _calibResult.CheckResult = _testResult;
                            _calibState = CalibState.Checking;
                        }
                        break;
                    case CalibState.Checking:
                        WriteCalibData(_calibResult);
                        //if (_repeat > _currRepeatIdx)
                        //{
                        //    _currRepeatIdx++;
                        //    _calibState = CalibState.Start;
                        //}
                        _calibState = CalibState.Finishing;
                        break;
                    case CalibState.Finishing:
                        if (ChkbChangeIP.IsChecked == true)
                        {
                            ApplyIP(_ipAddress);
                        }

                        if(_calibResult.IsPass)
                        {
                            LbCalibResPass.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            LbCalibResFail.Visibility = Visibility.Visible;
                        }

                        BtnStartCalibration.Content = "START";
                        _calibState = CalibState.None;
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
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

                    for (int i = 0; i <= _lastFinStepIdx; i++)
                    {
                        var stepRes = testRes.StepResult[i];
                    }

                    if (status.TestLastFinStepIdx + 1 == status.TestStepCnt)
                    {
                        _isTesting = false;
                    }
                }
            }
        }

        private void CalcGain()
        {
            List<st_eis_test_procedure_result2> InPhases = new List<st_eis_test_procedure_result2>();
            for (int i = 0; i <= _calibResult.MeasureResult.StTestResult.FinStepIdx; i++)
            {
                var stepResult = _calibResult.MeasureResult.StTestResult.StepResult[i];
                var zPhase = ConvertDegreeToRadian(stepResult.ZPhaseDegree);

                if (zPhase <= _calibPhaseThreashold
                    && zPhase >= -_calibPhaseThreashold
                    && stepResult.Frequency.Frequency <= _calibGainFreqMax
                    && stepResult.Frequency.Frequency >= _calibGainFreqMin)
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

        private void ApplyGain()
        {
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
        }

        private void ApplyL(double induct)
        {
            var idx = (int)(_currRange - 1) * 3;
            _calibEis.EisFactors[idx + 0].ZImaginaryCoeff = (float)induct;
            _calibEis.EisFactors[idx + 1].ZImaginaryCoeff = (float)induct;
            _calibEis.EisFactors[idx + 2].ZImaginaryCoeff = (float)induct;
            _mxzComm.WriteData(_calibEis);
        }

        private void ApplyIP(string ip)
        {
            var manufac = new st_manufacturing_info(0);
            _mxzComm.ReadData(ref manufac);
            var ipByte = new byte[4];
            Util.IpAddrToByteArray(ip, out ipByte);
            manufac.IP[0] = ipByte[0];
            manufac.IP[1] = ipByte[1];
            manufac.IP[2] = ipByte[2];
            manufac.IP[3] = ipByte[3];

            manufac.SubNetmask[0] = 255;
            manufac.SubNetmask[1] = 255;
            manufac.SubNetmask[2] = 255;
            manufac.SubNetmask[3] = 0;

            manufac.Gateway[0] = ipByte[0];
            manufac.Gateway[1] = ipByte[1];
            manufac.Gateway[2] = ipByte[2];
            manufac.Gateway[3] = 1;

            manufac.DNS[0] = 8;
            manufac.DNS[1] = 8;
            manufac.DNS[2] = 8;
            manufac.DNS[3] = 8;

            _mxzComm.WriteData(manufac);
        }

        private void SendStart(CurrentRange range, List<MZItem> freqs)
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
            var filePath = string.Format("{0}Calibration_[{1}]_{2}.csv", targForderPath, _mxzComm.HostName.Replace('.', '_'), DateTime.Now.ToString("yyyyMMddHHmmss"));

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

            var range = Util.GetRange(_calibResult.Range);
            file.WriteLine("Test R(Ohm),Test Range(A),Input L(H),Mode,");
            file.WriteLine("{0},{1},{2},", _calibResult.TestResist, range, _calibResult.InputInduct, Util.GetEnumDescription(_calibResult.Mode));
            file.WriteLine();

            file.WriteLine("Avg Vac,Gain Vac,Avg Iac,Gain Iac,N1,N2,N3,D1,D2,D3,");

            file.Write("{0},{1},{2},{3},", _calibResult.AvgVac, _calibResult.GainVac, _calibResult.AvgIac, _calibResult.GainIac);
            if (_calibResult.Factor1 != null)
            {
                file.WriteLine("{0},{1},{2},{3},{4},{5}", _calibResult.Factor1.N1, _calibResult.Factor1.N2, _calibResult.Factor1.N3,
                    _calibResult.Factor1.D1, _calibResult.Factor1.D2, _calibResult.Factor1.D3);
            }
            else
            {
                file.WriteLine(",,,,,,");
            }

            file.WriteLine();
            file.WriteLine("Initial Result,,,,,,,,,Filt Raws,,,,Gain Applied,,,,,,,,,Reference,,,,Calibration Result,");
            file.WriteLine("Frequency(Hz),Zreal,Zimag,Magnitude,Phase,Phase(Dgree),Vac p-p(mV),Iac p-p(mA),,Freq(Hz),Vac(mV),Iac(mA),," +
                "Frequency(Hz),Zreal,Zimag,Magnitude,Phase,Phase(Dgree),Vac p-p(mV),Iac p-p(mA),," +
                "Frequency(Hz),Zreal,Zimag,," +
                "Frequency(Hz),Zreal,Zimag,Magnitude,Phase,Phase(Dgree),Vac p-p(mV),Iac p-p(mA),");

            // 가장 긴 결과 찾기
            var cnt = 0;
            if(res.MeasureResult != null)
                cnt = res.MeasureResult.StTestResult.StepCount > cnt ? res.MeasureResult.StTestResult.StepCount : cnt;
            if(res.FiltMeasureResult != null)
                cnt = res.FiltMeasureResult.Count > cnt ? res.FiltMeasureResult.Count : cnt;
            if(res.ApplyGainResult != null)
                cnt = res.ApplyGainResult.StTestResult.StepCount > cnt ? res.ApplyGainResult.StTestResult.StepCount : cnt;

            for (int i = 0; i < cnt; i++)
            {
                if (res.MeasureResult != null && i < res.MeasureResult.StTestResult.StepCount)
                {
                    var stepRes = res.MeasureResult.StTestResult.StepResult[i];
                    var zPhase = ConvertDegreeToRadian(stepRes.ZPhaseDegree);
                    file.Write("{0:F4},{1},{2},{3:F8},{4:F4},{5:F4},{6:F4},{7:F4},",
                        stepRes.Frequency.Frequency,
                        stepRes.ZReal,
                        stepRes.ZImaginary,
                        stepRes.ZMagnitude,
                        zPhase,
                        stepRes.ZPhaseDegree,
                        (stepRes.VACPlusPeak - stepRes.VACMinusPeak) * 1000,
                        (stepRes.IACPlusPeak - stepRes.IACMinusPeak) * 1000
                        );
                }
                else
                {
                    file.Write(",,,,,,,,,");
                }

                if (res.FiltMeasureResult != null && i < res.FiltMeasureResult.Count)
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

                if (res.ApplyGainResult != null && i < res.ApplyGainResult.StTestResult.StepCount)
                {
                    var agRes = res.ApplyGainResult.StTestResult.StepResult[i];
                    file.Write(",{0:F4},{1},{2},{3:F8},{4:F4},{5:F4},{6:F4},{7:F4},",
                        agRes.Frequency.Frequency,
                        agRes.ZReal,
                        agRes.ZImaginary,
                        agRes.ZMagnitude,
                        ConvertDegreeToRadian(agRes.ZPhaseDegree),
                        agRes.ZPhaseDegree,
                        (agRes.VACPlusPeak - agRes.VACMinusPeak) * 1000,
                        (agRes.IACPlusPeak - agRes.IACMinusPeak) * 1000
                    );
                }
                else
                {
                    file.Write(",,,,,,,,,");
                }

                if (res.Reference != null && i < res.Reference.Count)
                {
                    var chkRes = res.Reference[i];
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

                file.Write(",,,,,,,,,");
                file.WriteLine();
            }

            file.Flush();
            file.Close();
            file.Dispose();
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

        private void WriteEISFactor(CurrentRange range, int fIdx, CalibCoefficient factor)
        {
            var idx = (int)(range - 1) * 3 + fIdx;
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
                _loadedReference = Util.Parse3LineData(fileName);
                if (_loadedReference == null)
                {
                    MessageBox.Show(@"파일에 문제가있어 불러오지 못했습니다.");
                    return;
                }

                LbIsRefOpened.Content = "Opened";
            }
        }

        private void BtnChangeIP_Click(object sender, RoutedEventArgs e)
        {
            var ip = new byte[4];
            if (!Util.IpAddrToByteArray(TbInputIP.Text, out ip))
            {
                MessageBox.Show(@"올바른 IP Address를 입력해야합니다.");
                return;
            }
            ApplyIP(TbInputIP.Text);
        }

        private void BtnApplyL_Click(object sender, RoutedEventArgs e)
        {
            double induct;
            if (!double.TryParse(TbApplyL.Text, out induct))
            {
                MessageBox.Show(@"올바른 L값을 입력하세요. (Test L > 0)");
                return;
            }
            ApplyL(induct);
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
    }
}
