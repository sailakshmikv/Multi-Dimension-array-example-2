using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multi_Dimension_array_example_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] b = { { 1, 2, 3 }, { 4, 5, 6 } };

            // using for loop
            // loop for rows
            for (int i = 0; i < 2; i++)
            {
                // loop for columns
                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine(b[i, j]);
                }
            }
        }
    }
}
