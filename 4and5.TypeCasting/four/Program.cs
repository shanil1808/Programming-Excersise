namespace four
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // constant = immutable values which are known at compile time
            //            and do not change for the life of the program

           const double pi = 3.14159; // pi is not a constant here

            Console.WriteLine("Value of pi is : " + pi);


            //type casting = Converting a calue to a different data type
            //               Useful when we accept user input (string)
            //               Different data types can do different things

            //Convert double to int
            double a = 3.14;
            int b = Convert.ToInt32(a);

            //Convert int to double
            int c = 123;
            double d = Convert.ToDouble(c) + 0.1;

            //Convert int to string
            int e = 321;
            string f = Convert.ToString(e);

            //Convert string to Char
            string g = "$";
            char h = Convert.ToChar(g);

            //string to bool
            string i = "true";
            bool j = Convert.ToBoolean(i);

            Console.WriteLine(b);
            Console.WriteLine(d);
            Console.WriteLine(f);
            Console.WriteLine(h);
            Console.WriteLine(j);

            //check data types
            Console.WriteLine(b.GetType());
            Console.WriteLine(d.GetType());
            Console.WriteLine(f.GetType());
            Console.WriteLine(h.GetType());
            Console.WriteLine(j.GetType());


            Console.ReadKey();
        }
    }
}
