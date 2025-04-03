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

using MZ21_ADCTester.ViewModel;
using System.IO;
using System.Windows.Forms;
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
        }

        private void BtnBuild_Click(object sender, RoutedEventArgs e)
        {
            double result;
            if (!double.TryParse(TbStartFreq.Text, out result))
            {
                System.Windows.MessageBox.Show("올바른 Start Frequency값을 입력하여야합니다.");
            }
            startFreq = result;

            if (!double.TryParse(TbEndFreq.Text, out result))
            {
                System.Windows.MessageBox.Show("올바른 End Frequency값을 입력하여야합니다.");
            }
            endFreq = result;

            int resInt;
            if (!int.TryParse(TbDensity.Text, out resInt))
            {
                System.Windows.MessageBox.Show("올바른 Density 값을 입력하여야합니다.");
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
                System.Windows.MessageBox.Show("올바른 주파수를 입력하여야합니다.");
            }

            int selectedIndex = LvTestFreq.SelectedIndex;

            for(int i = 0; i < Convert.ToInt16(TbInsertCount.Text); i++)
            {
                if (selectedIndex >= 0) _freqList.Insert(selectedIndex, result);
                else _freqList.Add(result);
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
            DialogResult = true;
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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            saveDlg.Filter = "freq 파일 (*.freq)|*.freq";

            if (saveDlg.ShowDialog() == System.Windows.Forms.DialogResult.Cancel)
            {
                return;
            
            }
            
            
            FileStream fs = new FileStream(saveDlg.FileName, FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);

            for (int i = 0; i < freqList.Count; i++)
            {
                sw.WriteLine("," + freqList[i].Frequency.ToString() + ", 0,");
            }

            sw.Close();
            fs.Close();

            System.Windows.MessageBox.Show(saveDlg.FileName + "의 저장이 완료되었습니다.", "파일 저장 완료");
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory; 
            openDlg.Filter = "freq 파일 (*.freq)|*.freq";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.Multiselect = false;

            _freqList.Clear();

            if (openDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                List<double> tmp = new List<double>();
                StreamReader sr = new StreamReader(openDlg.FileName);
                int lineCnt = 0;
                while (!sr.EndOfStream)
                {

                    //pse TO DO : 측정 결과 파일에 result항목 추가 하면 파싱 로직에 관련 항목 파싱 부분 변경
                    string s = sr.ReadLine();
                    string[] line = s.Split(',');
                    _freqList.Add(double.Parse(line[1]));
                    
                    //tmp.Add(double.Parse(line[1]));
                    lineCnt++;

                }

                RefreshFrequencyList();
            }
            //printListview_frequency(freqList);
            //isListMod = true;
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
