using System;
using System.Runtime.InteropServices;

namespace Mintech.Device.MxZ.Packets
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_acia_info // 0xD0 Get ACIA Information
    {
        public st_fw_info FWDetailInfo;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] ModelName; //ASCII MBT-1000, ABT-500Z
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] SerialNumber; //ASCII XX-XXXX-123456789 (사내 규격);
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
        public byte[] TechnicalSpec; //ASCII 상세 사양(전기적 사양, 정밀도, 인증정보 등등);
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public byte[] Memo;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] HWVersion; //ASCII;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] Password; //ASCII;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] IP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] SubNetmask;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Gateway;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] DNS;
        public UInt16 TCPPort;
        public UInt16 UDPPort;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] BootloaderInfo; //ASCII;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] BootloaderVersion; //ASCII;
        public UInt32 BootloaderBuildTime; //HEX UNIX Time(Second);
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] FWInfo;   //ASCII;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] FWVersion; //ASCII;
        public UInt32 FWBuildTime;      // UNIX Time(Second);
        public UInt32 MemoryMapInfo;    // Version;


        public st_acia_info(byte init)
        {
            FWDetailInfo = new st_fw_info(0);

            ModelName = new byte[64];
            SerialNumber = new byte[32];
            TechnicalSpec = new byte[512];
            Memo = new byte[128];
            HWVersion = new byte[32];
            Password = new byte[32];

            IP = new byte[4];
            SubNetmask = new byte[4];
            Gateway = new byte[4];
            DNS = new byte[4];
            TCPPort = 0;
            UDPPort = 0;

            BootloaderInfo = new byte[64];
            BootloaderVersion = new byte[32];
            BootloaderBuildTime = 0;
            FWInfo = new byte[64];
            FWVersion = new byte[32];

            FWBuildTime = 0;
            MemoryMapInfo = 0;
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
    public struct st_fw_info
    {
        public uint ImageFileType;      // 1 : Download Application
                                        // 2 : Download Bootloader
                                        // 3 : Download Library
                                        // 4 : Factory Application
                                        // 5 : Factory Bootloader
                                        // 6 : Factory Library
        public uint FileLocation;       // 파일 저장 위치
                                        // 0 : 사용하지 않음
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public byte[] FileName;         // ASCII 이미지 이름
        public uint FileLength;         // 이미지 크기
        public uint ModificationDate;   // 최종 이미지 생성 or 전송 시간(UNIX Time)
        public uint UpdateDate;         // HEX 이미지 적용 일자(UNIX Time)
                                        // 0 : 즉시 적용
        public uint FileCheckSum;       // 이미지 체크섬(CRC-32)
        // 사용자 정보(868 byte)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] Copyright;        // UTF-8     민테크
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] Department;       // UTF-8     MZ-21
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] Author;           // UTF-8     최기학
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public byte[] Project;          // UTF-8     충북 TP 납품
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public byte[] ProductName;      // UTF-8     MFZ-H_4A
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public byte[] Specification;    // UTF-8     MxZ_H 통신 프로토콜 V0.1.5
        public uint CreationDate;       // UNIX Time 메인 라인 이미지 생성 시간()
        public uint ReleaseDate;        // UNIX Time 이미지 배포 일자()
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
        public byte[] Commit;           // HEX       Commit ID
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 292)]
        public byte[] Memo;             // UTF-8     기타 정보
        // 향후 사용(1024 byte)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
        public byte[] Padding;
        // 체크섬(4 byte)
        public uint HeaderCheckSum;     // HEX       Header 체크섬(CRC-32, File Type ~Memo)

        public st_fw_info(int init)
        {
            ImageFileType = 0;
            FileLocation = 0;
            FileName = new byte[128];
            FileLength = 0;
            ModificationDate = 0;
            UpdateDate = 0;
            FileCheckSum = 0;
            Copyright = new byte[64];
            Department = new byte[64];
            Author = new byte[16];
            Project = new byte[128];
            ProductName = new byte[128];
            Specification = new byte[128];
            CreationDate = 0;
            ReleaseDate = 0;
            Commit = new byte[40];
            Memo = new byte[292];
            Padding = new byte[1024];
            HeaderCheckSum = 0;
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
            this = (st_fw_info)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(st_fw_info));
            pinnedArr.Free();
        }
    }

    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct st_manufacturing_info // 0xE2 Set Manufacturing information
    {                                   // 0xE3 Get Manufacturing information
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] ModelName;        // ASCII: MBT-1000, ABT-500Z
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] SerialNumber;     // ASCII: XX-XXXX-123456789 (사내 규격)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
        public byte[] TechnicalSpec;    // UTF-8: 상세 사양(전기적 사양, 정밀도, 인증정보 등등)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public byte[] Memo;             // UTF-8
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] HWVersion;        // UTF-8
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] Password;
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
            ModelName = new byte[64];
            SerialNumber = new byte[32];
            TechnicalSpec = new byte[512];
            Memo = new byte[128];
            HWVersion = new byte[32];
            Password = new byte[32];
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
