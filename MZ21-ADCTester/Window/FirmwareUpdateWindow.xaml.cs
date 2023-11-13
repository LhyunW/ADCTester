using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;
using System.ComponentModel;
using System.Windows.Threading;
using System.Diagnostics;

using Mintech.Device;
using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

namespace MZ21_ADCTester
{
    /// <summary>
    /// FirmwareUpdateWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class FirmwareUpdateWindow : Window
    {
        enum UpdateState
        {
            [Description("IDLE")]
            IDLE,
            [Description("INITIATE")]
            INITIATE,               // Firmware Update 전송 초기화
            [Description("IMAGE TRANSFER")]
            TRANSFER,               // Firmware Image 전송
            [Description("IMAGE VERIFY")]
            VERIFY,                 // Firmware Image 검증
            [Description("IMAGE ACTIVATE")]
            ACTIVATE,                // Firmware 실행
            [Description("Finished")]
            FINISHED,               // Firmware Update 완료
            [Description("Error Occured")]
            ERROR                   // Error
        }

        MxZCom _mxzComm;
        UpdateState _state;

        public FirmwareUpdateWindow()
        {
            InitializeComponent();
        }

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            int port;
            if (!int.TryParse(TBTcpPort.Text, out port))
            {
                TBTcpPort.Text = "" + Properties.Settings.Default.TCPPort;
                return;
            }

            if (_mxzComm == null || !_mxzComm.IsConnected)
            {
                _mxzComm = new MxZCom();
                if (_mxzComm.Connect(TBHostName.Text, port))
                {
                    Properties.Settings.Default.TCPHostName = TBHostName.Text;
                    Properties.Settings.Default.TCPPort = port;
                    Properties.Settings.Default.Save();

                    DisableConUI(true);
                    _mxzComm.WriteData(st_rtc_t.Now);
                }
            }
            else
            {
                DisableConUI(false);
                _mxzComm.Disconnect();
            }
        }

        private void DisableConUI(bool disable)
        {
            if (disable)
            {
                BtnConnect.Content = "Disconnect";
                TBHostName.IsEnabled = false;
                TBTcpPort.IsEnabled = false;
                BtnStartUpdate.IsEnabled = true;
            }
            else
            {
                BtnConnect.Content = "Connect";
                TBHostName.IsEnabled = true;
                TBTcpPort.IsEnabled = true;
                BtnStartUpdate.IsEnabled = false;
            }
        }

        private void Window_Unloaded(object sender, RoutedEventArgs e)
        {
            _mxzComm?.Disconnect();
        }

        private void BtnOpenFW_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.CheckFileExists = true;
            //dlg.Filter = "CSV 파일|*.csv";
            dlg.Multiselect = false;

            Nullable<bool> result = dlg.ShowDialog();
            if (result == true)
            {
                _fileName = dlg.FileNames[0];

                //fileInfo.Length;
                //_loadedReference = Util.ParseData(fileName);
                //if (_loadedReference == null)
                //{
                //    MessageBox.Show(@"파일에 문제가있어 불러오지 못했습니다.");
                //    return;
                //}

                FileInfo fileInfo = new FileInfo(_fileName);

                LbFilePath.Content = _fileName;
                LbFileSize.Content = (fileInfo.Length / 1000) + "kb";
            }
        }

        DispatcherTimer _timer;
        string _fileName;
        FileStream _fileStream;
        int _blockSize;
        private void BtnStartUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_state == UpdateState.FINISHED || _state == UpdateState.ERROR
                || _state == UpdateState.IDLE)
            {
                int blockSize;
                if (!int.TryParse(TbBlockSize.Text, out blockSize)
                    || blockSize <= 0 || blockSize > DeviceConstants.MAX_FW_IMAGE_DATA_LEN)
                {
                    MessageBox.Show(string.Format("옳바른 Block Size 입력 필요.(1 ~ {0})",
                        DeviceConstants.MAX_FW_IMAGE_DATA_LEN));
                    return;
                }
                _blockSize = blockSize;

                _fileStream = new FileStream(_fileName, FileMode.Open);
                BtnStartUpdate.Content = "STOP";
                _state = UpdateState.INITIATE;

                _timer = new DispatcherTimer();                      //객체생성
                _timer.Interval = TimeSpan.FromMilliseconds(500);    //시간간격 설정
                _timer.Tick += new EventHandler(MainUITimerTick);    //이벤트 추가
                _timer.Start();
            }
            else
            {
                BtnStartUpdate.Content = "START";
                _timer.Stop();
            }
        }

        private void MainUITimerTick(object sender, EventArgs e)
        {
            switch (_state)
            {
                case UpdateState.INITIATE:
                    _mxzComm.DoFWUpdateMethod(FWUpdateMethod.FOTA_IMAGE_TRANSFER_INITIATE);
                    _mxzComm.DoFWUpdateMethod(FWUpdateMethod.FOTA_IMAGE_BLOCK_TRANSFER);
                    _state = UpdateState.TRANSFER;
                    break;
                case UpdateState.TRANSFER:
                    var len = (_fileStream.Length - _fileStream.Position) > _blockSize
                        ? _blockSize : _fileStream.Length - _fileStream.Position;
                    byte[] buffer = new byte[len];
                    var offset = (int)_fileStream.Position;
                    var bytesRead = _fileStream.Read(buffer, 0, buffer.Length);
                    _mxzComm.WriteFWImage((int)offset, buffer);
                    PbProgress.Value = (double)_fileStream.Position / (double)_fileStream.Length;
                    if (_fileStream.Position >= _fileStream.Length)
                    {
                        _fileStream.Close();
                        _state = UpdateState.VERIFY;
                    }
                    break;
                case UpdateState.VERIFY:
                    _mxzComm.DoFWUpdateMethod(FWUpdateMethod.FOTA_IMAGE_VERIFY);
                    _mxzComm.DoFWUpdateMethod(FWUpdateMethod.FOTA_IMAGE_ACTIVATE);
                    BtnStartUpdate.Content = "START";
                    _state = UpdateState.FINISHED;
                    break;
                case UpdateState.ACTIVATE:
                    break;
                case UpdateState.FINISHED:
                    break;
                case UpdateState.ERROR:
                    break;
            }
        }
    }
}
