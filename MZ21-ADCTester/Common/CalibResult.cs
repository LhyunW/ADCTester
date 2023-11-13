using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;
namespace MZ21_ADCTester.Common
{
    public class CalibCoefficient
    {
        public double N1;
        public double N2;
        public double N3;
        public double D1;
        public double D2;
        public double D3;
        public double L;

        public CalibCoefficient() { }
        public CalibCoefficient(double N1, double N2, double N3, double D1, double D2, double D3)
        {
            this.N1 = N1;
            this.N2 = N2;
            this.N3 = N3;
            this.D1 = D1;
            this.D2 = D2;
            this.D3 = D3;
        }
    }

    public enum CalibState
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
        Checking,
        [Description("Finishing")]
        Finishing

    }

    public enum CalibMode
    {
        [Description("All")]
        All = 0,
        [Description("GainOnly")]
        GainOnly = 1,
        [Description("EISOnly")]
        EISOnly = 2
    }

    public class CalibResult
    {
        public CalibMode Mode;
        public CurrentRange Range;
        public double TestResist;
        public double TestInduct;
        public double GainFreqMax;
        public double GainFreqMin;
        public double PhaseThreshold;
        public double ResultThreshold;
        public int Repeat;
        public int CurrRepeat;
        public List<ZItem> Referens;
        public TestResult MeasureResult;
        public List<st_eis_test_procedure_result2> FiltMeasureResult;
        public double AvgVac;
        public double AvgIac;
        public double GainVac;
        public double GainIac;
        public TestResult ApplyGainResult;
        public CalibCoefficient Factor1;
        public CalibCoefficient Factor2;
        public CalibCoefficient Factor3;
        public TestResult CheckResult;
    }
}
