// Decompiled with JetBrains decompiler
// Type: BRSSampleLib.BRSMain
// Assembly: BRSSampleLib, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: F6CD319A-58C5-44B0-8643-10A1029957E5
// Assembly location: E:\Work\MinTech\DevDoc\nyquist_sample_C#\nyquist_sample\bin\Debug\BRSSampleLib.dll

using System;
using System.Collections.Generic;

namespace Mintech.EIS
{
    public class EisCals
    {
        private static double rdPi = 4.0 * Math.Atan(1.0);
        private static double rd2Pi = 8.0 * Math.Atan(1.0);

        // start_index -1, end_index -1, 
        public static void CalcNyquist(ref MZData zData)
        {
            var freqList = new List<double>();
            var zreList = new List<double>();
            var zimList = new List<double>();
            for(int i = 0; i < zData.ZItems.Count; i++)
            {
                var zItem = zData.ZItems[i];
                freqList.Add(zItem.Freq);
                zreList.Add(zItem.Real);
                zimList.Add(zItem.Imaginary);
            }

            var start_index = approximation_calc_starting(zimList);
            var end_index = -1;
            double[] auto_result = { -1.0, -1.0, -1.0, 0.0, 0.0, 0.0 };

            if (start_index < 0 || start_index > freqList.Count)
            {

            }
            else if (start_index > freqList.Count - 3)
            {
                auto_result[0] = zreList[start_index - 1];
            }
            else
            {
                end_index = approximation_calc_ending(start_index, zreList, zimList);
                if (end_index > zimList.Count || end_index <= 0)
                {

                }
                else
                {
                    calc_nyquist(freqList.Count, start_index, end_index, freqList.ToArray(), zreList.ToArray(), zimList.ToArray(), auto_result);
                }
            }
            zData.Rs = auto_result[0];
            zData.Rct = auto_result[1];
            zData.Cdl = auto_result[2];
            zData.ApproxStartIndex = start_index;
            zData.ApproxEndIndex = end_index;
        }

        public static int approximation_calc_starting(List<double> Zimg)
        {
            int ret = -1;
            for (int i = 0; i < Zimg.Count - 3; i++)
            {
                if (Zimg[i] < 0)
                {
                    ret = i;
                    break;
                }
            }
            if (ret > 0)
            {
                if (Math.Abs(Zimg[ret] * 10000 / 10000) > Math.Abs(Zimg[ret - 1] * 10000 / 10000))
                {
                    ret = ret - 1;
                }
            }
            return ret;

        }

        public static int approximation_calc_ending(int starting_point, List<double> Zreal, List<double> Zimg)
        {
            int ret = -1, min_im_diff_idx = -1;
            double prev_im_diff = 10000.0;
            if ((Zreal.Count > 3) && (Zreal.Count < starting_point + 3))
                return ret;

            //if ((Zreal[Zreal.Count - 1] * 10000 / 10000) >= (Zreal[Zreal.Count - 2] * 10000 / 10000)) // real값 역행 판단.
            if (true)
            {
                if (Math.Abs(Zimg[Zreal.Count - 1] * 10000 / 10000) < Math.Abs(Zimg[Zreal.Count - 2] * 10000 / 10000))
                {
                    ret = Zreal.Count - 1;
                }
                else
                {
                    for (int i = Zreal.Count - 2; i >= (starting_point + 3); i--)
                    {
                        if (Math.Abs(Zimg[i] * 10000 / 10000) > Math.Abs(Zimg[i + 1] * 10000 / 10000))
                        {
                            ret = i;
                            break;
                        }
                        if (prev_im_diff >= Math.Abs((Zimg[i] * 10000 / 10000) - (Zimg[i + 1] * 10000 / 10000)))
                        {
                            prev_im_diff = Math.Abs((Zimg[i] * 10000 / 10000) - (Zimg[i + 1] * 10000 / 10000));
                            min_im_diff_idx = i;
                        }
                    }
                    if (ret == -1)
                    {
                        ret = min_im_diff_idx;
                    }
                }
            }
            return ret;
        }


        public static double TrimPhase(double prdPhase)
        {
            if (double.IsInfinity(prdPhase) || double.IsNaN(prdPhase))
            return 0.0;
            while (prdPhase > 2.0 * rdPi)
            prdPhase -= 2.0 * rdPi;
            while (prdPhase < -2.0 * rdPi)
            prdPhase += 2.0 * rdPi;
            if (prdPhase < -rdPi)
            prdPhase += 2.0 * rdPi;
            if (prdPhase > rdPi)
            prdPhase -= 2.0 * rdPi;
            return prdPhase;
        }

