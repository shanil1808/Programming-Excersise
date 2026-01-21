namespace arithmetic_operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int friends = 10;

            // types of increment 

            friends = friends + 1; // friends is now 11
            friends += 2; // friends is now 12
            friends++;

            // types of decrement

            friends = friends - 1;
            friends -= 1;
            friends--;

            // types of multiply

            friends = friends * 2; // friends is now 20
            friends *= 2;

            // types of divide

            friends = friends / 2;
            friends /= 2;

            // modulus(Remainder)

            int remainder = friends % 3;


            Console.WriteLine( friends);



            Console.ReadKey();
        }
    }
}
