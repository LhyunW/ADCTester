using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Mintech.Device.MxZ.Utilities
{
    public class PingHost
    {
        public Dictionary<string, PhysicalAddress> SearchedDevice { get; private set; }

        public List<string> ListOfIPs { get; private set; }

        public event EventHandler PingCompleted;

        public PingHost(EventHandler pingCompleted = null)
        {
            SearchedDevice = new Dictionary<string, PhysicalAddress>();

            BuildPingList();

            PingCompleted = pingCompleted;            
        }

        private void BuildPingList()
        {
            List<string> list = new List<string>();

            byte[] ipbytes = NetUtilities.GetLocalIPAddress();
            if (ipbytes != null)
            {
                for (int i = 2; i <= 255; i++)
                    list.Add(string.Format("{0}.{1}.{2}.{3}", ipbytes[0], ipbytes[1], ipbytes[2], i));

                for (int i = 2; i <= 255; i++)
                    list.Add(string.Format("{0}.{1}.{2}.{3}", 169, 254, 17, i));
            }

            ListOfIPs = list;
        }

        public async Task ScanAsync()
        {
            try
            {
                SearchedDevice.Clear();

                var longRunningTask = PingAsync();
                var result = await longRunningTask;
            }
            catch (Exception)
            { }
        }

        private async Task<List<PingReply>> PingAsync()
        {
            var tasks = ListOfIPs.Select(ip => SendPingAsync(ip));
            var results = await Task.WhenAll(tasks);

            return results.ToList();
        }

        private Task<PingReply> SendPingAsync(string ip, int timeout = 2000)
        {
            Ping pingSender = new Ping();
            pingSender.PingCompleted += new PingCompletedEventHandler(OnPingCompleted);
            return pingSender.SendPingAsync(ip, timeout);
        }

        private void OnPingCompleted(object sender, PingCompletedEventArgs e)
        {
            Ping ping = (Ping)sender;

            if (e.Reply.Status == IPStatus.Success)
            {
                PhysicalAddress mac = NetUtilities.GetMacUsingARP(e.Reply.Address);
                string ipstr = e.Reply.Address.ToString();
                string hostName = NetUtilities.GetHostName(e.Reply.Address.ToString());
                if (IsRightDevice(mac) || IsRightDevice(hostName))  //pse
                {
                    SearchedDevice.Add(e.Reply.Address.ToString(), mac);
                }
            }

            PingCompleted?.Invoke(sender, e);
        }
        private bool IsRightDevice(String hostName)
        {
            if (hostName != null && (hostName.Contains("MBT") || hostName.Contains("mbt") || hostName.Contains("Mbt"))) 
                return true;
            return false;
        }
        private bool IsRightDevice(PhysicalAddress mac)
        {
            long physical = long.Parse(mac.ToString(), NumberStyles.HexNumber);

            if (physical >= LegacyDeviceConstants.MIN_MAC_ADDR && physical <= LegacyDeviceConstants.MAX_MAC_ADDR)
            {
                return true;
            }
            return false;
        }

        public byte[] localIPAddress()
        {
            IPHostEntry host;
            byte[] localIP = null;
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                localIP = ip.GetAddressBytes();

                if (ip.AddressFamily == AddressFamily.InterNetwork && localIP[0] == 192)
                {
                    break;
                }
                else localIP = null;
            }
            return localIP;
        }
    }
}
