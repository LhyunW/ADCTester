using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mintech.Devices
{
    public enum CurrentRange
    {
        A04 = '1',
        A02 = '2',
        A004 = '3',
        A002 = '4'
    }

    public enum VoltageRange
    {
        V003334 = 'A',
        V006668 = 'B'
    }

    public enum Decade
    {
        D3 = '3',
        D6 = '6'
    }

    public enum Freqeuncy
    {
        F23 = '0',
        F29 = '1',
        Single = '2'
    }

    public enum Delay
    {
        S2 = '1',
        S4 = '2',
        S6 = '3',
        S8 = '4',
        S10 = '5',
        S12 = '6',
        S14 = '7',
        S16 = '8',
        S18 = '9'
    }

    public enum UseSingle
    {
        // 01
        YES,
        // 00
        NO
    }

    public class MeasureParam
    {
        public CurrentRange CurrRange;

        public VoltageRange VoltRange;

        public Decade Decade;

        public Freqeuncy Freq;

        public Delay Delay;

        public UseSingle IsSingle;

        public MeasureParam(CurrentRange cr, VoltageRange vr, Decade dec, Freqeuncy freq, Delay delay, UseSingle single)
        {
            this.CurrRange = cr;
            this.VoltRange = vr;
            this.Decade = dec;
            this.Freq = freq;
            this.Delay = delay;
            this.IsSingle = single;
        }
    }

    public class VDCItem
    {
        public int Index;
        public double V;
        public double I;
        public double Frequency;
        public int PointsInCycle;

        public VDCItem(int index, double v, double i, int pointsInCycle, double freq)
        {
            this.Index = index;
            this.V = v;
            this.I = i;
            this.Frequency = freq;
            this.PointsInCycle = pointsInCycle;
        }
    }

    //public delegate void ConnectEventHandler();
    //public delegate void DisconnectEventHandler();
    //public delegate void TempReadEventHandler(st_mbt_temp mbtTemp);
    //public delegate void ZimTempReadEventHandler(st_zim_rtd_data zimTemp);
    //public delegate void EisStatusReadEventHandler(st_zim_eis_status status);
    //public delegate void AuxVdcReadEventHandler(st_zim_adc_vdc auxVdc);
    public delegate void DataReadEventHandler(List<VDCItem> vdcItems);

    public interface IMCZComm
    {
        List<VDCItem> VDCDataList { get; }
        bool IsConnected { get; }
        bool IsMeasuring { get; }

        void Disconnect();
    }
}
