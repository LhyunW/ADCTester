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

using Mintech.Device.MxZ;
using Mintech.Device.MxZ.Packets;
using Complex = System.Numerics.Complex;
namespace MZ21_ADCTester.Common
{
    class Util
    {
        // Enum 멤버의 Description 어트리뷰트 값을 가져오는 함수
        public static string GetEnumDescription(Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            DescriptionAttribute attribute = (DescriptionAttribute)field.GetCustomAttribute(typeof(DescriptionAttribute));
            return attribute == null ? value.ToString() : attribute.Description;
        }

        public static List<ZItem> ParseData(string filePath)
        {
            var res = new List<ZItem>();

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

                res.Add(new ZItem(freq, real, img));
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
            var reference = new List<ZItem>();
            for (int i = 0; i < zDatas.Count(); i++)
            {
                reference.Add(new ZItem(zDatas[i].Frequency.Frequency, trueR, 0));
            }

            return SolveLinearEquations(zDatas, reference);
        }

        public static CalibCoefficient SolveLinearEquations(List<st_eis_test_procedure_result2> zDatas, List<ZItem> reference)
        {
            var reals = new List<ZItem>();
            for (int i = 0; i < zDatas.Count(); i++)
            {
                reals.Add(new ZItem(zDatas[i].Frequency.Frequency, zDatas[i].ZReal, zDatas[i].ZImaginary));
            }
            return SolveLinearEquations(reals, reference);
        }

        public static CalibCoefficient SolveLinearEquations(List<ZItem> zDatas, List<ZItem> reference)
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

    }
}
