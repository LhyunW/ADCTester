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

using Mintech.Device;
using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

using Mintech.EIS;

using MZ21_ADCTester.Common;
using MZ21_ADCTester.Panel;

using Complex = System.Numerics.Complex;
using System.Runtime.InteropServices;
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageCalibration.xaml에 대한 상호 작용 논리
    /// </summary>
    /// 
    public partial class PageKiwoomCalibration : UserControl
    {
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        //MxZCom _mxzComm;
        DispatcherTimer _calibTimer;

        #region Cabilb Condition

        class CalibCondition
        {
            public CurrentRange Range;
            public double Resistance;
            public double Inductance;
            public List<MZItem> Reference;

            public CalibCondition(CurrentRange range, double resist, double induct, List<MZItem> reference)
            {
                Range = range;
                Resistance = resist;
                Inductance = induct;
                Reference = reference;
            }
        }

        int _currRangeIdx = 0;
        List<CalibCondition> _conditions;

        List<float> _measureFreq = new List<float> // REF 3000
        {
            1000f, 681.292f, 464.159f, 316.228f, 215.443f, 146.78f,
            100f, 68.1292f, 46.4159f, 31.6228f, 21.5443f, 14.678f,
            10f, 6.81292f, 4.64159f, 3.16228f, 2.15443f, 1.4678f, 1f
        };

        List<float> _checkFreq = new List<float> // REF 3000
        {
            //4000f, 3162.28f, 2154.43f, 1467.8f,
            1000f, 681.292f, 464.159f, 316.228f, 215.443f, 146.78f,
            100f, 68.1292f, 46.4159f, 31.6228f, 21.5443f, 14.678f,
            10f, 6.81292f, 4.64159f, 3.16228f, 2.15443f, 1.4678f,
            1f, 0.681292f, 0.464159f, 0.316228f, 0.215443f, 0.14678f, 0.1f
        };

        //List<float> _measureFreq = new List<float> // REF 3000
        //{
        //    4000f, 3200f, 2500f, 2000f, 1600f,1300f,
        //    1000f, 790f, 630f, 500f, 400f, 320f, 250f, 200f, 160f, 130f,
        //    100f, 79f, 63f, 50f, 40f, 32f, 25f, 20f, 16f, 13f,
        //    10f, 7.9f, 6.3f, 5f, 4f, 3.2f, 2.5f, 2f, 1.6f, 1.3f, 1f
        //};
        //List<float> _checkFreq = new List<float> // REF3000
        //{
        //    4000f, 3200f, 2500f, 2000f, 1600f,1300f,
        //    1000f, 790f, 630f, 500f, 400f, 320f, 250f, 200f, 160f, 130f,
        //    100f, 79f, 63f, 50f, 40f, 32f, 25f, 20f, 16f, 13f,
        //    10f, 7.9f, 6.3f, 5f, 4f, 3.2f, 2.5f, 2f, 1.6f, 1.3f,
        //    1f, 0.79f, 0.63f, 0.5f, 0.4f, 0.32f, 0.25f, 0.2f, 0.16f, 0.13f, 0.1f
        //};

        double _resist;
        double _induct;
        CurrentRange _currRange = CurrentRange.I4A;
        List<MZItem> _reference;

        CalibMode _calibMode = CalibMode.GainOnlyLApply;
        CalibState _calibState = CalibState.None;

        double _calibGainFreqMax;
        double _calibGainFreqMin;
        double _calibPhaseThreashold;
        double _calibResultThreashold;
        double _startDelay = 18;
        #endregion Cabilb Condition

        List<CalibResult> _calibResults;
        CalibResult _calibResult;
        st_calib_ac_adc_data _calibGain;
        st_calib_eis_data _calibEis;

        Button[] BtnRange = new Button[6];
        CheckBox[] CbRange = new CheckBox[6];

        
        public PageKiwoomCalibration()
        {
            InitializeComponent();
            //BindEnumToComboBox(CbLRange, typeof(CurrentRange));
            //CbLRange.SelectedIndex = 0;

            Init();
        }

        private void Init()
        {
            LoadSetting();
            //ResetUICalib();
            SetCalibRes2();
            CalibrationGetValue();

            _calibTimer = new DispatcherTimer();                    //객체생성
            _calibTimer.Interval = TimeSpan.FromMilliseconds(500);  //시간간격 설정
            _calibTimer.Tick += new EventHandler(CalibTimerTick);   //이벤트 추가
            _calibTimer.Start();

            BtnRange[0] = BtnRange4A;
            BtnRange[1] = BtnRange2A;
            BtnRange[2] = BtnRange04A;
            BtnRange[3] = BtnRange02A;
            BtnRange[4] = BtnRange004A;
            BtnRange[5] = BtnRange002A;

            CbRange[0] = ChkbRange4A;
            CbRange[1] = ChkbRange2A;
            CbRange[2] = ChkbRange400mA;
            CbRange[3] = ChkbRange200mA;
            CbRange[4] = ChkbRange40mA;
            CbRange[5] = ChkbRange20mA;

            if(KiwoomCommon.SelectModelIndex == 0)
            {
                LbCalRes4A.Content = "4A";
                LbCalRes2A.Content = "2A";
                LbCalRes04A.Content = "0.4A";
                LbCalRes02A.Content = "0.2A";
            }
            else 
            {
                LbCalRes4A.Content = "0.4A";
                LbCalRes2A.Content = "0.2A";
                LbCalRes04A.Content = "0.04A";
                LbCalRes02A.Content = "0.02A";
            }
        }

        public void ResetUICalib()
        {
            SetCalibRes(CurrentRange.I4A, Visibility.Collapsed);
            SetCalibRes(CurrentRange.I2A, Visibility.Collapsed);
            SetCalibRes(CurrentRange.I400mA, Visibility.Collapsed);
            SetCalibRes(CurrentRange.I200mA, Visibility.Collapsed);

            //PnNyquistPlot.Clear();
            //PnNyquistPlotFitted.Clear();
        }

        public void SetCalibRes(CurrentRange range, Visibility visibility, bool isPass = true)
        {
            Border border = range == CurrentRange.I4A ? BdCalibRes4A
                : range == CurrentRange.I2A ? BdCalibRes2A
                : range == CurrentRange.I400mA ? BdCalibRes400mA : BdCalibRes200mA;

            Label lbPass = range == CurrentRange.I4A ? LbCalibResPass4A
                : range == CurrentRange.I2A ? LbCalibResPass2A
                : range == CurrentRange.I400mA ? LbCalibResPass400mA : LbCalibResPass200mA;

            Label lbFail = range == CurrentRange.I4A ? LbCalibResFail4A
                : range == CurrentRange.I2A ? LbCalibResFail2A
                : range == CurrentRange.I400mA ? LbCalibResFail400mA : LbCalibResFail200mA;

            //border.Visibility = visibility;
            lbPass.Visibility = isPass ? Visibility.Visible : Visibility.Collapsed;
            lbFail.Visibility = isPass ? Visibility.Collapsed : Visibility.Visible;



        }

        public void SetCalibRes2()
        {
            LbCalibResPass4A.Visibility = Visibility.Collapsed;
            LbCalibResFail4A.Visibility = Visibility.Collapsed;

            LbCalibResPass2A.Visibility = Visibility.Collapsed;
            LbCalibResFail2A.Visibility = Visibility.Collapsed;

            LbCalibResPass400mA.Visibility = Visibility.Collapsed;
            LbCalibResFail400mA.Visibility = Visibility.Collapsed;

            LbCalibResPass200mA.Visibility = Visibility.Collapsed;
            LbCalibResFail200mA.Visibility = Visibility.Collapsed;
        }

        private void LoadSetting()
        {
            var setting = Properties.Calibration2.Default;

            TbPhaseThreashold.Text = "" + setting.GainCalcPhaseThreshold;

            TbGainFreqMax.Text = "" + setting.GainCalcFreqMax;
            TbGainFreqMin.Text = "" + setting.GainCalcFreqMin;
            TbResultThreashold.Text = "" + setting.ResultThreshold;

            TbRefResist4A.Text = "" + setting.TestResist4A;
            TbInputL4A.Text = "" + setting.InputInduct4A;
            TbRefResist2A.Text = "" + setting.TestResist2A;
            TbInputL2A.Text = "" + setting.InputInduct2A;
            TbRefResist400mA.Text = "" + setting.TestResist400mA;
            TbInputL400mA.Text = "" + setting.InputInduct400mA;
            TbRefResist200mA.Text = "" + setting.TestResist200mA;
            TbInputL200mA.Text = "" + setting.InputInduct200mA;
        }

        private void SaveSetting()
        {
            var setting = Properties.Calibration2.Default;

            setting.GainCalcPhaseThreshold = _calibPhaseThreashold;

            setting.GainCalcFreqMax = _calibGainFreqMax;
            setting.GainCalcFreqMin = _calibGainFreqMin;
            setting.ResultThreshold = _calibResultThreashold;


            setting.TestResist4A = double.Parse(TbRefResist4A.Text);

            setting.InputInduct4A = double.Parse(TbInputL4A.Text);
            setting.TestResist2A = double.Parse(TbRefResist2A.Text);
            setting.InputInduct2A = double.Parse(TbInputL2A.Text);
            setting.TestResist400mA = double.Parse(TbRefResist400mA.Text);
            setting.InputInduct400mA = double.Parse(TbInputL400mA.Text);
            setting.TestResist200mA = double.Parse(TbRefResist200mA.Text);
            setting.InputInduct200mA = double.Parse(TbInputL200mA.Text);
            setting.Save();
        }

        private void ResetFactors(CurrentRange range, bool isEISOnly)
        {
            _calibGain = new st_calib_ac_adc_data(0);
            _calibEis = new st_calib_eis_data(0);

            KiwoomCommon.MxzComm.ReadData(ref _calibGain);
            KiwoomCommon.MxzComm.ReadData(ref _calibEis);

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
                KiwoomCommon.MxzComm.WriteData(_calibGain);
            }
            KiwoomCommon.MxzComm.WriteData(_calibEis);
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

       
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            //KiwoomCommon.MxzComm?.Disconnect();
            _calibState = CalibState.Stopping;
            _calibTimer?.Stop();
        }

        private void BtnStartCalibration_Click(object sender, RoutedEventArgs e)
        {
            if (BtnStartCalibration.Content.Equals("STOP"))
            {
                _calibState = CalibState.Stopping;
                return;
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

            if (RbDecade10.IsChecked != true && RbDecade6.IsChecked != true)
            {
                MessageBox.Show(@"Decade를 선택해주세요.");
            }

            if (ChkbRange4A.IsChecked != true && ChkbRange2A.IsChecked != true
                && ChkbRange400mA.IsChecked != true && ChkbRange200mA.IsChecked != true)
            {
                MessageBox.Show(@"적어도 한개의 Range를 선택해야합니다.");
                return;
            }

            //if(RbDecade10.IsChecked == true)
            //{
            //    _measureFreq = _measureFreqDec10;
            //}
            //else
            //{
            //    _measureFreq = _measureFreqDec6;
            //}

            _conditions = new List<CalibCondition>();
            for (int i = 0; i < 4; i++) // 체크박스 확인 후 교정 조건 추가
            {
                if ((i == 0 && ChkbRange4A.IsChecked == true)
                 || (i == 1 && ChkbRange2A.IsChecked == true)
                 || (i == 2 && ChkbRange400mA.IsChecked == true)
                 || (i == 3 && ChkbRange200mA.IsChecked == true))
                {
                    var cond = GetCond(i == 0 ? CurrentRange.I4A
                                     : i == 1 ? CurrentRange.I2A
                                     : i == 2 ? CurrentRange.I400mA
                                              : CurrentRange.I200mA);
                    if (cond == null)
                        return;
                    _conditions.Add(cond);
                }
            }

            SaveSetting();

            _currRangeIdx = 0;
            _currRange = _conditions[0].Range;
            _reference = _conditions[0].Reference;
            _resist = _conditions[0].Resistance;
            _induct = _conditions[0].Inductance;

            _calibMode = CalibMode.GainOnlyLApply;
            _currRepeatIdx = -1;
            _calibResults = new List<CalibResult>();

            switch (_calibMode)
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
            CurrStage = 1;
            bStageUp = false;
            //ResetUICalib();
            SetCalibRes2();

        }

        private CalibCondition GetCond(CurrentRange range)
        {

            TextBox tbRefResist = null, tbInputL = null;
            double resist, induct;

            switch (range)
            {
                case CurrentRange.I4A:
                    tbRefResist = TbRefResist4A;
                    tbInputL = TbInputL4A;
                    break;
                case CurrentRange.I2A:
                    tbRefResist = TbRefResist2A;
                    tbInputL = TbInputL2A;
                    break;
                case CurrentRange.I400mA:
                    tbRefResist = TbRefResist400mA;
                    tbInputL = TbInputL400mA;
                    break;
                case CurrentRange.I200mA:
                    tbRefResist = TbRefResist200mA;
                    tbInputL = TbInputL200mA;
                    break;
            }

            //mΩ -> Ω 단위 변경 계산 - lhw
            if (!double.TryParse(tbRefResist.Text, out resist) || (resist /= 1000) <= 0.0)
            {
                MessageBox.Show(string.Format("올바른 {0} Test R값을 입력하세요. (Test R > 0)", Util.GetEnumDescription(range)));
                return null;
            }

            if (!double.TryParse(tbInputL.Text, out induct) || induct <= 0.0)
            {
                MessageBox.Show(string.Format("올바른 {0} Test L값을 입력하세요. (Test L > 0)", Util.GetEnumDescription(range)));
                return null;
            }

            var reference = new List<MZItem>();
            for (int i = 0; i < _checkFreq.Count; i++)
            {

                reference.Add(new MZItem(_checkFreq[i], resist, 0));
            }

            return new CalibCondition(range, resist, induct, reference);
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
                        //LvGainFilt.ItemsSource = filtResult;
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
                        //LvReference.ItemsSource = reference;
                    }

                    if (_calibMode == CalibMode.EISOnly)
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
                            //LvGainApplied.ItemsSource = gainAppliedDatas;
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
                            //LvFactorApplied.ItemsSource = checkResult;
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
                            var phase = Util.GetRadian(stepRes.ZPhaseDegree);
                            var error = phase > _calibPhaseThreashold || phase < -_calibPhaseThreashold ? "Fault" : "";
                            initDatas.Add(new DisplayZItem(i + 1, stepRes.Frequency.Frequency, stepRes.ZReal, stepRes.ZImaginary, 0, error));
                        }
                        zDatasList.Add(initDatas);
                        //LvInitialData.ItemsSource = initDatas;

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
                            //LvGainApplied.ItemsSource = gainAppliedDatas;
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
                            //LvFactorApplied.ItemsSource = checkResult;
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
                        //PnNyquistPlot.CurrSeriesIndex = 0;
                        //PnNyquistPlot.CurrPointIndex = zDatasList[0].Count - 1;
                        //PnNyquistPlot.SetValues(Util.Convert(zDatasList));
                    }

                    if (zDatasListFitted.Count > 0)
                    {
                        if (zDatasListFitted.Count > 1 && zDatasListFitted.Count > 0)
                        {
                            //PnNyquistPlotFitted.CurrSeriesIndex = zDatasListFitted.Count - 1;
                            //PnNyquistPlotFitted.CurrPointIndex = zDatasListFitted.Last().Count - 1;
                        }
                        else
                        {
                            //PnNyquistPlotFitted.CurrSeriesIndex = -1;
                        }

                        //PnNyquistPlotFitted.SetValues(Util.Convert(zDatasListFitted));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
        }

        int _repeat = 1;
        int _currRepeatIdx = -1;
        private void CalibTimerTick(object sender, EventArgs e)
        {
            try
            {
                //TbCalibStat.Text = Util.GetEnumDescription(_calibState);
                //TbRange.Text = Util.GetEnumDescription(_currRange);
                RefreshNyquist();

                switch (_calibState)
                {
                    case CalibState.Start:
                        _calibResult = new CalibResult();
                        _calibResults.Add(_calibResult);
                        _calibResult.Reference = _reference;

                        _calibResult.PhaseThreshold = _calibPhaseThreashold;
                        _calibResult.ResultThreshold = _calibResultThreashold;
                        _calibResult.Repeat = _repeat;

                        _calibResult.TestResist = _resist;
                        _calibResult.InputInduct = _induct;
                        _calibResult.Range = _currRange;
                        _calibResult.Mode = _calibMode;

                        //PnNyquistPlot.Clear();
                        //PnNyquistPlotFitted.Clear();
                        //ResetListview();
                        _currRepeatIdx++;
                        ResetFactors(_currRange, false);
                        SendStart(_currRange, _measureFreq);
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
                        if (_calibMode == CalibMode.GainOnlyLApply)
                        {
                            ApplyL(_currRange, _induct);
                        }
                        _calibState = CalibState.StartGainApplied;
                        break;
                    case CalibState.StartGainApplied:
                        ResetFactors(_currRange, true);
                        SendStart(_currRange, _checkFreq);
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
                                //WriteCalibData(_calibResult);
                                _calibState = CalibState.Checking;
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

                        if (_conditions.Count > _currRangeIdx + 1)
                        {
                            _currRangeIdx++;
                            _currRange = _conditions[_currRangeIdx].Range;
                            _reference = _conditions[_currRangeIdx].Reference;
                            _resist = _conditions[_currRangeIdx].Resistance;
                            _induct = _conditions[_currRangeIdx].Inductance;

                            _calibState = CalibState.Start;

                            SetCalibRes(_calibResult.Range, Visibility.Visible, _calibResult.IsPass);
                            break;
                        }
                        else
                        {
                            _calibState = CalibState.Finishing;
                        }
                        //if (_repeat > _currRepeatIdx)
                        //{
                        //    _currRepeatIdx++;
                        //    _calibState = CalibState.Start;
                        //}
                        break;
                    case CalibState.Finishing:

                        SetCalibRes(_calibResult.Range, Visibility.Visible, _calibResult.IsPass);

                        //BtnStartCalibration.Content = "START";
                        _calibState = CalibState.None;

                        GbRange.IsEnabled = true;
                        BtnStartCalibration.IsEnabled = false;

                        if (_calibResult.IsPass) Console.Beep(300, 5000);
                        else
                        {
                            Console.Beep(1000, 500);
                            Thread.Sleep(200);
                            Console.Beep(1000, 500);
                            Thread.Sleep(200);
                            Console.Beep(1000, 500);
                        }

                        break;
                    case CalibState.Stopping:
                        
                        if(_calibResult != null) SetCalibRes(_calibResult.Range, Visibility.Collapsed);
                        //BtnStartCalibration.Content = "START";
                        _calibState = CalibState.None;

                        GbRange.IsEnabled = true;
                        BtnStartCalibration.IsEnabled = false;

                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
            }
        }

        bool _isTesting;
        int _lastFinStepIdx;
        TestResult _testResult;
        int CurrStage;
        bool bStageUp;
        private void DoMeasure()
        {
            var status = new st_acia_status(0);
            KiwoomCommon.MxzComm.ReadData(ref status);
            var tStat = status.TestStatus;
            int CurrValue;

            //LbTestStepNum.Content = (status.TestLastFinStepIdx + 1) + "/" + status.TestStepCnt;
            //TbTestType.Text = Util.GetEnumDescription((TestType)tStat.Type);
            //TbTestStat.Text = Util.GetEnumDescription((State)tStat.Test);
            //TbTestStep.Text = Util.GetEnumDescription((TestState)tStat.Step);

            if (_isTesting)
            {
                progressBar.Maximum = status.TestStepCnt;
                progressBar.Minimum = 0;

                if (status.TestLastFinStepIdx < 0) CurrValue = 0;
                else CurrValue = status.TestLastFinStepIdx+1;

                progressBar.Value = CurrValue;

                Console.WriteLine("{0}/{1}", progressBar.Maximum, status.TestLastFinStepIdx);

                if (progressBar.Maximum == status.TestLastFinStepIdx+1 && !bStageUp)
                {
                    CurrStage++;
                    bStageUp = true;
                }

                LbProgress.Content = string.Format("2 to {0} 진행률: {1}%", CurrStage, (int)Math.Round((double)CurrValue / status.TestStepCnt * 100));

                Debug.WriteLine("{0}/{1} LastFinIdx:{2}", status.TestLastFinStepIdx, status.TestStepCnt, _lastFinStepIdx);
                if (status.TestLastFinStepIdx > _lastFinStepIdx)
                {
                    var testRes = new st_eis_test_procedure_result(0);
                    KiwoomCommon.MxzComm.ReadData(ref testRes);

                    _testResult.StTestResult = testRes;

                    for (int i = _lastFinStepIdx + 1; i <= status.TestLastFinStepIdx; i++)
                    {
                        Debug.WriteLine("_lastFinStepIdx:{0}, status.TestLastFinStepIdx: {1}, i:{2}", _lastFinStepIdx, status.TestLastFinStepIdx, i);
                        Thread.Sleep(100);
                        st_adc_raw_data adc_raw_data = new st_adc_raw_data(0);
                        if (KiwoomCommon.MxzComm.ReadData(ref adc_raw_data, 2 + i))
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
                var zPhase = Util.GetRadian(stepResult.ZPhaseDegree);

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
            KiwoomCommon.MxzComm.WriteData(_calibGain);
        }

        private void ApplyL(CurrentRange range, double induct)
        {
            var idx = (int)(range - 1) * 3;
            _calibEis.EisFactors[idx + 0].ZImaginaryCoeff = (float)induct;
            _calibEis.EisFactors[idx + 1].ZImaginaryCoeff = (float)induct;
            _calibEis.EisFactors[idx + 2].ZImaginaryCoeff = (float)induct;
            KiwoomCommon.MxzComm.WriteData(_calibEis);
        }

        private void ApplyIP(string ip)
        {
            var manufac = new st_manufacturing_info(0);
            KiwoomCommon.MxzComm.ReadData(ref manufac);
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

            KiwoomCommon.MxzComm.WriteData(manufac);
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

            KiwoomCommon.MxzComm.WriteData(cond);
        }

        private void WriteCalibData(CalibResult res)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}Calibration_[{1}]_[{2}]_{3}.csv", targForderPath, KiwoomCommon.MxzComm.HostName.Replace('.', '_'),
                Util.GetEnumDescription(res.Range), DateTime.Now.ToString("yyyyMMddHHmmss"));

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
            if (res.MeasureResult != null)
                cnt = res.MeasureResult.StTestResult.StepCount > cnt ? res.MeasureResult.StTestResult.StepCount : cnt;
            if (res.FiltMeasureResult != null)
                cnt = res.FiltMeasureResult.Count > cnt ? res.FiltMeasureResult.Count : cnt;
            if (res.ApplyGainResult != null)
                cnt = res.ApplyGainResult.StTestResult.StepCount > cnt ? res.ApplyGainResult.StTestResult.StepCount : cnt;

            for (int i = 0; i < cnt; i++)
            {
                if (res.MeasureResult != null && i < res.MeasureResult.StTestResult.StepCount)
                {
                    var stepRes = res.MeasureResult.StTestResult.StepResult[i];
                    var zPhase = Util.GetRadian(stepRes.ZPhaseDegree);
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
                    file.Write(",,,,,,,,");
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
                        Util.GetRadian(agRes.ZPhaseDegree),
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
            KiwoomCommon.MxzComm.WriteData(_calibEis);
        }


        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            DateTime now = DateTime.Now;

            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog()
            {
                Title = "파일 저장",
                Filter = "텍스트 파일 (*.ini)|*.ini|모든 파일 (*.*)|*.*",
                FileName = string.Format("{0}{1:d2}{2:d2}_{3:d2}{4:d2}{5:d2}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second)
            };

            dlg.ShowDialog();

            //저장하기
            WritePrivateProfileString("4A", "Check", ChkbRange4A.IsChecked.ToString(), dlg.FileName);
            WritePrivateProfileString("4A", "TestR", TbRefResist4A.Text, dlg.FileName);
            WritePrivateProfileString("4A", "INputL", TbInputL4A.Text, dlg.FileName);

            WritePrivateProfileString("2A", "Check", ChkbRange2A.IsChecked.ToString(), dlg.FileName);
            WritePrivateProfileString("2A", "TestR", TbRefResist2A.Text, dlg.FileName);
            WritePrivateProfileString("2A", "INputL", TbInputL2A.Text, dlg.FileName);

            WritePrivateProfileString("400mA", "Check", ChkbRange400mA.IsChecked.ToString(), dlg.FileName);
            WritePrivateProfileString("400mA", "TestR", TbRefResist400mA.Text, dlg.FileName);
            WritePrivateProfileString("400mA", "INputL", TbInputL400mA.Text, dlg.FileName);

            WritePrivateProfileString("200mA", "Check", ChkbRange200mA.IsChecked.ToString(), dlg.FileName);
            WritePrivateProfileString("200mA", "TestR", TbRefResist200mA.Text, dlg.FileName);
            WritePrivateProfileString("200mA", "INputL", TbInputL200mA.Text, dlg.FileName);
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog()
            {
                Filter = "텍스트 파일 (*.ini)|*.ini|모든 파일 (*.*)|*.*"
            };

            dlg.ShowDialog();

            ChkbRange4A.IsChecked = Convert.ToBoolean(GetValue(dlg.FileName, "4A", "Check", "True"));
            TbRefResist4A.Text = GetValue(dlg.FileName, "4A", "TestR", "0");
            TbInputL4A.Text = GetValue(dlg.FileName, "4A", "INputL", "0");

            ChkbRange2A.IsChecked = Convert.ToBoolean(GetValue(dlg.FileName, "2A", "Check", "True"));
            TbRefResist2A.Text = GetValue(dlg.FileName, "2A", "TestR", "0");
            TbInputL2A.Text = GetValue(dlg.FileName, "2A", "INputL", "0");

            ChkbRange400mA.IsChecked = Convert.ToBoolean(GetValue(dlg.FileName, "400mA", "Check", "True"));
            TbRefResist400mA.Text = GetValue(dlg.FileName, "400mA", "TestR", "0");
            TbInputL400mA.Text = GetValue(dlg.FileName, "400mA", "INputL", "0");

            ChkbRange200mA.IsChecked = Convert.ToBoolean(GetValue(dlg.FileName, "200mA", "Check", "True"));
            TbRefResist200mA.Text = GetValue(dlg.FileName, "200mA", "TestR", "0");
            TbInputL200mA.Text = GetValue(dlg.FileName, "200mA", "INputL", "0");
        }

        private void CalibrationGetValue()
        {
            string CalibrationValPath = string.Empty;

            if (KiwoomCommon.SelectModelName.Equals("MFZ"))
            {
                BtnRange4A.Visibility  = Visibility.Visible;
                BtnRange2A.Visibility  = Visibility.Visible;
                BtnRange04A.Visibility = Visibility.Visible;
                BtnRange02A.Visibility = Visibility.Visible;

                Grid.SetColumn(BtnRange4A, 0);

                CalibrationValPath = AppDomain.CurrentDomain.BaseDirectory + "MFZ_Calibration.txt";
                ChkbRange4A.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "4A", "Check", "True"));
                TbRefResist4A.Text = GetValue(CalibrationValPath, "4A", "TestR", "0");
                TbInputL4A.Text = GetValue(CalibrationValPath, "4A", "INputL", "0");

                Grid.SetColumn(BtnRange2A, 1);
                BtnRange2A.Margin = new Thickness(10, 0, 0, 0);

                ChkbRange2A.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "2A", "Check", "False"));
                TbRefResist2A.Text = GetValue(CalibrationValPath, "2A", "TestR", "0");
                TbInputL2A.Text = GetValue(CalibrationValPath, "2A", "INputL", "0");

                Grid.SetColumn(BtnRange04A, 2);
                BtnRange04A.Margin =   new Thickness(10, 0, 0, 0);

                ChkbRange400mA.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "400mA", "Check", "False"));
                TbRefResist400mA.Text = GetValue(CalibrationValPath, "400mA", "TestR", "0");
                TbInputL400mA.Text = GetValue(CalibrationValPath, "400mA", "INputL", "0");

                Grid.SetColumn(BtnRange02A, 3);
                BtnRange02A.Margin = new Thickness(10, 0, 0, 0);

                ChkbRange200mA.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "200mA", "Check", "False"));
                TbRefResist200mA.Text = GetValue(CalibrationValPath, "200mA", "TestR", "0");
                TbInputL200mA.Text = GetValue(CalibrationValPath, "200mA", "INputL", "0");
            }
                

            else if (KiwoomCommon.SelectModelName.Equals("MCZ"))
            {
                BtnRange04A.Visibility  = Visibility.Visible;
                BtnRange02A.Visibility  = Visibility.Visible;
                BtnRange004A.Visibility = Visibility.Visible;
                BtnRange002A.Visibility = Visibility.Visible;

                CalibrationValPath = AppDomain.CurrentDomain.BaseDirectory + "MCZ_Calibration.txt";

                Grid.SetColumn(BtnRange04A, 0);

                ChkbRange400mA.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "400mA", "Check", "True"));
                TbRefResist400mA.Text = GetValue(CalibrationValPath, "400mA", "TestR", "0");
                TbInputL400mA.Text = GetValue(CalibrationValPath, "400mA", "INputL", "0");

                Grid.SetColumn(BtnRange02A, 1);
                BtnRange02A.Margin = new Thickness(10, 0, 0, 0);

                ChkbRange200mA.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "200mA", "Check", "False"));
                TbRefResist200mA.Text = GetValue(CalibrationValPath, "200mA", "TestR", "0");
                TbInputL200mA.Text = GetValue(CalibrationValPath, "200mA", "INputL", "0");

                Grid.SetColumn(BtnRange004A, 2);
                BtnRange004A.Margin = new Thickness(10, 0, 0, 0);

                ChkbRange40mA.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "40mA", "Check", "False"));
                TbRefResist40mA.Text = GetValue(CalibrationValPath, "40mA", "TestR", "0");
                TbInputL40mA.Text = GetValue(CalibrationValPath, "40mA", "INputL", "0");

                Grid.SetColumn(BtnRange002A, 3);
                BtnRange002A.Margin = new Thickness(10, 0, 0, 0);

                ChkbRange20mA.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "20mA", "Check", "False"));
                TbRefResist20mA.Text = GetValue(CalibrationValPath, "20mA", "TestR", "0");
                TbInputL20mA.Text = GetValue(CalibrationValPath, "20mA", "INputL", "0");
            }

            else if (KiwoomCommon.SelectModelName.Equals("MUZ"))
            {
                BtnRange04A.Visibility = Visibility.Visible;
                BtnRange02A.Visibility = Visibility.Visible;

                CalibrationValPath = AppDomain.CurrentDomain.BaseDirectory + "MUZ_Calibration.txt";

                Grid.SetColumn(BtnRange04A, 1);

                ChkbRange40mA.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "400mA", "Check", "True"));
                TbRefResist40mA.Text = GetValue(CalibrationValPath, "400mA", "TestR", "0");
                TbInputL40mA.Text = GetValue(CalibrationValPath, "400mA", "INputL", "0");

                Grid.SetColumn(BtnRange02A, 2);
                BtnRange02A.Margin = new Thickness(10, 0, 0, 0);

                ChkbRange20mA.IsChecked = Convert.ToBoolean(GetValue(CalibrationValPath, "200mA", "Check", "False"));
                TbRefResist20mA.Text = GetValue(CalibrationValPath, "200mA", "TestR", "0");
                TbInputL20mA.Text = GetValue(CalibrationValPath, "200mA", "INputL", "0");
            }

        }

        public static string GetValue(string path, string Section, string Key, string Default)
        {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(Section, Key, Default, temp, 255, path);
            if (temp != null && temp.Length > 0) return temp.ToString();
            else return Default;
        }

        private void BtnSettingRange_Click(object sender, RoutedEventArgs e)
        {
            _conditions = new List<CalibCondition>();

            if (_calibState != CalibState.None)
            {
                return;
            }
            if (KiwoomCommon.MxzComm == null || !KiwoomCommon.MxzComm.IsConnected)
            {
                return;
            }

            Button Btn = sender as Button;

            for (int i = 0; i < BtnRange.Length; i++)
            {
                if (BtnRange[i].Name == Btn.Name) BtnRange[i].Background = Brushes.LightGray;
                else BtnRange[i].Background = Brushes.Transparent;

                if (Btn.Content.Equals(CbRange[i].Content)) CbRange[i].IsChecked = true;
                else CbRange[i].IsChecked = false;
            }

            //장비별 Range Setting
            if (KiwoomCommon.SelectModelIndex == 0)
            {
                var rangeNum = (byte)(Btn.Name == "BtnRange4A" ? 1
                                    : Btn.Name == "BtnRange2A" ? 2
                                    : Btn.Name == "BtnRange04A" ? 3 : 4);

                var rangeCond = new st_range_cond(0);
                rangeCond.Range = rangeNum;
                KiwoomCommon.MxzComm.WriteData(rangeCond);

                for (int i = 0; i < 4; i++) 
                {
                    if ((i == 0 && ChkbRange4A.IsChecked == true)
                     || (i == 1 && ChkbRange2A.IsChecked == true)
                     || (i == 2 && ChkbRange400mA.IsChecked == true)
                     || (i == 3 && ChkbRange200mA.IsChecked == true))
                    {
                        var cond = GetCond(i == 0 ? CurrentRange.I4A
                                         : i == 1 ? CurrentRange.I2A
                                         : i == 2 ? CurrentRange.I400mA
                                                  : CurrentRange.I200mA);
                        if (cond == null)
                            return;
                        _conditions.Add(cond);
                    }
                }
            }

            else if (KiwoomCommon.SelectModelIndex == 1 || KiwoomCommon.SelectModelIndex == 2)
            {
                var rangeNum = (byte)(Btn.Name == "BtnRange04A" ? 1
                                    : Btn.Name == "BtnRange02A" ? 2
                                    : Btn.Name == "BtnRange004A" ? 3 : 4);

                var rangeCond = new st_range_cond(0);
                rangeCond.Range = rangeNum;
                KiwoomCommon.MxzComm.WriteData(rangeCond);

                for (int i = 0; i < 4; i++) 
                {
                    if ((i == 0 && ChkbRange400mA.IsChecked == true)
                     || (i == 1 && ChkbRange200mA.IsChecked == true)
                     || (i == 2 && ChkbRange40mA.IsChecked == true)
                     || (i == 3 && ChkbRange20mA.IsChecked == true))
                    {
                        var cond = GetCond(i == 0 ? CurrentRange.I4A
                                         : i == 1 ? CurrentRange.I2A
                                         : i == 2 ? CurrentRange.I400mA
                                                  : CurrentRange.I200mA);
                        if (cond == null)
                            return;
                        _conditions.Add(cond);
                    }
                }
            }

            SaveSetting();

            _currRangeIdx = 0;
            _currRange    = _conditions[0].Range;
            _reference    = _conditions[0].Reference;
            _resist       = _conditions[0].Resistance;
            _induct       = _conditions[0].Inductance;

            _calibMode = CalibMode.GainOnlyLApply;
            _currRepeatIdx = -1;
            _calibResults = new List<CalibResult>();

            switch (_calibMode)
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
            CurrStage = 1;
            bStageUp = false;
            //ResetUICalib();

            //SetCalibRes2();
            GbRange.IsEnabled = false;
            BtnStartCalibration.IsEnabled = true;
        }

        public void DisConnectActionFunc(bool conntectFlag)
        {
            if (conntectFlag) ImConnectState.Source = new BitmapImage(new Uri("Pack://application:,,,/Resources/Smile.png"));
            else ImConnectState.Source = new BitmapImage(new Uri("Pack://application:,,,/Resources/angry.png"));
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            Init();
        }

        private void BtnResetCalibration_Click(object sender, RoutedEventArgs e)
        {
            LbCalibResPass4A.Content = "";
            LbCalibResPass2A.Content = "";
            LbCalibResPass400mA.Content = "";
            LbCalibResPass200mA.Content = "";

            LbCalibResFail4A.Content = "";
            LbCalibResFail2A.Content = "";
            LbCalibResFail400mA.Content = "";
            LbCalibResFail200mA.Content = "";

            //Console.Beep(1000, 500);
            //Thread.Sleep(200);
            //Console.Beep(1000, 500);
            //Thread.Sleep(200);
            //Console.Beep(1000, 500);
        }

        private void BtnResetCalibration_Click22(object sender, RoutedEventArgs e)
        {
            //Console.Beep(300, 5000);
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
