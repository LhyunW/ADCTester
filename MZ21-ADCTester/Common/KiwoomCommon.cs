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

        public static double RangeMin = 0;
        public static double RangeMax = 0;

        public static string SelectModelName;
        public static int SelectModelIndex;

        static KiwoomCommon()
        {
        }
    }
}
