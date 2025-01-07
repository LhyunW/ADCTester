using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using MathNet.Numerics;
using MathNet.Numerics.IntegralTransforms;

using Mintech.Primer;
namespace Mintech.EIS
{
    public class SignalInfo
    {
        public double TimeInterval { get; private set; }
        public double SamplingRate { get; private set; }

        public double Frequency { get; private set; }
        public int Cycles { get; private set; } // must be power of 2
        public int PointsInCycle { get; private set; } // must be power of 2

        public double[] Times { get; private set; }
        public double[] Samples { get; private set; } // must be 2^n data
        public double[] BaseSignal { get; private set; }
        public double[] ErrorSignal { get; private set; }
        public double SampleRMS { get; private set; }
        public double ErrorRMS { get; private set; }
        public double SNR { get; private set; }
        public double SNRbyMag { get; private set; }

        public double[] Frequencies { get; private set; }
        public Complex[] FFT { get; private set; } // rms
        public double[] Magnitude { get; private set; }
        public double[] Phase { get; private set; } // radian
        public double[] PhaseInDegree { get; private set; } // degree
        public double[] Power { get; private set; }
        public double[] PowerIndB { get; private set; } // dB

        public Complex Component { get; private set; }
        public double THD { get; private set; }

        public SignalInfo() // remove this after validation!
        {
            int length = 256;
            TimeInterval = 1.0 / length;
            SamplingRate = 1.0 / TimeInterval;
            Frequency = 1.0;
            double amplitude = 1.0;
            Samples = Generate.Sinusoidal(length, SamplingRate, Frequency, amplitude);
            double dc = 1.0;
            for (int i = 0; i < Samples.Length; i++)
            {
                Samples[i] += dc;
            }

            PointsInCycle = (int)(1.0 / (TimeInterval * Frequency));
            Cycles = (int)(Samples.Length / PointsInCycle);

            GenerateTimesAndFrequencies();
            FourierTransform();
            ErrorAnalysis();
        }

        //public SignalAnalyzer(ZItem data)
        //{
        //    Samples = (usingVoltageSamples)
        //        ? data.VoltageSamples.ToArray()
        //        : data.CurrentSamples.ToArray();

        //    SamplingRate = data.SamplingRate;
        //    TimeInterval = 1.0 / SamplingRate;
        //    Frequency = data.Frequency;

        //    PointsInCycle = (int)(1.0 / (TimeInterval * Frequency));
        //    Cycles = (int)(Samples.Length / PointsInCycle);

        //    GenerateTimesAndFrequencies();
        //    FourierTransform();
        //    ErrorAnalysis();
        //}

        public SignalInfo(double[] samples, uint pointsInCycle, double frequency)
        {
            Samples = samples;

            SamplingRate = frequency * pointsInCycle;
            TimeInterval = 1.0 / frequency / pointsInCycle;
            Frequency = frequency;

            PointsInCycle = (int)(1.0 / (TimeInterval * Frequency));
            Cycles = (int)(Samples.Length / PointsInCycle);

            GenerateTimesAndFrequencies();
            FourierTransform();
            ErrorAnalysis();
        }

        public SignalInfo(double[] samples, double dt, double frequency)
        {
            Samples = samples;
            TimeInterval = dt;
            SamplingRate = 1.0 / TimeInterval;
            Frequency = frequency;

            PointsInCycle = (int)(1.0 / (TimeInterval * Frequency));
            Cycles = (int)(Samples.Length / PointsInCycle);

            GenerateTimesAndFrequencies();
            FourierTransform();
            ErrorAnalysis();
        }

        public SignalInfo(double[] samples, double dt, int pointsInCycle)
        {
            Samples = samples;
            TimeInterval = dt;
            SamplingRate = 1.0 / TimeInterval;

            PointsInCycle = pointsInCycle;
            Cycles = (int)(Samples.Length / PointsInCycle);
            Frequency = 1.0 / (PointsInCycle * TimeInterval);

            GenerateTimesAndFrequencies();
            FourierTransform();
            ErrorAnalysis();
        }

        public SignalInfo(double[] samples, int pointsInCycle)
        {
            Samples = samples;
            TimeInterval = 1.0;
            SamplingRate = 1.0 / TimeInterval;

            PointsInCycle = pointsInCycle;
            Cycles = (int)(Samples.Length / PointsInCycle);
            Frequency = 1.0 / (PointsInCycle * TimeInterval);

            GenerateTimesAndFrequencies();
            FourierTransform();
            ErrorAnalysis();
        }

