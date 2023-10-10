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

namespace MZ21_ADCTester.Panels
{
    /// <summary>
    /// PanelSignalInfo.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PanelSignalInfo : UserControl
    {
        public PanelSignalInfo()
        {
            InitializeComponent();
            this.VisualBitmapScalingMode = BitmapScalingMode.HighQuality;
        }

        List<KeyValuePair<string, string>> _value;
        public List<KeyValuePair<string, string>> Values
        {
            get => _value;

            set
            {
                PnList.Children.Clear();
                foreach (var pair in value)
                {
                    var sp = new StackPanel();
                    sp.Orientation = Orientation.Horizontal;

                    var lbkey = new Label();
                    lbkey.Width = 120;
                    lbkey.Content = "" + pair.Key;

                    var lbValue = new Label();
                    lbValue.Content = "" + pair.Value;

                    sp.Children.Add(lbkey);
                    sp.Children.Add(lbValue);

                    PnList.Children.Add(sp);
                }

                _value = value;
            }
        }
    }
}
