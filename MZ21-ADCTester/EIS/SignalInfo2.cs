using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

using Mintech.Primer;

namespace Mintech.EIS
{
    public class SignalInfo2
    {
        public SampleData _sampleData;
        SignalInfo _signalInfoV;
        SignalInfo _signalInfoI;
        Complex _impedence;

        public SampleData SampleData => _sampleData;

        public SignalInfo SignalInfoV
        {
            get => _signalInfoV;
        }

        public SignalInfo SignalInfoI
        {
            get => _signalInfoI;
        }

        public Complex Impedance
        {
            get => _impedence;
        }

        //public SignalAnalyzer2(SampleData sampleData)
        //{
        //    _sampleData = sampleData;
        //    if (ZData == null || ZData.Count == 0) return;
        //    if (Index < 0 || Index >= ZData.Count) return;

        //    if (ZData[Index].VoltageSamples == null || ZData[Index].VoltageSamples.Count == 0) return;
        //    if (ZData[Index].CurrentSamples == null || ZData[Index].CurrentSamples.Count == 0) return;

        //    _waveformV = new SignalAnalyzer(sampleData.VAC);
        //    _waveformI = new SignalAnalyzer(sampleData.IAC);

        //    _impedence = _waveformV.Component / _waveformI.Component;
        //}

        public SignalInfo2(SampleData sampleData)
        {
            _sampleData = sampleData;

            _signalInfoV = new SignalInfo(sampleData.VAC, sampleData.PointsInCycle, sampleData.Frequency);
            _signalInfoI = new SignalInfo(sampleData.IAC, sampleData.PointsInCycle, sampleData.Frequency);

            //if (ZData == null || ZData.Count == 0) return;
            //if (Index < 0 || Index >= ZData.Count) return;

            //if (ZData[Index].VoltageSamples == null || ZData[Index].VoltageSamples.Count == 0) return;
            //if (ZData[Index].CurrentSamples == null || ZData[Index].CurrentSamples.Count == 0) return;

            //_waveformV = new SignalAnalyzer(sampleData.VAC);
            //_waveformI = new SignalAnalyzer(sampleData.IAC);

            // Summary
            _impedence = _signalInfoV.Component / _signalInfoI.Component;
        }

        public List<KeyValuePair<string, string>> ToKeyValuePairs()
        {
            NumericFormatter NF = new NumericFormatter();

            var list = new List<KeyValuePair<string, string>>();
            list.AddRange(_signalInfoV.ToKeyValuePairs(true));
            list.AddRange(_signalInfoI.ToKeyValuePairs());
            list.Add(new KeyValuePair<string, string>("[Impedance]", ""));
            list.Add(new KeyValuePair<string, string>("Real", string.Format(NF, "{0:%.3pΩ}", _impedence.Real)));
            list.Add(new KeyValuePair<string, string>("Imaginary", string.Format(NF, "{0:%.3pΩ}", _impedence.Imaginary)));
            list.Add(new KeyValuePair<string, string>("Magnitude", string.Format(NF, "{0:%.3pΩ}", _impedence.Magnitude)));
            list.Add(new KeyValuePair<string, string>("Phase", string.Format(NF, "{0:%.3f°}", _impedence.Phase * 180.0 / Math.PI)));

            return list;
        }
    }
}
