using System;
using System.Runtime.InteropServices;
using System.Diagnostics;

using Mintech.Device.MxZ.Utilities;
namespace Mintech.Device.MxZ.Packets
{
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

        public static st_rtc_t Now
        {
            get
            {
                var dtNow = DateTime.Now;
                return Util.DatetimeToUnixTime(dtNow);
            }
        }

        public DateTime ToDateTime()
        {
            return Util.UnixTimeToDateTime(this);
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
    public struct st_eis_test_procedure_condition // 0xD2 Set EIS Test Procedure Condition
    {                                             // 0xD3 Get EIS Test Procedure Condition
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
    public struct st_eis_test_procedure_result // 0xD4 Get EIS Test Procedure Result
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
        public Int16 FinStepIdx;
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
            FinStepIdx = -1;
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
        public float ZPhaseDegree;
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
            ZPhaseDegree = 0;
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

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_instantaneous_data //(CMD : 0xD8) Get Instantaneous Data
    {
        public st_rtc_t TimeStamp;  // rtc_t 8 rtc_t = RTC UNIX Time(4 bytes) + us(4 byte)
        public uint StepDuration;   // uint32_t 4 HEX ms
        public uint DDSMode;        // uint32_t 4 HEX
                                    // 1 : Triangle
                                    // 2 : Sine
                                    // 3 : Square
        public float DDSFrequency;  // float32_t 4 HEX 0 ~ 1000000
        public float DDSPhase;      // float32_t 4 HEX 0 ~ 360
        public uint ADCFilter;      // uint32_t 4 HEX
                                    // 0 : Wideband filter
                                    // 1 : Wideband filter BW 433khz
                                    // 2 : Sinc6 filter
                                    // 3 : Sinc3 filter
                                    // 4 : Sinc3 filter with 50 Hz and 60 Hz rejection
        public float ADCFrequency;  // float32_t 4	HEX	0.01~20000	Hz
        public float ADCDataRate;   // float32_t 4	HEX	0.01~921600
        public uint SHDN;           // uint32_t 4	HEX
                                    // 0 : Off(Disconnect)
                                    // 1 : On(Connect)
        public float Temperature;    // uint32_t 4	HEX
        public byte EISMethod;      // uint8_t 1	HEX
                                    // 1 : Normal
                                    // 2 : FFT
                                    // 3 : LIA
                                    // 4 : FFT + LIA
        public byte Range;          // uint8_t1	HEX	1~4
                                    // 1 : 4A
                                    // 2 : 2A
                                    // 3 : 400mA
                                    // 4 : 200mA
        public ushort Padding;            // uint8_t	2
        public ushort SamplingNumber;   // uint16_t	2 HEX 1024 Step 계산을 위한 ADC 샘플링 개수
        public ushort SamplingCount;    // uint16_t	2 HEX 1 Cycle 샘플링 개수
        public float VACOffset;         // float32_t 4 HEX mV
        public float VACRMS;            // float32_t 4 HEX mVrms
        public float VACTHD;            // float32_t 4 HEX %
        public float VACPlusPeak;       // float32_t 4 HEX mV
        public float VACMinusPeak;      // float32_t 4 HEX mV
        public float IACOffset;         // float32_t 4 HEX mV
        public float IACRMS;            // float32_t 4 HEX mVrms
        public float IACTHD;            // float32_t 4 HEX %
        public float IACPlusPeak;       // float32_t 4 HEX mV
        public float IACMinusPeak;      // float32_t 4 HEX mV
        public float ZReal;             // float32_t 4 HEX
        public float ZImaginary;        // float32_t 4 HEX
        public float ZMagnitude;        // float32_t 4 HEX mΩ
        public float ZPhase;            // float32_t 4 HEX
        public float VDCBegin;          // float32_t 4 HEX
        public float VDCEnd;            // float32_t 4 HEX
        public float VDCMax;            // float32_t 4 HEX
        public float VDCMin;            // float32_t 4 HEX
        public float VDCRMS;            // float32_t 4 HEX
        public uint ADCCaptureTime;     // uint32_t 4 HEX us
        public uint ADCConversionTime;  // uint32_t 4 HEX us
        public uint ADCCorrectionTime;  // uint32_t 4 HEX us
        public uint EISStableTime;      // uint32_t 4 HEX us
        public uint EISTestTime;        // uint32_t 4 HEX ms
        public uint EISCalcTime;        // uint32_t 4 HEX us
        public uint EISCorrectionTime;  // uint32_t 4 HEX us


        public st_instantaneous_data(byte init)
        {
            TimeStamp = new st_rtc_t(0);
            StepDuration = 0;
            DDSMode = 0;
            DDSFrequency = 0;
            DDSPhase = 0;
            ADCFilter = 0;
            ADCFrequency = 0;
            ADCDataRate = 0;
            SHDN = 0;
            Temperature = 0;
            EISMethod = 0;
            Range = 0;
            Padding = 0;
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
            VDCBegin = 0;
            VDCEnd = 0;
            VDCMax = 0;
            VDCMin = 0;
            VDCRMS = 0;
            ADCCaptureTime = 0;
            ADCConversionTime = 0;
            ADCCorrectionTime = 0;
            EISStableTime = 0;
            EISTestTime = 0;
            EISCalcTime = 0;
            EISCorrectionTime = 0;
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
            this = (st_instantaneous_data)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_instantaneous_data));
            pinnedArr.Free();
        }
    }
}
