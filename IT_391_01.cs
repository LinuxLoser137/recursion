using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_391_O1
{
    internal class Program
    {
        /// <summary>
        /// Recursively calculates the Fibonacci number at position n.
        /// </summary>
        /// <param name="n">The position in the Fibonacci sequence</param>
        /// <returns>The Fibonacci number at position n</returns>
        static int Fibonacci(int n)
        {
            if (n <= 1) // base case: F(0)=0, F(1)=1
            {
                return n;
            }
            // recursive case
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }
        /// <summary>
        /// Recursively calculates the factorial of a number.
        /// </summary>
        /// <param name="n">The number to calculate factorial for</param>
        /// <returns>The factorial of n</returns>
        static int Factorial(int n)
        {
            if (n == 0 || n == 1) // base case: 0! = 1, 1! = 1
            {
                return 1;
            }
            // recursive case
            return n * Factorial(n - 1);
        }
        static void Main(string[] args)
        {
            // Section 1 Output
            Console.WriteLine();
            Console.WriteLine("********** Section 1 **********");
            Console.WriteLine();

            int fibInput = 10;
            Console.WriteLine("Fibonacci of " + fibInput + " is: " + Fibonacci(fibInput));

            // Section 2 Output
            Console.WriteLine();
            Console.WriteLine("********** Section 2 **********");
            Console.WriteLine();

            for (int i = 1; i <= 4; i++)
            {
                Console.WriteLine(i + "! = " + Factorial(i));
            }

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine(); // keeps console window open
        }
    }
}
