using System;
using System.Runtime.InteropServices;

namespace Mintech.Device.MxZ.Packets
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_manufacturing_info // 0xE2 Set Manufacturing information
    {                                   // 0xE3 Get Manufacturing information
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] ModelName; // ASCII: MBT-1000, ABT-500Z
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public char[] SerialNumber; // ASCII: XX-XXXX-123456789 (사내 규격)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
        public char[] TechnicalSpec; // ASCII: 상세 사양(전기적 사양, 정밀도, 인증정보 등등)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public char[] Memo; // ASCII
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public char[] Password;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] IP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] SubNetmask;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Gateway;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] DNS;
        public Int16 TCPPort1;
        public Int16 TCPPort2;

        public st_manufacturing_info(int init)
        {
            ModelName = new char[64]; // ASCII: MBT-1000, ABT-500Z
            SerialNumber = new char[32]; // ASCII: XX-XXXX-123456789 (사내 규격)
            TechnicalSpec = new char[512]; // ASCII: 상세 사양(전기적 사양, 정밀도, 인증정보 등등)
            Memo = new char[128]; // ASCII
            Password = new char[32];
            IP = new byte[4];
            SubNetmask = new byte[4];
            Gateway = new byte[4];
            DNS = new byte[4];
            TCPPort1 = 0;
            TCPPort2 = 0;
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
            this = (st_manufacturing_info)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_manufacturing_info));
            pinnedArr.Free();
        }
    }
}
