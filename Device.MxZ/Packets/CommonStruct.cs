using System;
using System.Runtime.InteropServices;

namespace Mintech.Device.MxZ.Packets
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_ACIA_Info // 0xD0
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

        public UInt32 FWBuildTime; //HEX UNIX Time(Second);
        public UInt32 MemoryMapInfo; //HEX Version;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] IP; //HEX;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] SubNetmask; //HEX;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Gateway; //HEX;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] DNS; //HEX;
        public UInt16 TCPPort; //HEX;
        public UInt16 UDPPort; // uint16_t	2	HEX;
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_instantaneous_data     // 0xD9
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
    public struct st_adc_raw_data     // 0xD9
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
        public float ADCDataRate; // 0.01~921600

        public st_adc_cond(byte init)
        {
            ADCFilter = 0;
            ADCDataRate = 0;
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
}
