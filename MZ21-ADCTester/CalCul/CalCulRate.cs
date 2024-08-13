using DevExpress.Pdf.Native;
using DevExpress.Utils;
using DevExpress.Xpf.Editors.Helpers;
using DevExpress.Xpo.DB;
using Mintech.Device.MBT;
using MZ21_ADCTester.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

        //Channel 별
        static double[,] ZMagChaAvgData = new double[10, 256];
        static double ZMagChAbsMaxData;    //절대값 Max

        static double[,] ZPhaseChaAvgData = new double[10, 256];
        static double ZPhaseChAbsMaxData;    //절대값 Max

        static double[,] ZChaResultData = new double[10, 2];

        //Ref
        static double[] ZMagRefAvgData;
        static double ZMagRefAbsMaxData;    //절대값 Max

        static double[] ZPhaseRefAvgData;
        static double ZPhaseRefAbsMaxData;    //절대값 Max

        static double ZMagRefDisData;      //오차
        static double ZPhaseRefDisData;      //오차

        static double ZMagRefAbsData;      //절대값
        static double ZPhaseRefAbsData;      //절대값

        static double[,] ZRefResultData;



        static List<Hzdifference> Hzdifferences = new List<Hzdifference>();

        static Dictionary<int, List<List<double>>> ZMagOrgDic = new Dictionary<int, List<List<double>>>();
        static Dictionary<int, List<List<double>>> ZPhaseOrgDic = new Dictionary<int, List<List<double>>>();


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

            ZMagOrgDic.Clear();
            ZPhaseOrgDic.Clear();
            
            MZItemCnt = TestList[0].EisData.MZItems.Count;

            ZMagRefAvgData = new double[MZItemCnt];
            ZPhaseRefAvgData = new double[MZItemCnt];

            //평균, Min, Max 
            for (int i = 0; i < TestList.Count; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    //평균
                    ZMagRefAvgData[j] += Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 5);
                    ZPhaseRefAvgData[j] += TestList[i].EisData.MZItems[j].PhaseInDegree;
                }
            }

            for (int j = 0; j < MZItemCnt; j++)
            {
                //평균
                ZMagRefAvgData[j] = Math.Round(ZMagRefAvgData[j] / TestList.Count, 5);
                ZPhaseRefAvgData[j] = Math.Round(ZPhaseRefAvgData[j] / TestList.Count, 4);
            }
        }

        public static void RefOrgCreate(List<DataFileInfo> TestList, int ChIndex)
        {
            MZItemCnt = TestList[0].EisData.MZItems.Count;

            //평균, Min, Max 
            for (int i = 0; i < TestList.Count; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    if (ZMagOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZMagOrgDic[ChIndex].Count <= i) ZMagOrgDic[ChIndex].Add(new List<double>());
                        ZMagOrgDic[ChIndex][i].Add(Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 5));
                    }
                    else
                    {
                        ZMagOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 5) } // 첫 번째 값 추가
                        });
                    }

                    if (ZPhaseOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZPhaseOrgDic[ChIndex].Count <= i) ZPhaseOrgDic[ChIndex].Add(new List<double>());
                        ZPhaseOrgDic[ChIndex][i].Add(Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 4));
                    }
                    else
                    {
                        ZPhaseOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree,4) } // 첫 번째 값 추가
                        });
                    }
                }
            }
        }

        //public static void RefAvgCreate(List<DataFileInfo> TestList)
        //{
        //    MZItemCnt = TestList[0].EisData.MZItems.Count;

        //    ZMagRefAvgData = new double[MZItemCnt];
        //    ZPhaseRefAvgData = new double[MZItemCnt];

        //    //평균, Min, Max 
        //    for (int i = 0; i < TestList.Count; i++)
        //    {
        //        for (int j = 0; j < MZItemCnt; j++)
        //        {
        //            //평균
        //            ZMagRefAvgData[j] += Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 3);
        //            ZPhaseRefAvgData[j] += Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 3);
        //        }
        //    }
        //}

        public static double[,] RefResultCreate(int DataCnt)
        {
            ZRefResultData = new double[DataCnt, 2];

            ZMagAbsMaxData = new double[MZItemCnt];
            ZMagAbsData = new double[DataCnt, MZItemCnt];
            ZMagDisData = new double[DataCnt, MZItemCnt];
            ZMagAvgData = new double[MZItemCnt];
            ZMagMaxData = new double[MZItemCnt];
            ZMagMinData = new double[MZItemCnt];
            ZMagDiffData = new double[MZItemCnt];

            ZPhaseAbsMaxData = new double[MZItemCnt];
            ZPhaseAbsData = new double[DataCnt, MZItemCnt];
            ZPhaseDisData = new double[DataCnt, MZItemCnt];
            ZPhaseAvgData = new double[MZItemCnt];
            ZPhaseMaxData = new double[MZItemCnt];
            ZPhaseMinData = new double[MZItemCnt];
            ZPhaseDiffData = new double[MZItemCnt];

            ZMagResultData = double.MinValue;
            ZPhaseResultData = double.MinValue;

            for (int i = 0; i < MZItemCnt; i++)
            {
                ZMagMaxData[i] = double.MinValue;
                ZMagMinData[i] = double.MaxValue;
                ZPhaseMaxData[i] = double.MinValue;
                ZPhaseMinData[i] = double.MaxValue;
                ZMagAbsMaxData[i] = double.MinValue;
                ZPhaseAbsMaxData[i] = double.MinValue;
            }
            //평균, Min, Max 
            for (int i = 0; i < DataCnt; i++)
            {
                for (int j = 0; j < ZMagOrgDic[i].Count; j++)
                {
                    for (int z = 0; z < MZItemCnt; z++)
                    {
                        //FreqData[i, z] = TestList[i].EisData.MZItems[z].Frequency;

                        //Min,Max
                        if (ZMagMaxData[z] < ZMagOrgDic[i][j][z] * 1000) ZMagMaxData[z] = ZMagOrgDic[i][j][z] * 1000;
                        if (ZMagMinData[z] > ZMagOrgDic[i][j][z] * 1000) ZMagMinData[z] = ZMagOrgDic[i][j][z] * 1000;
                        if (ZPhaseMaxData[z] < ZPhaseOrgDic[i][j][z]) ZPhaseMaxData[z] = ZPhaseOrgDic[i][j][z];
                        if (ZPhaseMinData[z] > ZPhaseOrgDic[i][j][z]) ZPhaseMinData[z] = ZPhaseOrgDic[i][j][z];

                        //주파수별 편차
                        ZMagDiffData[z] = Math.Round((1 - (ZMagMinData[z] / ZMagMaxData[z])) * 100, 2);
                        ZPhaseDiffData[z] = Math.Round((1 - (ZPhaseMinData[z] / ZPhaseMaxData[z])) * 100, 2);
                    }
                }
            }

            for (int i = 0; i < DataCnt; i++)
            {
                ZMagResultData = double.MinValue;
                ZPhaseResultData = double.MinValue;
                ZMagRefAbsMaxData = double.MinValue;
                ZPhaseRefAbsMaxData = double.MinValue;

                for (int j = 0; j < ZMagOrgDic[i].Count; j++)
                {
                    //절대값, 오차, 절대값들 중 Max
                    for (int z = 0; z < MZItemCnt; z++)
                    {
                        //오차
                        ZMagRefDisData = Math.Round(Math.Abs((1 - (ZMagOrgDic[i][j][z] / (Math.Round(ZMagRefAvgData[z], 5))))) * 100, 2);
                        ZPhaseRefDisData = Math.Round(Math.Abs(Math.Abs(Math.Round(ZPhaseRefAvgData[z], 4))  - ZPhaseOrgDic[i][j][z]), 4);

                        //절대값
                        ZMagRefAbsData = Math.Abs(Math.Round(ZMagRefDisData, 2));
                        ZPhaseRefAbsData = Math.Abs(ZPhaseRefDisData);

                        //절대값들 중 Max
                        if (ZMagRefAbsMaxData < ZMagRefAbsData) ZMagRefAbsMaxData = ZMagRefAbsData;
                        if (ZPhaseRefAbsMaxData < ZPhaseRefAbsData)  ZPhaseRefAbsMaxData = ZPhaseRefAbsData;

                        //절대값들 중 Max -> Max
                        if (ZMagResultData < ZMagRefAbsMaxData) ZMagResultData = Math.Round(ZMagRefAbsMaxData, 2);
                        if (ZPhaseResultData < ZPhaseRefAbsMaxData) ZPhaseResultData = Math.Round(ZPhaseRefAbsMaxData,2);
                    }
                }

                ZRefResultData[i, 0] = ZMagResultData;
                ZRefResultData[i, 1] = ZPhaseResultData;
            }

            return ZRefResultData;
        }

        public static void ChannelAvgCreate(List<DataFileInfo> TestList, int ChIndex)
        {
            MZItemCnt = TestList[0].EisData.MZItems.Count;

            ZMagAbsMaxData = new double[MZItemCnt];
            ZMagAbsData = new double[TestList.Count, MZItemCnt];
            ZMagDisData = new double[TestList.Count, MZItemCnt];
            ZMagAvgData = new double[MZItemCnt];
            ZMagMaxData = new double[MZItemCnt];
            ZMagMinData = new double[MZItemCnt];
            ZMagDiffData = new double[MZItemCnt];

            ZPhaseAbsMaxData = new double[MZItemCnt];
            ZPhaseAbsData = new double[TestList.Count, MZItemCnt];
            ZPhaseDisData = new double[TestList.Count, MZItemCnt];
            ZPhaseAvgData = new double[MZItemCnt];
            ZPhaseMaxData = new double[MZItemCnt];
            ZPhaseMinData = new double[MZItemCnt];
            ZPhaseDiffData = new double[MZItemCnt];

            ZMagResultData = double.MinValue;
            ZPhaseResultData = double.MinValue;

            

            //평균, Min, Max 
            for (int i = 0; i < TestList.Count; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    //평균
                    ZMagChaAvgData[ChIndex, j]   += Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000,5);
                    ZPhaseChaAvgData[ChIndex, j] += TestList[i].EisData.MZItems[j].PhaseInDegree;

                    if (ZMagOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZMagOrgDic[ChIndex].Count <= i)  ZMagOrgDic[ChIndex].Add(new List<double>());
                        ZMagOrgDic[ChIndex][i].Add(Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 5));
                    }
                    else
                    {
                        ZMagOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 5) } // 첫 번째 값 추가
                        });
                    }

                    if (ZPhaseOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZPhaseOrgDic[ChIndex].Count <= i) ZPhaseOrgDic[ChIndex].Add(new List<double>());
                        ZPhaseOrgDic[ChIndex][i].Add(TestList[i].EisData.MZItems[j].PhaseInDegree);
                    }
                    else
                    {
                        ZPhaseOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { TestList[i].EisData.MZItems[j].PhaseInDegree } // 첫 번째 값 추가
                        });
                    }
                }
            }

            for (int j = 0; j < MZItemCnt; j++)
            {
                //평균
                ZMagChaAvgData[ChIndex, j] = Math.Round(ZMagChaAvgData[ChIndex, j] / TestList.Count,5);
                ZPhaseChaAvgData[ChIndex, j] = Math.Round(ZPhaseChaAvgData[ChIndex, j] / TestList.Count, 4);
            }
        }

        public static double[,] ChannelResultCreate(int DataCnt)
        {
            ZChaResultData = new double[DataCnt, 2];

            for (int i = 0; i < MZItemCnt; i++)
            {
                ZMagMaxData[i] = double.MinValue;
                ZMagMinData[i] = double.MaxValue;
                ZPhaseMaxData[i] = double.MinValue;
                ZPhaseMinData[i] = double.MaxValue;
                ZMagAbsMaxData[i] = double.MinValue;
                ZPhaseAbsMaxData[i] = double.MinValue;
            }


            //평균, Min, Max 
            for (int i = 0; i < DataCnt; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    //FreqData[i, j] = TestList[i].EisData.MZItems[j].Frequency;

                    //평균
                    ZMagAvgData[j] += ZMagChaAvgData[i, j];
                    ZPhaseAvgData[j] += ZPhaseChaAvgData[i, j];

                    //Min,Max
                    if (ZMagMaxData[j] < ZMagChaAvgData[i,j]) ZMagMaxData[j] = ZMagChaAvgData[i, j];
                    if (ZMagMinData[j] > ZMagChaAvgData[i,j]) ZMagMinData[j] = ZMagChaAvgData[i, j];
                    if (ZPhaseMaxData[j] < ZPhaseChaAvgData[i,j]) ZPhaseMaxData[j] = ZPhaseChaAvgData[i, j];
                    if (ZPhaseMinData[j] > ZPhaseChaAvgData[i,j]) ZPhaseMinData[j] = ZPhaseChaAvgData[i, j];

                    //주파수별 편차
                    ZMagDiffData[j] = Math.Round((1 - (ZMagMinData[j] / ZMagMaxData[j])) * 100, 2);
                    ZPhaseDiffData[j] = Math.Round((1 - (ZPhaseMinData[j] / ZPhaseMaxData[j])) * 100, 2);
                }
            }

            for (int i = 0; i < DataCnt; i++)
            {
                ZMagResultData = double.MinValue;
                ZPhaseResultData = double.MinValue;
                ZMagChAbsMaxData = double.MinValue;
                ZPhaseChAbsMaxData = double.MinValue;

                ZMagDisData = new double[ZMagOrgDic[i].Count, MZItemCnt];
                ZPhaseDisData = new double[ZMagOrgDic[i].Count, MZItemCnt];
                ZMagAbsData = new double[ZMagOrgDic[i].Count, MZItemCnt];
                ZPhaseAbsData = new double[ZMagOrgDic[i].Count, MZItemCnt];

                for (int j = 0; j < ZMagOrgDic[i].Count; j++)
                {
                    //절대값, 오차, 절대값들 중 Max
                    for (int z = 0; z < MZItemCnt; z++)
                    {
                        //오차
                        ZMagDisData[j, z] = Math.Round(Math.Abs((1 - (ZMagOrgDic[i][j][z] / (Math.Round(ZMagAvgData[z] / DataCnt, 5))))) * 100, 2);
                        ZPhaseDisData[j, z] = Math.Round(Math.Abs(Math.Abs(Math.Round(ZPhaseAvgData[z],4)) / DataCnt - ZPhaseOrgDic[i][j][z]), 4);

                        //절대값
                        ZMagAbsData[j, z] = Math.Abs(Math.Round(ZMagDisData[j, z],2));
                        ZPhaseAbsData[j, z] = Math.Abs(ZPhaseDisData[j, z]);

                        //절대값들 중 Max
                        if (ZMagChAbsMaxData < ZMagAbsData[j, z]) ZMagChAbsMaxData = ZMagAbsData[j, z];
                        if (ZPhaseChAbsMaxData < ZPhaseAbsData[j, z])
                        {
                            ZPhaseChAbsMaxData = ZPhaseAbsData[j, z];
                            Console.WriteLine(string.Format("j:{0}, z:{2},  Value{1}", j, ZPhaseAbsData[j, z], z));
                        }
                            

                        //절대값들 중 Max -> Max
                        if (ZMagResultData < ZMagChAbsMaxData) ZMagResultData = Math.Round(ZMagChAbsMaxData, 2);
                        if (ZPhaseResultData < ZPhaseChAbsMaxData) ZPhaseResultData = ZPhaseChAbsMaxData;
                    }
                }
                ZChaResultData[i, 0] = ZMagResultData;
                ZChaResultData[i, 1] = ZPhaseResultData;
            }

            ZMagChaAvgData = new double[10, 256];
            ZPhaseChaAvgData = new double[10, 256];

            return ZChaResultData;
        }

        public static List<Hzdifference> HzDiffFunc(List<DataFileInfo> TestList)
        {
            Hzdifferences.Clear();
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
