using System;
using System.Runtime.InteropServices;

namespace Mintech.Device.MxZ.Packets
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_acia_info // 0xD0 Get ACIA Information
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] ModelName; //ASCII MBT-1000, ABT-500Z
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] SerialNumber; //ASCII XX-XXXX-123456789 (사내 규격);
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
        public char[] TechnicalSpec; //ASCII 상세 사양(전기적 사양, 정밀도, 인증정보 등등);
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public char[] HWVersion; //ASCII;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public char[] BootloaderInfo; //ASCII;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public char[] BootloaderVersion; //ASCII;
        public UInt32 BootloaderBuildTime; //HEX UNIX Time(Second);
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public char[] FWInfo; //ASCII;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public char[] FWVersion; //ASCII;
        public UInt32 FWBuildTime;      // UNIX Time(Second);
        public UInt32 MemoryMapInfo;    // Version;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] IP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] SubNetmask;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Gateway;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] DNS;
        public UInt16 TCPPort;
        public UInt16 UDPPort;

        public st_acia_info(byte init)
        {
            ModelName = new char[64];
            SerialNumber = new char[64];
            TechnicalSpec = new char[1024];
            HWVersion = new char[32];
            BootloaderInfo = new char[128];
            BootloaderVersion = new char[32];
            BootloaderBuildTime = 0;
            FWInfo = new char[128];
            FWVersion = new char[32];

            FWBuildTime = 0;
            MemoryMapInfo = 0;
            IP = new byte[4];
            SubNetmask = new byte[4];
            Gateway = new byte[4];
            DNS = new byte[64];
            TCPPort = 0;
            UDPPort = 0;
        }

        public byte[] ToByteArray()
        {
            int Size = Marshal.SizeOf(this);
            byte[] arr;
            arr = new byte[Size];
            IntPtr Ptr = Marshal.AllocHGlobal(Size);
            Marshal.StructureToPtr(this, Ptr, false);
            Marshal.Copy(Ptr, arr, 0, Size);
            Marshal.FreeHGlobal(Ptr);
            return arr;
        }

        public void ToWritePtr(byte[] Arr)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
            this = (st_acia_info)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_acia_info));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_test_status
    {
        public byte Type;// 시험 종류
                         // 0 : None
                         // 1 : Test Procedure
                         // 2 : Test Single
                         // 3 : Test Other(IDLE 조건이 아닌 상태)
        public byte Test;// 시험 진행 정보
                         // 0  : None
                         // 1  : RUN
                         // 2  : FIN
                         // 3  : STOP
                         // 4  : NCRUN
                         // 5  : OVERT
                         // 6  : FAIL
                         // 7  : NOTRDY
                         // 18 : CONTFAIL
        public byte Step;// 스텝 상태 정보
                         // 0  : None
                         // 1  : BEGIN
                         // 2  : LOADON
                         // 3  : DCON
                         // 4  : ONDELAY
                         // 5  : EIS_INIT
                         // 6  : RDY
                         // 7  : ING
                         // 8  : FFT
                         // 9  : EISSTOP
                         // 10 : LOADOFF
                         // 11 : FIN
        public byte Error;// 시험 오류 정보
                          // 0 : None
                          // 255: unknown error

        public st_test_status(byte init)
        {
            Type = 0;
            Test = 0;
            Step = 0;
            Error = 0;
        }

        public byte[] ToByteArray()
        {
            int Size = Marshal.SizeOf(this);
            byte[] arr;
            arr = new byte[Size];
            IntPtr Ptr = Marshal.AllocHGlobal(Size);
            Marshal.StructureToPtr(this, Ptr, false);
            Marshal.Copy(Ptr, arr, 0, Size);
            Marshal.FreeHGlobal(Ptr);
            return arr;
        }

        public void ToWritePtr(byte[] Arr)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
            this = (st_test_status)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_test_status));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_com_status
    {
        public uint Serial_Status; //   uint32_t	4	HEX Serial COM 통신 상태 정보
                                   // Busy BIT0    1	BIT		0 : IDLE
                                   // 1 : Processing TX / RX
                                   // Error   BIT1	1	BIT 이 정보를 읽어가면 자동 클리어
                                   // 0 : OK
                                   // 1 : Parity, Frame, Stop 등 포맷 에러 발생
        public uint Serial_Baudrate; // uint32_t    4	HEX		115200 ~ 10000000 bps
        public uint TCP_Port_1_Status; // uint32_t    4	HEX Eternet TCP 통신 상태 정보
                                       // PHY BIT0    1	BIT		0 : PHY Connect
                                       // 1 : PHY Disconnected
                                       // Connect BIT1    1	BIT		0 : IDLE
                                       // 1 : Connected
                                       // Error   BIT2	1	BIT		0 : OK
                                       // 1 : 에러 발생
        public uint TCP_Port_2_Status; // uint32_t    4	HEX Eternet TCP 통신 상태 정보
                                       // PHY BIT0    1	BIT		0 : PHY Connect
                                       // 1 : PHY Disconnected
                                       // Connect BIT1    1	BIT		0 : IDLE
                                       // 1 : Connected
                                       // Error   BIT2	1	BIT		0 : OK
                                       // 1 : 에러 발생
        public byte IP; // uint8_t 4	HEX 현재 IP
        public byte Sub_Netmask; // uint8_t 4	HEX 현재 Sub Netmask
        public byte Gateway; // uint8_t 4	HEX 현재 Gateway
        public byte DNS; // uint8_t	4	HEX 현재 DNS
        public byte Peer_IP_1;//  uint8_t	4	HEX 접속 Peer IP 1
        public UInt16 Peer_Port_1;// uint16_t	2	HEX 접속 Peer Port 1
        public UInt16 TCP_Port_1;//   uint16_t	2	HEX 현재 Port 1
        public byte Peer_IP_2;//  uint8_t	4	HEX 접속 Peer IP 2
        public UInt16 Peer_Port_2;//  uint16_t	2	HEX 접속 Peer Port 2
        public UInt16 TCP_Port_2;//   uint16_t	2	HEX 현재 Port 2

        public st_com_status(byte init)
        {
            Serial_Status = 0;
            Serial_Baudrate = 0;
            TCP_Port_1_Status = 0;
            TCP_Port_2_Status = 0;
            IP = 0;
            Sub_Netmask = 0;
            Gateway = 0;
            DNS = 0;
            Peer_IP_1 = 0;
            Peer_Port_1 = 0;
            TCP_Port_1 = 0;
            Peer_IP_2 = 0;
            Peer_Port_2 = 0;
            TCP_Port_2 = 0;
        }

        public byte[] ToByteArray()
        {
            int Size = Marshal.SizeOf(this);
            byte[] arr;
            arr = new byte[Size];
            IntPtr Ptr = Marshal.AllocHGlobal(Size);
            Marshal.StructureToPtr(this, Ptr, false);
            Marshal.Copy(Ptr, arr, 0, Size);
            Marshal.FreeHGlobal(Ptr);
            return arr;
        }

        public void ToWritePtr(byte[] Arr)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
            this = (st_com_status)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_com_status));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_acia_status // 0xD1 Get ACIA Status
    {
        public uint DeviceStatus; //   uint32_t	4	HEX Device 상태 정보
                                  //Power BIT0	1	BIT		0 : Power On
                                  //1 : Power Off
                                  //Image Verify    BIT1	1	BIT		0 : OK
                                  //1 : App F/W Image Check Error
                                  //Battery BIT2	1	BIT		0 : OK
                                  //1 : Error(Low Voltage or Missing Battery)
        public UInt16 TestStepCnt; // 총 스탭 갯수
        public Int16 TestLastFinStepIdx; // 완료된 스탭 IDX
        public st_test_status TestStatus; // struct  4	HEX 시험 상태 정보
        public st_com_status COMStatus; // struct  48	-		통신 정보 - (1) COM Status 구조
        public uint CommandStatus; // uint32_t	4	HEX 명령 수행 정보
        public uint Mode; // uint32_t	4	HEX 내부 상태 동작 정보
        public st_dds_cond DDSCondition; // struct  12	HEX		3.9.1.9. DDS Condition
        public st_adc_cond ADCCondition; // struct  8	HEX		3.9.1.10. ADC Condition
        public st_range_cond RangeCondition; // struct  4	HEX		3.9.1.11. Range Condition

        public st_acia_status(byte init)
        {
            DeviceStatus = 0;
            TestStepCnt = 0;
            TestLastFinStepIdx = 0;
            TestStatus = new st_test_status(0);
            COMStatus = new st_com_status(0);
            CommandStatus = 0;
            Mode = 0;
            DDSCondition = new st_dds_cond(0);
            ADCCondition = new st_adc_cond(0);
            RangeCondition = new st_range_cond(0);
        }

        public byte[] ToByteArray()
        {
            int Size = Marshal.SizeOf(this);
            byte[] arr;
            arr = new byte[Size];
            IntPtr Ptr = Marshal.AllocHGlobal(Size);
            Marshal.StructureToPtr(this, Ptr, false);
            Marshal.Copy(Ptr, arr, 0, Size);
            Marshal.FreeHGlobal(Ptr);
            return arr;
        }

        public void ToWritePtr(byte[] Arr)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
            this = (st_acia_status)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_acia_status));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_instantaneous_data // 0xD9
    {
        public long TimeStamp;              // rtc_t = RTC UNIX Time(4 bytes) + us(4 byte)
        public int StepDuration;            //HEX ms
        public int DDSMode;                 // HEX
                                            //      0 : Sine
                                            //      1 : Triangle
                                            //      2 : Square
        public float DDSFrequency;          // HEX	0 ~ 4000000
        public float DDSPhase;              // HEX	0 ~ 360
        public int ADCFilter;               // HEX		0 : Wideband filter
                                            //      1 : Wideband filter BW 433khz
                                            //      2 : Sinc6 filter
                                            //      3 : Sinc3 filter
                                            //      4 : Sinc3 filter with 50 Hz and 60 Hz rejection
        public float ADCFrequency;          // HEX	0.001~16000
        public float ADCDataRate;           // HEX	0.01~921600
        public int SHDN;                    // HEX
                                            //      0 : Off(Disconnect)
                                            //      1 : On(Connect)
        public byte Method;                 // uint8_t 1	HEX
                                            //      1 : Normal
                                            //      2 : FFT
                                            //      3 : LIA
                                            //      4 : FFT + LIA
                                            //      5 : FFT #1
                                            //      6 : LIA #1
                                            //      7 : FFT + LIA #1
        public byte Range;                  //HEX	1~4
                                            //      1 : 400mA
                                            //      2 : 200mA
                                            //      3 : 40mA
                                            //      4 : 20mA
        public UInt16 SamplingNumber;       // HEX	1024	Step 계산을 위한 ADC 샘플링 개수
        public UInt16 SamplingCount;        // HEX  1 : Cycle 샘플링 개수
        public float VACOffset;             // HEX mV
        public float VACRMS;                // HEX mVrms
        public float VACTHD;                // HEX		%
        public float VACPlusPeak;           // HEX mV
        public float VACMinusPeak;          // HEX mV
        public float IACOffset;             // HEX mV
        public float IACRMS;                // HEX mVrms
        public float IACTHD;                // HEX		%
        public float IACPlusPeak;           // HEX mV
        public float IACMinusPeak;          // HEX mV
        public float ZReal;                 // HEX
        public float ZImaginary;            // HEX
        public float ZMagnitude;            // HEX mΩ
        public float ZPhase;                // HEX
        public float VACOffsetCorrection;   // HEX mV
        public float VACRMSCorrection;      // HEX mVrms
        public float VACPhaseCorrection;    // HEX Degree
        public float IACOffsetCorrection;   // HEX mV
        public float IACRMSCorrection;      // HEX mVrms
        public float IACPhaseCorrection;    // HEX Degree
        public float VIPhaseCorrection;     // HEX Degree
        public int ADCCaptureTime;          // HEX us
        public int ADCConversionTime;       // HEX us
        public int ADCCorrectionTime;       // HEX us
        public int EISStableTime;           // HEX us
        public int EISPeriodTime;           // HEX ms
        public int EISCalcTime;             // HEX us
        public int EISCorrectionTime;       // HEX us

        public st_instantaneous_data(byte init)
        {
            TimeStamp = 0;
            StepDuration = 0;
            DDSMode = 0;
            DDSFrequency = 0;
            DDSPhase = 0;
            ADCFilter = 0;
            ADCFrequency = 0;
            ADCDataRate = 0;
            SHDN = 0;
            Method = 0;
            Range = 0;
            SamplingNumber = 0;
            SamplingCount = 0;
            VACOffset = 0;
            VACRMS = 0;
            VACTHD = 0;
            VACPlusPeak = 0;
            VACMinusPeak = 0;
            IACOffset = 0;
            IACRMS = 0;
            IACTHD = 0;
            IACPlusPeak = 0;
            IACMinusPeak = 0;
            ZReal = 0;
            ZImaginary = 0;
            ZMagnitude = 0;
            ZPhase = 0;
            VACOffsetCorrection = 0;
            VACRMSCorrection = 0;
            VACPhaseCorrection = 0;
            IACOffsetCorrection = 0;
            IACRMSCorrection = 0;
            IACPhaseCorrection = 0;
            VIPhaseCorrection = 0;
            ADCCaptureTime = 0;
            ADCConversionTime = 0;
            ADCCorrectionTime = 0;
            EISStableTime = 0;
            EISPeriodTime = 0;
            EISCalcTime = 0;
            EISCorrectionTime = 0;
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_adc_raw_data // 0xD9
    {
        public UInt16 SamplingCount;
        public UInt16 PointInCycle;
        public float DDSFrequency;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
        public float[] VACSamples;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
        public float[] IACSamples;

        public st_adc_raw_data(byte init)
        {
            SamplingCount = 0;
            PointInCycle = 0;
            DDSFrequency = 0;
            VACSamples = new float[1024];
            IACSamples = new float[1024];
        }

        public byte[] ToByteArray()
        {
            int Size = Marshal.SizeOf(this);
            byte[] arr;
            arr = new byte[Size];
            IntPtr Ptr = Marshal.AllocHGlobal(Size);
            Marshal.StructureToPtr(this, Ptr, false);
            Marshal.Copy(Ptr, arr, 0, Size);
            Marshal.FreeHGlobal(Ptr);
            return arr;
        }

        public void ToWritePtr(byte[] Arr)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
            this = (st_adc_raw_data)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_adc_raw_data));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_dds_cond // 0xDA
    {
        public uint DDSMode;// 1 : Triangle
                            // 2 : Sine
                            // 3 : Square
        public float DDSFrequency;
        public float DDSPhase;

        public st_dds_cond(byte init)
        {
            DDSMode = 0;
            DDSFrequency = 0;
            DDSPhase = 0;
        }

        public byte[] ToByteArray()
        {
            int Size = Marshal.SizeOf(this);
            byte[] arr;
            arr = new byte[Size];
            IntPtr Ptr = Marshal.AllocHGlobal(Size);
            Marshal.StructureToPtr(this, Ptr, false);
            Marshal.Copy(Ptr, arr, 0, Size);
            Marshal.FreeHGlobal(Ptr);
            return arr;
        }

        public void ToWritePtr(byte[] Arr)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
            this = (st_dds_cond)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_dds_cond));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_adc_cond // 0xDB
    {
        public float ADCFilter; // 0 : Wideband filter
                                // 1 : Wideband filter BW 433khz
                                // 2 : Sinc6 filter
                                // 3 : Sinc3 filter
                                // 4 : Sinc3 filter with 50 Hz and 60 Hz rejection
        public float ADCFrequency; // 0.01~20000.0

        public st_adc_cond(byte init)
        {
            ADCFilter = 0;
            ADCFrequency = 0;
        }

        public byte[] ToByteArray()
        {
            int Size = Marshal.SizeOf(this);
            byte[] arr;
            arr = new byte[Size];
            IntPtr Ptr = Marshal.AllocHGlobal(Size);
            Marshal.StructureToPtr(this, Ptr, false);
            Marshal.Copy(Ptr, arr, 0, Size);
            Marshal.FreeHGlobal(Ptr);
            return arr;
        }

        public void ToWritePtr(byte[] Arr)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
            this = (st_adc_cond)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_adc_cond));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_range_cond // 0xDC
    {
        public byte Range;  // 1 : 4A
                            // 2 : 2A
                            // 3 : 400mA
                            // 4 : 200mA
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] Padding;

        public st_range_cond(byte init)
        {
            Range = 4;
            Padding = new byte[3];
        }

        public byte[] ToByteArray()
        {
            int Size = Marshal.SizeOf(this);
            byte[] arr;
            arr = new byte[Size];
            IntPtr Ptr = Marshal.AllocHGlobal(Size);
            Marshal.StructureToPtr(this, Ptr, false);
            Marshal.Copy(Ptr, arr, 0, Size);
            Marshal.FreeHGlobal(Ptr);
            return arr;
        }

        public void ToWritePtr(byte[] Arr)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
            this = (st_range_cond)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_range_cond));
            pinnedArr.Free();
        }
    }

    //[Serializable]
    //[StructLayout(LayoutKind.Sequential, Pack = 1)]
    //public struct st_range_cond // 0xDC
    //{
    //    public byte Range;  // 1 : 4A
    //                        // 2 : 2A
    //                        // 3 : 400mA
    //                        // 4 : 200mA
    //    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
    //    public byte[] Padding;

    //    public st_range_cond(byte init)
    //    {
    //        Range = 4;
    //        Padding = new byte[3];
    //    }

    //    public byte[] ToByteArray()
    //    {
    //        int Size = Marshal.SizeOf(this);
    //        byte[] arr;
    //        arr = new byte[Size];
    //        IntPtr Ptr = Marshal.AllocHGlobal(Size);
    //        Marshal.StructureToPtr(this, Ptr, false);
    //        Marshal.Copy(Ptr, arr, 0, Size);
    //        Marshal.FreeHGlobal(Ptr);
    //        return arr;
    //    }

    //    public void ToWritePtr(byte[] Arr)
    //    {
    //        GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);
    //        this = (st_range_cond)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_range_cond));
    //        pinnedArr.Free();
    //    }
    //}
}
