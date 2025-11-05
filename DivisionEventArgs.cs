using System;

namespace PracticalWork
{
    public class DivisionEventArgs : EventArgs
    {
        public int Dividend { get; }
        public int Divisor { get; }
        public double Result { get; }

        public DivisionEventArgs(int dividend, int divisor, double result)
        {
            Dividend = dividend;
            Divisor = divisor;
            Result = result;
        }
    }
}
