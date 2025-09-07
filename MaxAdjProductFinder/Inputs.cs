using System;
namespace MaxAdjProductFinder
{
    internal class Inputs
    {
        public static int[] GetInputArray()
        {
            while (true)
            {
                Console.WriteLine("\nEnter integers separated by spaces:");
                try
                {
                    var input = Console.ReadLine();
                    int[] arr = input.Split(' ').Select(int.Parse).ToArray();

                    if (arr.Length < 4)
                    {
                        throw new ArgumentException("Array must contain at least 4 elements.");
                    }
                    return arr;
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Please enter only integers.");
                }

                Console.WriteLine("\nDo you want to continue? Enter 'Y' to continue:");
                string choice = Console.ReadLine().Trim();
            }
        }
        public static bool AskToContinue()
        {
            Console.WriteLine("\nDo you want to continue? Enter 'Y' to continue:");
            string choice = Console.ReadLine().Trim();
            if(choice!="Y" &&  choice!="y")
            {
                return false;
            }
            return true;
        }
    }
}

