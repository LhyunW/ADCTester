using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using System.Numerics;

using Mintech.EIS;
using Mintech.Device;
using Mintech.Device.MBT;

namespace Mintech.Device.MBT
{
    public class MBTZItem : MZItem
    {
        public double Time;
        public double VDC;
        public double Temp;

        public MBTZItem(double freq, double real, double imaginary)
            : base(freq, real, imaginary)
        {
        }

        public MBTZItem(double freq, Complex impedance)
            :base(freq, impedance)
        {
        }
    }

    public class MBTEISData
    {
        public string Model;
        public string SN;

        public DateTime Start;
        public DateTime End;

        public double AlternatingCurr;
        public int SkipCycles;
        public double MaxDelay;
        public string CableType;

        public List<MBTZItem> ZItems = new List<MBTZItem>();
        public double Rs, Rct, Cdl;
        public int ApproxStartIndex, ApproxEndIndex;

        public List<SignalInfo2> SignalInfos = new List<SignalInfo2>();

        public void Add(MBTZItem zItem)
        {
            ZItems.Add(zItem);
        }

        public void SetZData(int i, double freq, double real, double img)
        {
            if (ZItems.Count > i)
            {
                ZItems[i] = new MBTZItem(freq, real, img);
            }
        }

        public List<MZItem> MZItems
        {
            get
            {
                var res = new List<MZItem>();
                foreach (var zItem in ZItems)
                {
                    res.Add((MZItem)zItem);
                }

                return res;
            }
        }
    }
}

namespace MZ21_ADCTester.Common
{
    class DataFileInfo
    {
        public Boolean IsChecked { get; set; }
        public string Name { get; set; }

        private string dirPath;
        public string DirPath => dirPath;

        private string fileName;
        public string FileName => fileName;

        private string path;
        public string Path
        {
            get => path;
            set
            {
                dirPath = System.IO.Path.GetDirectoryName(value);
                fileName = System.IO.Path.GetFileName(value);
                path = value;
            }
        }

        private MBTEISData eisData;
        public MBTEISData EisData { get => eisData; set => eisData = value; }

        //private DataFileType type;
        //public DataFileType Type { get => type; set => type = value; }

        //private string fileVersion;
        //public string FileVersion { get => fileVersion; set => fileVersion = value; }

        //public List<ZData> zDatas = new List<ZData>();
        //public EisInfo eisInfo = new EisInfo();

        //public string ReplacePath(string s)
        //{
        //    Regex regex = new Regex(string.Format("{0}", Regex.Escape(new string(Path.GetInvalidPathChars()))));
        //    s = regex.Replace(s, "");
        //    return s;
        //}
    }

    class DataParser
    {
        public static DataFileInfo ParseDataFile(string filepath)
        {
            var ret = new DataFileInfo();
            ret.Name = "ZData";// + AppData.dataFileInfos.Count;
            ret.Path = filepath;

            //StreamReader sr;
            //try
            //{
            //    sr = new StreamReader(new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
            //}
            //catch (Exception ex)
            //{
            //    Debug.WriteLine(ex.Message);
            //    Debug.WriteLine(ex.StackTrace);

            //    return ret;
            //}
            //string s = sr.ReadLine();
            //string format = s.Split(',')[0];
            //string ver = s.Split(',')[1];

            //if (format == "MFT Data File")
            //{
            //    switch (ver)
            //    {
            //        case "1.0.0.0":
            //            //ret = ParseMFT_1_0_0_0(sr, ret);
            //            break;
            //        case "1.0.1.0":
            //            //ParseMFT_1_0_1_0(sr, ref ret);
            //            break;
            //    }
            //}
            //else if (format == "MBT Data File")
            //{
            //    switch (ver)
            //    {
            //        case "1.0.0.0":
            //            //ret = ParseMBT_1_0_0_0(sr, ret);
            //            break;
            //        case "1.0.1.0":
            //            //ret = ParseMBT_1_0_1_0(sr, ret);
            //            break;
            //    }
            //}
            //else
            //{
            //    sr.Close();
            var sw = Stopwatch.StartNew();
            ret.EisData = ParseMBT(filepath);
            ret.EisData.SignalInfos = ParseMBTSampleData(filepath);
            sw.Stop();
            Console.WriteLine("222 :" + sw.Elapsed);
                // TODO : 나중에 정리
                //Debug.WriteLine("The format of this file is not \"MFT Data File\" format. filePath=" + filepath);
                //}

            //try { sr.Close(); } catch { }

            return ret;
        }

