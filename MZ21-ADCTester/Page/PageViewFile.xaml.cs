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
using System.Windows.Navigation;
using System.Windows.Shapes;

using MZ21_ADCTester.Common;

namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageViewFile.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageViewFile : UserControl
    {
        List<DataFileInfo> _dataFileInfos;

        private int selectedDataInfosIndex = -1;
        public int SelectedDataInfosIndex
        {
            get
            {
                return this.selectedDataInfosIndex;
            }

            set
            {
                this.selectedDataInfosIndex = value;
                //OnPropertyChanged();
                //this.LvZData.ItemsSource = _dataFileInfos[this.selectedDataInfosIndex].zDatas;
                this.LvZData.Items.Refresh();
                //AppData.elements[((ListView)sender).SelectedIndex].Element;
                //LoadElement(AppData.elements[((ListView)sender).SelectedIndex].Element);
            }
        }

        public PageViewFile()
        {
            InitializeComponent();
        }

        private void CbFileInfosSelectAll_Checked(object sender, RoutedEventArgs e)
        {
            foreach (DataFileInfo item in LvDataInfos.ItemsSource)
            {
                item.IsChecked = true;
            }
            LoadDataInfos();
        }

        private void CbFileInfosSelectAll_Unchecked(object sender, RoutedEventArgs e)
        {
            foreach (DataFileInfo item in LvDataInfos.ItemsSource)
            {
                item.IsChecked = false;
            }
            LoadDataInfos();
        }

        private void LvDataInfos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (((ListView)sender).SelectedIndex >= 0)
            {
                SelectedDataInfosIndex = ((ListView)sender).SelectedIndex;
                //LvZData.ItemsSource = _dataFileInfos[SelectedDataInfosIndex].TestResult.StTestResult;
            }
        }

        private void LoadDataInfos()
        {
            //RefreshDataInfosListView();
            //CbDataInfos.Items.Clear();
            //foreach (var dataInfo in AppData.dataFileInfos)
            //{
            //    CbDataInfos.Items.Add(dataInfo.Path != null ? dataInfo.Path : dataInfo.Name);
            //}
        }

        private void LvZData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (LvZData.SelectedIndex >= 0)
            //{
            //    // 선택된 행의 인덱스를 가져옵니다.
            //    int selectedIndex = LvZData.SelectedIndex;
            //    _sample = new SampleData(_testResult.RawData[selectedIndex]);
            //    try
            //    {
            //        ChartVI.SampleData = _sample;

            //        var sigInfo = new SignalInfo2(_sample);
            //        PnSignalInfo.Values = sigInfo.ToKeyValuePairs();
            //    }
            //    catch (Exception ex)
            //    {
            //        Debug.WriteLine(ex.Message);
            //        Debug.WriteLine(ex.StackTrace);
            //    }
            //}
        }
    }
}
