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
using System.Collections.ObjectModel;

using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

namespace MZ21_ADCTester
{
    /// <summary>
    /// ConfigurationWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ConfigurationWindow : Window
    {
        MxZCom _mxzCom;
        st_manufacturing_info _stManufacInfo = new st_manufacturing_info(0);

        class ACADCFactor
        {
            float VACOffsetFactor { get; set; }
            float VACGainFactor { get; set; }
            float VIPhaseCorrection { get; set; }
        }

        public class ListViewItem
        {
           public string Name { get; set; }
           public string Value { get; set; }

            public ListViewItem(string name, string value)
            {
                Name = name;
                Value = value;
            }
        }

        public ObservableCollection<ListViewItem> ListViewItems { get; set; }
        public ObservableCollection<ListViewItem> ACADCListViewItems { get; set; }
        public ConfigurationWindow(MxZCom mxzCom)
        {
            InitializeComponent();

            _mxzCom = mxzCom;
            ResetManufacInfo();
        }

        public static string CharArrayToString(char[] charArray)
        {
            int nullIndex = Array.IndexOf(charArray, '\0'); // null 문자('\0')의 인덱스를 찾음

            if (nullIndex >= 0)
            {
                return new string(charArray, 0, nullIndex); // null 이전까지의 데이터를 string으로 변환
            }
            else
            {
                return new string(charArray); // char 배열의 모든 데이터를 string으로 변환
            }
        }

        public string ByteArrayToIpAddress(byte[] byteArray)
        {
            if (byteArray.Length != 4)
            {
                throw new ArgumentException("바이트 배열은 4바이트여야 합니다.");
            }

            return $"{byteArray[0]}.{byteArray[1]}.{byteArray[2]}.{byteArray[3]}";
        }

        public void ReplaceWithNull(ref char[] charArray, string str)
        {
            // char 배열에 문자열 복사
            for (int i = 0; i < charArray.Length; i++)
            {
                if (i < str.Length)
                {
                    charArray[i] = str[i];
                }
                else
                {
                    charArray[i] = '\0';
                    break;
                }
            }

            charArray[charArray.Length - 1] = '\0';
        }


        // IP 주소 문자열을 파싱하고 byte 배열에 저장.
        public bool ParseIpStringToByteArray(string ipString, out byte[] ipAddressBytes)
        {
            ipAddressBytes = new byte[4]; // IP 주소를 저장할 4바이트 배열

            // IP 주소를 '.'으로 분할
            string[] parts = ipString.Split('.');
            if (parts.Length != 4)
            {
                return false; // 올바른 IP 주소가 아님
            }

            for (int i = 0; i < 4; i++)
            {
                if (byte.TryParse(parts[i], out byte octet))
                {
                    ipAddressBytes[i] = octet;
                }
                else
                {
                    return false; // 올바른 IP 주소가 아님
                }
            }

            return true; // 올바른 IP 주소임
        }

        private void ResetManufacInfo()
        {
            _mxzCom.ReadData(ref _stManufacInfo);
            ACADCListViewItems = new ObservableCollection<ListViewItem>();
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
            ACADCListViewItems.Add(new ListViewItem("Model", CharArrayToString(_stManufacInfo.ModelName)));
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            ACADCListViewItems.Add(new ListViewItem("Model", CharArrayToString(_stManufacInfo.SerialNumber)));
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
            ACADCListViewItems.Add(new ListViewItem("TechnicalSpec", CharArrayToString(_stManufacInfo.TechnicalSpec)));
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
            ACADCListViewItems.Add(new ListViewItem("Memo", CharArrayToString(_stManufacInfo.Memo)));
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            ACADCListViewItems.Add(new ListViewItem("Password", CharArrayToString(_stManufacInfo.Password)));
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            ACADCListViewItems.Add(new ListViewItem("IP", ByteArrayToIpAddress(_stManufacInfo.IP)));
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            ACADCListViewItems.Add(new ListViewItem("SubNetmask", ByteArrayToIpAddress(_stManufacInfo.SubNetmask)));
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            ACADCListViewItems.Add(new ListViewItem("Gateway", ByteArrayToIpAddress(_stManufacInfo.Gateway)));
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            ACADCListViewItems.Add(new ListViewItem("DNS", ByteArrayToIpAddress(_stManufacInfo.DNS)));
            ACADCListViewItems.Add(new ListViewItem("TCPPort1", "" + _stManufacInfo.TCPPort1));
            ACADCListViewItems.Add(new ListViewItem("TCPPort2", "" + _stManufacInfo.TCPPort2));
            DgManufacInfo.ItemsSource = ACADCListViewItems;
        }

        private void DgManufacInfo_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // 셀 편집이 완료된 후 호출됩니다.
            if (e.EditAction == DataGridEditAction.Commit)
            {
                DataGrid dataGrid = (DataGrid)sender;
                int rowIndex = e.Row.GetIndex();
                ListViewItem calibItem = (ListViewItem)dataGrid.Items[rowIndex];
                string editedPropertyName = e.Column.Header.ToString();
                if (editedPropertyName == "Name")
                {
                    // 이름이 변경되었음
                }
                else if (editedPropertyName == "Value")
                {
                    var cellContent = dataGrid.SelectedCells[1].Column.GetCellContent(dataGrid.Items[rowIndex]);
                    string editedValue = ((TextBox)e.EditingElement).Text;
                    calibItem.Value = editedValue;

                    switch (rowIndex)
                    {
                        //case 0:
                        //    //ReplaceWithNull(ref _stManufacInfo.ModelName, calibItem.Value);
                        //    //ReplaceWithNull(ref _stManufacInfo.SerialNumber, calibItem.Value)));
                        //    //ReplaceWithNull(ref _stManufacInfo.TechnicalSpec, calibItem.Value)));
                        //    //ReplaceWithNull(ref _stManufacInfo.Memo, calibItem.Value)));
                        //    //ReplaceWithNull(ref _stManufacInfo.Password, calibItem.Value)));
                        //    //ReplaceWithNull(ref _stManufacInfo.IP, )));

                        //    //ParseIpStringToByteArray
                        //    //ReplaceWithNull(ref _stManufacInfo.SubNetmask)));
                        //    //ReplaceWithNull(ref _stManufacInfo.Gateway)));
                        //    //ReplaceWithNull(ref _stManufacInfo.DNS)));
                        //    //ReplaceWithNull(ref _stManufacInfo.TCPPort1));
                        //    //ReplaceWithNull(ref _stManufacInfo.TCPPort2);
                        //    break;
                        //case :
                        //    break;
                        //case 2:
                        //    break;
                    }
                }
            }
        }

        private void BtnApplyManufacInfo_Click(object sender, RoutedEventArgs e)
        {
            _mxzCom.WriteData(_stManufacInfo);
        }

        private void BtnResetManufacInfo_Click(object sender, RoutedEventArgs e)
        {
            ResetManufacInfo();
        }
    }
}