        ////public BindingList<DisplayZItem> ParseMFT_1_0_0_0(StreamReader sr, BindingList<DisplayZItem> ret)
        ////{
        ////    try
        ////    {
        ////        int lineCnt = 0;
        ////        int currCat = 0;
        ////        string s = null;
        ////        while ((s = sr.ReadLine()) != null)
        ////        {
        ////            if (s.Contains("[Instrument Information]")
        ////                || s.Contains("[Measuring Condition]")
        ////                || s.Contains("[Measurement Data]")
        ////                || s.Contains("[Measurement Result]"))
        ////            {
        ////                currCat = s.Contains("[Instrument Information]") ? 1
        ////                        : s.Contains("[Measuring Condition]") ? 2
        ////                        : s.Contains("[Measurement Data]") ? 3
        ////                        : s.Contains("[Measurement Result]") ? 4 : 0;
        ////                lineCnt = 0;
        ////                continue;
        ////            }

        ////            lineCnt++;
        ////            if (currCat == 1) // [Instrument Information]
        ////            {
        ////                if (lineCnt == 2)
        ////                {
        ////                    string[] line = s.Split(',');
        ////                    //line[0] inst model
        ////                    //line[1] inst serial No
        ////                }
        ////            }
        ////            else if (currCat == 2) // [Measuring Condition]
        ////            {
        ////                if (lineCnt == 2)
        ////                {
        ////                    string[] line = s.Split(',');
        ////                    //line[0] inst model
        ////                    //line[1] inst serial No
        ////                }
        ////            }
        ////            else if (currCat == 3) // [Measurement Data]
        ////            {
        ////                string[] line = s.Split(',');
        ////                if (lineCnt > 1 && line.Length > 0 && line[0] != "")
        ////                {
        ////                    int i = 0;
        ////                    DisplayZItem tmp = new DisplayZItem();
        ////                    tmp.Index = double.Parse(line[i++]);
        ////                    tmp.TimeStamp = DateTime.Parse(line[i++]);
        ////                    tmp.Freq = double.Parse(line[i++]);
        ////                    tmp.Zreal = double.Parse(line[i++]) / 1000.0;
        ////                    tmp.Zimag = double.Parse(line[i++]) / 1000.0;
        ////                    tmp.Zmag = double.Parse(line[i++]) / 1000.0;
        ////                    tmp.Zphase = double.Parse(line[i++]);
        ////                    tmp.Vdc = double.Parse(line[i++]);
        ////                    tmp.Temp = double.Parse(line[i++]);
        ////                    tmp.IRange = double.Parse(line[i++]);
        ////                    tmp.Repeat = int.Parse(line[i++]);
        ////                    tmp.Iter = int.Parse(line[i++]);
        ////                    tmp.Rs = GetZVal(line[i++]);
        ////                    tmp.Rct = GetZVal(line[i++]);
        ////                    tmp.Cdl = GetZVal(line[i++]);
        ////                    tmp.ApproxStart = GetApVal(line[i++]);
        ////                    tmp.ApproxEnd = GetApVal(line[i++]);
        ////                    ret.Add(tmp);
        ////                }
        ////            }
        ////            else if (currCat == 4) // [Result]
        ////            {
        ////                string[] line = s.Split(',');
        ////                //tmp.TimeStamp = DateTime.Parse(line[i++]);
        ////            }
        ////        }
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        Debug.WriteLine(ex.Message);
        ////        Debug.WriteLine(ex.StackTrace);
        ////    }
        ////    return ret;
        ////}

