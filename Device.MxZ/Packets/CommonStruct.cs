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
    public struct st_adc_raw_data // 0xD9
    {
        public UInt16 SamplingCount;
        public UInt16 PointInCycle;
        public float DDSFrequency;

        ////24.12.16 1024 -> 262144 변경 lhw
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 262144)]
        //public float[] VACSamples;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 262144)]
        //public float[] IACSamples;

        //24.12.16 1024 -> 262144 변경 lhw
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 262144)]
        public float[] VACSamples;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 262144)]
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

        public void ToWritePtr(byte[] Arr, bool byteFlag = false)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);

            //24.12.16 마샬에서 하위로 변경. lhw
            //this = (st_adc_raw_data)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_adc_raw_data));
            //
            int offset = 0;

            SamplingCount = BitConverter.ToUInt16(Arr, offset); //Sampling Number 2byte
            offset += 2;

            PointInCycle = BitConverter.ToUInt16(Arr, offset);  //Sampling Count
            offset += 2;

            DDSFrequency = BitConverter.ToSingle(Arr, offset);
            offset += 4;

            VACSamples = new float[SamplingCount];
            IACSamples = new float[SamplingCount];

            for (int i = 0; i < SamplingCount; i++)
            {
                VACSamples[i] = BitConverter.ToSingle(Arr, offset);
                offset += 4;
            }

            for (int i = 0; i < SamplingCount; i++)
            {
                IACSamples[i] = BitConverter.ToSingle(Arr, offset);
                offset += 4;
            }
            //

            pinnedArr.Free();
        }
    }

    public struct st_adc_raw_data2 // 0xD9
    {
        public uint SamplingCount;
        public uint PointInCycle;
        public float DDSFrequency;

        //24.12.16 1024 -> 262144 변경 lhw
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 262144)]
        public float[] VACSamples;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 262144)]
        public float[] IACSamples;

        public st_adc_raw_data2(byte init)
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

        public void ToWritePtr(byte[] Arr, bool byteFlag = false)
        {
            GCHandle pinnedArr = GCHandle.Alloc(Arr, GCHandleType.Pinned);

            //24.12.16 마샬에서 하위로 변경. lhw
            //this = (st_adc_raw_data2)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_adc_raw_data2));

            int offset = 0;

            SamplingCount = BitConverter.ToUInt32(Arr, offset); //Sampling Number 2byte
            offset += 4;

            PointInCycle = BitConverter.ToUInt32(Arr, offset);  //Sampling Count
            offset += 4;

            DDSFrequency = BitConverter.ToSingle(Arr, offset);
            offset += 4;

            VACSamples = new float[SamplingCount];
            IACSamples = new float[SamplingCount];

            for (int i = 0; i < SamplingCount; i++)
            {
                VACSamples[i] = BitConverter.ToSingle(Arr, offset);
                offset += 4;
            }

            for (int i = 0; i < SamplingCount; i++)
            {
                IACSamples[i] = BitConverter.ToSingle(Arr, offset);
                offset += 4;
            }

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
        //2025.07.16 Range 조건 변경 lhw - 정덕주C

        public byte Range;  // 1 : 2A
                            // 2 : 400mA
                            // 3 : 200mA
                            // 4 : 40mA
                            // 5 : 10mA

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] Padding;

        public st_range_cond(byte init)
        {
            Range = 5;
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
