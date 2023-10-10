using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO.Ports;
using System.Diagnostics;
using System.ComponentModel;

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

    public class MczComm
    {
        public DataReadEventHandler OnDataRead;

        private SerialPort _serial;
        private Thread _readThread;
        private Object _monitorLock = new Object();

        private bool _isMeasuring;
        private DateTime _startTime;
        private DateTime _endTime;

        public MeasureParam MeasureParam;
        public List<VDCItem> VDCDataList;

        #region Properties
        public bool IsConnected => _serial == null ? false : _serial.IsOpen;
        public bool IsMeasuring => _isMeasuring;

        public DateTime StartTime => _startTime;
        public DateTime EndTime => _endTime;
        public long TestTimeTicks => ((_isMeasuring ? DateTime.Now : _endTime) - StartTime).Ticks;

        public int TotalTestFreqLen
        {
            get => MeasureParam.IsSingle == UseSingle.YES ? 1
                : MeasureParam.Freq == Freqeuncy.F23
                ? MeasureParam.Decade == Decade.D3 ? 12 : 23 //Freqeuncy.F23, Decade.D6
                : MeasureParam.Decade == Decade.D3 ? 15 : 29; //Freqeuncy.F29, Decade.D6
        }
        #endregion Properties

        // ------------------------------------
        //
        // ------------------------------------
        public MczComm()
        {
            //this._serial.DataReceived += new SerialDataReceivedEventHandler(EventDataReceived);
        }

        // ------------------------------------
        //
        // ------------------------------------
        ~MczComm()
        {
            Disconnect();
        }

        // -------------------------------------------------------
        // open communication port
        // -------------------------------------------------------
        public bool Connect(string port, int baudrate)
        {
            if (this.IsConnected) return true;
            this._serial = new SerialPort();
            // TODO:
            // 예외:
            //   T:System.UnauthorizedAccessException:
            //     포트에 액세스할 수 없습니다. 또는 지정된 된 COM 포트를 열에 이미 현재 프로세스 또는 시스템에서 다른 프로세스는 System.IO.Ports.SerialPort
            //     인스턴스 또는 관리 되지 않는 코드입니다.
            //
            //   T:System.ArgumentOutOfRangeException:
            //     이 인스턴스에 대 한 속성 중 하나 이상이 올바르지 않습니다. 예를 들어는 System.IO.Ports.SerialPort.Parity,
            //     System.IO.Ports.SerialPort.DataBits, 또는 System.IO.Ports.SerialPort.Handshake
            //     속성이 잘못 된 값 이며, System.IO.Ports.SerialPort.BaudRate 보다 작거나 같으면 0;는 System.IO.Ports.SerialPort.ReadTimeout
            //     또는 System.IO.Ports.SerialPort.WriteTimeout 속성 보다 작은 0 이며 아닌 경우 System.IO.Ports.SerialPort.InfiniteTimeout합니다.
            //
            //   T:System.ArgumentException:
            //     포트 이름을 "COM"으로 시작 되지 않습니다. 또는 포트의 파일 형식이 지원 되지 않습니다.
            //
            //   T:System.IO.IOException:
            //     포트가 잘못 된 상태입니다. 또는 기본 포트의 상태를 설정 하지 못했습니다. 이 매개 변수가 전달 되는 예를 들어 System.IO.Ports.SerialPort
            //     개체가 잘못 되었습니다.
            //
            //   T:System.InvalidOperationException:
            //     현재 인스턴스에서 지정된 된 포트는 System.IO.Ports.SerialPort 가 이미 열려 있습니다.

            try
            {
                // ---------------------------------------------------------
                // Set comport
                // ---------------------------------------------------------
                this._serial.PortName = port;
                this._serial.BaudRate = baudrate;
                this._serial.DataBits = 8;
                this._serial.StopBits = StopBits.One;
                this._serial.Parity = Parity.None;
                this._serial.Handshake = Handshake.None;

                this._serial.RtsEnable = true;
                this._serial.DtrEnable = true;

                this._serial.ReadTimeout = 3000;
                this._serial.ReadBufferSize = 2048;
                this._serial.WriteBufferSize = 2048;

                this._serial.Open();
                if (!this._serial.IsOpen)
                {
                    return false;
                }
                //_serial.ReadTo("\r\n");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Disconnect();
                return false;
            }

            this._serial.DiscardInBuffer();

            this._readThread = new Thread(new ThreadStart(this.ReadDataThreadFunc));
            this._readThread.IsBackground = true;
            this._readThread.Start();

            return true;
        }

        public void Disconnect()
        {
            this._serial?.Close();
            this._serial = null;
        }

        private void ReadDataThreadFunc()
        {
            Debug.WriteLine("ThreadStart");
            VDCDataList = new List<VDCItem>();
            while (IsConnected)
            {
                Monitor.Enter(this._monitorLock);
                string res;
                try
                {
                    res = _serial.ReadTo("\r\n");

                    var resSplit = res.Split(',');
                    var idx = int.Parse(resSplit[0]);
                    var ptInCycle = int.Parse(resSplit[1]);
                    var freq = double.Parse(resSplit[2]);
                    var vdc1 = double.Parse(resSplit[3]);
                    var vdc2 = double.Parse(resSplit[4]);

                    if(idx == 0)
                    {
                        if (VDCDataList.Count > 0)
                        {
                            this.OnDataRead?.Invoke(VDCDataList);
                        }
                        VDCDataList = new List<VDCItem>();
                    }

                    Console.WriteLine(res);
                    //Console.WriteLine("{0},{1},{2}", idx, vdc1, vdc2);
                    VDCDataList.Add(new VDCItem(idx, vdc1, vdc2, ptInCycle, freq));
                    //Debug.WriteLine(res);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    Debug.WriteLine(ex.StackTrace);
                    Console.WriteLine(ex.StackTrace);
                }
                //Debug.WriteLine("Monitor Start");
                Monitor.Exit(this._monitorLock);
                //Debug.WriteLine("Monitor End");
            }
            Debug.WriteLine("ThreadEnd");
            //sw.Stop();
            //Debug.WriteLine(string.Format("{0:F3}", (double)sw.ElapsedTicks / (double)TimeSpan.TicksPerSecond));
        }
    }
}