        //public static void ParseMFT_1_0_1_0(StreamReader sr, ref DataFileInfo ret)
        //{
        //    try
        //    {
        //        int lineCnt = 0;
        //        int currCat = 0;
        //        string s = null;
        //        while ((s = sr.ReadLine()) != null)
        //        {
        //            if (s.Contains("[Instrument Information]")
        //                || s.Contains("[Measuring Condition]")
        //                || s.Contains("[Measurement Data]")
        //                || s.Contains("[Measurement Result]"))
        //            {
        //                currCat = s.Contains("[Instrument Information]") ? 1
        //                        : s.Contains("[Measuring Condition]") ? 2
        //                        : s.Contains("[Measurement Data]") ? 3
        //                        : s.Contains("[Measurement Result]") ? 4 : 0;
        //                lineCnt = 0;
        //                continue;
        //            }

        //            lineCnt++;
        //            if (currCat == 1) // [Instrument Information]
        //            {
        //                if (lineCnt == 2)
        //                {
        //                    string[] line = s.Split(',');
        //                    //line[0] inst model
        //                    //line[1] inst serial No
        //                }
        //            }
        //            else if (currCat == 2) // [Measuring Condition]
        //            {
        //                if (lineCnt == 2)
        //                {
        //                    string[] line = s.Split(',');
        //                    //line[0] inst model
        //                    //line[1] inst serial No
        //                }
        //            }
        //            else if (currCat == 3) // [Measurement Data]
        //            {
        //                string[] line = s.Split(',');
        //                if (lineCnt > 1 && line.Length > 0 && line[0] != "")
        //                {
        //                    int i = 0;
        //                    var zData = new MBTZData(double.Parse(line[2]), double.Parse(line[3]) / 1000.0, double.Parse(line[4]) / 1000.0);
        //                    ret.zDatas.Add(zData);
        //                    //DisplayZItem tmp = new DisplayZItem();
        //                    //tmp.Index = double.Parse(line[i++]);
        //                    //tmp.TimeStamp = DateTime.Parse(line[i++]);
        //                    //tmp.Freq = double.Parse(line[i++]);
        //                    //tmp.Zreal = double.Parse(line[i++]) / 1000.0;
        //                    //tmp.Zimag = double.Parse(line[i++]) / 1000.0;
        //                    //tmp.Zmag = double.Parse(line[i++]) / 1000.0;
        //                    //tmp.Zphase = double.Parse(line[i++]);
        //                    //tmp.Vdc = double.Parse(line[i++]);
        //                    //tmp.Temp = double.Parse(line[i++]);
        //                    //tmp.IRange = double.Parse(line[i++]);
        //                    //tmp.Repeat = int.Parse(line[i++]);
        //                    //tmp.Iter = int.Parse(line[i++]);
        //                    //tmp.Rs = GetZVal(line[i++]);
        //                    //tmp.Rct = GetZVal(line[i++]);
        //                    //tmp.Cdl = GetZVal(line[i++]);
        //                    //tmp.ApproxStart = GetApVal(line[i++]);
        //                    //tmp.ApproxEnd = GetApVal(line[i++]);
        //                    //ret.Add(tmp);
        //                }
        //            }
        //            else if (currCat == 4) // [Result]
        //            {
        //                string[] line = s.Split(',');
        //                //tmp.TimeStamp = DateTime.Parse(line[i++]);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine(ex.Message);
        //        Debug.WriteLine(ex.StackTrace);
        //    }
        //}

