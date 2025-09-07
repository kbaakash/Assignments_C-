using System;
namespace MaxAdjProductFinder
{
    public class MaxAdjacentProductFinder
    {
        public static int FindMaxAdjacentProduct(int[] arr)
        {
            if (arr.Length < 4)
            {
                throw new ArgumentException("Array must contain at least 4 elements.");
            }
            int maxProduct = int.MinValue;
            for (int i = 0; i < arr.Length - 3; i++)
            {
                int product = arr[i] * arr[i + 1] * arr[i + 2] * arr[i + 3];
                if (product > maxProduct)
                    maxProduct = product;
            }
            return maxProduct;
        }
    }
}

