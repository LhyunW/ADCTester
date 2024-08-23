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

        static double ZRealResultData;
        static double[] ZRealAbsMaxData;
        static double[,] ZRealAbsData;
        static double[,] ZRealDisData;
        static double[] ZRealAvgData;
        static double[] ZRealMaxData;
        static double[] ZRealMinData;
        static double[] ZRealDiffData;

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
        static double[,] ZRealChaAvgData = new double[10, 256];
        static double ZRealChAbsMaxData;    //절대값 Max

        static double[,] ZMagChaAvgData = new double[10, 256];
        static double ZMagChAbsMaxData;    //절대값 Max

        static double[,] ZPhaseChaAvgData = new double[10, 256];
        static double ZPhaseChAbsMaxData;    //절대값 Max

        static double[,] ZChaResultData = new double[10, 3];

        //Ref
        static double[] ZRealRefAvgData;
        static double ZRealRefAbsMaxData;    //절대값 Max

        static double[] ZMagRefAvgData;
        static double ZMagRefAbsMaxData;    //절대값 Max

        static double[] ZPhaseRefAvgData;
        static double ZPhaseRefAbsMaxData;    //절대값 Max

        static double ZRealRefDisData;      //오차
        static double ZMagRefDisData;      //오차
        static double ZPhaseRefDisData;      //오차

        static double ZRealRefAbsData;      //절대값
        static double ZMagRefAbsData;      //절대값
        static double ZPhaseRefAbsData;      //절대값

        static double[,] ZRefResultData;

        static List<Hzdifference> Hzdifferences = new List<Hzdifference>();

        static Dictionary<int, List<List<double>>> ZRealOrgDic = new Dictionary<int, List<List<double>>>();
        static Dictionary<int, List<List<double>>> ZMagOrgDic = new Dictionary<int, List<List<double>>>();
        static Dictionary<int, List<List<double>>> ZPhaseOrgDic = new Dictionary<int, List<List<double>>>();


        static CalCulRate() 
        {
        }

        public static double[] CalculRator(List<DataFileInfo> TestList, int ModeIndex)
        {
            MZItemCnt       = TestList[0].EisData.MZItems.Count;

            FreqData        = new double[TestList.Count, MZItemCnt];

            ZRealAbsMaxData = new double[MZItemCnt];
            ZRealAbsData    = new double[TestList.Count, MZItemCnt];
            ZRealDisData    = new double[TestList.Count, MZItemCnt];
            ZRealAvgData    = new double[MZItemCnt];
            ZRealMaxData    = new double[MZItemCnt];
            ZRealMinData    = new double[MZItemCnt];
            ZRealDiffData   = new double[MZItemCnt];

            ZMagAbsMaxData  = new double[MZItemCnt];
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


            ZRealResultData  = double.MinValue;
            ZMagResultData   = double.MinValue;
            ZPhaseResultData = double.MinValue;

            for (int i = 0; i < MZItemCnt; i++)
            {
                ZRealMaxData[i]     = double.MinValue;
                ZRealMinData[i]     = double.MaxValue;
                ZMagMaxData[i]      = double.MinValue;
                ZMagMinData[i]      = double.MaxValue;
                ZPhaseMaxData[i]    = double.MinValue;
                ZPhaseMinData[i]    = double.MaxValue;
                ZRealAbsMaxData[i]  = double.MinValue;
                ZMagAbsMaxData[i]   = double.MinValue;
                ZPhaseAbsMaxData[i] = double.MinValue;
            }

            try
            {
                //평균, Min, Max 
                for (int i = 0; i < TestList.Count; i++)
                {
                    for (int j = 0; j < MZItemCnt; j++)
                    {
                        FreqData[i, j] = TestList[i].EisData.MZItems[j].Frequency;

                        double RealValue = Math.Round(TestList[i].EisData.MZItems[j].Real * 1000, 4);
                        double MagValue = Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 4);
                        double PhaselValue = Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 4);

                        //평균
                        ZRealAvgData[j] += RealValue;
                        ZMagAvgData[j] += MagValue;
                        ZPhaseAvgData[j] += PhaselValue;

                        //Min,Max
                        if (ZRealMaxData[j] < RealValue) ZRealMaxData[j] = RealValue;
                        if (ZRealMinData[j] > RealValue) ZRealMinData[j] = RealValue;
                        if (ZMagMaxData[j] < MagValue) ZMagMaxData[j] = MagValue;
                        if (ZMagMinData[j] > MagValue) ZMagMinData[j] = MagValue;
                        if (ZPhaseMaxData[j] < PhaselValue) ZPhaseMaxData[j] = PhaselValue;
                        if (ZPhaseMinData[j] > PhaselValue) ZPhaseMinData[j] = PhaselValue;

                        //주파수별 편차
                        ZRealDiffData[j] = Math.Round((1 - (ZRealMinData[j] / ZRealMaxData[j])) * 100, 2);
                        ZMagDiffData[j] = Math.Round((1 - (ZMagMinData[j] / ZMagMaxData[j])) * 100, 2);
                        ZPhaseDiffData[j] = Math.Round((1 - (ZPhaseMinData[j] / ZPhaseMaxData[j])) * 100, 2);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            
            //절대값, 오차, 절대값들 중 Max
            for (int i = 0; i < TestList.Count; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    double RealValue = Math.Round(TestList[i].EisData.MZItems[j].Real * 1000, 4);
                    double MagValue = Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 4);
                    double PhaselValue = Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 4);

                    //오차
                    if (ModeIndex == 0)
                    {
                        ZRealDisData[i, j] = Math.Round((1 - (RealValue / Math.Abs((Math.Round(ZRealAvgData[j], 4) / TestList.Count)))) * 100, 4);
                        ZMagDisData[i, j] = Math.Round((1 - (MagValue / Math.Abs((Math.Round(ZMagAvgData[j], 4) / TestList.Count)))) * 100, 4);
                        ZPhaseDisData[i, j] = Math.Round(Math.Abs(Math.Round(ZPhaseAvgData[j], 4) / TestList.Count) - Math.Abs(PhaselValue), 4);
                    }
                    else if (ModeIndex == 2)
                    {
                        ZRealDisData[i, j] = Math.Round((1 - (RealValue / Math.Abs((ZRealRefAvgData[j] / TestList.Count)))) * 100, 4);
                        ZMagDisData[i, j] = Math.Round((1 - (MagValue / Math.Abs((ZMagRefAvgData[j] / TestList.Count)))) * 100, 4);
                        ZPhaseDisData[i, j] = Math.Round(Math.Abs(ZPhaseRefAvgData[j] / TestList.Count) - Math.Abs(PhaselValue), 4);
                    }

                    //절대값
                    ZRealAbsData[i, j] = Math.Abs(Math.Round(ZRealDisData[i, j], 3));
                    ZMagAbsData[i, j]   = Math.Abs(Math.Round(ZMagDisData[i, j], 3));
                    ZPhaseAbsData[i, j] = Math.Abs(Math.Round(ZPhaseDisData[i, j], 3));

                    //절대값들 중 Max
                    if (ZRealAbsMaxData[j] < ZRealAbsData[i, j]) ZRealAbsMaxData[j] = Math.Round(ZRealAbsData[i, j], 3);
                    if (ZMagAbsMaxData[j] < ZMagAbsData[i, j]) ZMagAbsMaxData[j] = Math.Round(ZMagAbsData[i, j], 3);
                    if (ZPhaseAbsMaxData[j] < ZPhaseAbsData[i, j]) ZPhaseAbsMaxData[j] = Math.Round(ZPhaseAbsData[i, j], 3);

                    //절대값들 중 Max -> Max
                    if (ZRealResultData < ZRealAbsMaxData[j]) ZRealResultData = Math.Round(ZRealAbsMaxData[j], 2);
                    if (ZMagResultData < ZMagAbsMaxData[j]) ZMagResultData = Math.Round(ZMagAbsMaxData[j], 2);
                    if (ZPhaseResultData < ZPhaseAbsMaxData[j]) ZPhaseResultData = ZPhaseAbsMaxData[j];
                }
            }

            return new double[] { ZMagResultData, ZPhaseResultData, ZRealResultData };
        }

        public static void RefAvgCreate(List<DataFileInfo> TestList)
        {
            ZRealOrgDic.Clear();
            ZMagOrgDic.Clear();
            ZPhaseOrgDic.Clear();
            
            MZItemCnt = TestList[0].EisData.MZItems.Count;

            ZRealRefAvgData = new double[MZItemCnt];
            ZMagRefAvgData = new double[MZItemCnt];
            ZPhaseRefAvgData = new double[MZItemCnt];

            //평균, Min, Max 
            for (int i = 0; i < TestList.Count; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    double RealValue = Math.Round(TestList[i].EisData.MZItems[j].Real * 1000, 5);
                    double MagValue = Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 5);
                    double PhaselValue = Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 5);

                    //평균
                    ZRealRefAvgData[j]  += RealValue;
                    ZMagRefAvgData[j]   += MagValue;
                    ZPhaseRefAvgData[j] += PhaselValue;
                }
            }

            for (int j = 0; j < MZItemCnt; j++)
            {
                //평균
                ZRealRefAvgData[j]  = Math.Round(ZRealRefAvgData[j] / TestList.Count, 8);
                ZMagRefAvgData[j]   = Math.Round(ZMagRefAvgData[j] / TestList.Count, 8);
                ZPhaseRefAvgData[j] = Math.Round(ZPhaseRefAvgData[j] / TestList.Count, 8);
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
                    double RealValue = Math.Round(TestList[i].EisData.MZItems[j].Real * 1000, 5);
                    double MagValue = Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 5);
                    double PhaselValue = Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 5);

                    if (ZRealOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZRealOrgDic[ChIndex].Count <= i) ZRealOrgDic[ChIndex].Add(new List<double>());
                        ZRealOrgDic[ChIndex][i].Add(RealValue);
                    }
                    else
                    {
                        ZRealOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { RealValue } // 첫 번째 값 추가
                        });
                    }

                    if (ZMagOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZMagOrgDic[ChIndex].Count <= i) ZMagOrgDic[ChIndex].Add(new List<double>());
                        ZMagOrgDic[ChIndex][i].Add(MagValue);
                    }
                    else
                    {
                        ZMagOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { MagValue } // 첫 번째 값 추가
                        });
                    }

                    if (ZPhaseOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZPhaseOrgDic[ChIndex].Count <= i) ZPhaseOrgDic[ChIndex].Add(new List<double>());
                        ZPhaseOrgDic[ChIndex][i].Add(PhaselValue);
                    }
                    else
                    {
                        ZPhaseOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { PhaselValue } // 첫 번째 값 추가
                        });
                    }
                }
            }
        }

        public static double[,] RefResultCreate(int DataCnt)
        {
            ZRefResultData = new double[DataCnt, 3];

            ZRealAbsMaxData = new double[MZItemCnt];
            ZRealAbsData = new double[DataCnt, MZItemCnt];
            ZRealDisData = new double[DataCnt, MZItemCnt];
            ZRealAvgData = new double[MZItemCnt];
            ZRealMaxData = new double[MZItemCnt];
            ZRealMinData = new double[MZItemCnt];
            ZRealDiffData = new double[MZItemCnt];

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

            ZRealResultData = double.MinValue;
            ZMagResultData = double.MinValue;
            ZPhaseResultData = double.MinValue;

            for (int i = 0; i < MZItemCnt; i++)
            {
                ZRealMaxData[i] = double.MinValue;
                ZRealMinData[i] = double.MaxValue;
                ZMagMaxData[i] = double.MinValue;
                ZMagMinData[i] = double.MaxValue;
                ZPhaseMaxData[i] = double.MinValue;
                ZPhaseMinData[i] = double.MaxValue;
                ZRealAbsMaxData[i] = double.MinValue;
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
                        if (ZRealMaxData[z] < ZRealOrgDic[i][j][z]) ZRealMaxData[z] = ZRealOrgDic[i][j][z];
                        if (ZRealMinData[z] > ZRealOrgDic[i][j][z] ) ZRealMinData[z] = ZRealOrgDic[i][j][z];
                        if (ZMagMaxData[z] < ZMagOrgDic[i][j][z]) ZMagMaxData[z] = ZMagOrgDic[i][j][z];
                        if (ZMagMinData[z] > ZMagOrgDic[i][j][z]) ZMagMinData[z] = ZMagOrgDic[i][j][z];
                        if (ZPhaseMaxData[z] < ZPhaseOrgDic[i][j][z]) ZPhaseMaxData[z] = ZPhaseOrgDic[i][j][z];
                        if (ZPhaseMinData[z] > ZPhaseOrgDic[i][j][z]) ZPhaseMinData[z] = ZPhaseOrgDic[i][j][z];

                        //주파수별 편차
                        ZRealDiffData[z] = Math.Round((1 - (ZRealMinData[z] / ZRealMaxData[z])) * 100, 2);
                        ZMagDiffData[z] = Math.Round((1 - (ZMagMinData[z] / ZMagMaxData[z])) * 100, 2);
                        ZPhaseDiffData[z] = Math.Round((1 - (ZPhaseMinData[z] / ZPhaseMaxData[z])) * 100, 2);
                    }
                }
            }

            

            for (int i = 0; i < DataCnt; i++)
            {
                ZRealResultData = double.MinValue;
                ZMagResultData = double.MinValue;
                ZPhaseResultData = double.MinValue;
                ZRealRefAbsMaxData = double.MinValue;
                ZMagRefAbsMaxData = double.MinValue;
                ZPhaseRefAbsMaxData = double.MinValue;

                for (int j = 0; j < ZMagOrgDic[i].Count; j++)
                {
                    //절대값, 오차, 절대값들 중 Max
                    for (int z = 0; z < MZItemCnt; z++)
                    {
                        //오차
                        ZRealRefDisData = Math.Round(Math.Abs((1 - (ZRealOrgDic[i][j][z] / (Math.Round(ZRealRefAvgData[z], 5))))) * 100, 2);
                        ZMagRefDisData = Math.Round(Math.Abs(1 - (ZMagOrgDic[i][j][z] / ZMagRefAvgData[z])) * 100, 2);
                        Console.WriteLine(string.Format("{0}", ZMagRefDisData));

                        ZPhaseRefDisData = Math.Round(Math.Abs(Math.Abs(Math.Round(ZPhaseRefAvgData[z], 4))  - ZPhaseOrgDic[i][j][z]), 4);

                        //절대값
                        ZRealRefAbsData = Math.Abs(Math.Round(ZRealRefDisData, 2));
                        ZMagRefAbsData = Math.Abs(Math.Round(ZMagRefDisData, 2));
                        ZPhaseRefAbsData = Math.Abs(ZPhaseRefDisData);

                        //절대값들 중 Max
                        if (ZRealRefAbsMaxData < ZRealRefAbsData) ZRealRefAbsMaxData = ZRealRefAbsData;
                        if (ZMagRefAbsMaxData < ZMagRefAbsData) ZMagRefAbsMaxData = ZMagRefAbsData;
                        if (ZPhaseRefAbsMaxData < ZPhaseRefAbsData)  ZPhaseRefAbsMaxData = ZPhaseRefAbsData;

                        //절대값들 중 Max -> Max
                        if (ZRealResultData < ZRealRefAbsMaxData) ZRealResultData = Math.Round(ZRealRefAbsMaxData, 2);
                        if (ZMagResultData < ZMagRefAbsMaxData) ZMagResultData = Math.Round(ZMagRefAbsMaxData, 2);
                        if (ZPhaseResultData < ZPhaseRefAbsMaxData) ZPhaseResultData = Math.Round(ZPhaseRefAbsMaxData,2);
                    }
                }

                ZRefResultData[i, 0] = ZMagResultData;
                ZRefResultData[i, 1] = ZPhaseResultData;
                ZRefResultData[i, 2] = ZRealResultData;
            }

            ZRealOrgDic = new Dictionary<int, List<List<double>>>();
            ZMagOrgDic = new Dictionary<int, List<List<double>>>();
            ZPhaseOrgDic = new Dictionary<int, List<List<double>>>();

            return ZRefResultData;
        }

        public static void ChannelAvgCreate(List<DataFileInfo> TestList, int ChIndex)
        {
            MZItemCnt = TestList[0].EisData.MZItems.Count;

            ZRealAbsMaxData = new double[MZItemCnt];
            ZRealAbsData = new double[TestList.Count, MZItemCnt];
            ZRealDisData = new double[TestList.Count, MZItemCnt];
            ZRealAvgData = new double[MZItemCnt];
            ZRealMaxData = new double[MZItemCnt];
            ZRealMinData = new double[MZItemCnt];
            ZRealDiffData = new double[MZItemCnt];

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

            ZRealResultData = double.MinValue;
            ZMagResultData = double.MinValue;
            ZPhaseResultData = double.MinValue;



            //평균, Min, Max 
            for (int i = 0; i < TestList.Count; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    double RealValue = Math.Round(TestList[i].EisData.MZItems[j].Real * 1000, 4);
                    double MagValue = Math.Round(TestList[i].EisData.MZItems[j].Magnitude * 1000, 4);
                     double PhaselValue = Math.Round(TestList[i].EisData.MZItems[j].PhaseInDegree, 4);

                    //평균
                    ZRealChaAvgData[ChIndex, j]  += RealValue;
                    ZMagChaAvgData[ChIndex, j]   += MagValue;
                    ZPhaseChaAvgData[ChIndex, j] += PhaselValue;

                    if (ZRealOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZRealOrgDic[ChIndex].Count <= i) ZRealOrgDic[ChIndex].Add(new List<double>());
                        ZRealOrgDic[ChIndex][i].Add(RealValue);
                    }
                    else
                    {
                        ZRealOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { RealValue } // 첫 번째 값 추가
                        });
                    }

                    if (ZMagOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZMagOrgDic[ChIndex].Count <= i)  ZMagOrgDic[ChIndex].Add(new List<double>());
                        ZMagOrgDic[ChIndex][i].Add(MagValue);
                    }
                    else
                    {
                        ZMagOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { MagValue } // 첫 번째 값 추가
                        });
                    }

                    if (ZPhaseOrgDic.ContainsKey(ChIndex))
                    {
                        if (ZPhaseOrgDic[ChIndex].Count <= i) ZPhaseOrgDic[ChIndex].Add(new List<double>());
                        ZPhaseOrgDic[ChIndex][i].Add(PhaselValue);
                    }
                    else
                    {
                        ZPhaseOrgDic.Add(ChIndex, new List<List<double>>
                        {
                            new List<double> { PhaselValue } // 첫 번째 값 추가
                        });
                    }
                }
            }



            for (int j = 0; j < MZItemCnt; j++)
            {
                //평균
                ZRealChaAvgData[ChIndex, j] = Math.Round(ZRealChaAvgData[ChIndex, j] / TestList.Count, 5);
                ZMagChaAvgData[ChIndex, j] = Math.Round(ZMagChaAvgData[ChIndex, j] / TestList.Count,5);
                ZPhaseChaAvgData[ChIndex, j] = Math.Round(ZPhaseChaAvgData[ChIndex, j] / TestList.Count, 5);
            }
        }

        public static double[,] ChannelResultCreate(int DataCnt)
        {
            ZChaResultData = new double[DataCnt, 3];

            for (int i = 0; i < MZItemCnt; i++)
            {
                ZRealMaxData[i] = double.MinValue;
                ZRealMinData[i] = double.MaxValue;
                ZMagMaxData[i] = double.MinValue;
                ZMagMinData[i] = double.MaxValue;
                ZPhaseMaxData[i] = double.MinValue;
                ZPhaseMinData[i] = double.MaxValue;
                ZMagAbsMaxData[i] = double.MinValue;
                ZPhaseAbsMaxData[i] = double.MinValue;
                ZRealAbsMaxData[i] = double.MinValue;
            }


            //평균, Min, Max 
            for (int i = 0; i < DataCnt; i++)
            {
                for (int j = 0; j < MZItemCnt; j++)
                {
                    //FreqData[i, j] = TestList[i].EisData.MZItems[j].Frequency;

                    //평균
                    ZRealAvgData[j] += ZRealChaAvgData[i, j];
                    ZMagAvgData[j] += ZMagChaAvgData[i, j];
                    ZPhaseAvgData[j] += ZPhaseChaAvgData[i, j];

                    //Min,Max
                    if (ZRealMaxData[j] < ZRealChaAvgData[i, j]) ZRealMaxData[j] = ZRealChaAvgData[i, j];
                    if (ZRealMinData[j] > ZRealChaAvgData[i, j]) ZRealMinData[j] = ZRealChaAvgData[i, j];
                    if (ZMagMaxData[j] < ZMagChaAvgData[i,j]) ZMagMaxData[j] = ZMagChaAvgData[i, j];
                    if (ZMagMinData[j] > ZMagChaAvgData[i,j]) ZMagMinData[j] = ZMagChaAvgData[i, j];
                    if (ZPhaseMaxData[j] < ZPhaseChaAvgData[i,j]) ZPhaseMaxData[j] = ZPhaseChaAvgData[i, j];
                    if (ZPhaseMinData[j] > ZPhaseChaAvgData[i,j]) ZPhaseMinData[j] = ZPhaseChaAvgData[i, j];

                    //주파수별 편차
                    ZRealDiffData[j] = Math.Round((1 - (ZRealMinData[j] / ZRealMaxData[j])) * 100, 2);
                    ZMagDiffData[j] = Math.Round((1 - (ZMagMinData[j] / ZMagMaxData[j])) * 100, 2);
                    ZPhaseDiffData[j] = Math.Round((1 - (ZPhaseMinData[j] / ZPhaseMaxData[j])) * 100, 2);
                }
            }

            for (int i = 0; i < DataCnt; i++)
            {
                ZRealResultData = double.MinValue;
                ZMagResultData = double.MinValue;
                ZPhaseResultData = double.MinValue;

                ZRealChAbsMaxData = double.MinValue;
                ZMagChAbsMaxData = double.MinValue;
                ZPhaseChAbsMaxData = double.MinValue;

                ZRealDisData = new double[ZMagOrgDic[i].Count, MZItemCnt];
                ZMagDisData = new double[ZMagOrgDic[i].Count, MZItemCnt];
                ZPhaseDisData = new double[ZMagOrgDic[i].Count, MZItemCnt];

                ZRealAbsData = new double[ZMagOrgDic[i].Count, MZItemCnt];
                ZMagAbsData = new double[ZMagOrgDic[i].Count, MZItemCnt];
                ZPhaseAbsData = new double[ZMagOrgDic[i].Count, MZItemCnt];

                for (int j = 0; j < ZMagOrgDic[i].Count; j++)
                {
                    //절대값, 오차, 절대값들 중 Max
                    for (int z = 0; z < MZItemCnt; z++)
                    {
                        //오차
                        ZRealDisData[j, z] = Math.Round(Math.Abs((1 - (ZRealOrgDic[i][j][z] / (Math.Round(ZRealAvgData[z] / DataCnt, 5))))) * 100, 2);
                        ZMagDisData[j, z] = Math.Round(Math.Abs((1 - (ZMagOrgDic[i][j][z] / (Math.Round(ZMagAvgData[z] / DataCnt, 5))))) * 100, 2);
                        ZPhaseDisData[j, z] = Math.Abs(Math.Round(Math.Abs(ZPhaseAvgData[z] / DataCnt) - ZPhaseOrgDic[i][j][z], 4));

                        //절대값
                        ZRealAbsData[j, z] = Math.Abs(Math.Round(ZRealDisData[j, z], 2));
                        ZMagAbsData[j, z] = Math.Abs(Math.Round(ZMagDisData[j, z],2));
                        ZPhaseAbsData[j, z] = Math.Abs(ZPhaseDisData[j, z]);

                        //절대값들 중 Max
                        if (ZRealChAbsMaxData < ZRealAbsData[j, z]) ZRealChAbsMaxData = ZRealAbsData[j, z];
                        if (ZMagChAbsMaxData < ZMagAbsData[j, z]) ZMagChAbsMaxData = ZMagAbsData[j, z];
                        if (ZPhaseChAbsMaxData < ZPhaseAbsData[j, z]) ZPhaseChAbsMaxData = ZPhaseAbsData[j, z];

                        //절대값들 중 Max -> Max
                        if (ZRealResultData < ZRealChAbsMaxData) ZRealResultData = ZRealChAbsMaxData;
                        if (ZMagResultData < ZMagChAbsMaxData) ZMagResultData = Math.Round(ZMagChAbsMaxData, 2);
                        if (ZPhaseResultData < ZPhaseChAbsMaxData) ZPhaseResultData = ZPhaseChAbsMaxData;
                        
                    }
                }
                ZChaResultData[i, 0] = ZMagResultData;
                ZChaResultData[i, 1] = ZPhaseResultData;
                ZChaResultData[i, 2] = ZRealResultData;
            }

            ZMagChaAvgData = new double[10, 256];
            ZPhaseChaAvgData = new double[10, 256];
            ZRealChaAvgData = new double[10, 256];

            ZRealOrgDic = new Dictionary<int, List<List<double>>>();
            ZMagOrgDic = new Dictionary<int, List<List<double>>>();
            ZPhaseOrgDic = new Dictionary<int, List<List<double>>>();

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

            MZItemCnt = 0;

            return Hzdifferences;

        }
    }

    public  class AbsCalCul
    {
        public string name { get; set; }
        public string value { get; set; }

        public AbsCalCul()
        {
            name = string.Empty;
            value = string.Empty;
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
