using DevExpress.XtraPrinting.Export;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MZ21_ADCTester
{
    /// <summary>
    /// Window1.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ADCWindow : Window
    {
        public ADCWindow()
        {
            InitializeComponent();

            PageADCClib.keyVauePairEvent += (s, data) =>
            {
                PagePhase.KeyPairEvetnFunc(data);
            };

            PageADCClib.disConntectActionEvent += (s, flag) =>
            {
                PagePhase.DisConnectActionFunc(flag);
            };

            PageADCClib.disConntectActionEvent += (s, flag) =>
            {
                ConnectEventFunc(flag);
            };
        }

        private void ConnectEventFunc(bool Flag)
        {
            if (Flag == true)
            {
                TbPhase.IsEnabled = true;
            }
            else
            {
                TbControl.SelectedIndex = 0;
                TbPhase.IsEnabled = false;
            }
                
        }
    }
}
