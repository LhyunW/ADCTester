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
using System.Collections.ObjectModel;
using ScottPlot.Drawing.Colormaps;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.ConstrainedExecution;
using DevExpress.XtraReports.Diagnostics;
using ScottPlot.Plottable;
using MZ21_ADCTester.Panel;
using DevExpress.Xpf.Core.Native;
using DevExpress.Mvvm.Native;
using Mintech.Device;
using System.IO;
namespace MZ21_ADCTester.Page
{
    /// <summary>
    /// PageViewFile.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PageAnalyzeImpedance : UserControl
    {
        SampleData NewSampleData;
        List<DataFileInfo> _CalculdataFileInfos = new List<DataFileInfo>();
        List<DataFileInfo> _dataFileInfos = new List<DataFileInfo>();

        DataGrid[] DGResult = new DataGrid[3];

        bool _isRefreshing = false;
        private int _selectedDataInfosIndex = -1;
        private int _MoveAvgValueIndex = 0;
        public int SelectedDataInfosIndex
        {
            get
            {
                return this._selectedDataInfosIndex;
            }

            set
            {
                //if (this._selectedDataInfosIndex != value)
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
        private int SampleDataCount;
        public int SelectedStepIndex
        {
            get
            {
                return this._selectedStepIndex;
            }

            set
            {
                if (value >= _dataFileInfos[this._selectedDataInfosIndex].EisData.ZItems.Count)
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
                    PnSignalPlot.SampleData = NewSampleDataFunc(_dataFileInfos[SelectedDataInfosIndex].EisData.SignalInfos[_selectedStepIndex].SampleData);
                    SampleDataCount = _dataFileInfos[SelectedDataInfosIndex].EisData.SignalInfos.Count;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.StackTrace);
                    Debug.WriteLine(ex.Message);
                }
            }
        }

        private SampleData NewSampleDataFunc(SampleData OriSample)
        {
            double[] NewVac = new double[OriSample.VAC.Length];
            double[] NewIac = new double[OriSample.IAC.Length];

            try
            {
                NewSampleData = new SampleData(OriSample);

                if (_MoveAvgValueIndex == 0) return OriSample;
                else
                {
                    for (int i = 0; i < OriSample.VAC.Length; i++)
                    {
                        double VacSum = 0;
                        double IacSum = 0;

                        for (int j = 0; j < _MoveAvgValueIndex; j++)
                        {
                            VacSum += OriSample.VAC[(i + j) % OriSample.VAC.Length];
                            IacSum += OriSample.IAC[(i + j) % OriSample.IAC.Length];
                        }

                        NewSampleData.VAC[i] = VacSum / _MoveAvgValueIndex;
                        NewSampleData.IAC[i] = IacSum / _MoveAvgValueIndex;
                    }
                    Console.WriteLine(string.Format("{0} // {1}", NewSampleData.VAC[1023], NewSampleData.IAC[1023]));
                    return NewSampleData;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("NewSampleDataFunc Exception: " + ex);
                return OriSample;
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
            //init();
            List<Data> list = new List<Data>();
            list.Add(new Data { name = "Mag.diff(%)", value = "4.12" });
            list.Add(new Data { name = "Phase(degree)", value = "5.55" });

            var WaveChartView  = PnSignalPlot.WaveChartControl;

            if (WaveChartView != null)
            {
                WaveChartView.TbMoveAvgChanged += Chart_TbMoveValueChanged;
                WaveChartView.BtnCsvCreateClick += Chart_BtnCsvCreateClick;
            }
        }

        private void Chart_BtnCsvCreateClick(object sender, RoutedEventArgs e)
        {
            WriteCsvFile();
        }

        private void Chart_TbMoveValueChanged(object sender, EventArgs e)
        {
            if (!(sender is TextBox tb)) return;

            if (tb.Text == "") return;
            if(_selectedStepIndex < 0) return;

            _MoveAvgValueIndex = Convert.ToInt16(tb.Text);
            PnSignalPlot.SampleData = NewSampleDataFunc(_dataFileInfos[SelectedDataInfosIndex].EisData.SignalInfos[_selectedStepIndex].SampleData);
            
            var SignalInfo2 = new SignalInfo2(PnSignalPlot.SampleData);
            PnSignalInfo.Values = SignalInfo2.ToKeyValuePairs();
        }

        private void init()
        {
            //DGResult[0] = DGResult1;
            //DGResult[1] = DGResult2;
            //DGResult[2] = DGResult3;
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

        // lhw
        private void UICreate(double[] value)
        {
            // 기존 TabItem에 접근
            TabItem calculTabItem = TCMain.Items[2] as TabItem; // 첫 번째 TabItem (Header가 "Calcul") 접근

            // StackPanel 생성
            StackPanel stackPanel = new StackPanel
            {
                Name = "SpResultPanel",
                Width = 234
            };

            // DataGrid를 동적으로 생성하고 StackPanel에 추가

            // Label 생성
            Label label = new Label
            {
                Content = $"#{1}"
            };
            stackPanel.Children.Add(label);

            // DataGrid 생성
            DataGrid dataGrid = new DataGrid
            {
                Name = $"DGResult{1}",
                Height = 90,
                CanUserAddRows = false,
                AutoGenerateColumns = false,
                HeadersVisibility = DataGridHeadersVisibility.Column,
                Width = 218
            };

            // DataGrid의 컬럼 정의
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Name",
                Binding = new System.Windows.Data.Binding("name"),
                Width = 130
            });

            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Result",
                Binding = new System.Windows.Data.Binding("value"),
                Width = 80
            });

            // 데이터 소스 생성 및 추가
            var dataSource = new ObservableCollection<AbsCalCul>
            {
                new AbsCalCul { name = "Zreal_diff(%)", value = string.Format("{0:0.00}", value[2]) },
                new AbsCalCul { name = "Mag.diff(%)", value = string.Format("{0:0.00}", value[0]) },
                new AbsCalCul { name = "Phase(degree)", value = string.Format("{0:0.00}", value[1]) }

            };

            dataGrid.ItemsSource = dataSource;

            // StackPanel에 DataGrid 추가
            stackPanel.Children.Add(dataGrid);

            // StackPanel을 MainWindow의 Content로 설정
            SpCalcul.Children.Add(stackPanel);
        }

