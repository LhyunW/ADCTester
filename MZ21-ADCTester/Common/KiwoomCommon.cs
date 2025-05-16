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
        public static MxZCom MxzComm;
        public static TcpClient MuxClient;
        public static NetworkStream MuxStream;

        public static int RangeMin = -4;
        public static int RangeMax = -2;

        static KiwoomCommon()
        {
        }
    }
}
