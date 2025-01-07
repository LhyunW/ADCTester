using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mintech.Device;

namespace MZ21_ADCTester.EIS
{
    public class SampleData
    {
        //24.12.16 1024 -> 262144 변경 lhw
        const int SampleLen = 262144;
        public double[] VAC;
        public double[] IAC;
        public double Frequency;
        public uint PointsInCycle;

        public SampleData(List<VDCItem> vdcItems)
        {
            PointsInCycle = vdcItems[0].PointsInCycle;
            Frequency = vdcItems[0].Frequency;
            VAC = new double[SampleLen];
            IAC = new double[SampleLen];

            int forLen = SampleLen < vdcItems.Count ? SampleLen : vdcItems.Count;
            for (int i = 0; i < forLen; i++)
            {
                VAC[i] = vdcItems[i].V;
                IAC[i] = vdcItems[i].I;
            }
        }
    }
}