        private void UICreate(double[,] value)
        {
            // 기존 TabItem에 접근
            TabItem calculTabItem = TCMain.Items[2] as TabItem; // 첫 번째 TabItem (Header가 "Calcul") 접근

            // StackPanel 생성
            StackPanel stackPanel = new StackPanel
            {
                Name = "SpResultPanel",
                Width = 234
            };

            // DataGrid를 동적으로 생성하고 StackPanel에 추가
            for (int i = 0; i < value.GetLength(0); i++)
            {
                // Label 생성
                Label label = new Label
                {
                    Content = $"#{i + 1}"
                };
                stackPanel.Children.Add(label);

                // DataGrid 생성
                DataGrid dataGrid = new DataGrid
                {
                    Name = $"DGResult{i + 1}",
                    Height = 90,
                    CanUserAddRows = false,
                    AutoGenerateColumns = false,
                    HeadersVisibility = DataGridHeadersVisibility.Column,
                    Width = 218
                };

                // DataGrid의 컬럼 정의
                dataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Name",
                    Binding = new System.Windows.Data.Binding("name"),
                    Width = 130
                });

                dataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Result",
                    Binding = new System.Windows.Data.Binding("value"),
                    Width = 80
                });

                // 데이터 소스 생성 및 추가
                var dataSource = new ObservableCollection<AbsCalCul>
                {
                    new AbsCalCul { name = "Zreal_diff(%)", value = string.Format("{0:0.00}", value[i,2]) },
                    new AbsCalCul { name = "Mag.diff(%)", value = string.Format("{0:0.00}", value[i,0]) },
                    new AbsCalCul { name = "Phase(degree)", value = string.Format("{0:0.00}", value[i,1]) }
                };

                dataGrid.ItemsSource = dataSource;

                // StackPanel에 DataGrid 추가
                stackPanel.Children.Add(dataGrid);
            }

            // StackPanel을 MainWindow의 Content로 설정
            SpCalcul.Children.Add(stackPanel);
        }

        private void BtnCalcul_Click(object sender, RoutedEventArgs e)
        {


            if (Rbtn_R.IsChecked == true)
            {
                double[] Value = CalCulRate.CalculRator(_dataFileInfos, RbtnSelectIndex);
                UICreate(Value);
            }
            //else if (Rbtn_SS.IsChecked == true)
            //{
            //    double[] Value = CalCulRate.CalculRator(_dataFileInfos);
            //    UICreate(1, Value);
            //}
            else if (Rbtn_RS.IsChecked == true)
            {
                double[] Value = CalCulRate.CalculRator(_dataFileInfos, RbtnSelectIndex);
                UICreate(Value);
            }


        }

        string RefFileName;
        int RbtnSelectIndex = 0;

        private void Rbtn_Ref_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is RadioButton rbtn)) return;

            int nTag = Convert.ToInt16(rbtn.Tag);

            _dataFileInfos.Clear();
            LvDataInfos.ItemsSource = null;
            LvDiff.ItemsSource = null;

            RbtnSelectIndex = nTag;

            var stackPanel = SpCalcul.Children.OfType<StackPanel>().FirstOrDefault(sp => sp.Name == "SpResultPanel");
            if (stackPanel != null) SpCalcul.Children.Remove(stackPanel);

            if (nTag == 0)
            {
                Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
                dlg.CheckFileExists = true;
                dlg.Filter = "CSV 파일|*.csv";
                dlg.Multiselect = true;

                Nullable<bool> result = dlg.ShowDialog();

                if (result == true)
                {
                    int errorCnt = 0;
                    string errorPath = "";
                    foreach (string fileName in dlg.FileNames)
                    {
                        var dataFileInfo = DataParser.ParseDataFile(fileName);

                        if (dataFileInfo == null)
                        {
                            errorCnt++;
                            errorPath = fileName;
                            continue;
                        }
                        _dataFileInfos.Add(dataFileInfo);
                    }

                    if (errorCnt > 0)
                    {
                        MessageBox.Show(errorCnt == 1 ? @"파일 '" + errorPath + "'에 문제가있어 불러오지 못했습니다."
                                                      : @"파일 '" + errorPath + "'외 " + errorCnt + "개의 파일에 문제가있어 불러오지 못했습니다.");
                    }

                    LoadDataInfos();
                    double[] Value = CalCulRate.CalculRator(_dataFileInfos, RbtnSelectIndex);
                    UICreate(Value);
                    LvDiff.ItemsSource = CalCulRate.HzDiffFunc(_dataFileInfos);
                }
            }

            else if (nTag == 1)
            {
                int nChannel = 1;

            Start:
                _CalculdataFileInfos.Clear();
                Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog()
                {
                    Title = "Channel Data Select",
                    CheckFileExists = true,
                    Filter = "CSV 파일|*.csv",
                    Multiselect = true
                };

                Nullable<bool> result = dlg.ShowDialog();

                if (result == true)
                {
                    int errorCnt = 0;
                    string errorPath = "";
                    foreach (string fileName in dlg.FileNames)
                    {
                        var dataFileInfo = DataParser.ParseDataFile(fileName);

                        if (dataFileInfo == null)
                        {
                            errorCnt++;
                            errorPath = fileName;
                            continue;
                        }
                        _CalculdataFileInfos.Add(dataFileInfo);
                        _dataFileInfos.Add(dataFileInfo);
                    }

                    if (errorCnt > 0)
                    {
                        MessageBox.Show(errorCnt == 1 ? @"파일 '" + errorPath + "'에 문제가있어 불러오지 못했습니다."
                                                      : @"파일 '" + errorPath + "'외 " + errorCnt + "개의 파일에 문제가있어 불러오지 못했습니다.");
                    }

                    CalCulRate.ChannelAvgCreate(_CalculdataFileInfos, nChannel - 1);
                    LoadDataInfos();
                }
                else
                {
                    nChannel--;

                    double[,] Value = CalCulRate.ChannelResultCreate(nChannel);
                    UICreate(Value);

                    LvDiff.ItemsSource = CalCulRate.HzDiffFunc(_dataFileInfos);
                    return;
                }

                MessageBoxResult InforMessage = MessageBox.Show($"{nChannel + 1}번 채널 Data를 불러오시겠습니까?", "Confirmation", MessageBoxButton.YesNo);

                if (InforMessage == MessageBoxResult.Yes)
                {
                    nChannel++;
                    goto Start;
                }
                else if (InforMessage == MessageBoxResult.No)
                {
                    double[,] Value = CalCulRate.ChannelResultCreate(nChannel);
                    UICreate(Value);

                    LvDiff.ItemsSource = CalCulRate.HzDiffFunc(_dataFileInfos);
                }
            }

            else if (nTag == 2)
            {
                int Loop = 0;
                int nChannel = 0;
                MessageBox.Show("Ref 파일 선택.");

            Start:
                _CalculdataFileInfos.Clear();
                Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog()
                {
                    Title = "Channel Data Select",
                    CheckFileExists = true,
                    Filter = "CSV 파일|*.csv",
                    Multiselect = true
                };

                Nullable<bool> result = dlg.ShowDialog();

                if (result == true)
                {
                    int errorCnt = 0;
                    string errorPath = "";
                    foreach (string fileName in dlg.FileNames)
                    {
                        var dataFileInfo = DataParser.ParseDataFile(fileName);

                        if (dataFileInfo == null)
                        {
                            errorCnt++;
                            errorPath = fileName;
                            continue;
                        }
                        _CalculdataFileInfos.Add(dataFileInfo);
                        _dataFileInfos.Add(dataFileInfo);
                    }

                    if (errorCnt > 0)
                    {
                        MessageBox.Show(errorCnt == 1 ? @"파일 '" + errorPath + "'에 문제가있어 불러오지 못했습니다."
                                                      : @"파일 '" + errorPath + "'외 " + errorCnt + "개의 파일에 문제가있어 불러오지 못했습니다.");
                    }

                    if (Loop == 0)
                    {
                        CalCulRate.RefAvgCreate(_CalculdataFileInfos);
                        Loop++;
                    }
                    else
                    {
                        CalCulRate.RefOrgCreate(_CalculdataFileInfos, nChannel);
                        nChannel++;
                    }
                    LoadDataInfos();
                }
                else
                {
                    double[,] Value = CalCulRate.RefResultCreate(nChannel);
                    UICreate(Value);
                    LvDiff.ItemsSource = CalCulRate.HzDiffFunc(_dataFileInfos);
                    return;
                }


                MessageBoxResult InforMessage = MessageBox.Show($"{nChannel + 1}번 채널 Data를 선택", "Confirmation", MessageBoxButton.YesNo);

                if (InforMessage == MessageBoxResult.Yes)
                {
                    goto Start;
                }
                else if (InforMessage == MessageBoxResult.No)
                {
                    double[,] Value = CalCulRate.RefResultCreate(nChannel);
                    UICreate(Value);
                    LvDiff.ItemsSource = CalCulRate.HzDiffFunc(_dataFileInfos);
                }
            }
        }

        private void BtnFileClear_Click(object sender, RoutedEventArgs e)
        {
            LvDataInfos.ItemsSource = null;
            LvZData.ItemsSource = null;
            LvDiff.ItemsSource = null;
            PnNyquistPlot.Clear();
        }

        public void WriteCsvFile()
        {
            var targForderPath = string.Format("{0}Data\\MovAvgTest\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}MoveAvgEISData_{1}.csv", targForderPath,DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            var di = new DirectoryInfo(targForderPath);
            if (!di.Exists)
            {
                di.Create();
            }

            StreamWriter file;
            try
            {
                file = new StreamWriter(filePath, false, Encoding.UTF8);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
                Debug.WriteLine(e.Message);
                return;
            }

            file.WriteLine("Measurement Result,");
            file.WriteLine(",No.,Time(s),Freq(Hz),Z_re(mΩ),Z_im(mΩ),Z_mag(mΩ),Z_phase(°),Vdc(V),Temp(℃),");

            for (int i = 0; i < SampleDataCount; i++)
            {
                var sigInfo = new SignalInfo2(NewSampleDataFunc(_dataFileInfos[SelectedDataInfosIndex].EisData.SignalInfos[i].SampleData));

                file.WriteLine(",{0},{1},{2},{3},{4},{5},{6},{7},{8},",
                    (i + 1),
                    0,
                    sigInfo.SampleData.Frequency.ToString("F3"),
                    sigInfo.Impedance.Real,
                    sigInfo.Impedance.Imaginary,
                    sigInfo.Impedance.Magnitude,
                    sigInfo.Impedance.Phase,
                    "000",
                    "9999");
            }

            file.WriteLine("");
            file.WriteLine("Values of Circuit Elements,");
            file.WriteLine(",Rs[mΩ],Rct[mΩ],Cdl[F],Approximation Start,Approximation End,");
            file.WriteLine(",{0:G6},{1:G6},{2:G6},{3},{4},", 0, 0, 0, 0, 0);

            file.WriteLine("SampleRawData");

            for (int i = 0; i < SampleDataCount; i++)
            {
                var sample = new SampleData(NewSampleDataFunc(_dataFileInfos[SelectedDataInfosIndex].EisData.SignalInfos[i].SampleData));
                var sigInfo = new SignalInfo(sample.VAC, sample.PointsInCycle, sample.Frequency);
                var sigInfo2 = new SignalInfo2(sample);


                file.Write(0.0 + ","); // AuxTemperature
                file.Write(0.0 + ","); // AuxVoltage
                file.Write(0.0 + ","); //CurrentRange
                file.Write(sigInfo.Cycles + ",");
                file.Write(sigInfo.Frequency + ",");
                file.Write(sigInfo2.Impedance.Real + ",");
                file.Write(sigInfo2.Impedance.Imaginary + ",");
                file.Write(sigInfo.SamplingRate.ToString() + ",");
                file.Write(0.0 + ","); // Time


                foreach (var iac in sample.IAC)
                {
                    file.Write(iac + ",");
                }

                foreach (var vac in sample.VAC)
                {
                    file.Write(vac + ",");
                }

                file.WriteLine();
            }

            file.Flush();
            file.Close();
            file.Dispose();
        }
    }
}
