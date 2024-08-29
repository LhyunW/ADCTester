using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.ComponentModel;
using System.IO;
using System.Diagnostics;

using MathNet.Numerics.LinearAlgebra;

using Mintech.EIS;
using Mintech.Device;
using Mintech.Device.MBT;
using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;

using MZ21_ADCTester.ViewModel;

using Complex = System.Numerics.Complex;
namespace MZ21_ADCTester.Common
{
    class Util
    {
        public static List<List<MZItem>> Convert(List<List<DisplayZItem>> zDatasList)
        {
            var listList = new List<List<MZItem>>();

            foreach (var zDatas in zDatasList)
            {
                listList.Add(Convert(zDatas));
            }
            return listList;
        }

        public static List<MZItem> Convert(List<DisplayZItem> zDatas)
        {
            var list = new List<MZItem>();
            foreach (var zItem in zDatas)
            {
                list.Add(((MZItem)zItem));
            }
            return list;
        }

        public static List<ListItemZData2> Convert(List<MBTZItem> zItems)
        {
            var list = new List<ListItemZData2>();
            for (int i = 0; i < zItems.Count; i++)
            {
                var zItem = zItems[i];
                list.Add((new ListItemZData2(i + 1, zItem)));
            }
            return list;
        }


        // Enum 멤버의 Description 어트리뷰트 값을 가져오는 함수
        public static string GetEnumDescription(Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            DescriptionAttribute attribute = (DescriptionAttribute)field.GetCustomAttribute(typeof(DescriptionAttribute));
            return attribute == null ? value.ToString() : attribute.Description;
        }

        public static List<MZItem> Parse3LineData(string filePath)
        {
            var res = new List<MZItem>();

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

            while (!sr.EndOfStream)
            {
                string s = sr.ReadLine();
                var data = s.Split(',');

                double freq;
                if(!double.TryParse(data[0], out freq))
                {
                    continue;
                }

                double real;
                if (!double.TryParse(data[1], out real))
                {
                    continue;
                }

                double img;
                if (!double.TryParse(data[2], out img))
                {
                    continue;
                }

                res.Add(new MZItem(freq, real, img));
            }

            if (res.Count == 0)
                return null;

            return res;
        }

        public static double GetRange(CurrentRange range)
        {
            return GetRange((int)range);
        }

        public static double GetRange(int range)
        {
            var res = range == 1 ? 4
                : range == 2 ? 2
                : range == 3 ? 0.4 : 0.2;
            return res;
        }

        public static CalibCoefficient SolveLinearEquations(List<st_eis_test_procedure_result2> zDatas, double trueR)
        {
            var reference = new List<MZItem>();
            for (int i = 0; i < zDatas.Count(); i++)
            {
                reference.Add(new MZItem(zDatas[i].Frequency.Frequency, trueR, 0));
            }

            return SolveLinearEquations(zDatas, reference);
        }

        public static CalibCoefficient SolveLinearEquations(List<st_eis_test_procedure_result2> zDatas, List<MZItem> reference)
        {
            var reals = new List<MZItem>();
            for (int i = 0; i < zDatas.Count(); i++)
            {
                reals.Add(new MZItem(zDatas[i].Frequency.Frequency, zDatas[i].ZReal, zDatas[i].ZImaginary));
            }
            return SolveLinearEquations(reals, reference);
        }

