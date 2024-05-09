using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mintech.EIS;
using Mintech.Device.MBT;
using Mintech.Device.MxZ.Packets;
namespace MZ21_ADCTester.ViewModel
{
    public class ListItemZData
    {
        public int No { get; set; }
        public uint DuringTime { get; set; }
        public double Frequency { get; set; }
        public double ZReal { get; set; }
        public double ZImagenary { get; set; }
        public double ZMagnitude { get; set; }
        public double ZPhase { get; set; }
        public double VDC { get; set; }
        public double Temp { get; set; }

        public ListItemZData(int no, st_eis_test_procedure_result2 packet)
        {
            No = no;
            DuringTime = packet.StepDuration;
            Frequency = packet.Frequency.Frequency;
            ZReal = packet.ZReal;
            ZImagenary = packet.ZImaginary;
            ZMagnitude = packet.ZMagnitude;
            ZPhase = packet.ZPhaseDegree;
            VDC = packet.VDCRms;
            Temp = 0;

        }
    }

    public class ListItemFreq
    {
        public int No { get; set; }
        public double Frequency { get; set; }
        public double Skip { get; set; }

        public ListItemFreq(int no, double freq, double skip)
        {
            No = no;
            Frequency = freq;
            Skip = skip;
        }
    }

    public class ListItemZData2
    {
        public int No { get; set; }
        public double DuringTime { get; }
        public double Frequency { get; set; }
        public double ZReal { get; set; }
        public double ZImagenary { get; set; }
        public double ZMagnitude { get; set; }
        public double ZPhase { get; set; }
        public double VDC { get; set; }
        public double Temp { get; set; }

        public double ZRealmOhm => ZReal * 1000;
        public double ZImagenarymOhm => ZImagenary * 1000;
        public double ZMagnitudemOhm => ZMagnitude * 1000;
        public double ZPhaseInDegree => ZPhase * 180.0 / Math.PI;

        public ListItemZData2(int no, MBTZItem zItem)
        {
            No = no;
            DuringTime = zItem.Time;
            Frequency = zItem.Frequency;
            ZReal = zItem.Real;
            ZImagenary = zItem.Imaginary;
            ZMagnitude = zItem.Magnitude;
            ZPhase = zItem.Phase;
            VDC = zItem.VDC;
            Temp = zItem.Temp;
        }
    }
}
