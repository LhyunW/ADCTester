using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.ComponentModel;
using System.IO;
using System.Diagnostics;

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
    }
}