        public static double MagnFromKartesian(double rdRe, double rdIm)
        {
            return Math.Sqrt(Math.Pow(rdRe, 2.0) + Math.Pow(rdIm, 2.0));
        }

        public static double PhaseFromKartesian(double rdRe, double rdIm)
        {
            return Math.Atan2(rdIm, rdRe);
        }

        public static void GetPolar(double rdRealR, double rdImagR, ref double prdBetrag, ref double prdPhase)
        {
            double num1 = MagnFromKartesian(rdRealR, rdImagR);
            double prdPhase1 = PhaseFromKartesian(rdRealR, rdImagR);
            Console.WriteLine("GetPolar1:{0}", (object) prdPhase1);
            double num2 = TrimPhase(prdPhase1);
            Console.WriteLine("GetPolar2: {0}, {1}", (object) num1, (object) num2);
            prdBetrag = num1;
            prdPhase = num2;
        }

        public static void GetKartesian(double rdBetrag_, double rdPhase_, ref double prdReal, ref double prdImag)
        {
            double num = TrimPhase(rdPhase_);
            prdReal = rdBetrag_ * Math.Cos(num);
            prdImag = rdBetrag_ * Math.Sin(num);
        }

        public static void InvertKartesian(tsCARTESIAN sIn, tsCARTESIAN psOut)
        {
            double prdBetrag = 0.0;
            double prdPhase = 0.0;
            GetPolar(sIn.rdRe, sIn.rdIm, ref prdBetrag, ref prdPhase);
            GetKartesian(1.0 / prdBetrag, -prdPhase, ref psOut.rdRe, ref psOut.rdIm);
        }

        public static double CfromCPE(tsRND_INVERS sRndInvers)
        {
            double x1 = sRndInvers.rdFrq * rd2Pi;
            double x2 = sRndInvers.rdReRmess - sRndInvers.rdRs;
            double rdImRmess = sRndInvers.rdImRmess;
            double rdRp = sRndInvers.rdRp;
            double rdnZ = sRndInvers.rdnZ;
            double num1 = Math.Atan(rdImRmess / x2);
            double num2 = Math.Sqrt(Math.Pow(x2, 2.0) + Math.Pow(rdImRmess, 2.0));
            double num3 = 1.0 / num2 * Math.Cos(num1);
            double x3 = 1.0 / num2 * Math.Sin(num1);
            double num4 = 1.0 / rdRp;
            return Math.Sqrt(Math.Pow(num3 - num4, 2.0) + Math.Pow(x3, 2.0)) / Math.Pow(x1, rdnZ);
        }

