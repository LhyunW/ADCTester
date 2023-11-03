using System;
using System.Runtime.InteropServices;
using System.Diagnostics;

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
                return Convert(dtNow);
            }
        }

        //public UnixTime(long secondsSinceEpoch)
        //{
        //    SecondsSinceEpoch = secondsSinceEpoch;
        //}

        public static st_rtc_t Convert(DateTime dateTime)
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

        public DateTime ToDateTime()
        {
            var res = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(RTC);
            res.AddMilliseconds(RTC_US / 1000);
            return res;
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
