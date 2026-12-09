using System;
using System.Globalization;

namespace Game3
{
    public struct BigDouble : IComparable<BigDouble>, IEquatable<BigDouble>
    {
        public static readonly BigDouble Zero = new BigDouble(0.0, 0L);
        public static readonly BigDouble One = new BigDouble(1.0, 0L);

        private static readonly double[] POW10_POS = new double[309];
        private static readonly double[] POW10_NEG = new double[21];

        static BigDouble()
        {
            POW10_POS[0] = 1.0;
            for (int i = 1; i < POW10_POS.Length; i++)
                POW10_POS[i] = double.Parse("1e" + i, CultureInfo.InvariantCulture);
            POW10_NEG[0] = 1.0;
            for (int i = 1; i < POW10_NEG.Length; i++)
                POW10_NEG[i] = double.Parse("1e-" + i, CultureInfo.InvariantCulture);
        }

        public double m;
        public long e;

        private BigDouble(double mantissa, long exponent)
        {
            this.m = mantissa;
            this.e = exponent;
        }

        public static BigDouble Of(double m, long e)
        {
            if (double.IsNaN(m) || m == 0.0) return Zero;
            if (double.IsInfinity(m)) return m > 0 ? new BigDouble(1.0, long.MaxValue / 4) : new BigDouble(-1.0, long.MaxValue / 4);
            double absM = System.Math.Abs(m);
            if (absM >= 1.0 && absM < 10.0) return new BigDouble(m, e);
            int shift = (int)System.Math.Floor(System.Math.Log10(absM));
            if (shift < -300)
            {
                m *= 1e300;
                e -= 300;
                absM = System.Math.Abs(m);
                shift = (int)System.Math.Floor(System.Math.Log10(absM));
            }
            double normM;
            if (shift >= 0 && shift <= 308) normM = m / POW10_POS[shift];
            else if (shift < 0 && -shift <= 308) normM = m * POW10_POS[-shift];
            else normM = m / System.Math.Pow(10.0, shift);
            long normE = e + shift;
            double absN = System.Math.Abs(normM);
            while (absN >= 10.0) { normM /= 10.0; normE++; absN = System.Math.Abs(normM); }
            while (absN > 0.0 && absN < 1.0) { normM *= 10.0; normE--; absN = System.Math.Abs(normM); }
            return new BigDouble(normM, normE);
        }

        public static BigDouble Of(double v) => (v == 0.0 || double.IsNaN(v)) ? Zero : Of(v, 0L);
        public static BigDouble Of(long v) => v == 0L ? Zero : Of((double)v, 0L);
        public static BigDouble Abs(BigDouble v) => v.m < 0.0 ? new BigDouble(-v.m, v.e) : v;

        public bool IsZero => m == 0.0;

        public double ToDouble()
        {
            if (m == 0.0) return 0.0;
            if (e > 308) return m > 0 ? double.MaxValue : -double.MaxValue;
            if (e < -308) return 0.0;
            if (e >= 0)
            {
                double r = m * POW10_POS[(int)e];
                return double.IsInfinity(r) ? (m > 0 ? double.MaxValue : -double.MaxValue) : r;
            }
            return m / POW10_POS[(int)(-e)];
        }

        public long ToLong()
        {
            if (m == 0.0 || e < 0) return 0L;
            if (e >= 19) return m > 0 ? long.MaxValue : long.MinValue;
            double d = ToDouble();
            if (d >= long.MaxValue) return long.MaxValue;
            if (d <= long.MinValue) return long.MinValue;
            return (long)d;
        }

        public int CompareTo(BigDouble o)
        {
            int s1 = m > 0.0 ? 1 : (m < 0.0 ? -1 : 0);
            int s2 = o.m > 0.0 ? 1 : (o.m < 0.0 ? -1 : 0);
            if (s1 != s2) return s1.CompareTo(s2);
            if (s1 == 0) return 0;
            int ce = e.CompareTo(o.e);
            if (ce != 0) return s1 > 0 ? ce : -ce;
            return m.CompareTo(o.m);
        }

        public bool Equals(BigDouble o) => m == o.m && e == o.e;
        public override bool Equals(object obj) => obj is BigDouble o && Equals(o);
        public override int GetHashCode() => m.GetHashCode() ^ e.GetHashCode();
        public override string ToString() => NinjaUtil.NumberText(this);

        public static BigDouble operator +(BigDouble a) => a;
        public static BigDouble operator -(BigDouble a) => a.m == 0.0 ? Zero : new BigDouble(-a.m, a.e);

        public static BigDouble operator +(BigDouble a, BigDouble b)
        {
            if (a.m == 0.0) return b;
            if (b.m == 0.0) return a;
            long diff = a.e - b.e;
            if (diff > 16) return a;
            if (diff < -16) return b;
            if (diff >= 0) return Of(a.m + b.m * POW10_NEG[(int)diff], a.e);
            return Of(b.m + a.m * POW10_NEG[(int)(-diff)], b.e);
        }

        public static BigDouble operator -(BigDouble a, BigDouble b) => a + (-b);
        public static BigDouble operator *(BigDouble a, BigDouble b) => (a.m == 0.0 || b.m == 0.0) ? Zero : Of(a.m * b.m, a.e + b.e);
        public static BigDouble operator /(BigDouble a, BigDouble b) => (a.m == 0.0 || b.m == 0.0) ? Zero : Of(a.m / b.m, a.e - b.e);

        public static bool operator ==(BigDouble a, BigDouble b) => a.CompareTo(b) == 0;
        public static bool operator !=(BigDouble a, BigDouble b) => a.CompareTo(b) != 0;
        public static bool operator <(BigDouble a, BigDouble b) => a.CompareTo(b) < 0;
        public static bool operator >(BigDouble a, BigDouble b) => a.CompareTo(b) > 0;
        public static bool operator <=(BigDouble a, BigDouble b) => a.CompareTo(b) <= 0;
        public static bool operator >=(BigDouble a, BigDouble b) => a.CompareTo(b) >= 0;

        public static implicit operator BigDouble(double v) => Of(v);
        public static implicit operator BigDouble(float v) => Of((double)v);
        public static implicit operator BigDouble(long v) => Of(v);
        public static implicit operator BigDouble(int v) => Of((long)v);

        public static explicit operator double(BigDouble v) => v.ToDouble();
        public static explicit operator float(BigDouble v) => (float)v.ToDouble();
        public static explicit operator long(BigDouble v) => v.ToLong();
        public static explicit operator int(BigDouble v) => (int)v.ToLong();
    }
}