        public static int CalcZARC(tsRND_ANAYLZE_PAR sRndAnalyzePar, ref tsRNDPAR psRndPar)
        {
            double num1 = 0.0;
            tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS();
            tsZARC_SPEC tsZarcSpec = new tsZARC_SPEC();
            tsMEAS_EIS tsMeasEis1 = new tsMEAS_EIS();
            tsMEAS_EIS tsMeasEis2 = new tsMEAS_EIS();
            tsMEAS_EIS tsMeasEis3 = new tsMEAS_EIS();
            tsPLOT_VAL_EIS psPlotOrgEis = sRndAnalyzePar.psPlotOrg_EIS;
            tsZARC_SPEC psZarc = sRndAnalyzePar.psZarc;
            int iStrtIdx = sRndAnalyzePar.iStrtIdx;
            int iStopIdx = sRndAnalyzePar.iStopIdx;
            psZarc.reset();
            int num2 = psPlotOrgEis.size - 1;
            if (psPlotOrgEis.size <= 0)
            return 1;
            double num3 = 0.0;
            int num4 = 0;

            for (int index = 0; index <= num2; ++index)
            {
                if (index > iStrtIdx && index < iStopIdx)
                {
                    double num5 = Math.Sqrt(Math.Pow(psPlotOrgEis.vsMeas[index].rdRe - psPlotOrgEis.vsMeas[iStrtIdx].rdRe, 2.0) +
                                Math.Pow(psPlotOrgEis.vsMeas[index].rdIm - psPlotOrgEis.vsMeas[iStrtIdx].rdIm, 2.0)) *
                                Math.Sqrt(Math.Pow(psPlotOrgEis.vsMeas[iStopIdx].rdRe - psPlotOrgEis.vsMeas[index].rdRe, 2.0) +
                                Math.Pow(psPlotOrgEis.vsMeas[iStopIdx].rdIm - psPlotOrgEis.vsMeas[index].rdIm, 2.0));
                    if (num5 >= num3)
                    {
                        num3 = num5;
                        num4 = index;
                    }
                }
            }

            int index1 = num4;
            tsMeasEis1.set_data(psPlotOrgEis.vsMeas[iStrtIdx].rdRe, psPlotOrgEis.vsMeas[iStrtIdx].rdIm, psPlotOrgEis.vsMeas[iStrtIdx].rdFrq, psPlotOrgEis.vsMeas[iStrtIdx].iIdx);
            tsMeasEis2.set_data(psPlotOrgEis.vsMeas[index1].rdRe, psPlotOrgEis.vsMeas[index1].rdIm, psPlotOrgEis.vsMeas[index1].rdFrq, psPlotOrgEis.vsMeas[index1].iIdx);
            tsMeasEis3.set_data(psPlotOrgEis.vsMeas[iStopIdx].rdRe, psPlotOrgEis.vsMeas[iStopIdx].rdIm, psPlotOrgEis.vsMeas[iStopIdx].rdFrq, psPlotOrgEis.vsMeas[index1].iIdx);
            double num6 = (tsMeasEis1.rdRe + tsMeasEis2.rdRe) / 2.0;
            double num7 = (tsMeasEis1.rdIm + tsMeasEis2.rdIm) / 2.0;
            double num8 = (tsMeasEis2.rdRe + tsMeasEis3.rdRe) / 2.0;
            double num9 = (tsMeasEis2.rdIm + tsMeasEis3.rdIm) / 2.0;
            double num10 = (tsMeasEis2.rdIm - tsMeasEis1.rdIm) / (tsMeasEis2.rdRe - tsMeasEis1.rdRe);

            if (Math.Abs(num10) > double.MaxValue)
            num10 = num10 >= 0.0 ? double.MaxValue : double.MinValue;
            double num11 = (tsMeasEis3.rdIm - tsMeasEis2.rdIm) / (tsMeasEis3.rdRe - tsMeasEis2.rdRe);

            if (Math.Abs(num11) > double.MaxValue)
            num11 = num11 >= 0.0 ? double.MaxValue : double.MinValue;

            if (Math.Abs(num10 / num11 - 1.0) < 1E-12)
            return 1;

            double x1;
            if (Math.Abs(num10) == 0.0 && Math.Abs(num11) != 0.0)
            {
                double num5 = -1.0 / num11;
            num1 = num6;
            x1 = (num1 - num8) * num5 + num9;
            }
            else if (Math.Abs(num11) == 0.0 && Math.Abs(num10) != 0.0)
            {
            double num5 = -1.0 / num10;
            x1 = (num9 - num7) / num5 + num6;
            }
            else
            {
            double num5 = -1.0 / num10;
            double num12 = -1.0 / num11;
            num1 = (num9 - num7 + num5 * num6 - num12 * num8) / (num5 - num12);
            x1 = num5 * (num1 - num6) + num7;
            }
            double x2 = Math.Sqrt(Math.Pow(num1 - tsMeasEis1.rdRe, 2.0) + Math.Pow(x1 - tsMeasEis1.rdIm, 2.0));
            double num13 = Math.Sqrt(Math.Pow(x2, 2.0) - Math.Pow(x1, 2.0));
            psZarc.rdCenterX = num1;
            psZarc.rdCenterY = x1;
            psZarc.rdRadius = x2;
            psZarc.rdInterpolSehne_2 = num13;
            psRndPar.rdRs = num1 - num13;
            psRndPar.rdRp = 2.0 * num13;
            psRndPar.rdnZ = 1.0 - Math.Atan(x1 / num13) / (0.5 * rdPi);
            return 0;
        }

        public static void Randles0_Sequence(tsRND_ANAYLZE_PAR sRndAnalyzePar)
        {
            tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS();
            tsRES_RANDLES_HLP tsResRandlesHlp1 = new tsRES_RANDLES_HLP();
            tsPlotValEis.reset();
            tsPLOT_VAL_EIS psPlotOrgEis = sRndAnalyzePar.psPlotOrg_EIS;
            if ((uint) sRndAnalyzePar.eTechnology > 3U)
            return;
            tsRES_RANDLES_HLP tsResRandlesHlp2 = Randles2_Analyze(sRndAnalyzePar);
            sRndAnalyzePar.pardZarcVal[4] = tsResRandlesHlp2.rdAw1;
            sRndAnalyzePar.pardZarcVal[5] = tsResRandlesHlp2.rdKap1;
        }

