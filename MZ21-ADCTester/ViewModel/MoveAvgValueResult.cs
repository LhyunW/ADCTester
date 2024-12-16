using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MZ21_ADCTester.ViewModel
{
    public class MoveAvgValueResult
    {
        private string _sharedText = "0";
        public string SharedText
        {
            get { return _sharedText; }
            set
            {
                _sharedText = value;
                OnPropertyChanged(nameof(SharedText));
            }
        }

        //속성값 변경 여부 이벤트
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