        public static CalibCoefficient SolveLinearEquations(List<MZItem> zDatas, List<MZItem> reference)
        {
            var count = zDatas.Count();
            // Ztrue = Rtrue = Zmeas * (1 + j*1/f*N1 + j*f*N2 + f*f*N3) / (1 + j*1/f*D1 + j*f*D2 + f*f*D3)
            Matrix<double> A = Matrix<double>.Build.Dense(count * 2, 6);
            Vector<double> y = Vector<double>.Build.Dense(count * 2);

            for (int i = 0; i < count; i++)
            {
                double f = zDatas[i].Frequency;
                double fsq = f * f;
                double real = zDatas[i].Real;
                double img = zDatas[i].Imaginary;

                double tReal = reference[i].Real;
                double tImag = reference[i].Imaginary;

                A[2 * i, 0] = -img / f;
                A[2 * i, 1] = -img * f;
                A[2 * i, 2] = real * fsq;
                A[2 * i, 3] = tImag / f;
                A[2 * i, 4] = tImag * f;
                A[2 * i, 5] = -tReal * fsq;
                A[2 * i + 1, 0] = real / f;
                A[2 * i + 1, 1] = real * f;
                A[2 * i + 1, 2] = img * fsq;
                A[2 * i + 1, 3] = -tReal / f;
                A[2 * i + 1, 4] = -tReal * f;
                A[2 * i + 1, 5] = -tImag * fsq;
                y[2 * i] = tReal - real;
                y[2 * i + 1] = tImag - img;
            }

            Vector<double> result = Vector<double>.Build.Dense(6);
            try
            {
                result = A.Solve(y);
                var resList = result.ToList();
                var res = new CalibCoefficient(resList[0], resList[1], resList[2], resList[3], resList[4], resList[5]);
                return res;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public static string ToUTF8String(byte[] array)
        {
            int nullIndex = Array.IndexOf(array, (byte)0x00);
            var decodLen = nullIndex == -1 ? array.Length : nullIndex + 1;
            return Encoding.UTF8.GetString(array, 0, decodLen);
        }

        public static string CharArrayToString(char[] array)
        {
            int nullIndex = Array.IndexOf(array, '\0'); // null 문자('\0')의 인덱스를 찾음

            if (nullIndex >= 0)
            {
                return new string(array, 0, nullIndex); // null 이전까지의 데이터를 string으로 변환
            }
            else
            {
                return new string(array); // char 배열의 모든 데이터를 string으로 변환
            }
        }

        public static void ReplaceWithNull(ref byte[] array, string str)
        {
            var strBytes = Encoding.UTF8.GetBytes(str);
            // char 배열에 문자열 복사
            for (int i = 0; i < array.Length; i++)
            {
                if (i < strBytes.Length)
                {
                    array[i] = strBytes[i];
                }
                else
                {
                    array[i] = 0x00;
                    break;
                }
            }

            array[array.Length - 1] = 0x00;
        }

        public static string ByteArrayToIpAddr(byte[] ip)
        {
            if (ip.Length != 4)
            {
                throw new ArgumentException("바이트 배열은 4바이트여야 합니다.");
            }

            return $"{ip[0]}.{ip[1]}.{ip[2]}.{ip[3]}";
        }
        // IP 주소 문자열을 파싱하고 byte 배열에 저장.
        public static bool IpAddrToByteArray(string ip, out byte[] ipBytes)
        {
            ipBytes = new byte[4]; // IP 주소를 저장할 4바이트 배열

            // IP 주소를 '.'으로 분할
            string[] parts = ip.Split('.');
            if (parts.Length != 4)
            {
                return false; // 올바른 IP 주소가 아님
            }

            for (int i = 0; i < 4; i++)
            {
                if (byte.TryParse(parts[i], out byte octet))
                {
                    ipBytes[i] = octet;
                }
                else
                {
                    return false; // 올바른 IP 주소가 아님
                }
            }

            return true; // 올바른 IP 주소임
        }

        public static void WriteEisDataFile(TestResult testResult, string hostName)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}EIS_[{1}]_{2}.csv", targForderPath, hostName.Replace('.', '_'), DateTime.Now.ToString("yyyyMMddHHmmss"));
            var di = new DirectoryInfo(targForderPath);
            if (!di.Exists)
            {
                di.Create();
            }

            StreamWriter file;
            try
            {
                file = new StreamWriter(filePath, false, Encoding.UTF8);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
                return;
            }

            //var sample = new SampleData(tResItems);
            //var sigInfo = new SignalInfo(sample.VAC, sample.PointsInCycle, sample.Frequency);
            //var sigInfo2 = new SignalInfo2(sample);
            var tRes = testResult.StTestResult;

            var stepResult = tRes.StepResult;
            var currentRange = tRes.Range == 1 ? 4
                : tRes.Range == 2 ? 2
                : tRes.Range == 3 ? 0.4 : 0.2;
            file.WriteLine("SampleRawData");
            for (int i = 0; i < tRes.StepCount; i++)
            {
                var stepResItem = stepResult[i];
                var freq = stepResItem.Frequency.Frequency;
                var cycles = stepResItem.SamplingNumber / stepResItem.SamplingCount;
                var samplingRate = freq * stepResItem.SamplingCount;

                file.Write(0.0 + ","); // AuxTemperature
                file.Write(stepResItem.VDCRms + ","); // AuxVoltage
                file.Write(currentRange + ","); //CurrentRange
                file.Write(cycles + ",");
                file.Write(freq + ",");
                file.Write(stepResItem.ZReal + ",");
                file.Write(stepResItem.ZImaginary + ",");
                file.Write(samplingRate + ",");
                file.Write(stepResItem.StepDuration + ","); // Time

                var tResItems = testResult.RawData[i];
                foreach (VDCItem item in tResItems)
                {
                    file.Write(item.I + ",");
                }
                foreach (VDCItem item in tResItems)
                {
                    file.Write(item.V + ",");
                }
                file.WriteLine();
            }

            file.WriteLine();

            file.Flush();
            file.Close();
            file.Dispose();
        }

