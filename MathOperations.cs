using System;

namespace PracticalWork
{
    public class MathOperations
    {
        public event EventHandler<DivisionEventArgs>? IntegerDivision;

        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
        public int Multiply(int a, int b) => a * b;

        public int Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Ділення на нуль неможливе.");

            int result = a / b;

            OnIntegerDivision(new DivisionEventArgs(a, b, result));
            return result;
        }

        protected virtual void OnIntegerDivision(DivisionEventArgs e)
        {
            IntegerDivision?.Invoke(this, e);
        }
    }
}
