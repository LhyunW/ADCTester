using Mintech.Device.MxZ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MZ21_ADCTester.Common
{
    public static class KiwoomCommon
    {
        public static MxZCom _mxzComm;
        public static TcpClient _muxClient;
        public static NetworkStream _muxStream;

        static KiwoomCommon()
        {
        }
    }
}
