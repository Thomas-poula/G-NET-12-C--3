namespace Assignment2
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            double d = 9.99;
            int x1 = (int)d;
            Console.WriteLine(x1);
            #endregion

            #region Q2
            int n = 5;
            double d2 = (double)n / 2;
            Console.WriteLine(d2);
            #endregion

            #region Q3
            Console.Write("Enter your age: ");
            int age;
            int.TryParse(Console.ReadLine(), out age);
            #endregion

            #region Q4
            string s = "12a";
            int x4 = int.Parse(s);
            Console.WriteLine(x4);
            #endregion

            #region Q5
            string s5 = "12a";
            int x5;
            if (int.TryParse(s5, out x5))
                Console.WriteLine(x5);
            else
                Console.WriteLine("Invalid");
            #endregion

            #region Q6
            object o6 = 10;
            int a6 = (int)o6;
            Console.WriteLine(a6 + 1);
            #endregion

            #region Q7
            object o7 = 10;
            long x7 = (long)(int)o7;
            Console.WriteLine(x7);
            #endregion

            #region Q8
            object o8 = 10;
            long x8;

            if (o8 is int)
                x8 = (int)o8;
            else
                x8 = -1;

            Console.WriteLine(x8);
            #endregion

            #region Q9
            string? name = null;
            Console.WriteLine(name?.Length);
            #endregion

            #region Q10
            string? name2 = null;
            int length = name2?.Length ?? 0;
            Console.WriteLine(length);
            #endregion

            #region Q11
            string? s11 = null;
            int x11 = int.Parse(s11 ?? "0");
            Console.WriteLine(x11);
            #endregion

            #region Q12
            string? s12 = null;
            if (s12 != null)
                Console.WriteLine(s12.Length);
            #endregion

            #region Q13
            string? s13 = null;
            int x13 = Convert.ToInt32(s13);
            Console.WriteLine(x13);
            #endregion

            #region Q14
            string? s14 = null;
            int b14 = Convert.ToInt32(s14);
            Console.WriteLine(b14);
            #endregion

            #region Q15
            string? user = null;
            Console.WriteLine(user?.ToUpper() ?? "Guest");
            #endregion

        }
    }
}