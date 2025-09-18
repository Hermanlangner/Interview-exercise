using System;
using System.Collections.Generic;

namespace Interview.Recursion
{
    /// <summary>
    /// Example implementations of common recursive algorithms
    /// These demonstrate the fundamental concepts of recursion with base cases and recursive calls
    /// </summary>
    public class RecursionExample
    {
        /// <summary>
        /// Calculates the factorial of a number recursively
        /// Example: 5! = 5 * 4 * 3 * 2 * 1 = 120
        /// </summary>
        /// <param name="n">The number to calculate factorial for</param>
        /// <returns>The factorial of n</returns>
        public static long Factorial(int n)
        {
            // Base case: factorial of 0 or 1 is 1
            if (n <= 1)
                return 1;

            // Recursive case: n! = n * (n-1)!
            return n * Factorial(n - 1);
        }

        /// <summary>
        /// Calculates the nth Fibonacci number recursively
        /// Fibonacci sequence: 0, 1, 1, 2, 3, 5, 8, 13, 21...
        /// </summary>
        /// <param name="n">The position in the Fibonacci sequence</param>
        /// <returns>The nth Fibonacci number</returns>
        public static int Fibonacci(int n)
        {
            // Base cases
            if (n <= 0)
                return 0;
            if (n == 1)
                return 1;

            // Recursive case: F(n) = F(n-1) + F(n-2)
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        /// <summary>
        /// Optimized Fibonacci using memoization to avoid redundant calculations
        /// </summary>
        /// <param name="n">The position in the Fibonacci sequence</param>
        /// <returns>The nth Fibonacci number</returns>
        public static int FibonacciMemoized(int n)
        {
            var memo = new Dictionary<int, int>();
            return FibonacciHelper(n, memo);
        }

        private static int FibonacciHelper(int n, Dictionary<int, int> memo)
        {
            // Check if already calculated
            if (memo.ContainsKey(n))
                return memo[n];

            // Base cases
            if (n <= 0)
                return 0;
            if (n == 1)
                return 1;

            // Calculate and store in memo
            memo[n] = FibonacciHelper(n - 1, memo) + FibonacciHelper(n - 2, memo);
            return memo[n];
        }

        /// <summary>
        /// Reverses a string recursively
        /// </summary>
        /// <param name="str">The string to reverse</param>
        /// <returns>The reversed string</returns>
        public static string ReverseString(string str)
        {
            // Base case: empty or single character string
            if (str.Length <= 1)
                return str;

            // Recursive case: last char + reverse of rest
            return str[str.Length - 1] + ReverseString(str.Substring(0, str.Length - 1));
        }

        /// <summary>
        /// Calculates the sum of all numbers from 1 to n recursively
        /// </summary>
        /// <param name="n">The upper limit</param>
        /// <returns>Sum of numbers from 1 to n</returns>
        public static int SumToN(int n)
        {
            // Base case
            if (n <= 0)
                return 0;

            // Recursive case: n + sum(1 to n-1)
            return n + SumToN(n - 1);
        }

        /// <summary>
        /// Checks if a string is a palindrome recursively
        /// </summary>
        /// <param name="str">The string to check</param>
        /// <returns>True if the string is a palindrome, false otherwise</returns>
        public static bool IsPalindrome(string str)
        {
            // Remove spaces and convert to lowercase for comparison
            str = str.Replace(" ", "").ToLower();
            return IsPalindromeHelper(str, 0, str.Length - 1);
        }

        private static bool IsPalindromeHelper(string str, int left, int right)
        {
            // Base case: crossed or met in the middle
            if (left >= right)
                return true;

            // Check if characters match
            if (str[left] != str[right])
                return false;

            // Recursive case: check inner substring
            return IsPalindromeHelper(str, left + 1, right - 1);
        }

        /// <summary>
        /// Calculates x raised to the power of n recursively
        /// Using the efficient approach: x^n = x^(n/2) * x^(n/2) for even n
        /// </summary>
        /// <param name="x">The base</param>
        /// <param name="n">The exponent</param>
        /// <returns>x raised to the power of n</returns>
        public static double Power(double x, int n)
        {
            // Base cases
            if (n == 0)
                return 1;

            // Handle negative exponents
            if (n < 0)
                return 1 / Power(x, -n);

            // Efficient recursive calculation
            if (n % 2 == 0)
            {
                double half = Power(x, n / 2);
                return half * half;
            }
            else
            {
                return x * Power(x, n - 1);
            }
        }

        /// <summary>
        /// Finds the Greatest Common Divisor (GCD) using Euclidean algorithm
        /// </summary>
        /// <param name="a">First number</param>
        /// <param name="b">Second number</param>
        /// <returns>The GCD of a and b</returns>
        public static int GCD(int a, int b)
        {
            // Ensure positive values
            a = Math.Abs(a);
            b = Math.Abs(b);

            // Base case
            if (b == 0)
                return a;

            // Recursive case: GCD(a, b) = GCD(b, a % b)
            return GCD(b, a % b);
        }
    }
}