        public static MBTEISData ParseMBT(string filePath)
        {
            MBTEISData ret = null;
            try
            {
                StreamReader sr;
                try
                {
                    sr = new StreamReader(new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    Debug.WriteLine(ex.StackTrace);
                    return null;
                }

                var zData = new MBTEISData();

                double Irange = 0.0;
                int lineCnt = 0;
                bool optionEnd = false;
                string s = null;
                while ((s = sr.ReadLine()) != null && !s.Contains("Circuit Elements"))
                {
                    if (!s.Contains("Measurement Result") && !s.Contains("Measuring Result") && !optionEnd)
                    {
                        if (lineCnt == 1)
                        {
                            lineCnt = 0;
                            zData.AlternatingCurr = double.Parse(s.Split(',')[1]);
                            zData.SkipCycles = int.Parse(s.Split(',')[2]);
                            zData.MaxDelay = double.Parse(s.Split(',')[3]);
                            //zData.CableType = s.Split(',')[4];
                        }
                        if (s.Contains("Alternating Current"))
                        {
                            lineCnt = 1;
                        }

                        continue;
                    }
                    else
                    {
                        optionEnd = true;
                    }

                    string[] line = s.Split(',');
                    if (line.Length < 2 || !double.TryParse(line[1], out double result))
                        continue;

                    if (line.Length >= 10)
                    {
                        var zItem = new MBTZItem(double.Parse(line[3]), double.Parse(line[4]) / 1000.0, double.Parse(line[5]) / 1000.0);
                        //zItem.Index = double.Parse(line[1]);
                        zItem.Time = double.Parse(line[2]);
                        //zItem.Freq = double.Parse(line[3]);
                        //zItem.Zreal = double.Parse(line[4]) / 1000;
                        //zItem.Zimag = double.Parse(line[5]) / 1000;
                        //zItem.Zmod = double.Parse(line[6]) / 1000;
                        //zItem.Zphase = double.Parse(line[7]);
                        zItem.VDC = double.Parse(line[8]);
                        zItem.Temp = double.Parse(line[9]);
                        zData.Add(zItem);
                    }
                }
                sr.Close();

                ret = zData;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }

            return ret;
            //var zData = new MBTEISData(double.Parse(line[2]), double.Parse(line[3]) / 1000.0, double.Parse(line[4]) / 1000.0);
        }

        public static List<SignalInfo2> ParseMBTSampleData(string filePath)
        {
            List<SignalInfo2> ret = null;

            StreamReader sr;
            try
            {
                sr = new StreamReader(new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
                return null;
            }

            try
            {
                var sigInfos = new List<SignalInfo2>();
                bool isSampleData = false;
                string s = null;
                while ((s = sr.ReadLine()) != null)
                {
                    if (isSampleData)
                    {
                        string[] line = s.Split(',');
                        if (line.Length < 2 || !double.TryParse(line[1], out double result))
                            continue;

                        if (line.Length >= 10)
                        {
                            var temp            = double.Parse(line[0]); //file.Write(item.AuxTemperature.ToString() + ",");
                            var volt            = double.Parse(line[1]); //file.Write(item.AuxVoltage.ToString() + ",");
                            var currRange       = double.Parse(line[2]); //file.Write(((int)item.CurrentRange).ToString() + ",");
                            var cycle           = double.Parse(line[3]);//file.Write(item.Cycle.ToString() + ",");
                            var freq            = double.Parse(line[4]);//file.Write(item.Frequency.ToString() + ",");
                            var real            = double.Parse(line[5]);//file.Write(item.Impedance.Real.ToString() + ",");
                            var imaginary       = double.Parse(line[6]);//file.Write(item.Impedance.Imaginary.ToString() + ",");
                            var samplingRate    = double.Parse(line[7]);//file.Write(item.SamplingRate.ToString() + ",");
                            var time            = double.Parse(line[8]);//file.Write(item.Time.ToString() + ",");

                            var currs = new List<double>();
                            var volts = new List<double>();

                            var pointsInCycle = samplingRate / freq;

                            var startIdx = 9;
                            for (int i = startIdx; i < 1024 + startIdx; i++)
                            {
                                currs.Add(double.Parse(line[i]));
                            }

                            startIdx += 1024;
                            for (int i = startIdx; i < 1024 + startIdx; i++)
                            {
                                volts.Add(double.Parse(line[i]));
                            }

                            var vDCItems = new List<VDCItem>();
                            for (int i = 0; i < 1024; i++)
                            {
                                var a = new VDCItem(i, volts[i], currs[i], (int)pointsInCycle, freq);
                                vDCItems.Add(a);
                            }

                            var zItem = new SignalInfo2(new SampleData(vDCItems));
                            sigInfos.Add(zItem);
                        }
                    }
                    else if (s.Contains("SampleRawData"))
                    {
                        isSampleData = true;
                        continue;
                    }
                }
                ret = sigInfos;
                sr.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
            }

            return ret;
        }

        //private static void SampleWriteFile(String fullFilePath, List<ZItem> samples)
        //{
        //    StreamWriter file = new StreamWriter(fullFilePath + ".csv", true);
        //    file.WriteLine();
        //    file.WriteLine("SampleRawData");

        //    foreach (ZItem item in samples)
        //    {
        //        file.Write(item.AuxTemperature.ToString() + ",");
        //        file.Write(item.AuxVoltage.ToString() + ",");
        //        file.Write(((int)item.CurrentRange).ToString() + ",");
        //        file.Write(item.Cycle.ToString() + ",");
        //        file.Write(item.Frequency.ToString() + ",");
        //        file.Write(item.Impedance.Real.ToString() + ",");
        //        file.Write(item.Impedance.Imaginary.ToString() + ",");
        //        file.Write(item.SamplingRate.ToString() + ",");
        //        file.Write(item.Time.ToString() + ",");
        //        foreach (double cur in item.CurrentSamples)
        //        {
        //            file.Write(cur.ToString() + ",");
        //        }
        //        foreach (double vol in item.VoltageSamples)
        //        {
        //            file.Write(vol.ToString() + ",");
        //        }
        //        file.WriteLine();
        //    }

        //    file.Flush();
        //    file.Close();
        //}
        //public List<ZData> LoadZData(string path)
        //{
        //    List<ZData> result = new List<ZData>();
        //    if (File.Exists(path))
        //    {
        //        using (var sr = new StreamReader(path))
        //        {
        //            string s;
        //            while ((s = sr.ReadLine()) != null)
        //            {
        //                double freq = 0.0, real = 0.0, image = 0.0;
        //                string[] valueStrs = s.Split(',');

        //                try { freq = double.Parse(valueStrs[0]); } catch { Debug.WriteLine("Data에 문제있음"); }
        //                try { real = double.Parse(valueStrs[1]); } catch { Debug.WriteLine("Data에 문제있음"); }
        //                try { image = double.Parse(valueStrs[2]); } catch { Debug.WriteLine("Data에 문제있음"); }
        //                result.Add(new ZData(freq, real, image));
        //            }
        //        }
        //    }
        //    return result;
        //}

        //public static EisInfo ParseDataFile(string filePath)
        //{
        //    StreamReader sr = null;
        //    try
        //    {
        //        sr = new StreamReader(filePath);
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine("파일을 열 수 없습니다. FilePath : " + filePath);
        //        return null;
        //    }

        //    try
        //    {
        //        EisInfo eisInfo = new EisInfo();
        //        eisInfo.EisDatas = new List<EisData>();
        //        eisInfo.ZDatas = new List<ZData>();

        //        LogState state = LogState.None;
        //        int lineCnt = 0;

        //        string s = null;
        //        while ((s = sr.ReadLine()) != null)
        //        {
        //            if (s.Contains("Instrument Information") || s.Contains("Measuring Time") || s.Contains("Measuring Conditions")
        //                || s.Contains("Measurement Result") || s.Contains("Values of Circuit Elements"))
        //            {
        //                if (s.Contains("Instrument Information"))
        //                {
        //                    state = LogState.InstrumentInformation;
        //                }
        //                else if (s.Contains("Measuring Time"))
        //                {
        //                    state = LogState.MeasuringTime;
        //                }
        //                else if (s.Contains("Measuring Conditions"))
        //                {
        //                    state = LogState.MeasuringConditions;
        //                }
        //                else if (s.Contains("Measurement Result"))
        //                {
        //                    state = LogState.MeasurementResult;
        //                }
        //                else //(s.Contains("Values of Circuit Elements"))
        //                {
        //                    state = LogState.ValuesofCircuitElements;
        //                }
        //                lineCnt = 0;
        //                continue;
        //            }
        //            else
        //            {
        //                lineCnt++;
        //            }

        //            string[] csvDatas = s.Split(',');
        //            if (state == LogState.InstrumentInformation && lineCnt == 2)
        //            {
        //                eisInfo.model = csvDatas[1];
        //                eisInfo.serialNo = csvDatas[2];
        //            }
        //            else if (state == LogState.MeasuringTime && lineCnt == 2)
        //            {

        //                eisInfo.start = csvDatas[1];
        //                eisInfo.end = csvDatas[2];
        //                //eisInfo.start = DateTime.Parse(csvDatas[1]);
        //                //eisInfo.end = DateTime.Parse(csvDatas[2]);
        //            }
        //            else if (state == LogState.MeasuringConditions && lineCnt == 2)
        //            {
        //                eisInfo.current = double.Parse(csvDatas[1]);
        //                eisInfo.skipCycles = double.Parse(csvDatas[2]);
        //                eisInfo.maxDelay = double.Parse(csvDatas[3]);
        //            }
        //            else if (state == LogState.MeasurementResult && lineCnt > 1)
        //            {
        //                if (csvDatas.Length > 9 && double.TryParse(csvDatas[1], out double result)
        //                   && double.TryParse(csvDatas[9], out double result2))
        //                {
        //                    EisData eisData = new EisData();
        //                    eisData.time = double.Parse(csvDatas[2]);
        //                    double freq = double.Parse(csvDatas[3]);
        //                    double zReal = double.Parse(csvDatas[4]) / 1000.0;
        //                    double zImag = double.Parse(csvDatas[5]) / 1000.0;
        //                    double zMod = double.Parse(csvDatas[6]) / 1000.0;
        //                    double zPhase = double.Parse(csvDatas[7]);
        //                    eisData.vdc = double.Parse(csvDatas[8]);
        //                    eisData.temp = double.Parse(csvDatas[9]);
        //                    ZData zData = new ZData(freq, zReal, zImag);

        //                    eisInfo.EisDatas.Add(eisData);
        //                    eisInfo.ZDatas.Add(zData);
        //                }
        //            }
        //            if (state == LogState.ValuesofCircuitElements && lineCnt == 2)
        //            {
        //                if (double.TryParse(csvDatas[1], out eisInfo.Rs))
        //                {
        //                    eisInfo.Rs /= 1000.0;
        //                }
        //                else
        //                {
        //                    eisInfo.Rs = -1;
        //                }

        //                if (double.TryParse(csvDatas[2], out eisInfo.Rct))
        //                {
        //                    eisInfo.Rct /= 1000.0;
        //                }
        //                else
        //                {
        //                    eisInfo.Rct = -1;
        //                }

        //                if (double.TryParse(csvDatas[3], out eisInfo.Cdl))
        //                {
        //                    eisInfo.Cdl /= 1000.0;
        //                }
        //                else
        //                {
        //                    eisInfo.Cdl = -1;
        //                }

        //                if (!(int.TryParse(csvDatas[4], out eisInfo.ApproxStart)))
        //                {
        //                    eisInfo.ApproxStart = -1;
        //                }

        //                if (!(int.TryParse(csvDatas[5], out eisInfo.ApproxEnd)))
        //                {
        //                    eisInfo.ApproxEnd = -1;
        //                }
        //            }
        //        }

        //        sr.Close();
        //        if (state != LogState.None)
        //        {
        //            return eisInfo;
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine("Data에 문제있음");
        //        Debug.WriteLine(ex.StackTrace);
        //        sr.Close();
        //        return null;
        //    }
        //}
    }
}
