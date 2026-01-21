namespace _9.Random_numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Generate random numbers automatically

            Random random = new Random();

           int num1 = random.Next(1, 7); // Returns a non-negative random whole integer

            int num2 = random.Next(10, 70);

            int num3 = random.Next(100, 700);

            double num4 = random.NextDouble(); // Returns a random floating-point number between 0 and 1

            Console.WriteLine(num1);
            Console.WriteLine(num2);
            Console.WriteLine(num3);
            Console.WriteLine(num4);

            Console.ReadKey();
        }
    }
}