        private void GenerateTimesAndFrequencies()
        {
            Times = new double[Samples.Length];
            for (int i = 0; i < Samples.Length; i++)
            {
                Times[i] = TimeInterval * i;
            }

            int N = Samples.Length / 2;

            Frequencies = new double[N];
            for (int i = 0; i < N; i++)
            {
                Frequencies[i] = SamplingRate / Samples.Length * i;
            }
        }

        private void FourierTransform()
        {
            Complex[] spectrum = new Complex[Samples.Length];
            for (int i = 0; i < Samples.Length; i++)
            {
                spectrum[i] = new Complex(Samples[i], 0);
            }

            Fourier.Forward(spectrum, FourierOptions.Matlab);

            // Scaling spectrum to convert into Magnitude, Phase and Power spectra

            int N = spectrum.Length / 2;
            double factor = Math.Sqrt(2.0) / spectrum.Length;

            FFT = new Complex[N];

            Magnitude = new double[N];
            Phase = new double[N];
            PhaseInDegree = new double[N];

            Power = new double[N];
            PowerIndB = new double[N];

            FFT[0] = spectrum[0] / spectrum.Length;
            Magnitude[0] = FFT[0].Real;
            Phase[0] = 0.0;
            PhaseInDegree[0] = Phase[0] * 180.0 / Constants.Pi;
            Power[0] = FFT[0].Magnitude * FFT[0].Magnitude;

            for (int i = 1; i < N; i++)
            {
                FFT[i] = spectrum[i] * factor;

                Magnitude[i] = FFT[i].Magnitude;
                Phase[i] = FFT[i].Phase;
                PhaseInDegree[i] = Phase[i] * 180.0 / Constants.Pi;

                Power[i] = FFT[i].Magnitude * FFT[i].Magnitude;
            }

            double maxPower = FFT[Cycles].Magnitude * FFT[Cycles].Magnitude; // set power of desired frequency as 0dB
            PowerIndB = Power.Select(v => 10.0 * Math.Log10(v / maxPower)).ToArray();

            var Z1 = Magnitude[Cycles] * Math.Cos(Phase[Cycles]);
            var Z2 = Magnitude[Cycles] * Math.Sin(Phase[Cycles]);
            Component = new Complex(Z1, Z2);
        }

        private void ErrorAnalysis()
        {
            BaseSignal = new double[Samples.Length];
            ErrorSignal = new double[Samples.Length];

            // Note that AC components of Magnitude, i.e. i > 0, are RMS values.
            for (int i = 0; i < Samples.Length; i++)
            {
                BaseSignal[i] = Magnitude[0]
                    + Constants.Sqrt2 * Magnitude[Cycles] * Math.Cos(Constants.Pi2 * Frequency * Times[i] + Phase[Cycles]);
                ErrorSignal[i] = Samples[i] - BaseSignal[i];
            }

            var meanError = ErrorSignal.Average();
            var sumSample = 0.0;
            var sumMag = 0.0;
            for (int i = 0; i < ErrorSignal.Length; i++)
            {
                sumSample += Samples[i] * Samples[i];
                sumMag += (ErrorSignal[i] - meanError) * (ErrorSignal[i] - meanError);
            }
            SampleRMS = Math.Sqrt(sumSample / Samples.Length);
            ErrorRMS = Math.Sqrt(sumMag / ErrorSignal.Length);

            SNR = 20.0 * Math.Log10(SampleRMS / ErrorRMS);
            SNRbyMag = 20.0 * Math.Log10(Magnitude[Cycles] / ErrorRMS);
        }

        static double CalculateTHD(Complex[] fftResult, int sampleRate, double fundamentalFrequency)
        {
            int sampleCount = fftResult.Length;
            double fundamentalPower = 0;
            double harmonicPower = 0;

            for (int i = 0; i < sampleCount / 2; i++)
            {
                double magnitude = fftResult[i].Magnitude;
                double frequency = (double)i * sampleRate / sampleCount;

                if (Math.Abs(frequency - fundamentalFrequency) < 1)
                {
                    fundamentalPower = magnitude;
                }
                else if (frequency > fundamentalFrequency && frequency < 10 * fundamentalFrequency)
                {
                    harmonicPower += magnitude * magnitude;
                }
            }

            double thd = Math.Sqrt(harmonicPower) / fundamentalPower;
            return thd;
        }

