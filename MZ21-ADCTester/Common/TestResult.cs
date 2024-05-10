using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

using Mintech.EIS;
using Mintech.Device;
using Mintech.Device.MxZ.Packets;

namespace MZ21_ADCTester.Common
{
    public class DisplayZItem : ZItem
    {
        public int No { get; set; }
        public double Error { get; set; }
        public string Result { get; set; }
        public string Result2 { get; set; }

        public DisplayZItem(int no, double freq, double real, double image, double error, string result)
        {
            this.Frequency = freq;
            this.Impedance = new Complex(real, image);

            this.No = no;
            this.Error = error;
            this.Result = result;
        }

        public DisplayZItem(int no, double freq, double real, double image, string result, string result2)
        {
            this.Frequency = freq;
            this.Impedance = new Complex(real, image);

            this.No = no;
            this.Result = result;
            this.Result2 = result2;
        }

        public DisplayZItem(double freq, double real, double image)
        {
            this.Frequency = freq;
            this.Impedance = new Complex(real, image);
        }

        public DisplayZItem(double freq, Complex data)
        {
            this.Frequency = freq;
            this.Impedance = data;
        }
    }

    public class ZItem
    {
        public double Frequency { get; set; }
        public Complex Impedance { get; set; }

        #region properties
        public double Real => Impedance.Real;

        public double Imaginary => Impedance.Imaginary;

        public double Magnitude => Impedance.Magnitude;

        public double Phase => Impedance.Phase;

        public double PhaseDegree => Impedance.Phase * 180.0 / Math.PI;
        #endregion

        public ZItem()
        {

        }

        public ZItem(double freq, double real, double image)
        {
            this.Frequency = freq;
            this.Impedance = new Complex(real, image);
        }

        public ZItem(double freq, Complex data)
        {
            this.Frequency = freq;
            this.Impedance = data;
        }
    }

    public class TestResult
    {
        public st_eis_test_procedure_result StTestResult = new st_eis_test_procedure_result(0);
        public List<List<VDCItem>> RawData;
        public MZData MZData;
    }
}
