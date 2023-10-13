using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO.Ports;
using System.Diagnostics;
using System.ComponentModel;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.IO;

namespace Mintech.Devices
{
    public class MCZCommTcp : IMCZComm
    {
        public DataReadEventHandler OnDataRead;

        private TcpClient _tcpClient;
        private NetworkStream networkStream;
        private StreamReader streamReader;

        private Thread _readThread;
        private Object _monitorLock = new Object();

        private bool _isMeasuring;
        private DateTime _startTime;
        private DateTime _endTime;

        public MeasureParam MeasureParam;
        public List<VDCItem> VDCDataList
        {
            get;
            private set;
        }

        #region Properties
        public bool IsConnected => _tcpClient == null ? false : _tcpClient.Connected;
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
        public MCZCommTcp()
        {
            //this._serial.DataReceived += new SerialDataReceivedEventHandler(EventDataReceived);
        }

        // ------------------------------------
        //
        // ------------------------------------
        ~MCZCommTcp()
        {
            Disconnect();
        }

        // -------------------------------------------------------
        // open communication port
        // -------------------------------------------------------
        public bool Connect(string hostName, int port)
        {
            if (this.IsConnected) return true;

            try
            {
                _tcpClient = new TcpClient();

                _tcpClient.SendTimeout = 2000;
                _tcpClient.ReceiveTimeout = 4000;
                _tcpClient.NoDelay = true;

                _tcpClient.Connect(hostName, port);
                if (_tcpClient.Connected)
                {
                    networkStream = _tcpClient.GetStream();
                    streamReader = new StreamReader(networkStream, Encoding.UTF8);
                }
                else
                {
                    return false;
                }

                //if (ar.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(4), false))
                //{
                //    _tcpClient.EndConnect(ar);


                //    trialsDisconnection = 0;
                //}
                //else
                //{
                //    _tcpClient.Close();
                //    SocketException SocketEx = new SocketException(10060);
                //    ErrorMessage = SocketEx.Message;
                //    isConnected = false;
                //}
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
                Debug.WriteLine(ex.Message);
                //isConnected = false;
                return false;
            }

            this._readThread = new Thread(new ThreadStart(this.ReadDataThreadFunc));
            this._readThread.IsBackground = true;
            this._readThread.Start();

            return true;
        }

        public void Disconnect()
        {
            this._tcpClient?.Close();
            this._tcpClient = null;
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
                    res = streamReader.ReadLine();

                    var resSplit = res.Split(',');
                    var idx = int.Parse(resSplit[0]);
                    var ptInCycle = int.Parse(resSplit[1]);
                    var freq = double.Parse(resSplit[2]);
                    var vdc1 = double.Parse(resSplit[3]);
                    var vdc2 = double.Parse(resSplit[4]);

                    if (idx == 0)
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
