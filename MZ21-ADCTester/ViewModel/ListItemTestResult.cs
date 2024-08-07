using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public ListItemZData(int no, st_eis_test_procedure_result2 packet, double battTemp)
        {
            No = no;
            DuringTime = packet.StepDuration;
            Frequency = packet.Frequency.Frequency;
            ZReal = packet.ZReal;
            ZImagenary = packet.ZImaginary;
            ZMagnitude = packet.ZMagnitude;
            ZPhase = packet.ZPhaseDegree;
            VDC = packet.VDCRms;
            Temp = battTemp;

        }
    }

    public class ListItemFreq
    {
        public int No { get; set; }
        public double Frequency { get; set; }
        public double Cycle { get; set; }

        public ListItemFreq(int no, double freq, double cycle)
        {
            No = no;
            Frequency = freq;
            Cycle = cycle;
        }
    }
}
