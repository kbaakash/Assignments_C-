namespace MaxAdjProductFinder
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Max Adjacent Product Finder ");
            do
            {
                try
                {
                    int[] input = Inputs.GetInputArray();
                    int result = MaxAdjacentProductFinder.FindMaxAdjacentProduct(input);
                    Console.WriteLine($"Max Product of 4 adjacent numbers: {result}");
                }
                catch (Exception)
                {
                    Console.WriteLine("Enetr valid inputs");
                }
            } while (Inputs.AskToContinue());
            {
                Console.WriteLine("Program Exited.");
            }
        }
    }

}