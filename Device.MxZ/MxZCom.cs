using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Mintech.Device.MxZ.Interface;
using Mintech.Device.MxZ.Packets;
using Mintech.Device.MxZ.LegacyPackets;
using Mintech.Device.MxZ.Utilities;

namespace Mintech.Device.MxZ
{
    public class MxZCom : IDisposable
    {
        public bool IsConnected;
        public MxZComTcp mComm;
        public MxZCom()
        {
            IsConnected = false;
            this.disposed = false;
        }

        public string HostName => mComm.HostName;

        public static byte[] HostNameToIP(string sHost)
        {
            IPAddress ip = IPAddress.Parse(sHost);
            return ip.GetAddressBytes();
        }

        public static bool HostNameToIP(string sHost, ref byte[] Address)
        {
            IPAddress ip;
            if(IPAddress.TryParse(sHost, out ip) == false)
            {
                return false;
            }
            Address = ip.GetAddressBytes();

            return true;
        }

        public static string GetHostName(byte bIp0, byte bIp1, byte bIp2, byte bIp3)
        {
            return string.Format("{0}.{1}.{2}.{3}", bIp0, bIp1, bIp2, bIp3);
        }

        private static bool CheckMacAddress(PhysicalAddress mac)
        {
            Int64 physical = Int64.Parse(mac.ToString(), NumberStyles.HexNumber);

            if (physical >= LegacyDeviceConstants.MIN_MAC_ADDR && physical <= LegacyDeviceConstants.MAX_MAC_ADDR)
            {
                return true;
            }
            return false;
        }

        public static byte[] LocalIPAddress()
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

        void DisonnectProc(object sender, EventArgs e)
        {
            IsConnected = false;
            Console.WriteLine(" received this message: {0}", e.ToString());
        }

        public bool Connect(string hostname, int port)
        {
            if (mComm != null)
            {
                mComm.Dispose();
            }
            IsConnected = false;
            mComm = new MxZComTcp(hostname, port);
            if (mComm.Connect() == false)
            {
                return false;
            }

            mComm.DisconnectedDevice += DisonnectProc;
            IsConnected = true;
            return true;
        }

        public void Disconnect()
        {
            mComm.Disconnect();
            IsConnected = false;
        }

        public bool CheckModelOfSif()
        {
            int ipage = 17 * defWebSiteInfomation.PAGE_PER_BLOCK;

            var tmpbuf = mComm.ReadFromDevice(CommandSet.CMD_GET_RDNAND, (int)ipage);
            if (tmpbuf == null)
            {
                return false;
            }
            return true;
        }

