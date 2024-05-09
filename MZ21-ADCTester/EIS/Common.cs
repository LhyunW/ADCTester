using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Mintech.EIS
{
    public class MZItem
    {
        public double Frequency { get; }
        public Complex Impedance { get; }

        public double Real { get => Impedance.Real; }
        public double Imaginary { get => Impedance.Imaginary; }
        public double Magnitude { get => Impedance.Magnitude; }
        public double Phase { get => Impedance.Phase; }
        public double PhaseInDegree { get => Impedance.Phase * (180.0 / Math.PI); }

        public MZItem(double freq, double real, double imaginary)
        {
            this.Frequency = freq;
            this.Impedance = new Complex(real, imaginary);
        }

        public MZItem(double freq, Complex impedance)
        {
            this.Frequency = freq;
            this.Impedance = impedance;
        }
    }

    public class MZData
    {
        public List<MZItem> ZItems = new List<MZItem>();
        public double Rs, Rct, Cdl;
        public int ApproxStartIndex, ApproxEndIndex;

        public void SetZData(int i, double freq, double real, double img)
        {
            if(ZItems.Count > i)
            {
                ZItems[i] = new MZItem(freq, real, img);
            }
        }
    }

    public class FittingResult2RC
    {
        public string ECM;     // 2RC
        public double Rst;     // 3.244251e+08
        public double Rs;      // 1.333333
        public double Rf;      // 0.013027
        public double Rct;     // 0.0086
        public double Cf;      // 586639.270944
        public double Cdl;     // 1.079894e+06
        public double L_1;     // 0.00033
        public double RstErr;  // % NaN
        public double RsErr;   // % NaN
        public double RfErr;   // % -0.0
        public double RctErr;  // % -0.0
        public double CfErr;   // % -0.0
        public double CdlErr;  // % -0.0
        public double L_1Err;  // % NaN

        public double Rp
        {
            get => Rct + Rf;
        }

        // ECM Rst(1)    Rs(2)    Rf(3)  Rct(4)        Cf(5)       Cdl(6)  L_1(7)  Rst(1)_err%  Rs(2)_err%  Rf(3)_err%  Rct(4)_err%  Cf(5)_err%  Cdl(6)_err%  L_1(7)_err%
        // 2RC 6.923796e+08 1.333333 0.004267  0.0086 1.065297e+09 2.989965e+09 0.00033          NaN NaN        -0.0         -0.0        -0.0         -0.0          NaN

        public FittingResult2RC()
        {

        }

        public FittingResult2RC(double rst, double rs, double rf, double rct, double cf, double cdl, double l_1)
        {
            Rst = rst;
            Rs = rs;
            Rf = rf;
            Rct = rct;
            Cf = cf;
            Cdl = cdl;
            L_1 = l_1;
        }
    }

    public class FittingResultCPE
    {
        public string ECM;     // 2RC+CPE
        public double Rst;     // 3.244251e+08
        public double Rs;      // 1.333333
        public double Rf;      // 0.013027
        public double Rct;     // 0.0086
        public double Cf;      // 586639.270944
        public double Cdl;     // 1.079894e+06
        public double L_1;     // 0.00033
        public double T;       // 299.568115
        public double P;       // 0.525991
        public double RstErr;  // % NaN
        public double RsErr;   // % NaN
        public double RfErr;   // % -0.0
        public double RctErr;  // % -0.0
        public double CfErr;   // % -0.0
        public double CdlErr;  // % -0.0
        public double L_1Err;  // % NaN
        public double TErr;    // % -0.0
        public double PErr;    // % -0.0

        public double Rp
        {
            get => Rct + Rf;
        }

        //    ECM       Rst(1)    Rs(2)    Rf(3)  Rct(4)         Cf(5)       Cdl(6)  L_1(7)       T(8)     P(9)  Rst(1)_err%  Rs(2)_err%  Rf(3)_err%  Rct(4)_err%  Cf(5)_err%  Cdl(6)_err%  L_1(7)_err%  T(8)_err%  P(9)_err%
        //2RC+CPE 3.244251e+08 1.333333 0.013027  0.0086 586639.270944 1.079894e+06 0.00033 299.568115 0.525991          NaN         NaN        -0.0         -0.0        -0.0         -0.0          NaN       -0.0       -0.0

        public FittingResultCPE()
        {

        }

        public FittingResultCPE(double rst, double rs, double rf, double rct, double cf, double cdl, double l_1, double t, double p)
        {
            Rst = rst;
            Rs = rs;
            Rf = rf;
            Rct = rct;
            Cf = cf;
            Cdl = cdl;
            L_1 = l_1;
            T = t;
            P = p;
        }
    }
}
