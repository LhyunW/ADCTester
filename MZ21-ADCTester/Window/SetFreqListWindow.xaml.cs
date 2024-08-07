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
using System.IO;

using Mintech.Device.MxZ;

using MZ21_ADCTester.ViewModel;
using Microsoft.Win32;

namespace MZ21_ADCTester
{
    /// <summary>
    /// SetFreqListWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class SetFreqListWindow : Window
    {
        public ObservableCollection<ListItemFreq> freqList = new ObservableCollection<ListItemFreq>();

        List<double> _freqList;
        public List<double> FreqList
        {
            get
            {
                return _freqList;
            }

            set
            {
                if(value == null)
                {
                    return;
                }

                _freqList = new List<double>();
                for (int i = 0; i < value.Count; i++)
                {
                    _freqList.Add(value[i]);
                }

                RefreshFrequencyList();

            }
        }

        private double endFreq;
        private double startFreq;
        private int density;
        public SetFreqListWindow()
        {
            InitializeComponent();

            _saveDlg = new SaveFileDialog();
            _saveDlg.Filter = "Freq files (*.freq)|*.freq";
            _saveDlg.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory
                + (Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + "Freqs") ? "Freqs" : "");

            _openDlg = new OpenFileDialog();
            _openDlg.Filter = "All files (*.*)|*.*|Freq files (*.freq)|*.freq";
            _openDlg.FilterIndex = 1;
            _openDlg.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory
                + (Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + "Freqs") ? "Freqs" : "");
            _openDlg.RestoreDirectory = true;
        }

        private void BtnBuild_Click(object sender, RoutedEventArgs e)
        {
            double result;
            if (!double.TryParse(TbStartFreq.Text, out result))
            {
                MessageBox.Show("올바른 Start Frequency값을 입력하여야합니다.");
            }
            startFreq = result;

            if (!double.TryParse(TbEndFreq.Text, out result))
            {
                MessageBox.Show("올바른 End Frequency값을 입력하여야합니다.");
            }
            endFreq = result;

            int resInt;
            if (!int.TryParse(TbDensity.Text, out resInt))
            {
                MessageBox.Show("올바른 Density 값을 입력하여야합니다.");
            }
            density = resInt;

            _freqList = GenerateFrequencys(startFreq, endFreq, density);

            RefreshFrequencyList();
            //isModified = true;
        }

        private void BtnInsert_Click(object sender, RoutedEventArgs e)
        {
            double result;
            if (!double.TryParse(TbInsertFreq.Text, out result))
            {
                MessageBox.Show("올바른 주파수를 입력하여야합니다.");
            }

            int selectedIndex = LvTestFreq.SelectedIndex;
            if (selectedIndex >= 0)
            {
                _freqList.Insert(selectedIndex, result);
            }
            else
            {
                _freqList.Add(result);
            }

            RefreshFrequencyList();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            int selectedIndex = LvTestFreq.SelectedIndex;
            if (selectedIndex >= 0)
            {
                _freqList.RemoveAt(selectedIndex);
                RefreshFrequencyList();
            }
        }

        private void BtnDeleteAll_Click(object sender, RoutedEventArgs e)
        {
            _freqList.Clear();
            RefreshFrequencyList();
        }

        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            if(freqList.Count > 0)
            {
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("적어도 한개의 주파수를 설정해야합니다.");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void RefreshFrequencyList()
        {
            freqList.Clear();

            for (int i = 0; i < _freqList.Count; i++)
            {
                freqList.Add(new ListItemFreq(i + 1, _freqList[i], 0));
            }

            LvTestFreq.ItemsSource = freqList;
        }

        //private bool isModified = false;
        //private bool isApplyBtnClick = false;
        //private double endFreq;
        //private double startFreq;
        //private int density;

        //private void startFreqText_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyValue == (int)13)
        //    {
        //        OnStartFreqValueChanged(TbStartFreq.Text);
        //    }
        //}
        //private void startFreqText_Leave(object sender, EventArgs e)
        //{

        //    OnStartFreqValueChanged(TbStartFreq.Text);
        //}

        //private void PanelSetupParameters_Load(object sender, EventArgs e)
        //{
        //    if (freqList != null)
        //        RefreshFrequencyList(freqList);
        //    OnStartFreqValueChanged(TbStartFreq.Text);
        //    OnEndFreqValueChanged(TbEndFreq.Text);
        //    OnDensityValueChanged(TbDensity.Text);
        //}

        //private void OnStartFreqValueChanged(string text)
        //{
        //    if (string.IsNullOrWhiteSpace(text))
        //        return;

        //    double val;
        //    if (double.TryParse(text, out val))
        //    {
        //        startFreq = val;
        //    }

        //    if (startFreq > DeviceConstants.MAX_EIS_FREQUENCY)
        //        startFreq = DeviceConstants.MAX_EIS_FREQUENCY;
        //    if (startFreq < DeviceConstants.MIN_EIS_FREQUENCY)
        //        startFreq = DeviceConstants.MIN_EIS_FREQUENCY;
        //    if (startFreq < endFreq)
        //        startFreq = endFreq;

        //    TbStartFreq.Text = string.Format("{0:#0.###}", startFreq);
        //}

        //private void TbEndFreq_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyValue == (int)13)
        //    {
        //        OnEndFreqValueChanged(TbEndFreq.Text);
        //    }
        //}

        //private void TbEndFreq_Leave(object sender, EventArgs e)
        //{

        //    OnEndFreqValueChanged(TbEndFreq.Text);
        //}

        //private void OnEndFreqValueChanged(string text)
        //{
        //    if (string.IsNullOrWhiteSpace(text))
        //        return;

        //    double val;
        //    if (double.TryParse(text, out val))
        //    {
        //        endFreq = val;
        //    }

        //    if (endFreq > DeviceConstants.MAX_EIS_FREQUENCY)
        //        endFreq = DeviceConstants.MAX_EIS_FREQUENCY;
        //    if (endFreq < DeviceConstants.MIN_EIS_FREQUENCY)
        //        endFreq = DeviceConstants.MIN_EIS_FREQUENCY;
        //    if (endFreq > startFreq)
        //        endFreq = startFreq;
        //    TbEndFreq.Text = string.Format("{0:#0.###}", endFreq);
        //}

        //private void TbDensity_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyValue == (int)13)
        //    {
        //        OnDensityValueChanged(TbDensity.Text);
        //    }
        //}

        //private void TbDensity_Leave(object sender, EventArgs e)
        //{
        //    OnDensityValueChanged(TbDensity.Text);
        //}

        //private void OnDensityValueChanged(string text)
        //{
        //    if (string.IsNullOrWhiteSpace(text))
        //        return;

        //    int val;
        //    if (int.TryParse(text, out val))
        //    {
        //        density = val;
        //    }

        //    if (density > 40)
        //        density = 40;
        //    if (density < 0)
        //        density = 1;

        //    TbDensity.Text = density.ToString();
        //}

        //private void btnGenFreq_Click(object sender, EventArgs e)
        //{

        //}

        //private void RefreshFrequencyList(List<double> freqList)
        //{
        //    LvTestFreq.Rows.Clear();
        //    String[] arr = new string[2];
        //    int cnt = 0;
        //    foreach (double db in freqList)
        //    {
        //        cnt++;
        //        arr[0] = cnt.ToString();
        //        arr[1] = db.ToString();
        //        LvTestFreq.Rows.Add(arr);
        //    }
        //}

        private List<double> GenerateFrequencys(double startFreq, double endFreq, int density)
        {
            List<double> ret = new List<double>();
            if (startFreq < endFreq)
                return null;

            double logInc = 1.0 / density;
            double logStart = Math.Log10(startFreq);

            int iter = (int)Math.Truncate(logStart * density);
            double currFreq = startFreq;
            for (int i = iter; currFreq > endFreq; i--)
            {
                ret.Add(currFreq);
                currFreq = Math.Pow(10, ((double)i) / ((double)density));
            }
            ret.Add(endFreq);
            return ret;
        }

        SaveFileDialog _saveDlg;
        OpenFileDialog _openDlg;
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + "Freqs"))
            {
                Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + "Freqs");
            }

            if (_saveDlg.ShowDialog() == true)
            {
                // 파일 경로를 가져와서 필요한 작업 수행
                string filePath = _saveDlg.FileName;
                SaveFrequencyPreset(filePath, freqList);
            }
        }

        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            // 프로그램 시작 디렉토리로 'Freqs' 폴더가 없으면 폴더 생성
            if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + "Freqs"))
            {
                Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + "Freqs");
            }

            if (_openDlg.ShowDialog() == true)
            {
                var testFreqs = OpenFrequencyPreset(_openDlg.FileName);
                if (testFreqs != null)
                {
                    FreqList = testFreqs.Select(x => x.Frequency).ToList();
                }
                else
                {
                    MessageBox.Show("The selected file is not in the correct format.", "Invalid File Format", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveFrequencyPreset(string filePath, ObservableCollection<ListItemFreq> testFreqs)
        {
            using (var sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                for (int index = 0; index < testFreqs.Count; index++)
                {
                    var testFreq = testFreqs[index];
                    sw.WriteLine($"{testFreq.Frequency},{testFreq.Cycle}");
                }
            }
        }

        private ObservableCollection<ListItemFreq> OpenFrequencyPreset(string filePath)
        {
            var ret = new ObservableCollection<ListItemFreq>();
            using (StreamReader sr = new StreamReader(filePath))
            {
                try
                {
                    int no = 1;
                    while (!sr.EndOfStream)
                    {
                        string s = sr.ReadLine();
                        string[] line = s.Split(',');
                        ret.Add(new ListItemFreq(no, double.Parse(line[0]), double.Parse(line[1])));
                        no++;
                    }
                }
                catch
                {
                    return null;
                }
            }
            return ret;
        }
        //private void btnInsert_Click(object sender, EventArgs e)
        //{
        //    if (freqList == null)
        //        freqList = new List<double>();
        //    if (freqList.Count >= 200)
        //    {
        //        MessageBox.Show("Freq List Count is Full (200)");
        //        return;
        //    }
        //    double db;
        //    if (double.TryParse(TbInsertFreq.Text, out db))
        //        freqList.Add(db);
        //    freqList.Sort();
        //    freqList.Reverse();

        //    RefreshFrequencyList(freqList);
        //    isModified = true;
        //}

        //private void btnDelete_Click(object sender, EventArgs e)
        //{
        //    DataGridViewSelectedRowCollection a = LvTestFreq.SelectedRows;
        //    foreach (DataGridViewRow dgvr in a)
        //    {
        //        freqList.RemoveAt(dgvr.Index);
        //    }
        //    freqList.Sort();
        //    freqList.Reverse();
        //    RefreshFrequencyList(freqList);
        //    isModified = true;
        //}

        //private void btnDeleteAll_Click(object sender, EventArgs e)
        //{
        //    freqList.Clear();
        //    RefreshFrequencyList(freqList);
        //    isModified = true;
        //}

        //private void btnApplyFreqs_Click(object sender, EventArgs e)
        //{
        //    if (freqList != null)
        //        this.DialogResult = DialogResult.OK;
        //    isApplyBtnClick = true;
        //    this.Close();
        //}

        //private void btnSavePreset_Click(object sender, EventArgs e)
        //{
        //    saveDlg = new SaveFileDialog();
        //    saveDlg.InitialDirectory = Application.StartupPath;
        //    saveDlg.Filter = "freq 파일 (*.freq)|*.freq";
        //    if (saveDlg.ShowDialog() == DialogResult.Cancel)
        //    {
        //        return;
        //    }
        //    MessageBox.Show(saveDlg.FileName + "의 저장이 완료되었습니다.", "파일 저장 완료");
        //    //이어쓰기 모드로 스트림을 생성.
        //    //한줄씩 입력하기 위해서 이어쓰기(Append) 모드로 한다.
        //    FileStream fs = new FileStream(saveDlg.FileName, FileMode.Create, FileAccess.Write);
        //    StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);

        //    for (int index = 0; index < freqList.Count; index++)
        //    {
        //        sw.WriteLine("," + freqList[index].ToString() + ", 0,");
        //    }

        //    sw.Close();
        //    fs.Close();
        //}

        //private void btnLoadPreset_Click(object sender, EventArgs e)
        //{
        //    openDlg.InitialDirectory = Application.StartupPath + "\\preset";
        //    openDlg.Filter = "freq 파일 (*.freq)|*.freq";
        //    openDlg.FilterIndex = 2;
        //    openDlg.RestoreDirectory = true;
        //    openDlg.Multiselect = false;

        //    if (openDlg.ShowDialog() == DialogResult.OK)
        //    {
        //        List<double> tmp = new List<double>();
        //        StreamReader sr = new StreamReader(openDlg.FileName);
        //        int lineCnt = 0;
        //        while (!sr.EndOfStream)
        //        {
        //            //pse TO DO : 측정 결과 파일에 result항목 추가 하면 파싱 로직에 관련 항목 파싱 부분 변경
        //            string s = sr.ReadLine();
        //            lineCnt++;
        //            string[] line = s.Split(',');
        //            tmp.Add(double.Parse(line[1]));
        //        }

        //        if (freqList != null)
        //        {
        //            freqList.Clear();
        //        }

        //        freqList = tmp;
        //    }
        //    RefreshFrequencyList(freqList);
        //    isModified = true;
        //}

        //private void tbInsertFreq_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyValue == (int)13)
        //    {
        //        OnInsertFreqValueChanged(tbInsertFreq.Text);
        //    }
        //}

        //private void OnInsertFreqValueChanged(string text)
        //{
        //    if (string.IsNullOrWhiteSpace(text))
        //        return;

        //    double insertFreq;
        //    if (!double.TryParse(text, out insertFreq))
        //    {
        //        return;
        //    }

        //    if (insertFreq > DeviceConstants.MAX_EIS_FREQUENCY)
        //        insertFreq = DeviceConstants.MAX_EIS_FREQUENCY;
        //    if (insertFreq < DeviceConstants.MIN_EIS_FREQUENCY)
        //        insertFreq = DeviceConstants.MIN_EIS_FREQUENCY;

        //    tbInsertFreq.Text = string.Format("{0:#0.###}", insertFreq);
        //}

        //private void tbInsertFreq_Leave(object sender, EventArgs e)
        //{
        //    OnInsertFreqValueChanged(tbInsertFreq.Text);
        //}

        //private void SetFrequencyListForm_FormClosing(object sender, FormClosingEventArgs e)
        //{
        //    if (!isApplyBtnClick)
        //    {
        //        if (isModified)
        //        {
        //            DialogResult result = MessageBox.Show("Do not Set Frequency List. \nAre you sure you want close the Set Frequency?", "", MessageBoxButtons.YesNo);
        //            if (result == DialogResult.No)
        //            {
        //                e.Cancel = true;
        //                return;
        //            }
        //        }
        //    }
        //    isApplyBtnClick = false;
        //    isModified = false;
        //}
    }
}
