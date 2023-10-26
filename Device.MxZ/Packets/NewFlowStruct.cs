using System;
using System.Runtime.InteropServices;

namespace Mintech.Device.MxZ.Packets
{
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
    public struct st_acia_status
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
    public struct st_rtc_t
    { // RTC UNIX Time (4 bytes) + us (4 byte)
        public uint RTC;
        public uint RTC_US;
        public st_rtc_t(byte init)
        {
            RTC = 0;
            RTC_US = 0;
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
            this = (st_rtc_t)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_rtc_t));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_freq_item
    {
        public float Skip; //(Delay or Skip Cycle)
        public float Frequency;

        public st_freq_item(byte init)
        {
            Skip = 0;
            Frequency = 0;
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
            this = (st_freq_item)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_freq_item));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_eis_test_procedure_condition
    {
        public byte Type;       // 1 : Use List
                                // 2 : Make List
        public byte EIS_Method; // 1 : Normal
                                // 2 : FFT
                                // 3 : LIA
                                // 4 : FFT + LIA
        public byte Range;      // 1 : 4A
                                // 2 : 2A
                                // 3 : 400mA
                                // 4 : 200mA
        public byte Padding;
        public byte Padding2;
        public byte Padding3;
        public UInt16 Test_Repeat; // 시험 반복 횟수(Max 32767)
        public float Start_Delay;
        public float Start_Freq;
        public float End_Freq;
        public UInt16 Density;
        public UInt16 Step_Count; // Step 개수
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 200)]
        public st_freq_item[] Freq_List;

        public st_eis_test_procedure_condition(byte init)
        {
            Type = 0;
            EIS_Method = 0;
            Range = 0;
            Padding = 0;
            Padding2 = 0;
            Padding3 = 0;
            Test_Repeat = 0;
            Start_Delay = 0;
            Start_Freq = 0;
            End_Freq = 0;
            Density = 0;
            Step_Count = 0;
            Freq_List = new st_freq_item[200];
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
            this = (st_eis_test_procedure_condition)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_eis_test_procedure_condition));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_eis_test_procedure_result
    {
        public st_rtc_t StartTimeStamp; // rtc_t = RTC UNIX Time(4 bytes) + us(4 byte)
        public st_rtc_t EndTimeStamp;   // rtc_t = RTC UNIX Time(4 bytes) + us(4 byte)
        // 시험 총 반복 횟수
        public UInt16 TestRepeatNumber;
        // 시험 현재 반복 횟수
        public UInt16 TestRepeatCount;    //-1 : 시험 대기
                                        //0 ~Test Repeat Number - 1 : Test Index
                                        //Test Repeat Number : 시험 완료

        // 시험 상태 정보
        public st_test_status TestStatus;
        public float StartDelay;
        public byte EISMethod;  // 1 : Normal
                                // 2 : FFT
                                // 3 : LIA
                                // 4 : FFT + LIA
        public byte Range;      // 1 : 4A
                                // 2 : 2A
                                // 3 : 400mA
                                // 4 : 200mA
        public UInt16 Padding;

        // 총 스탭 갯수
        public Int16 StepCount;
        // 완료된 스탭 IDX
        public Int16 TestLastFinStepIdx;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 200)]
        public st_eis_test_procedure_result2[] StepResult; //Array   Step Count

        public st_eis_test_procedure_result(byte init)
        {
            StartTimeStamp = new st_rtc_t(0);
            EndTimeStamp = new st_rtc_t(0);
            TestRepeatNumber = 0;
            TestRepeatCount = 0;
            TestStatus = new st_test_status(0);
            StartDelay = 0;
            EISMethod = 0;
            Range = 0;
            Padding = 0;
            StepCount = 0;
            TestLastFinStepIdx = 0;
            StepResult = new st_eis_test_procedure_result2[200];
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
            this = (st_eis_test_procedure_result)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_eis_test_procedure_result));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_eis_test_procedure_result2
    {
        public uint TestStatus; // uint32_t	4	HEX 시험 상태 정보
        public uint StepDuration; // ms
        public st_freq_item Frequency; // Array Freq List[1]
        public UInt16 SamplingNumber; // Step 계산을 위한 ADC 샘플링 개수
        public UInt16 SamplingCount; // 1 Cycle 샘플링 개수
        public float VACOffset; // mV
        public float VACRMS; // mVrms
        public float VACPlusPeak; // mV
        public float VACMinusPeak; // mV
        public float IACOffset; // mV
        public float IACRMS; // mVrms
        public float IACPlusPeak; // mV
        public float IACMinusPeak; // mV
        public float ZReal;
        public float ZImaginary;
        public float ZMagnitude;
        public float ZPhase;
        public float VDCBegin;
        public float VDCEnd;
        public float VDCMax;
        public float VDCMin;
        public float VDCRms;

        public st_eis_test_procedure_result2(byte init)
        {
            TestStatus = 0;
            StepDuration = 0;
            Frequency = new st_freq_item(0);
            SamplingNumber = 0;
            SamplingCount = 0;
            VACOffset = 0;
            VACRMS = 0;
            VACPlusPeak = 0;
            VACMinusPeak = 0;
            IACOffset = 0;
            IACRMS = 0;
            IACPlusPeak = 0;
            IACMinusPeak = 0;
            ZReal = 0;
            ZImaginary = 0;
            ZMagnitude = 0;
            ZPhase = 0;
            VDCBegin = 0;
            VDCEnd = 0;
            VDCMax = 0;
            VDCMin = 0;
            VDCRms = 0;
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
            this = (st_eis_test_procedure_result2)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_eis_test_procedure_result2));
            pinnedArr.Free();
        }
    }
}
