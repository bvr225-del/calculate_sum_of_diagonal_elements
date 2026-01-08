using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculate_sum_of_diagonal_elements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.ReadLine()=>read the data from the commandprompt.
            //Console.WriteLine()=>print the data in the commandprompt.
            int r, c, i, j, sum = 0; ;//int variable declaration assign the data to variables  
            Console.WriteLine("enter row size,column size values");
            r = int.Parse(Console.ReadLine());
            c = int.Parse(Console.ReadLine());
            int[,] a = new int[r, c];
            Console.WriteLine("enter array elements");
            for (i = 0; i < r; i++)
            {
                for (j = 0; j < c; j++)
                {
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("entered array elements are");
            for (i = 0; i < r; i++)
            {
                for (j = 0; j < c; j++)
                {
                    Console.Write(a[i, j] + " ");
                    if (i == j)
                    {
                        sum = sum + a[i, j];
                    }
                }
                Console.WriteLine(); // new line at each row
            }
            Console.WriteLine("Sum of Diagonal elements is " + sum);
            Console.ReadLine();
        }
    }
}
