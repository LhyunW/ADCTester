using Mintech.Device.MBT;
using MZ21_ADCTester.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MZ21_ADCTester
{
    internal class CalCulRate
    {
        static int MZItemCnt;

        static double[,] FreqData;

        static double ZMagResultData;
        static double[] ZMagAbsMaxData;    //절대값 Max
        static double[,] ZMagAbsData;      //절대값
        static double[,] ZMagDisData;      //오차
        static double[] ZMagAvgData;       //평균
        static double[] ZMagMaxData;       //Max
        static double[] ZMagMinData;       //Min
        static double[] ZMagDiffData;      //Min

        static double ZPhaseResultData;
        static double[] ZPhaseAbsMaxData;
        static double[,] ZPhaseAbsData;
        static double[,] ZPhaseDisData;
        static double[] ZPhaseAvgData;
        static double[] ZPhaseMaxData;
        static double[] ZPhaseMinData;
        static double[] ZPhaseDiffData;

        static double[] ZMagRefAvgData;
        static double[] ZPhaseRefAvgData;

        static List<Hzdifference> Hzdifferences = new List<Hzdifference>();

        static CalCulRate() 
        {
        }

        public static double[] CalculRator(List<DataFileInfo> TestList, int ModeIndex)
        {
            MZItemCnt       = TestList[0].EisData.MZItems.Count;

            FreqData        = new double[TestList.Count, MZItemCnt];

            ZMagAbsMaxData = new double[MZItemCnt];
            ZMagAbsData     = new double[TestList.Count, MZItemCnt];
            ZMagDisData     = new double[TestList.Count, MZItemCnt];
            ZMagAvgData     = new double[MZItemCnt];
            ZMagMaxData     = new double[MZItemCnt];
            ZMagMinData     = new double[MZItemCnt];
            ZMagDiffData    = new double[MZItemCnt];

            ZPhaseAbsMaxData = new double[MZItemCnt];
            ZPhaseAbsData    = new double[TestList.Count, MZItemCnt];
            ZPhaseDisData    = new double[TestList.Count, MZItemCnt];
            ZPhaseAvgData    = new double[MZItemCnt];
            ZPhaseMaxData    = new double[MZItemCnt];
            ZPhaseMinData    = new double[MZItemCnt];
            ZPhaseDiffData   = new double[MZItemCnt];
            

            ZMagResultData   = double.MinValue;
            ZPhaseResultData = double.MinValue;



            for (int i = 0; i < MZItemCnt; i++)
            {
                ZMagMaxData[i]    = double.MinValue;
                ZMagMinData[i]    = double.MaxValue;
                ZPhaseMaxData[i]  = double.MinValue;
                ZPhaseMinData[i]  = double.MaxValue;
                ZMagAbsMaxData[i] = double.MinValue;
                ZPhaseAbsMaxData[i] = double.MinValue;
            }

            //평균, Min, Max 
            for (int i = 0; i < TestList.Count; i++)
            {
                for(int j = 0; j < MZItemCnt; j++)
                {
                    FreqData[i,j] = TestList[i].EisData.MZItems[j].Frequency;

                    //평균
                    ZMagAvgData[j] += Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 3);
                    ZPhaseAvgData[j] += Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 3);

                    //Min,Max
                    if (ZMagMaxData[j] < TestList[i].EisData.MZItems[j].Magnitude *1000 )       ZMagMaxData[j]   = TestList[i].EisData.MZItems[j].Magnitude * 1000;
                    if (ZMagMinData[j] > TestList[i].EisData.MZItems[j].Magnitude * 1000)       ZMagMinData[j]   = TestList[i].EisData.MZItems[j].Magnitude * 1000;
                    if (ZPhaseMaxData[j] < TestList[i].EisData.MZItems[j].PhaseInDegree) ZPhaseMaxData[j] = TestList[i].EisData.MZItems[j].PhaseInDegree ;
                    if (ZPhaseMinData[j] > TestList[i].EisData.MZItems[j].PhaseInDegree) ZPhaseMinData[j] = TestList[i].EisData.MZItems[j].PhaseInDegree ;

                    //주파수별 편차
                    ZMagDiffData[j]   = Math.Round((1 - (ZMagMinData[j] / ZMagMaxData[j])) * 100, 2);
                    ZPhaseDiffData[j] = Math.Round((1 - (ZPhaseMinData[j] / ZPhaseMaxData[j])) * 100, 2);
                }
            }

            //절대값, 오차, 절대값들 중 Max
            for (int i = 0; i < TestList.Count; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    //오차
                    if (ModeIndex == 0)
                    {
                        ZMagDisData[i, j] = (1 - ((TestList[i].EisData.MZItems[j].Magnitude * 1000) / Math.Abs((ZMagAvgData[j] / TestList.Count)))) * 100;
                        ZPhaseDisData[i, j] = Math.Abs(ZPhaseAvgData[j] / TestList.Count) - TestList[i].EisData.MZItems[j].PhaseInDegree;
                    }
                    else if (ModeIndex == 2)
                    {
                        ZMagDisData[i, j] = (1 - ((TestList[i].EisData.MZItems[j].Magnitude * 1000) / Math.Abs((ZMagRefAvgData[j] / TestList.Count)))) * 100;
                        ZPhaseDisData[i, j] = Math.Abs(ZPhaseRefAvgData[j] / TestList.Count) - TestList[i].EisData.MZItems[j].PhaseInDegree;
                    }

                    //절대값
                    ZMagAbsData[i, j]   = Math.Abs(ZMagDisData[i, j]);
                    ZPhaseAbsData[i, j] = Math.Abs(ZPhaseDisData[i, j]);

                    //절대값들 중 Max
                    if (ZMagAbsMaxData[j] < ZMagAbsData[i, j]) ZMagAbsMaxData[j] = Math.Round(ZMagAbsData[i, j], 3);
                    if (ZPhaseAbsMaxData[j] < ZPhaseAbsData[i, j]) ZPhaseAbsMaxData[j] = Math.Round(ZPhaseAbsData[i, j], 3);

                    //절대값들 중 Max -> Max
                    if (ZMagResultData < ZMagAbsMaxData[j]) ZMagResultData = Math.Round(ZMagAbsMaxData[j], 2);
                    if (ZPhaseResultData < ZPhaseAbsMaxData[j]) ZPhaseResultData = ZPhaseAbsMaxData[j];
                }
            }

            return new double[] { ZMagResultData, ZPhaseResultData };
        }

        public static void RefAvgCreate(List<DataFileInfo> TestList)
        {
            MZItemCnt = TestList[0].EisData.MZItems.Count;

            ZMagRefAvgData = new double[MZItemCnt];
            ZPhaseRefAvgData = new double[MZItemCnt];

            //평균, Min, Max 
            for (int i = 0; i < TestList.Count; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    //평균
                    ZMagRefAvgData[j] += Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 3);
                    ZPhaseRefAvgData[j] += Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 3);
                }
            }
        }

        public static List<Hzdifference> HzDiffFunc(List<DataFileInfo> TestList)
        {
            for (int i = 0; i < MZItemCnt; i++)
            {
                Hzdifferences.Add(new Hzdifference(TestList[0].EisData.MZItems[i].Frequency
                                                 , ZMagDiffData[i]
                                                 , ZPhaseDiffData[i]));
            }

            return Hzdifferences;
        }
    }

    public  class AbsCalCul
    {
        public string name { get; set; }
        public double value { get; set; }

        public AbsCalCul()
        {
            name = string.Empty;
            value = 0;
        }
    }

    public class Hzdifference
    {
        public double Frequency {  get; set; }
        public double ZMagDiff { get; set; }
        public double ZPhaseDiff { get; set; }

        public Hzdifference(double frequency, double zmagdiff, double zphasediff)
        {
            Frequency = frequency;
            ZMagDiff = zmagdiff;
            ZPhaseDiff = zphasediff;
        }
    }

    public class Data
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}
