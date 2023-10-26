using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mintech.Device;
using Mintech.Device.MxZ.Packets;

namespace MZ21_ADCTester.Common
{
    public class TestResult
    {
        public st_eis_test_procedure_result StTestResult;
        public List<List<VDCItem>> RawData;
    }
}
