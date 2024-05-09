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
    public class DisplayZItem : MZItem
    {
        public int No { get; set; }
        public double Error { get; set; }
        public string Result { get; set; }
        public string Result2 { get; set; }

        public DisplayZItem(int no, double freq, double real, double image, double error, string result)
            : base(freq, real, image)
        {
            this.No = no;
            this.Error = error;
            this.Result = result;
        }

        public DisplayZItem(int no, double freq, double real, double image, string result, string result2)
            : base(freq, real, image)
        {
            this.No = no;
            this.Result = result;
            this.Result2 = result2;
        }

        public DisplayZItem(double freq, double real, double image)
            : base(freq, real, image)
        {

        }

        public DisplayZItem(double freq, Complex impedance)
            : base(freq, impedance)
        {

        }

        public DisplayZItem(int no, MZItem zItem)
            : base(zItem.Frequency, zItem.Real, zItem.Imaginary)
        {
            this.No = no;
        }
    }

    public class TestResult
    {
        public st_eis_test_procedure_result StTestResult = new st_eis_test_procedure_result(0);
        public List<List<VDCItem>> RawData;
    }
}
