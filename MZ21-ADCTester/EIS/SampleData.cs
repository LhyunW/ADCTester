using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mintech.Device;

namespace Mintech.EIS
{
    public class SampleData
    {
        //24.12.16 const 비활성 lhw
        //const int SampleLen = 1024;
        int SampleLen = 1024;

        public double[] VAC;
        public double[] IAC;
        public double Frequency;
        public uint PointsInCycle;

        public SampleData(List<VDCItem> vdcItems)
        {
            //24.12.16 SampleLen vdcItems.count할당 lhw
            SampleLen = vdcItems.Count;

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

        public SampleData(SampleData sampledata)
        {
            // 배열 복사
            VAC = new double[SampleLen];
            IAC = new double[SampleLen];
            Array.Copy(sampledata.VAC, VAC, SampleLen);
            Array.Copy(sampledata.IAC, IAC, SampleLen);

            // 값 타입 복사
            Frequency = sampledata.Frequency;
            PointsInCycle = sampledata.PointsInCycle;
        }
    }
}
