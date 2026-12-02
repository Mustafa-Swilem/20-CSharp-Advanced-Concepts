using System;

namespace OperatorOverloading_Money
{
    class Program
    {
        static void Main(string[] args)
        {
            clsMoney m1 = new clsMoney(200);
            clsMoney m2 = new clsMoney(50);

            clsMoney negativeM1 = -m1;
            clsMoney positiveM1 = +m1;

            clsMoney total = m1 + m2;
            clsMoney difference = m1 - m2;
            clsMoney doubled = m1 * 2;
            clsMoney half = m1 / 2;

            bool isEqual = (m1 == m2);
            bool isNotEqual = (m1 != m2);
            bool isGreater = (m1 > m2);
            bool isLess = (m1 < m2);

            Console.WriteLine("m1 = " + m1);
            Console.WriteLine("m2 = " + m2);
            Console.WriteLine("-m1 = " + negativeM1);
            Console.WriteLine("+m1 = " + positiveM1);
            Console.WriteLine("m1 + m2 = " + total);
            Console.WriteLine("m1 - m2 = " + difference);
            Console.WriteLine("m1 * 2 = " + doubled);
            Console.WriteLine("m1 / 2 = " + half);
            Console.WriteLine("m1 == m2: " + isEqual);
            Console.WriteLine("m1 != m2: " + isNotEqual);
            Console.WriteLine("m1 > m2: " + isGreater);
            Console.WriteLine("m1 < m2: " + isLess);

            Console.ReadKey();
        }
    }

    class clsMoney
    {
        public decimal Amount { get; set; }

        public clsMoney(decimal amount)
        {
            Amount = amount;
        }

        public static clsMoney operator +(clsMoney money)
        {
            return new clsMoney(+money.Amount);
        }

        public static clsMoney operator -(clsMoney money)
        {
            return new clsMoney(-money.Amount);
        }

        public static clsMoney operator +(clsMoney m1, clsMoney m2)
        {
            return new clsMoney(m1.Amount + m2.Amount);
        }

        public static clsMoney operator -(clsMoney m1, clsMoney m2)
        {
            return new clsMoney(m1.Amount - m2.Amount);
        }

        public static clsMoney operator *(clsMoney m, decimal factor)
        {
            return new clsMoney(m.Amount * factor);
        }

        public static clsMoney operator /(clsMoney m, decimal divisor)
        {
            if (divisor == 0)
            {
                throw new DivideByZeroException("Cannot divide money by zero.");
            }

            return new clsMoney(m.Amount / divisor);
        }

        public static bool operator ==(clsMoney m1, clsMoney m2)
        {
            if (ReferenceEquals(m1, m2))
                return true;

            if (m1 is null || m2 is null)
                return false;

            return m1.Amount == m2.Amount;
        }

        public static bool operator !=(clsMoney m1, clsMoney m2)
        {
            return !(m1 == m2);
        }

        public static bool operator >(clsMoney m1, clsMoney m2)
        {
            return m1.Amount > m2.Amount;
        }

        public static bool operator <(clsMoney m1, clsMoney m2)
        {
            return m1.Amount < m2.Amount;
        }

        public override bool Equals(object obj)
        {
            clsMoney other = obj as clsMoney;
            if (other == null)
            {
                return false;
            }

            return this.Amount == other.Amount;
        }

        public override int GetHashCode()
        {
            return Amount.GetHashCode();
        }

        public override string ToString()
        {
            return Amount.ToString() + " EGP";
        }
    }
}