        public static tsRES_RANDLES_HLP Randles2_Analyze(
        tsRND_ANAYLZE_PAR sRndAnalyzePar)
        {
            tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS();
            double[] numArray = new double[6];
            tsRES_RANDLES_HLP tsResRandlesHlp = new tsRES_RANDLES_HLP();
            tsRNDPAR psRndPar = new tsRNDPAR();
            tsPLOT_VAL_EIS psPlotOrgEis = sRndAnalyzePar.psPlotOrg_EIS;
            double[] pardZarcVal = sRndAnalyzePar.pardZarcVal;
            double rdZtriade = sRndAnalyzePar.rdZtriade;
            double rdCtriade = sRndAnalyzePar.rdCTriade;
            int eTechnology = (int) sRndAnalyzePar.eTechnology;
            int num = CalcZARC(sRndAnalyzePar, ref psRndPar);
            tsResRandlesHlp.bCalcErr = num;

            if (num == 1)
            return tsResRandlesHlp;

            pardZarcVal[0] = psRndPar.rdRs;
            pardZarcVal[1] = psRndPar.rdRp;
            pardZarcVal[3] = psRndPar.rdnZ;
            tsRND_INVERS sRndInvers = new tsRND_INVERS();
            sRndInvers.rdRs = psRndPar.rdRs / rdZtriade;
            sRndInvers.rdRp = psRndPar.rdRp / rdZtriade;
            sRndInvers.rdnZ = psRndPar.rdnZ;
            int iStrtIdx = sRndAnalyzePar.iStrtIdx;
            int iStopIdx = sRndAnalyzePar.iStopIdx;
            ref tsMEAS_EIS local = ref psPlotOrgEis.vsMeas[0];

            if (psPlotOrgEis.size <= 0)
            {
                tsResRandlesHlp.reset();
                return tsResRandlesHlp;
            }

            sRndInvers.rdFrq = psPlotOrgEis.vsMeas[iStrtIdx].rdFrq;
            sRndInvers.rdReRmess = psPlotOrgEis.vsMeas[iStrtIdx].rdRe / rdZtriade;
            sRndInvers.rdImRmess = psPlotOrgEis.vsMeas[iStrtIdx].rdIm / rdZtriade;
            pardZarcVal[2] = CfromCPE(sRndInvers);
            tsResRandlesHlp.reset();
            return tsResRandlesHlp;
        }

        public static void calc_nyquist(
        int sample_count,
        int start_index,
        int end_index,
        double[] freq_list,
        double[] re_list,
        double[] im_list,
        double[] result)
        {
            //tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS();  // aakk
            //sample_count = end_index - start_index + 1;
            tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS(sample_count);
            tsZARC_SPEC tsZarcSpec = new tsZARC_SPEC();
            tsMEAS_EIS tsMeasEis = new tsMEAS_EIS();
            for (int index = 0; index < sample_count; ++index)
            {
                if (index == 0)
                        tsPlotValEis.reset();
                tsMeasEis.rdRe = re_list[index];
                tsMeasEis.rdIm = im_list[index];
                tsMeasEis.rdFrq = freq_list[index];
                tsMeasEis.iIdx = index;
                tsPlotValEis.vsMeas[tsPlotValEis.size++] = tsMeasEis;
            }

            tsRND_ANAYLZE_PAR sRndAnalyzePar = new tsRND_ANAYLZE_PAR();
            double[] numArray1 = new double[6];
            int[] numArray2 = new int[2]{ start_index, end_index };
            double num1 = 1000.0;
            double num2 = 1.0;
            sRndAnalyzePar.psPlotOrg_EIS = tsPlotValEis;
            sRndAnalyzePar.psZarc = tsZarcSpec;
            sRndAnalyzePar.pardZarcVal = numArray1;
            sRndAnalyzePar.iStrtIdx = numArray2[0];
            sRndAnalyzePar.iStopIdx = numArray2[1];
            sRndAnalyzePar.paiFreqIdxOut = numArray2;
            sRndAnalyzePar.rdZtriade = num1;
            sRndAnalyzePar.rdCTriade = num2;
            sRndAnalyzePar.eTechnology = teTECHNOLOGY.E_A_NOTECH;
            sRndAnalyzePar.eApprOpt = teAPPR_OPT.E_AO_MANUELL;
            sRndAnalyzePar.iAusschlussWeight = 5;
            Randles0_Sequence(sRndAnalyzePar);
            result[0] = numArray1[0];
            result[1] = numArray1[1];
            result[2] = numArray1[2];
            result[3] = tsZarcSpec.rdCenterX;
            result[4] = tsZarcSpec.rdCenterY;
            result[5] = tsZarcSpec.rdRadius;
        }

