using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MZ21_ADCTester.Common
{
    public class ValueListViewItem
    {
        public string Name { get; set; }
        public string Value { get; set; }

        public ValueListViewItem(string name, string value)
        {
            Name = name;
            Value = value;
        }
    }
}
