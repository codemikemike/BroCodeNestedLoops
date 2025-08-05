namespace BroCodeNestedLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Nested loops = loops inside another loop
            // Uses vary. Used a lot in sorting algorithms, searching algorithms, etc.

            Console.WriteLine("How many rows?!");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("How many columns?");
            int columns = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("What symbol ");
            string symbol = Console.ReadLine();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write(symbol + " ");
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
