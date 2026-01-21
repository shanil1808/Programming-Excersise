namespace three
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x; //declaration
            x = 123; //initialization

            int y = 321; //declaration + initialization

            int z = x + y; // use of variables

            Console.WriteLine(x); //output
            Console.WriteLine(y); //output
            Console.WriteLine(z); //output



            int age = 30; //whole integer number
            double height = 300.5; //decimal number
            bool alive = true; //true or false
            char symbol = '@'; //single character
            string name = "Shanil"; //sequence of characters


            Console.WriteLine("Your name is : " + name);
            Console.WriteLine("Your age is : " + age);
            Console.WriteLine("Your height is : " + height + "cm");
            Console.WriteLine("Are you alive? : " + alive);
            Console.WriteLine("Your symbol is : " + symbol);

            string userName = symbol + name; //concatenation of char and string

            Console.WriteLine("Your user name is : " + userName);

            Console.ReadKey();
        }
    }
}
