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

using MZ21_ADCTester.Common;
namespace MZ21_ADCTester
{
    /// <summary>
    /// ConfigurationWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ConfigurationWindow : Window
    {
        MxZCom _mxzCom;
        st_manufacturing_info _stManufacInfo = new st_manufacturing_info(0);
        st_acia_info _stACIAInfo = new st_acia_info(0);

        public ObservableCollection<ValueListViewItem> _manufacInfoListViewItems { get; set; }
        public ObservableCollection<ValueListViewItem> _aciaInfoListViewItems { get; set; }

        public ConfigurationWindow(MxZCom mxzCom)
        {
            InitializeComponent();

            _mxzCom = mxzCom;
            ResetManufacInfo();
            ResetACIAInfo();
        }

        private void ResetManufacInfo()
        {
            _mxzCom.ReadData(ref _stManufacInfo);
            RefreshManufacInfo();
        }

        private void RefreshManufacInfo()
        {
            _manufacInfoListViewItems = new ObservableCollection<ValueListViewItem>();
            _manufacInfoListViewItems.Add(new ValueListViewItem("Model", Util.ToUTF8String(_stManufacInfo.ModelName)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("SerialNumber", Util.ToUTF8String(_stManufacInfo.SerialNumber)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("TechnicalSpec", Util.ToUTF8String(_stManufacInfo.TechnicalSpec)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("Memo", Util.ToUTF8String(_stManufacInfo.Memo)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("HWVersion", Util.ToUTF8String(_stManufacInfo.HWVersion)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("Password", Util.ToUTF8String(_stManufacInfo.Password)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("IP", Util.ByteArrayToIpAddr(_stManufacInfo.IP)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("SubNetmask", Util.ByteArrayToIpAddr(_stManufacInfo.SubNetmask)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("Gateway", Util.ByteArrayToIpAddr(_stManufacInfo.Gateway)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("DNS", Util.ByteArrayToIpAddr(_stManufacInfo.DNS)));
            _manufacInfoListViewItems.Add(new ValueListViewItem("TCPPort1", "" + _stManufacInfo.TCPPort1));
            _manufacInfoListViewItems.Add(new ValueListViewItem("TCPPort2", "" + _stManufacInfo.TCPPort2));
            DgManufacInfo.ItemsSource = _manufacInfoListViewItems;
        }

        private void DgManufacInfo_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // 셀 편집이 완료된 후 호출됩니다.
            if (e.EditAction == DataGridEditAction.Commit)
            {
                DataGrid dataGrid = (DataGrid)sender;
                int rowIndex = e.Row.GetIndex();
                string editedPropertyName = e.Column.Header.ToString();
                if (editedPropertyName == "Value")
                {
                    var cellContent = dataGrid.SelectedCells[1].Column.GetCellContent(dataGrid.Items[rowIndex]);
                    string editedValue = ((TextBox)e.EditingElement).Text;

                    switch (rowIndex)
                    {
                        case 0:
                            Util.ReplaceWithNull(ref _stManufacInfo.ModelName, editedValue);
                            break;
                        case 1:
                            Util.ReplaceWithNull(ref _stManufacInfo.SerialNumber, editedValue);
                            break;
                        case 2:
                            Util.ReplaceWithNull(ref _stManufacInfo.TechnicalSpec, editedValue);
                            break;
                        case 3:
                            Util.ReplaceWithNull(ref _stManufacInfo.Memo, editedValue);
                            break;
                        case 4:
                            Util.ReplaceWithNull(ref _stManufacInfo.HWVersion, editedValue);
                            break;
                        case 5:
                            Util.ReplaceWithNull(ref _stManufacInfo.Password, editedValue);
                            break;
                        case 6:
                            var ip = new byte[4];
                            if (Util.IpAddrToByteArray(editedValue, out ip))
                            {
                                _stManufacInfo.IP = ip;
                            }
                            break;
                        case 7:
                            var subnetmask = new byte[4];
                            if (Util.IpAddrToByteArray(editedValue, out subnetmask))
                            {
                                _stManufacInfo.SubNetmask = subnetmask;
                            }
                            break;
                        case 8:
                            var gateway = new byte[4];
                            if (Util.IpAddrToByteArray(editedValue, out gateway))
                            {
                                _stManufacInfo.Gateway = gateway;
                            }
                            break;
                        case 9:
                            var dns = new byte[4];
                            if (Util.IpAddrToByteArray(editedValue, out dns))
                            {
                                _stManufacInfo.DNS = dns;
                            }
                            break;
                        case 10:
                            short tcpPort1 = 0;
                            if(short.TryParse(editedValue, out tcpPort1))
                            {
                                _stManufacInfo.TCPPort1 = tcpPort1;
                            }
                            break;
                        case 11:
                            short tcpPort2 = 0;
                            if (short.TryParse(editedValue, out tcpPort2))
                            {
                                _stManufacInfo.TCPPort2 = tcpPort2;
                            }
                            break;
                    }
                    RefreshManufacInfo();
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

        private void ResetACIAInfo()
        {
            _mxzCom.ReadData(ref _stACIAInfo);
            RefreshACIAInfo();
        }

        private void RefreshACIAInfo()
        {
            _aciaInfoListViewItems = new ObservableCollection<ValueListViewItem>();

            st_fw_info fwInfo = _stACIAInfo.FWDetailInfo;
            _aciaInfoListViewItems.Add(new ValueListViewItem("ImageFileType", "" + fwInfo.ImageFileType));
            _aciaInfoListViewItems.Add(new ValueListViewItem("FileLocation", "" + fwInfo.FileLocation));
            _aciaInfoListViewItems.Add(new ValueListViewItem("FileName", Util.ToUTF8String(fwInfo.FileName)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("FileLength", "" + fwInfo.FileLength));
            _aciaInfoListViewItems.Add(new ValueListViewItem("ModificationDate", "" + fwInfo.ModificationDate));
            _aciaInfoListViewItems.Add(new ValueListViewItem("UpdateDate", "" + fwInfo.UpdateDate));
            _aciaInfoListViewItems.Add(new ValueListViewItem("FileCheckSum", "" + fwInfo.FileCheckSum));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Copyright", Util.ToUTF8String(fwInfo.Copyright)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Department", Util.ToUTF8String(fwInfo.Department)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Author", Util.ToUTF8String(fwInfo.Author)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Project", Util.ToUTF8String(fwInfo.Project)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("ProductName", Util.ToUTF8String(fwInfo.ProductName)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Specification", Util.ToUTF8String(fwInfo.Specification)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("CreationDate", "" + fwInfo.CreationDate));
            _aciaInfoListViewItems.Add(new ValueListViewItem("ReleaseDate", "" + fwInfo.ReleaseDate));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Commit", Util.ToUTF8String(fwInfo.Commit)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Memo", Util.ToUTF8String(fwInfo.Memo)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Padding", Util.ToUTF8String(fwInfo.Padding)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("HeaderCheckSum", "" + fwInfo.HeaderCheckSum));

            _aciaInfoListViewItems.Add(new ValueListViewItem("ModelName", Util.ToUTF8String(_stACIAInfo.ModelName)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("SerialNumber", Util.ToUTF8String(_stACIAInfo.SerialNumber)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("TechnicalSpec", Util.ToUTF8String(_stACIAInfo.TechnicalSpec)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("HWVersion", Util.ToUTF8String(_stACIAInfo.HWVersion)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("BootloaderInfo", Util.ToUTF8String(_stACIAInfo.BootloaderInfo)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("BootloaderVersion", Util.ToUTF8String(_stACIAInfo.BootloaderVersion)));

            _aciaInfoListViewItems.Add(new ValueListViewItem("BootloaderBuildTime", "" + _stACIAInfo.BootloaderBuildTime));
            _aciaInfoListViewItems.Add(new ValueListViewItem("FWInfo", Util.ToUTF8String(_stACIAInfo.FWInfo)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("FWVersion", Util.ToUTF8String(_stACIAInfo.FWVersion)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("FWBuildTime", "" + _stACIAInfo.FWBuildTime));
            _aciaInfoListViewItems.Add(new ValueListViewItem("MemoryMapInfo", "" + _stACIAInfo.MemoryMapInfo));
            _aciaInfoListViewItems.Add(new ValueListViewItem("IP", Util.ByteArrayToIpAddr(_stACIAInfo.IP)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("SubNetmask", Util.ByteArrayToIpAddr(_stACIAInfo.SubNetmask)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("Gateway", Util.ByteArrayToIpAddr(_stACIAInfo.Gateway)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("DNS;", Util.ByteArrayToIpAddr(_stACIAInfo.DNS)));
            _aciaInfoListViewItems.Add(new ValueListViewItem("TCPPort", "" + _stACIAInfo.TCPPort));
            _aciaInfoListViewItems.Add(new ValueListViewItem("UDPPort", "" + _stACIAInfo.UDPPort));

            DgACIAInfo.ItemsSource = _aciaInfoListViewItems;
        }
    }
}