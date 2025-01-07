using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mintech.Device
{
    public class VDCItem
    {
        public int Index;
        public double V;
        public double I;
        public double Frequency;
        public uint PointsInCycle;

        public VDCItem(int index, double v, double i, uint pointsInCycle, double freq)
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
