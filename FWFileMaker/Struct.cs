using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.ComponentModel;

namespace FileUpdateTest
{
    public enum FileType
    {
        [Description("Download Application")]
        DownloadApplication = 1,    // Download Application
        [Description("Download Bootloader")]
        DownloadBootloader = 2,     // Download Bootloader
        [Description("Download Library")]
        DownloadLibrary = 3,        // Download Library
        [Description("Factory Application")]
        FactoryApplication = 4,     // Factory Application
        [Description("Factory Bootloader")]
        FactoryBootloader = 5,      // Factory Bootloader
        [Description("Factory Library")]
        FactoryLibrary = 6          // Factory Library
    }


    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MxZImageStruct
    {
        public uint FileType;           // 1 : Download Application
                                        // 2 : Download Bootloader
                                        // 3 : Download Library
                                        // 4 : Factory Application
                                        // 5 : Factory Bootloader
                                        // 6 : Factory Library
        public uint FileLocation;       // 파일 저장 위치
                                        // 0 : 사용하지 않음
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public char[] FileName;         // ASCII 이미지 이름
        public uint FileLength;         // 이미지 크기
        public uint ModificationDate;   // 최종 이미지 생성 or 전송 시간(UNIX Time)
        public uint UpdateDate;         // HEX 이미지 적용 일자(UNIX Time)
                                        // 0 : 즉시 적용
        public uint FileCheckSum;       // 이미지 체크섬(CRC-32)
        // 사용자 정보(868 byte)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] Copyright;        // UTF-8     민테크
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] Department;       // UTF-8     MZ-21
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public char[] Author;           // UTF-8     최기학
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public char[] Project;          // UTF-8     충북 TP 납품
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public char[] ProductName;      // UTF-8     MFZ-H_4A
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public char[] Specification;    // UTF-8     MxZ_H 통신 프로토콜 V0.1.5
        public uint CreationDate;       // UNIX Time 메인 라인 이미지 생성 시간()
        public uint ReleaseDate;        // UNIX Time 이미지 배포 일자()
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
        public byte[] Commit;           // HEX       Commit ID
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 292)]
        public char[] Memo;             // UTF-8     기타 정보
        // 향후 사용(1024 byte)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
        public char[] Padding;
        // 체크섬(4 byte)
        public uint HeaderCheckSum;     // HEX       Header 체크섬(CRC-32, File Type ~Memo)

        public MxZImageStruct(int init)
        {
            FileType = 0;
            FileLocation = 0;
            FileName = new char[128];
            FileLength = 0;
            ModificationDate = 0;
            UpdateDate = 0;
            FileCheckSum = 0;
            Copyright = new char[64];
            Department = new char[64];
            Author = new char[16];
            Project = new char[128];
            ProductName = new char[128];
            Specification = new char[128];
            CreationDate = 0;
            ReleaseDate = 0;
            Commit = new byte[40];
            Memo = new char[292];
            Padding = new char[1024];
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
            this = (MxZImageStruct)Marshal.PtrToStructure(pinnedArr.AddrOfPinnedObject(), typeof(MxZImageStruct));
            pinnedArr.Free();
        }
    }
}
