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

namespace MZ21_ADCTester
{
    /// <summary>
    /// AnalyzeErrorWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class AnalyzeErrorWindow : Window
    {
        public AnalyzeErrorWindow()
        {
            InitializeComponent();
        }

        private void BtnAddData_Click(object sender, RoutedEventArgs e)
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
                    //TblDataPath.Text = dlg.FileName;
                    //TODO: 변경 해야함
                    //var dataFileInfo = DataParser.ParseDataFile(fileName);
                    //var eisData = new EisInfo();
                    //if (dataFileInfo == null)
                    //{
                    //    errorCnt++;
                    //    errorPath = fileName;
                    //    continue;
                    //}
                    //var zData = LoadZData(fileName);
                    //if (zData == null) {
                    //    errorCnt++;
                    //    errorPath = fileName;
                    //    continue;
                    //}

                    //zDatas.eisInfo = eisData;
                    //zDatas.eisInfo.ZDatas = LoadZData(fileName);
                    //AppData.dataFileInfos.Add(dataFileInfo);
                    //LoadDataInfos();
                }

                if (errorCnt > 0)
                {
                    MessageBox.Show(errorCnt == 1 ? @"파일 '" + errorPath + "'에 문제가있어 불러오지 못했습니다."
                                                  : @"파일 '" + errorPath + "'외 " + errorCnt + "개의 파일에 문제가있어 불러오지 못했습니다.");
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
