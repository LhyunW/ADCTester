using System.ComponentModel;

namespace Mintech.Device.MxZ
{

    public enum eDeviceType
    {
        [Description("Battery Cycler")]
        NotAssigned,
        [Description("FuelCellSystem")]
        SMART,
        [Description("Impedance Meter")]
        ZIM,
    }

    public enum State
    {
        [Description("N/A")]
        NotAssigned,
        [Description("Ready")]
        Idle,
        [Description("Measuring impedance")]
        Running,
        [Description("Measurement termination")]
        Finished,
        [Description("Manually stopped")]
        Stopped,
        [Description("Measuring noise level")]
        RunningNoiseLevel,
        [Description("Over Temp")]
        DetectedOverTemperatue,
        [Description("Fail")]
        DetectedFaild,
        [Description("Not Rdy")]
        DetectedNotYetReady,
        [Description("Err 8")]
        DetecteNoZIM,
        [Description("Err 9")]
        DetecteRefreshVAC,
        [Description("Err 16")]
        DetecteNotYetCalibrated,
        [Description("Err 17")]
        DetecteErrorCommZIM,
        [Description("Fail Ctrl")]
        DetecteFailedControl,
    }

    public enum VoltageRange
    {
        [Description("Auto")]
        NotAssigned = -1,
        [Description("1000 V")]
        V1000 = 0,
        [Description("100 V")]
        V100 = 1,
    }

    public enum CurrentRange
    {
        [Description("Auto")]
        NotAssigned = -1,
        [Description("2 A")]
        I2A = 0,
        [Description("400 ㎃")]
        I400mA = 1,
        [Description("200 ㎃")]
        I200mA = 2,
        [Description("40 ㎃")]
        I40mA = 3,
        [Description("20 ㎃")]
        I20mA = 4,
        [Description("4 ㎃")]
        I4mA = 5,
        [Description("2 ㎃")]
        I2mA = 6,
        [Description("400 ㎂")]
        I400uA = 7,
    }
}