        public static void WriteMBTEisDataFile(TestResult tRes, string hostName, string Temp)
        {
            var targForderPath = string.Format("{0}Data\\", AppDomain.CurrentDomain.BaseDirectory);
            var filePath = string.Format("{0}MBTEIS_[{1}]_{2}.csv", targForderPath, hostName.Replace('.', '_'), DateTime.Now.ToString("yyyyMMddHHmmss"));

            if (!Directory.Exists(targForderPath))
            {
                Directory.CreateDirectory(targForderPath);
            }

            StreamWriter file;
            try
            {
                file = new StreamWriter(filePath, false, Encoding.UTF8);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
                return;
            }

            //meas option str 처리부
            file.WriteLine("Instrument Information,");
            file.WriteLine(",Model,Serial No.,");
            file.WriteLine(",MFZ,S/N,");
            file.WriteLine("");
            file.WriteLine("Measuring Time,");
            file.WriteLine(",Start,End,Duration(s),");
            var startDt = tRes.StTestResult.StartTimeStamp.ToDateTime();
            var endDt = tRes.StTestResult.EndTimeStamp.ToDateTime();
            TimeSpan duration = endDt - startDt;
            file.WriteLine(",{0},{1},{2},", startDt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                endDt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"), duration.TotalSeconds.ToString("F3"));
            file.WriteLine();
            file.WriteLine("Measuring Condition,");
            file.WriteLine(",Alternating Current(A),Skip Cycles,Max Delay(s),Cable Type,");
            file.WriteLine(",{0},0,{1},None,", Util.GetRange(tRes.StTestResult.Range), tRes.StTestResult.StartDelay);
            file.WriteLine("");
            file.WriteLine("Measurement Result,");
            file.WriteLine(",No.,Time(s),Freq(Hz),Z_re(mΩ),Z_im(mΩ),Z_mag(mΩ),Z_phase(°),Vdc(V),Temp(℃),");

            //데이터 출력부
            for (int i = 0; i < tRes.StTestResult.StepCount; i++)
            {
                var step = tRes.StTestResult.StepResult[i];
                file.WriteLine(",{0},{1},{2},{3},{4},{5},{6},{7},{8},",
                    (i + 1),
                    0,
                    step.Frequency.Frequency.ToString("F3"),
                    step.ZReal * 1000,
                    step.ZImaginary * 1000,
                    step.ZMagnitude * 1000,
                    step.ZPhaseDegree,
                    step.VDCRms,
                    Temp);
            }

            //freq_list = freq.ToArray();
            //re_list = re.ToArray();
            //im_list = im.ToArray();

            file.WriteLine("");
            file.WriteLine("Values of Circuit Elements,");
            file.WriteLine(",Rs[mΩ],Rct[mΩ],Cdl[F],Approximation Start,Approximation End,");
            file.WriteLine(",{0:G6},{1:G6},{2:G6},{3},{4},", 0, 0, 0, 0, 0);
            //file.WriteLine(",{0:G6},{1:G6},{2:G6},{3},{4},", auto_result[0] * 1000, auto_result[1] * 1000, auto_result[2] / 1000, (start_index + 1), end_index + 1);

            //start_index = approximation_calc_starting(im);

            //if (start_index < 0 || start_index > im.Count)
            //{
            //    file.WriteLine(",Out of Range,Out of Range,Out of Range,,,");
            //    mf.Auto_result_msg = "Out of Range";
            //}
            //else if (start_index > im.Count - 3)
            //{
            //    file.WriteLine(",Out of Range,Out of Range,Out of Range,,,");
            //    auto_result[0] = re_list[start_index - 1];
            //    mf.Auto_result_msg = "Out of Range";
            //}
            //else
            //{
            //    end_index = approximation_calc_ending(start_index, re, im);
            //    if (end_index > im_list.Length || end_index <= 0)
            //    {
            //        file.WriteLine(",Out of Range,Out of Range,Out of Range,,,");
            //        mf.Auto_result_msg = "Out of Range";
            //    }
            //    else
            //    {
            //        Mintech.Devices.MBT1000.EisCals.calc_nyquist(freq_list.Length, start_index, end_index, freq_list, re_list, im_list, auto_result);
            //        if ((auto_result[0] < 0) || (auto_result[1] < 0) || (auto_result[2] < 0))
            //        {
            //            file.WriteLine(",Out of Range,Out of Range,Out of Range,,,");
            //            mf.Auto_result = auto_result;
            //            mf.Auto_result_msg = "Out of Range";
            //        }
            //        else
            //        {
            //            mf.Auto_result = auto_result;
            //            mf.Auto_result_msg = "OK";
            //            file.WriteLine("," + string.Format("{0:G6}", auto_result[0] * 1000) + "," + string.Format("{0:G6}", auto_result[1] * 1000) + "," + string.Format("{0:G6}", auto_result[2] / 1000) + "," + (start_index + 1) + "," + (end_index + 1) + ",");
            //        }
            //    }
            //}

            var stTRes = tRes.StTestResult;

            var stepResult = stTRes.StepResult;
            var currentRange = stTRes.Range == 1 ? 4
                : stTRes.Range == 2 ? 2
                : stTRes.Range == 3 ? 0.4 : 0.2;
            file.WriteLine("SampleRawData");
            for (int i = 0; i < stTRes.StepCount; i++)
            {
                var stepResItem = stepResult[i];
                var freq = stepResItem.Frequency.Frequency;
                var cycles = stepResItem.SamplingNumber / stepResItem.SamplingCount;
                var samplingRate = freq * stepResItem.SamplingCount;

                file.Write(0.0 + ","); // AuxTemperature
                file.Write(stepResItem.VDCRms + ","); // AuxVoltage
                file.Write(currentRange + ","); //CurrentRange
                file.Write(cycles + ",");
                file.Write(freq + ",");
                file.Write(stepResItem.ZReal + ",");
                file.Write(stepResItem.ZImaginary + ",");
                file.Write(samplingRate + ",");
                file.Write(stepResItem.StepDuration + ","); // Time

                if (i > tRes.RawData.Count-1) break;

                var tResItems = tRes.RawData[i];
                foreach (VDCItem item in tResItems)
                {
                    file.Write(item.I + ",");
                }
                foreach (VDCItem item in tResItems)
                {
                    file.Write(item.V + ",");
                }
                file.WriteLine();
            }

            file.WriteLine();

            //데이터 출력끝

            file.Flush();
            file.Close();
        }

        public static double GetRadian(double degree)
        {
            return (Math.PI / 180) * degree;
        }
    }
}
