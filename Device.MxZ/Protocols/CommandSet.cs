namespace Mintech.Device.MxZ
{
    public static class CommandSet
    {
        #region Legacy Commands
        public const byte CMD_GET_RDNAND = 0x05;

        public const byte CMD_ERASE_NAND = 0x30;
        public const byte CMD_PROG_NAND = 0x31;
        public const byte CMD_REFRESH_WEBSITE = 0x35;

        public const byte GET_CONN_INFO = 0x60;
        public const byte GET_SYSTEM_INFO = 0x61;
        public const byte SET_CONN_INFO = 0x62;
        public const byte SAVE_CONN_INFO = 0x64;
        public const byte GET_CONN_STAT = 0x65;

        public const byte START_DEVICE = 0x78;
        public const byte STOP_DEVICE = 0x79;
        public const byte CHK_NOISE = 0x7A;
        public const byte ENABLE_COMM_TIMEOUT = 0x7B;

        public const byte RESET_SET_FPGA_ICE = 0x90;
        public const byte RESET_CLR_FPGA_ICE = 0x91;
        public const byte CONN_FPGA_PROM = 0x92;
        public const byte CLOSE_FPGA_PROM = 0x93;
        public const byte EREASE_FPGA_PROM = 0x94;
        public const byte PROG_FPGA_PROM = 0x95;
        public const byte READ_FPGA_PROM = 0x96;

        public const byte READ_DATA = 0xA0;

        public const byte GET_RNGINFO = 0xA6;
        public const byte SET_RNGINFO = 0xA7;
        public const byte SAVE_RNGINFO = 0xAA;
        public const byte TEST_COMM = 0xAB;
        public const byte INIT_RNGINFO = 0xAC;

        public const byte GET_DDSCLK = 0xB1;
        public const byte SET_DDSCLK = 0xB2;
        public const byte GET_DDSSIG = 0xB3;
        public const byte SET_DDSSIG = 0xB4;
        public const byte GET_RTD_CFG = 0xB5;
        public const byte SET_RTD_CFG = 0xB6;
        public const byte GET_RTD_DTA = 0xB7;

        public const byte GET_DEV_DO = 0xB8;
        public const byte SET_DEV_DO = 0xB9;
        public const byte GET_AC_ADC_CFG = 0xBA;
        public const byte SET_AC_ADC_CFG = 0xBB;
        public const byte GET_AC_ADC_DATA = 0xBC;
        public const byte GET_VDC_ADC_DATA = 0xBD;
        public const byte SET_VDC_RNG = 0xBE;

        public const byte GET_COND_EIS = 0xC0;
        public const byte SET_COND_EIS = 0xC1;
        public const byte GET_STAT_EIS = 0xC2;
        public const byte GET_RAWVAL_EIS = 0xC3;
        public const byte GET_DATA_EIS = 0xC4;
        #endregion Legacy Commands

        public const byte GET_ACIA_INFORMATION                  = 0xD0;
	    public const byte GET_ACIA_STATUS                       = 0xD1;
	    public const byte SET_EIS_TEST_PROCEDURE_CONDITION      = 0xD2;
	    public const byte GET_EIS_TEST_PROCEDURE_CONDITION      = 0xD3;
	    public const byte GET_EIS_TEST_PROCEDURE_RESULT         = 0xD4;
	    public const byte SET_EIS_TEST_SINGLE_STEP_CONDITION    = 0xD5;
	    public const byte GET_EIS_TEST_SINGLE_STEP_CONDITION    = 0xD6;
	    public const byte GET_EIS_TEST_SINGLE_STEP_RESULT       = 0xD7;
        public const byte GET_INSTANTANEOUS_DATA                = 0xD8;
        public const byte GET_ADC_RAW_DATA                      = 0xD9;
        public const byte SET_DDS_COND                          = 0xDA;
        public const byte SET_ADC_COND                          = 0xDB;
        public const byte SET_RANGE_COND                        = 0xDC;
        public const byte SET_RTC                               = 0xDE;
        public const byte GET_RTC                               = 0xDF;
        public const byte SET_COM_PORT_SETTING                  = 0xDD;
        public const byte ACTION_COMMAND                        = 0XE0;
        public const byte GET_LOG                               = 0XE1;
        public const byte SET_MANUFACTURING_INFORMATION         = 0xE2;
        public const byte GET_MANUFACTURING_INFORMATION         = 0xE3;
        public const byte SET_CALIBRATION_TEMPERATURE           = 0xE4;
	    public const byte GET_CALIBRATION_TEMPERATURE           = 0xE5;
	    public const byte SET_CALIBRATION_DDS                   = 0xE6;
	    public const byte GET_CALIBRATION_DDS                   = 0xE7;
	    public const byte SET_CALIBRATION_AC_ADC                = 0xE8;
	    public const byte GET_CALIBRATION_AC_ADC                = 0xE9;
	    public const byte SET_CALIBRATION_DC_ADC                = 0xEA;
	    public const byte GET_CALIBRATION_DC_ADC                = 0xEB;
	    public const byte SET_CALIBRATION_EIS                   = 0xEC;
        public const byte GET_CALIBRATION_EIS                   = 0xED;
		public const byte SET_FIRMWARE_UPDATE_IMAGE             = 0xEE;
		public const byte ACTION_FIRMWARE_UPDATE_METHOD         = 0xEF;
        public const byte GET_ADC_RAW_DATA2                     = 0xF9;
    }
}