        public List<KeyValuePair<string, string>> ToKeyValuePairs(bool isVoltageSamples = false)
        {
            NumericFormatter NF = new NumericFormatter();
            var list = new List<KeyValuePair<string, string>>();

            if (isVoltageSamples)
            {
                list.Add(new KeyValuePair<string, string>("[Voltage Samples]", ""));
            }
            else
            {
                list.Add(new KeyValuePair<string, string>("[Current Samples]", ""));
            }

            list.Add(new KeyValuePair<string, string>("Sampling Rate", string.Format(NF, "{0:%.3pHz}", this.SamplingRate)));
            list.Add(new KeyValuePair<string, string>("Samples", this.Samples.Length.ToString()));
            list.Add(new KeyValuePair<string, string>("Cycles", this.Cycles.ToString()));
            list.Add(new KeyValuePair<string, string>("Points in cycle", this.PointsInCycle.ToString()));

            list.Add(new KeyValuePair<string, string>("Frequency", string.Format(NF, "{0:%.3pHz}", this.Frequency)));
            if (isVoltageSamples)
            {
                list.Add(new KeyValuePair<string, string>("Offset", string.Format(NF, "{0:%.3pV}", this.Magnitude[0])));
                list.Add(new KeyValuePair<string, string>("Peak", string.Format(NF, "{0:%.3pV}", this.Magnitude[Cycles] * Math.Sqrt(2))));
                list.Add(new KeyValuePair<string, string>("PeakMax", string.Format(NF, "{0:%.3pV}", this.Samples.Max())));
                list.Add(new KeyValuePair<string, string>("PeakMin", string.Format(NF, "{0:%.3pV}", this.Samples.Min())));
                list.Add(new KeyValuePair<string, string>("Magnitude", string.Format(NF, "{0:%.3pVrms}", this.Magnitude[Cycles])));
            }
            else
            {
                list.Add(new KeyValuePair<string, string>("Offset", string.Format(NF, "{0:%.3pA}", this.Magnitude[0])));
                list.Add(new KeyValuePair<string, string>("Peak", string.Format(NF, "{0:%.3pA}", this.Magnitude[Cycles] * Math.Sqrt(2))));
                list.Add(new KeyValuePair<string, string>("PeakMax", string.Format(NF, "{0:%.3pA}", this.Samples.Max())));
                list.Add(new KeyValuePair<string, string>("PeakMin", string.Format(NF, "{0:%.3pA}", this.Samples.Min())));
                list.Add(new KeyValuePair<string, string>("Magnitude", string.Format(NF, "{0:%.3pArms}", this.Magnitude[Cycles])));
            }
            list.Add(new KeyValuePair<string, string>("Phase", string.Format(NF, "{0:%.3f°}", this.PhaseInDegree[Cycles])));
            if (isVoltageSamples)
            {
                list.Add(new KeyValuePair<string, string>("Error", string.Format(NF, "{0:%.3pVrms}", this.ErrorRMS)));
                list.Add(new KeyValuePair<string, string>("SampleRMS", string.Format(NF, "{0:%.3pVrms}", this.SampleRMS)));
                list.Add(new KeyValuePair<string, string>("SNR", string.Format(NF, "{0:%.3pDB}", this.SNR)));
                list.Add(new KeyValuePair<string, string>("SNR.Mag", string.Format(NF, "{0:%.3pDB}", this.SNRbyMag)));
            }
            else
            {
                list.Add(new KeyValuePair<string, string>("Error", string.Format(NF, "{0:%.3pArms}", this.ErrorRMS)));
                list.Add(new KeyValuePair<string, string>("SampleRMS", string.Format(NF, "{0:%.3pArms}", this.SampleRMS)));
                list.Add(new KeyValuePair<string, string>("SNR", string.Format(NF, "{0:%.3pDB}", this.SNR)));
                list.Add(new KeyValuePair<string, string>("SNR.Mag", string.Format(NF, "{0:%.3pDB}", this.SNRbyMag)));
            }

            return list;
        }
    }
}