        public bool CmdStartToMeasureNoise(st_zim_eis_rms_Inf info)
        {
            if (mComm.WriteToDevice(CommandSet.CHK_NOISE, 0, 0, info.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool CmdEnableCommTimeOut(int iEnabled)
        {
            if (mComm.WriteToDevice(CommandSet.ENABLE_COMM_TIMEOUT, iEnabled, null) == false)
            {
 //               Connect();
                return false;
            }
            return true;
        }

        public bool CmdSetVdcAutoRange(int iAuto)
        {
            if (mComm.WriteToDevice(CommandSet.SET_VDC_RNG, iAuto, null) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool CmdStartToMeasureImpedance(bool bcalib = false)
        {
            var rtc = new st_rtc();
            rtc.tick = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond; //msec
            int iCalib = 0;

            if (bcalib == true) iCalib = 1;
            if (mComm.WriteToDevice(CommandSet.START_DEVICE, iCalib, rtc.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool CmdStopMeasurement()
        {
            if (mComm.WriteToDevice(CommandSet.STOP_DEVICE) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        public bool CmdStoreRangesInfo()
        {
            return mComm.WriteToDevice(CommandSet.SAVE_RNGINFO);
        }

        public bool CmdStoreConnCfgInfo()
        {
            return mComm.WriteToDevice(CommandSet.SAVE_CONN_INFO);
        }

        public bool CmdInitRangesInfo()
        {
            return mComm.WriteToDevice(CommandSet.INIT_RNGINFO);
        }
        public bool CmdResetFPGA(bool rst)
        {
            byte cmd;

            if (rst) cmd = CommandSet.RESET_SET_FPGA_ICE;
            else cmd = CommandSet.RESET_CLR_FPGA_ICE;

            if (mComm.WriteToDevice(cmd) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool CmdConnectPromOfZIM()
        {
            if (mComm.WriteToDevice(CommandSet.CONN_FPGA_PROM) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        public bool CmdEreasePromOfZIM()
        {
            if (mComm.WriteToDevice(CommandSet.EREASE_FPGA_PROM) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        public bool CmdProgramPromOfZIM(int address, byte[] buffer)
        {
            if (mComm.WriteToDevice(CommandSet.PROG_FPGA_PROM, address, buffer) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        public byte[] CmdReadPromOfZIM(int address)
        {
            return mComm.ReadFromDevice(CommandSet.READ_FPGA_PROM, address);
        }
        public bool CmdDisconnectPromOfZIM()
        {
            if (mComm.WriteToDevice(CommandSet.CLOSE_FPGA_PROM) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        #region Write

        public bool WriteConfigSignalDDS(st_zim_dds data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_DDSSIG, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteConfigClockDDS(st_zim_dds data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_DDSCLK, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public byte[] CmdReadRtdOfZIM()
        {
            return mComm.ReadFromDevice(CommandSet.GET_RTD_DTA, 0);
        }

        public bool RefreshWebSite()
        {
            if (mComm.WriteToDevice(CommandSet.CMD_REFRESH_WEBSITE) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }


        public bool WriteData(st_TestCmd data)
        {
            if (mComm.WriteToDevice(CommandSet.TEST_COMM, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_rnginf data)
        {
            data.ID = LegacyDeviceConstants.ID_RANGEINFO;
            if (mComm.WriteToDevice(CommandSet.SET_RNGINFO, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(stUserEthernetCfg data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_CONN_INFO, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_rtd_cfg data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_RTD_CFG, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_do data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_DEV_DO, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_adc_ac_cfg data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_AC_ADC_CFG, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_eis_cond data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_COND_EIS, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        #endregion Write

        #region Read

        public bool ReadData(ref st_zim_adc_ac_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_AC_ADC_DATA, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_eis_cond data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_COND_EIS, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_adc_vdc data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_VDC_ADC_DATA, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_rtd_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_RTD_DTA, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_eis_status data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_STAT_EIS, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_eis_raw_data data, int index)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_RAWVAL_EIS, index);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_eis_item data, int index)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_DATA_EIS, index);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref stConnCfg data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CONN_INFO, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadConnectStatus(ref stEthernetCfg data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CONN_STAT, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref stWebSiteFATHeader data)
        {
            int ipage = defWebSiteInfomation.HEAD_BLOCK_BASE * defWebSiteInfomation.PAGE_PER_BLOCK;
            int length = Marshal.SizeOf(typeof(stWebSiteFATHeader));
            int len;
            int offset = 0;
            byte[] rbuf = new byte[length];
            byte[] tmpbuf;
            Array.Clear(rbuf, 0, length);

            while (length > 0)
            {
                len = length > defWebSiteInfomation.PAGE_SIZE ? defWebSiteInfomation.PAGE_SIZE : length;
                tmpbuf = mComm.ReadFromDevice(CommandSet.CMD_GET_RDNAND, (int)ipage);
                if(tmpbuf == null)
                {
                    return false;
                }
                Array.Copy(tmpbuf, 0, rbuf, offset, len);
                ipage++;
                offset += len;

                length -= len;
            }
            data.ToWritePtr(rbuf);
            return true;
        }

        private bool EreaseNandBlock(int iblock)
        {
            return mComm.WriteToDevice(CommandSet.CMD_ERASE_NAND,(int)iblock, null);
        }

        private bool ProgramNand(int ipage, byte[] buffer)
        {
            int length = buffer.Length;
            int offset = 0;
            int len;

            while (length > 0)
            {
                len = length > defWebSiteInfomation.PAGE_SIZE ? defWebSiteInfomation.PAGE_SIZE : length;
                byte[] temp = new byte[len];
                Array.Copy(buffer, offset, temp, 0, len);
                if (mComm.WriteToDevice(CommandSet.CMD_PROG_NAND, (int)ipage, temp) == false)
                {
                    return false;
                }
                ipage++;
                offset += len;
                length -= len;
            }
            return true;
        }

        public bool WriteData(stWebSiteFATHeader data, ref ProgressBar progbar)
        {
            string str;
            string sroot;
            byte[] buffer = data.ToByteArray();
            int page = defWebSiteInfomation.HEAD_BLOCK_BASE * defWebSiteInfomation.PAGE_PER_BLOCK;
            int block = defWebSiteInfomation.HEAD_BLOCK_BASE;

            if (EreaseNandBlock(block) == false) return false;

            if (ProgramNand(page, buffer) == false) return false;

            block = defWebSiteInfomation.FILE_BLOCK_BASE;

            progbar.Maximum = 5;
            progbar.Step = 1;
            progbar.Value = 0;

            for (int i = 0; i < 5; i++)
            {
                if(EreaseNandBlock(block + i) == false)
                {
                    return false;
                }
                progbar.PerformStep();
            }

            sroot = Encoding.Default.GetString(data.existroot).Trim('\0');

            for (int i = 0; i < data.FileCount; i++)
            {
                str = Encoding.Default.GetString(data.sFileHeaders[i].Name).Trim('\0');
               if(str.Length < 1)
                {
                    return false;
                }

                str = Path.Combine(sroot, str);

                FileStream fs = File.Open(str, FileMode.Open, FileAccess.Read, FileShare.Read);
                byte[] tdata = new byte[defWebSiteInfomation.PAGE_SIZE];
                int nRead = 0;
                int ipage = data.sFileHeaders[i].StartPageNum;

                progbar.Maximum = (int)fs.Length;
                progbar.Step = 1;
                progbar.Value = 0;
                do
                {
                    nRead = fs.Read(tdata, 0, tdata.Length);
                    if (nRead > 0)
                    {
                        byte[] trdata = new byte[nRead];
                        Array.Copy(tdata, trdata, nRead);

                        if (ProgramNand(ipage, trdata) == false) return false;
                        ipage++;
                        progbar.Value += nRead;
                    }

                } while (nRead > 0);
            }
            return true;
        }

        public bool ReadData(ref stSystemConfig data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_SYSTEM_INFO, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_rnginf data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_RNGINFO, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            if (data.ID != LegacyDeviceConstants.ID_RANGEINFO)
            {
                MessageBox.Show("No match ID of ranges information.");
            }
            return true;
        }

        #endregion Read

        #region New Protocol
        // 0xD0 GET_ACIA_INFORMATION
        public bool ReadData(ref st_acia_info data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_ACIA_INFORMATION);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xD1 GET_ACIA_STATUS
        public bool ReadData(ref st_acia_status data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_ACIA_STATUS);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xD2 SET_EIS_TEST_PROCEDURE_CONDITION
        public bool WriteData(st_eis_test_procedure_condition data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_EIS_TEST_PROCEDURE_CONDITION, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xD3 GET_EIS_TEST_PROCEDURE_CONDITION
        public bool ReadData(ref st_eis_test_procedure_condition data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_EIS_TEST_PROCEDURE_CONDITION);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xD4 GET_EIS_TEST_PROCEDURE_RESULT
        public bool ReadData(ref st_eis_test_procedure_result data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_EIS_TEST_PROCEDURE_RESULT);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xD5 SET_EIS_TEST_SINGLE_STEP_CONDITION
        // 0xD6 GET_EIS_TEST_SINGLE_STEP_CONDITION
        // 0xD7 GET_EIS_TEST_SINGLE_STEP_RESULT
        // 0xD8 GET_INSTANTANEOUS_DATA
        public bool ReadData(ref st_instantaneous_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_INSTANTANEOUS_DATA);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xD9 GET_ADC_RAW_DATA
        public bool ReadData(ref st_adc_raw_data data, int idx)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_ADC_RAW_DATA, idx);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        // 0xF9 GET_ADC_RAW_DATA2
        public bool ReadData2(ref st_adc_raw_data2 data, int idx) //Sampling Count 4byte lhw
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_ADC_RAW_DATA2, idx);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf, true);
            return true;
        }

        // 0xDA SET_DDS_COND
        public bool WriteData(st_dds_cond data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_DDS_COND, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xDB SET_ADC_COND
        public bool WriteData(st_adc_cond data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_ADC_COND, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xDC SET_RANGE_COND
        public bool WriteData(st_range_cond data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_RANGE_COND, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xDE SET_RTC
        public bool WriteData(st_rtc_t data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_RTC, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xDF GET_RTC
        public bool ReadData(ref st_rtc_t data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_RTC);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xDD SET_COM_PORT_SETTING
        // 0XE0 ACTION_COMMAND
        // 0XE1 GET_LOG
        // 0xE2	Set Manufacturing information
        public bool WriteData(st_manufacturing_info data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_MANUFACTURING_INFORMATION, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xE3	GET_MANUFACTURING_INFORMATION
        public bool ReadData(ref st_manufacturing_info data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_MANUFACTURING_INFORMATION);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xE4 SET_CALIBRATION_TEMPERATURE
        public bool WriteData(st_calib_temperature_data data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_CALIBRATION_TEMPERATURE, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xE5 GET_CALIBRATION_TEMPERATURE
        public bool ReadData(ref st_calib_temperature_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CALIBRATION_TEMPERATURE);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xE6 SET_CALIBRATION_DDS
        public bool WriteData(st_calib_dds_data data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_CALIBRATION_DDS, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xE7 GET_CALIBRATION_DDS
        public bool ReadData(ref st_calib_dds_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CALIBRATION_DDS);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xE8 SET_CALIBRATION_AC_ADC
        public bool WriteData(st_calib_ac_adc_data data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_CALIBRATION_AC_ADC, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xE9 GET_CALIBRATION_AC_ADC
        public bool ReadData(ref st_calib_ac_adc_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CALIBRATION_AC_ADC);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xEA SET_CALIBRATION_DC_ADC
        public bool WriteData(st_calib_dc_adc_data data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_CALIBRATION_DC_ADC, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xEB GET_CALIBRATION_DC_ADC
        public bool ReadData(ref st_calib_dc_adc_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CALIBRATION_DC_ADC);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xEC SET_CALIBRATION_EIS
        public bool WriteData(st_calib_eis_data data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_CALIBRATION_EIS, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xED GET_CALIBRATION_EIS
        public bool ReadData(ref st_calib_eis_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CALIBRATION_EIS);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        // 0xEE SET_FIRMWARE_UPDATE_IMAGE
        public bool WriteFWImage(int offset, byte[] data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_FIRMWARE_UPDATE_IMAGE, offset, data) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        // 0xEF ACTION_FIRMWARE_UPDATE_METHOD
        public bool DoFWUpdateMethod(FWUpdateMethod method)
        {
            byte[] data = BitConverter.GetBytes((int)method);
            if (mComm.WriteToDevice(CommandSet.ACTION_FIRMWARE_UPDATE_METHOD, 0, data) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        #endregion New Protocol

        private bool disposed;
        public void Dispose()
        {
            this.Dispose(true);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (this.disposed) return;
            if (disposing)
            {
                mComm.Dispose();
            }
            // .NET Framework에 의하여 관리되지 않는 외부 리소스들을 여기서 정리합니다.
            this.disposed = true;
        }
    }
}
