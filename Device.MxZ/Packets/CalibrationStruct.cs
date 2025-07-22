using System;
using System.Runtime.InteropServices;

namespace Mintech.Device.MxZ.Packets
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_calib_temperature_data     // Set 0xE4, Get 0xE5
    {
        public float TemperatureFactor;

        public st_calib_temperature_data(byte init)
        {
            TemperatureFactor = 0;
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
            this = (st_calib_temperature_data)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_calib_temperature_data));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_calib_dds_data
    {
        public float MainDDSFactor;
        public st_calib_dds_data(byte init)
        {
            MainDDSFactor = 0;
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
            this = (st_calib_dds_data)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_calib_dds_data));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_calib_ac_adc_data2
    {
        public float Factor;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
        public float[] CoeffR;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
        public float[] CoeffL;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
        public float[] CoeffC;

        public st_calib_ac_adc_data2(byte init)
        {
            Factor = 0;
            CoeffR = new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f };
            CoeffL = new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f };
            CoeffC = new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f };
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
            this = (st_calib_ac_adc_data2)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_calib_ac_adc_data2));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_calib_ac_adc_data
    {
        public st_calib_ac_adc_data2 VAC1OffsetFactor;
        public st_calib_ac_adc_data2 VAC1GainFactor;
        public st_calib_ac_adc_data2 IAC1OffsetFactor;
        public st_calib_ac_adc_data2 IAC1GainFactor;
        public float VI1PhaseCorrection;

        public st_calib_ac_adc_data2 VAC2OffsetFactor;
        public st_calib_ac_adc_data2 VAC2GainFactor;
        public st_calib_ac_adc_data2 IAC2OffsetFactor;
        public st_calib_ac_adc_data2 IAC2GainFactor;
        public float VI2PhaseCorrection;

        public st_calib_ac_adc_data2 VAC3OffsetFactor;
        public st_calib_ac_adc_data2 VAC3GainFactor;
        public st_calib_ac_adc_data2 IAC3OffsetFactor;
        public st_calib_ac_adc_data2 IAC3GainFactor;
        public float VI3PhaseCorrection;

        public st_calib_ac_adc_data2 VAC4OffsetFactor;
        public st_calib_ac_adc_data2 VAC4GainFactor;
        public st_calib_ac_adc_data2 IAC4OffsetFactor;
        public st_calib_ac_adc_data2 IAC4GainFactor;
        public float VI4PhaseCorrection;

        //2025.06.24 lhw 추가
        public st_calib_ac_adc_data2 VAC5OffsetFactor;
        public st_calib_ac_adc_data2 VAC5GainFactor;
        public st_calib_ac_adc_data2 IAC5OffsetFactor;
        public st_calib_ac_adc_data2 IAC5GainFactor;
        public float VI5PhaseCorrection;

        public st_calib_ac_adc_data(byte init)
        {
            VAC1OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC1GainFactor = new st_calib_ac_adc_data2(0);
            VAC1GainFactor.Factor = 1.0f;
            IAC1OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC1GainFactor = new st_calib_ac_adc_data2(0);
            IAC1GainFactor.Factor = 1.0f;
            VI1PhaseCorrection = 0;

            VAC2OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC2GainFactor = new st_calib_ac_adc_data2(0);
            VAC2GainFactor.Factor = 1.0f;
            IAC2OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC2GainFactor = new st_calib_ac_adc_data2(0);
            IAC2GainFactor.Factor = 1.0f;
            VI2PhaseCorrection = 0;

            VAC3OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC3GainFactor = new st_calib_ac_adc_data2(0);
            VAC3GainFactor.Factor = 1.0f;
            IAC3OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC3GainFactor = new st_calib_ac_adc_data2(0);
            IAC3GainFactor.Factor = 1.0f;
            VI3PhaseCorrection = 0;

            VAC4OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC4GainFactor = new st_calib_ac_adc_data2(0);
            VAC4GainFactor.Factor = 1.0f;
            IAC4OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC4GainFactor = new st_calib_ac_adc_data2(0);
            IAC4GainFactor.Factor = 1.0f;
            VI4PhaseCorrection = 0;

            //2025.06.24 lhw 추가
            VAC5OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC5GainFactor = new st_calib_ac_adc_data2(0);
            VAC5GainFactor.Factor = 1.0f;
            IAC5OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC5GainFactor = new st_calib_ac_adc_data2(0);
            IAC5GainFactor.Factor = 1.0f;
            VI5PhaseCorrection = 0;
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
            this = (st_calib_ac_adc_data)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_calib_ac_adc_data));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_calib_dc_adc_data
    {
        public float VDCOffsetFactor;
        public float VDCGainFactor;
        public float VDCTempFactor;

        public st_calib_dc_adc_data(byte init)
        {
            VDCOffsetFactor = 0;
            VDCGainFactor = 1.0f;
            VDCTempFactor = 1.0f;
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
            this = (st_calib_dc_adc_data)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_calib_dc_adc_data));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_calib_eis_data2
    {
        public float Frequency;
        public float ZRealCoeff;
        public float ZImaginaryCoeff;
        public float ZMagnitudeCoeff;
        public float ZPhaseCoeff;
        public float N1;
        public float N2;
        public float N3;
        public float D1;
        public float D2;
        public float D3;

        public st_calib_eis_data2(byte init)
        {
            Frequency = 1.0f;
            ZRealCoeff = 1.0f;
            ZImaginaryCoeff = 1.0f;
            ZMagnitudeCoeff = 1.0f;
            ZPhaseCoeff = 1.0f;
            N1 = 1.0f;
            N2 = 1.0f;
            N3 = 1.0f;
            D1 = 1.0f;
            D2 = 1.0f;
            D3 = 1.0f;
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
            this = (st_calib_eis_data2)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_calib_eis_data2));
            pinnedArr.Free();
        }
    }

    public struct st_calib_eis_data
    {
        //2025 07 22 lhw 12 -> 15로 Size 변경 lhw

        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
        public st_calib_eis_data2[] EisFactors;

        public st_calib_eis_data(byte init)
        {
            EisFactors = new st_calib_eis_data2[15];
            //for(int i = 0; i < 12; i++)
            for (int i = 0; i < 15; i++)
            {
                EisFactors[i] = new st_calib_eis_data2(0);
            }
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
            this = (st_calib_eis_data)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_calib_eis_data));
            pinnedArr.Free();
        }
    }
}
