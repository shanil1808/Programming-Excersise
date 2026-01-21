namespace two
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hey!"); //prints Hey! but stays on the same line
            Console.WriteLine("Hello, World!"); //prints Hello, World! and moves to the next line
            Console.Write("Goodbye!"); //prints Goodbye! on the same line as Hello, World!  

            //This is a comment
            /*
             * This
             * is
             * a
             * multiline
             * comment
             */

            Console.WriteLine("\tBroCode"); //a tab space before BroCode


            Console.WriteLine("Bro\bCode"); //backspace between o and C


            Console.WriteLine("Bro\nCode"); //new line between Bro and Code


            Console.ReadKey();
        }
    }
}
