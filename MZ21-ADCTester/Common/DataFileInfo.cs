using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MZ21_ADCTester.Common
{
    class DataFileInfo
    {
        public Boolean IsChecked { get; set; }
        public string Name { get; set; }

        private string _dirPath;
        public string DirPath => _dirPath;

        private string _fileName;
        public string FileName => _fileName;

        private string _path;
        public string Path
        {
            get => _path;
            set
            {
                _dirPath = System.IO.Path.GetDirectoryName(value);
                _fileName = System.IO.Path.GetFileName(value);
                _path = value;
            }
        }

        public TestResult TestResult;
    }
}
