using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

using Mintech.Device;
using Mintech.Device.MxZ.Packets;

namespace MZ21_ADCTester.Common
{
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
        public st_eis_test_procedure_result StTestResult;
        public List<List<VDCItem>> RawData;
    }
}
