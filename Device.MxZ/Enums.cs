using System.ComponentModel;

namespace Mintech.Device.MxZ
{    
    // st_test_status: Type
    public enum TestType
    {
        [Description("None")]
        None = 0,
        [Description("Procedure")]
        Procedure = 1,
        [Description("Single")]
        Single = 2,
        [Description("Other")]
        Other = 3
    }

    // st_test_status: Test
    public enum State
    {
        [Description("Ready")]
        None = 0,
        [Description("Testing")]
        Run = 1,
        [Description("Finishing")]
        Finishing = 2,
        [Description("Stopping")]
        Stopping = 3,
        [Description("NoiseChecking")]
        NCRun = 4,
        [Description("OverTemp")]
        OverTemp = 5,
        [Description("Fail")]
        Fail = 6,
        [Description("NotReady")]
        NotReady = 7,
        [Description("ControlFail")]
        ContFail = 18
    }

    // Test Status: Step
    public enum TestState
    {
        [Description("None")]
        None = 0,
        [Description("Begin")]
        Begin = 1,
        [Description("Load On")]
        LoadOn = 2,
        [Description("DC On")]
        DCOn = 3,
        [Description("On Delay")]
        OnDelay = 4,
        [Description("Init EIS")]
        InitEIS = 5,
        [Description("Step Ready")]
        StepReady = 6,
        [Description("Step ING")]
        StepIng = 7,
        [Description("FFT")]
        DoFFT = 8,
        [Description("EisStop")]
        EisStop = 9,
        [Description("Load Off")]
        LoadOff = 10,
        [Description("Finished")]
        Finished = 11,
    }

    // Test Status Error
    public enum TestError
    {
        [Description("None")]
        None = 0,
        [Description("Unknown Error")]
        Unknown = 255,
    }

    public enum CurrentRange
    {
        //[Description("4A")]
        //I4A = 1,
        //[Description("2A")]
        //I2A = 2,
        //[Description("400㎃")]
        //I400mA = 3,
        //[Description("200㎃")]
        //I200mA = 4,

        ////2025.06.24 lhw 추가 -> 요청자 정덕주C
        //[Description("100㎃")]
        //I100mA = 5

        //2025.07.16 문구 변경
        [Description("2A")]
        I4A = 1,
        [Description("400mA")]
        I2A = 2,
        [Description("200㎃")]
        I400mA = 3,
        [Description("40㎃")]
        I200mA = 4,
        [Description("10㎃")]
        I100mA = 5
    }

    public enum FWUpdateMethod
    {
        [Description("INITIATE")]
        FOTA_IMAGE_TRANSFER_INITIATE = 1,   // Firmware Update 전송 초기화
        [Description("IMAGE TRANSFER")]
        FOTA_IMAGE_BLOCK_TRANSFER = 2,      // Firmware Image 전송
        [Description("IMAGE VERIFY")]
        FOTA_IMAGE_VERIFY = 3,              // Firmware Image 검증
        [Description("IMAGE ACTIVATE")]
        FOTA_IMAGE_ACTIVATE = 4             // Firmware 실행
    }

    public enum FWFileType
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
}