        public struct tsMEAS_EIS
        {
            public double rdRe;
            public double rdIm;
            public double rdFrq;
            public int iIdx;

            public void set_data(double _rdRe, double _rdIm, double _rdFrq, int _iIdx)
            {
                this.rdRe = _rdRe;
                this.rdIm = _rdIm;
                this.rdFrq = _rdFrq;
                this.iIdx = _iIdx;
            }
        }

        public class tsPLOT_VAL_EIS
        {
            //public BRSMain.tsMEAS_EIS[] vsMeas = new BRSMain.tsMEAS_EIS[24];
            public tsMEAS_EIS[] vsMeas = null;
            public int size;
            private int narraysize = 0;
            public tsPLOT_VAL_EIS()
            {
                narraysize = 50;
                vsMeas = new tsMEAS_EIS[50];
            }
            public tsPLOT_VAL_EIS (int nsize)
            {
                narraysize = nsize;
                vsMeas = new tsMEAS_EIS[nsize];
            }

            public void reset()
            {
                this.size = 0;
                //for (int index = 0; index < 24; ++index)
                for (int index = 0; index < narraysize; ++index)
                this.vsMeas[index].set_data(0.0, 0.0, 0.0, 0);
            }
        }

        public class tsZARC_SPEC
        {
            public double rdRadius;
            public double rdCenterX;
            public double rdCenterY;
            public double rdInterpolSehne_2;

            public void reset()
            {
                this.rdRadius = 0.0;
                this.rdCenterX = 0.0;
                this.rdCenterY = 0.0;
                this.rdInterpolSehne_2 = 0.0;
            }

            public void set_data( double _rdRadius, double _rdCenterX, double _rdCenterY, double _rdInterpolSehne_2)
            {
                this.rdRadius = _rdRadius;
                this.rdCenterX = _rdCenterX;
                this.rdCenterY = _rdCenterY;
                this.rdInterpolSehne_2 = _rdInterpolSehne_2;
            }
        }

        public enum teTECHNOLOGY
        {
            E_A_NOTECH,
            E_B_DLAW,
            E_C_ALLIGATOR,
            E_D,
        }

        public enum teAPPR_OPT
        {
            E_AO_AUTO,
            E_AO_MANUELL,
        }

        public class tsRND_ANAYLZE_PAR
        {
            public tsPLOT_VAL_EIS psPlot_EIS = new tsPLOT_VAL_EIS();
            public tsPLOT_VAL_EIS psPlotOrg_EIS = new tsPLOT_VAL_EIS();
            public tsZARC_SPEC psZarc = new tsZARC_SPEC();
            public double[] pardZarcVal;
            public int iStrtIdx;
            public int iStopIdx;
            public int[] paiFreqIdxOut;
            public double rdZtriade;
            public double rdCTriade;
            public teTECHNOLOGY eTechnology;
            public teAPPR_OPT eApprOpt;
            public int iAusschlussWeight;

            public void ref_psZarc(ref tsZARC_SPEC t)
            {
                this.psZarc = t;
            }

            public void ref_plot(ref tsPLOT_VAL_EIS t)
            {
                this.psPlotOrg_EIS = t;
            }
        }

        public class tsCARTESIAN
        {
            public double rdRe;
            public double rdIm;
        }

        public class tsRNDPAR
        {
            public double rdFrq;
            public double rdRs;
            public double rdRp;
            public double rdnZ;
            public double rdCp;
            public double rdAw;
            public double rdLs;
        }

        public class tsRND_INVERS
        {
            public double rdFrq;
            public double rdReRmess;
            public double rdImRmess;
            public double rdRs;
            public double rdRp;
            public double rdnZ;
        }

        public class tsFRAMEIDX
        {
            public int iStart;
            public int iStop;
        }

        public class tsZARC_PAR
        {
            public int iStrtIdx;
            public int iStopIdx;
            public tsRNDPAR psRes;
        }

        public class tsRES_RANDLES_HLP
        {
            public double rdImag0;
            public double rdAw0;
            public double rdKap0;
            public double rdImag1;
            public double rdAw1;
            public double rdKap1;
            public int bCalcErr;

            public void reset()
            {
                this.rdImag0 = 0.0;
                this.rdAw0 = 0.0;
                this.rdKap0 = 0.0;
                this.rdImag1 = 0.0;
                this.rdAw1 = 0.0;
                this.rdKap1 = 0.0;
                this.bCalcErr = 0;
            }
        }
    }
}
