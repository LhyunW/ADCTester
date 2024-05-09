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
using System.Diagnostics;

using Mintech.EIS;
using Mintech.Device.MBT;

using MZ21_ADCTester.Common;
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageViewFile.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageAnalyzeImpedance : UserControl
    {
        List<DataFileInfo> _dataFileInfos = new List<DataFileInfo>();

        bool _isRefreshing = false;
        private int _selectedDataInfosIndex = -1;
        public int SelectedDataInfosIndex
        {
            get
            {
                return this._selectedDataInfosIndex;
            }

            set
            {
                if (this._selectedDataInfosIndex != value)
                {
                    this._selectedDataInfosIndex = value;

                    this.LvZData.ItemsSource = Util.Convert(_dataFileInfos[this._selectedDataInfosIndex].EisData.ZItems);
                    this.LvZData.Items.Refresh();

                    this.PnNyquistPlot.CurrSeriesIndex = _selectedDataInfosIndex;
                    this.PnNyquistPlot.CurrPointIndex = _selectedStepIndex;

                    this.LvDataInfos.SelectedIndex = _selectedDataInfosIndex;
                    SelectedStepIndex = _selectedStepIndex;
                }
                //Refresh();
            }
        }

        private int _selectedStepIndex = -1;
        public int SelectedStepIndex
        {
            get
            {
                return this._selectedStepIndex;
            }

            set
            {
                if(value >= _dataFileInfos[this._selectedDataInfosIndex].EisData.ZItems.Count)
                {
                    this._selectedStepIndex = 0;
                }
                else
                {
                    this._selectedStepIndex = value;
                }

                this.LvZData.SelectedIndex = _selectedStepIndex;
                this.PnNyquistPlot.CurrPointIndex = _selectedStepIndex;
                try
                {
                    PnSignalInfo.Values = _dataFileInfos[SelectedDataInfosIndex].EisData.SignalInfos[_selectedStepIndex].ToKeyValuePairs();
                    PnSignalPlot.SampleData = _dataFileInfos[SelectedDataInfosIndex].EisData.SignalInfos[_selectedStepIndex].SampleData;
                }
                catch(Exception ex)
                {
                    Debug.WriteLine(ex.StackTrace);
                    Debug.WriteLine(ex.Message);
                }
            }
        }

        public void Refresh()
        {
            _isRefreshing = true;

            this.LvZData.ItemsSource = Util.Convert(_dataFileInfos[this._selectedDataInfosIndex].EisData.ZItems);
            this.LvZData.Items.Refresh();

            PnNyquistPlot.CurrSeriesIndex = _selectedDataInfosIndex;
            PnNyquistPlot.CurrPointIndex = _selectedStepIndex;

            LvDataInfos.SelectedIndex = _selectedDataInfosIndex;

            LvZData.SelectedIndex = _selectedStepIndex;

            try
            {
                PnSignalInfo.Values = _dataFileInfos[SelectedDataInfosIndex].EisData.SignalInfos[_selectedStepIndex].ToKeyValuePairs();
            }
            catch { }

            //AppData.elements[((ListView)sender).SelectedIndex].Element;
            //LoadElement(AppData.elements[((ListView)sender).SelectedIndex].Element);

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
            _isRefreshing = false;
        }

        public PageAnalyzeImpedance()
        {
            InitializeComponent();
        }

        private void BtnAddDataInfo_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEvent)
            {
                _isEvent = true;
                _dataFileInfos.Clear();

            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.CheckFileExists = true;
            dlg.Filter = "CSV 파일|*.csv";
            dlg.Multiselect = true;

            Nullable<bool> result = dlg.ShowDialog();
            var sw1 = Stopwatch.StartNew();
                if (result == true)
                {
                    int errorCnt = 0;
                    string errorPath = "";
                    sw1.Stop();
                    Console.WriteLine("111 :" + sw1.Elapsed);
                    foreach (string fileName in dlg.FileNames)
                    {
                        //TblDataPath.Text = dlg.FileName;
                        //TODO: 변경 해야함
                        var dataFileInfo = DataParser.ParseDataFile(fileName);
                        //var eisData = new EisInfo();
                        if (dataFileInfo == null)
                        {
                            errorCnt++;
                            errorPath = fileName;
                            continue;
                        }
                        //var zData = LoadZData(fileName);
                        //if (zData == null) {
                        //    errorCnt++;
                        //    errorPath = fileName;
                        //    continue;
                        //}

                        //zDatas.eisInfo = eisData;
                        //zDatas.eisInfo.ZDatas = LoadZData(fileName);
                        _dataFileInfos.Add(dataFileInfo);
                    }
                    var sw3 = Stopwatch.StartNew();
                    sw3.Stop();
                    Console.WriteLine("333 :" + sw3.Elapsed);
                    if (errorCnt > 0)
                    {
                        MessageBox.Show(errorCnt == 1 ? @"파일 '" + errorPath + "'에 문제가있어 불러오지 못했습니다."
                                                      : @"파일 '" + errorPath + "'외 " + errorCnt + "개의 파일에 문제가있어 불러오지 못했습니다.");
                    }

                    LoadDataInfos();

                    SelectedDataInfosIndex = 0;
                    SelectedStepIndex = 0;
                    _isEvent = false;
                }
            }
        }

        private void BtnRemoveDataInfo_Click(object sender, RoutedEventArgs e)
        {
            //int i = 0;
            //while (i < AppData.dataFileInfos.Count)
            //{
            //    if (AppData.dataFileInfos[i].IsChecked)
            //    {
            //        AppData.dataFileInfos.RemoveAt(i);
            //    }
            //    else
            //    {
            //        i++;
            //    }
            //}

            ///*            if (LvDataInfos.SelectedIndex < 0)
            //            {
            //                MessageBox.Show("제거 할 데이터를 선택해야 합니다.");
            //                return;
            //            }
            //            AppData.dataFileInfos.RemoveAt(LvDataInfos.SelectedIndex);*/
            //LoadDataInfos();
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
            if (!_isEvent)
            {
                _isEvent = true;
                if (((ListView)sender).SelectedIndex >= 0)
                {
                    SelectedDataInfosIndex = ((ListView)sender).SelectedIndex;
                    //LvZData.ItemsSource = _dataFileInfos[SelectedDataInfosIndex].TestResult.StTestResult;
                }
                _isEvent = false;
            }
        }

        private void RefreshDataInfosListView()
        {
            LvDataInfos.ItemsSource = null;
            LvDataInfos.ItemsSource = _dataFileInfos;
            LvDataInfos.Items.Refresh();
        }

        private void LoadDataInfos()
        {
            RefreshDataInfosListView();
            //CbDataInfos.Items.Clear();
            //foreach (var dataInfo in AppData.dataFileInfos)
            //{
            //    CbDataInfos.Items.Add(dataInfo.Path != null ? dataInfo.Path : dataInfo.Name);
            //}

            var fileInfos = new List<Panel.NyquistPlotFilePanel.FileInfo>();
            foreach (var dataInfo in _dataFileInfos)
            {
                var fileInfo = new Panel.NyquistPlotFilePanel.FileInfo();
                fileInfo.FileName = dataInfo.FileName;
                fileInfo.ZItems = dataInfo.EisData.MZItems;

                fileInfos.Add(fileInfo);
            }

            PnNyquistPlot.SetValues(fileInfos);
        }

        private void LvZData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isEvent)
            {
                _isEvent = true;
                int haha = LvZData.SelectedIndex;
                SelectedStepIndex = LvZData.SelectedIndex;
                _isEvent = false;
            }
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

        bool _isEvent;
        private void PnNyquistPlot_PointClick(object sender, EventArgs e)
        {
            if (!_isEvent)
            {
                _isEvent = true;
                var currSeriesIndex = PnNyquistPlot.CurrSeriesIndex;
                var currPointIndex = PnNyquistPlot.CurrPointIndex;
                SelectedDataInfosIndex = currSeriesIndex;
                SelectedStepIndex = currPointIndex;
                _isEvent = false;
            }
        }
    }
}
