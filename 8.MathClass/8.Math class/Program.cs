namespace _8.Math_class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //input values
            double x = 3.99;
            double y = 5;


            // power
            double a = Math.Pow(x, 3); // x raised to the power of 2
            Console.WriteLine(a);

            // square root
            double b = Math.Sqrt(x); // square root of x
            Console.WriteLine(b);

            // absolute value
            double c = Math.Abs(x); // absolute value of x
            Console.WriteLine(c);

            // round
            double d = Math.Round(x); // rounds x to the nearest integer
            Console.WriteLine(d);

            // ceiling
            double e = Math.Ceiling(x); // rounds x up to the nearest integer
            Console.WriteLine(e);

            // floor    
            double f = Math.Floor(x); // rounds x down to the nearest integer   
            Console.WriteLine(f);

            // maximum
            double g = Math.Max(x, y); // returns the larger of x and y
            Console.WriteLine(g);

            // minimum
            double h = Math.Min(x, y); // returns the smaller of x and y    
            Console.WriteLine(h);

            Console.ReadKey();
        }
    }
}
