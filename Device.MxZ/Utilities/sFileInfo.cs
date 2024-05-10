using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

using Mintech.Device.MxZ.Packets;
namespace Mintech.Device.MxZ.Utilities
{
    static class Util
    {
        public static st_rtc_t DatetimeToUnixTime(DateTime dateTime)
        {
            var res = new st_rtc_t();
            TimeSpan timeSpan = dateTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            res.RTC = (uint)timeSpan.TotalSeconds;
            res.RTC_US = (uint)(timeSpan.Milliseconds * 1000);
            Debug.WriteLine(dateTime.ToString());
            Debug.WriteLine("RTC : {0}", res.RTC);
            Debug.WriteLine("RTC_US : {0}", res.RTC_US);
            return res;
        }

        public static DateTime UnixTimeToDateTime(st_rtc_t rtc)
        {
            var res = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            res = res.AddSeconds(rtc.RTC);
            res = res.AddTicks(rtc.RTC_US * 10);
            return res;
        }
    }
}
