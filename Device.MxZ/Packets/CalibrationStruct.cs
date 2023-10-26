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
            CoeffR = new float[6];
            CoeffL = new float[6];
            CoeffC = new float[6];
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

        public st_calib_ac_adc_data(byte init)
        {
            VAC1OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC1GainFactor = new st_calib_ac_adc_data2(0);
            IAC1OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC1GainFactor = new st_calib_ac_adc_data2(0);
            VI1PhaseCorrection = 0;

            VAC2OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC2GainFactor = new st_calib_ac_adc_data2(0);
            IAC2OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC2GainFactor = new st_calib_ac_adc_data2(0);
            VI2PhaseCorrection = 0;

            VAC3OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC3GainFactor = new st_calib_ac_adc_data2(0);
            IAC3OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC3GainFactor = new st_calib_ac_adc_data2(0);
            VI3PhaseCorrection = 0;

            VAC4OffsetFactor = new st_calib_ac_adc_data2(0);
            VAC4GainFactor = new st_calib_ac_adc_data2(0);
            IAC4OffsetFactor = new st_calib_ac_adc_data2(0);
            IAC4GainFactor = new st_calib_ac_adc_data2(0);
            VI4PhaseCorrection = 0;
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
            VDCGainFactor = 0;
            VDCTempFactor = 0;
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

        public st_calib_eis_data2(byte init)
        {
            Frequency = 0;
            ZRealCoeff = 0;
            ZImaginaryCoeff = 0;
            ZMagnitudeCoeff = 0;
            ZPhaseCoeff = 0;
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
        st_calib_eis_data2 EisFactor00;
        st_calib_eis_data2 EisFactor01;
        st_calib_eis_data2 EisFactor02;
        st_calib_eis_data2 EisFactor10;
        st_calib_eis_data2 EisFactor11;
        st_calib_eis_data2 EisFactor12;
        st_calib_eis_data2 EisFactor20;
        st_calib_eis_data2 EisFactor21;
        st_calib_eis_data2 EisFactor22;
        st_calib_eis_data2 EisFactor30;
        st_calib_eis_data2 EisFactor31;
        st_calib_eis_data2 EisFactor32;

        public st_calib_eis_data(byte init)
        {
            EisFactor00 = new st_calib_eis_data2(0);
            EisFactor01 = new st_calib_eis_data2(0);
            EisFactor02 = new st_calib_eis_data2(0);
            EisFactor10 = new st_calib_eis_data2(0);
            EisFactor11 = new st_calib_eis_data2(0);
            EisFactor12 = new st_calib_eis_data2(0);
            EisFactor20 = new st_calib_eis_data2(0);
            EisFactor21 = new st_calib_eis_data2(0);
            EisFactor22 = new st_calib_eis_data2(0);
            EisFactor30 = new st_calib_eis_data2(0);
            EisFactor31 = new st_calib_eis_data2(0);
            EisFactor32 = new st_calib_eis_data2(0);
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
