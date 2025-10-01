using System;
using System.Collections.Generic;

namespace Interview.Recursion
{
    /// <summary>
    /// Recursion exercises for interview candidates
    /// Complete the implementation of each method using recursion
    /// </summary>
    public class RecursionExercise
    {
        /// <summary>
        /// Exercise 1: Count the number of digits in a positive integer recursively
        /// Example: CountDigits(12345) should return 5
        /// Example: CountDigits(0) should return 1
        /// </summary>
        /// <param name="n">The number to count digits for</param>
        /// <returns>The number of digits in n</returns>
        public static int CountDigits(int n)
        {
            // TODO: Implement this method recursively
            // Hint: Think about how you can reduce the problem size by dividing by 10
            // Don't forget the base case!
            // Consider: What happens with negative numbers? Use Math.Abs()
            n = Math.Abs(n);
            if (n == 0)
            {
                return 1;
            }
            if (n < 10)
            {
                return 1;
            }
            return 1 + CountDigits(n / 10);
            throw new NotImplementedException();
        }

        /// <summary>
        /// Exercise 2: Calculate the sum of digits in a positive integer recursively
        /// Example: SumOfDigits(123) should return 6 (1 + 2 + 3)
        /// Example: SumOfDigits(9875) should return 29 (9 + 8 + 7 + 5)
        /// </summary>
        /// <param name="n">The number to sum digits for</param>
        /// <returns>The sum of all digits in n</returns>
        public static int SumOfDigits(int n)
        {
            // TODO: Implement this method recursively
            // Hint: Use modulo (%) to get the last digit and division to get the rest
            // Base case: What happens when n becomes less than 10?
            // Consider: Handle negative numbers with Math.Abs()
            n = Math.Abs(n);
            if (n < 10)
            {
                return n;
            }
            return (n % 10) + SumOfDigits(n / 10);
            throw new NotImplementedException();
        }

        /// <summary>
        /// Exercise 3: Find the maximum element in an array recursively
        /// Example: FindMax([3, 7, 2, 9, 1]) should return 9
        /// </summary>
        /// <param name="arr">The array to search</param>
        /// <param name="index">Current index (start with 0)</param>
        /// <returns>The maximum element in the array</returns>
        public static int FindMax(int[] arr, int index = 0)
        {
            // TODO: Implement this method recursively
            // Hint: Compare current element with max of remaining array
            // Base case: what happens when you reach the last element?
            // Edge case: Consider throwing ArgumentException for null/empty array
            if (arr == null || arr.Length == 0)
            {
                throw new ArgumentException("Array cannot be null or empty");
            }

            if (index == arr.Length - 1)
            {
                return arr[index];
            }

            int maxOfRest = FindMax(arr, index + 1);
            return Math.Max(arr[index], maxOfRest);
        }

        /// <summary>
        /// Exercise 4: Generate all possible binary strings of length n
        /// Example: GenerateBinaryStrings(2) should return ["00", "01", "10", "11"]
        /// Example: GenerateBinaryStrings(3) should return ["000", "001", "010", "011", "100", "101", "110", "111"]
        /// </summary>
        /// <param name="n">The length of binary strings to generate</param>
        /// <returns>List of all possible binary strings of length n</returns>
        public static List<string> GenerateBinaryStrings(int n)
        {
            var result = new List<string>();
            // TODO: Implement the recursive helper method below
            GenerateBinaryHelper(n, "", result);
            return result;
        }

        private static void GenerateBinaryHelper(int n, string current, List<string> result)
        {
            // TODO: Implement this helper method
            // Hint: At each step, you can add either '0' or '1'
            // Base case: when the string reaches length n, add it to results
            // Recursive case: Make two recursive calls - one adding '0', one adding '1'
            if (current.Length == n)
            {
                result.Add(current);
                return;
            }

            GenerateBinaryHelper(n, current + "0", result);
            GenerateBinaryHelper(n, current + "1", result);
        }

        /// <summary>
        /// Exercise 5: Check if an array is sorted in ascending order recursively
        /// Example: IsSorted([1, 3, 5, 7, 9]) should return true
        /// Example: IsSorted([1, 3, 2, 7]) should return false
        /// </summary>
        /// <param name="arr">The array to check</param>
        /// <param name="index">Current index (start with 0)</param>
        /// <returns>True if array is sorted, false otherwise</returns>
        public static bool IsSorted(int[] arr, int index = 0)
        {
            // TODO: Implement this method recursively
            // Hint: Check if current element is less than or equal to next element
            // Base case: what happens when you reach the second-to-last element?
            // Edge case: What about null or single-element arrays? (should return true)
            if (arr == null || arr.Length <= 1)
            {
                return true;
            }

            if (index == arr.Length - 1)
            {
                return true;
            }

            if (arr[index] > arr[index + 1])
            {
                return false;
            }

            return IsSorted(arr, index + 1);
        }

        /// <summary>
        /// Exercise 6: Remove all occurrences of a character from a string recursively
        /// Example: RemoveCharacter("hello world", 'l') should return "heo word"
        /// Example: RemoveCharacter("programming", 'm') should return "prograing"
        /// </summary>
        /// <param name="str">The input string</param>
        /// <param name="ch">The character to remove</param>
        /// <returns>String with all occurrences of ch removed</returns>
        public static string RemoveCharacter(string str, char ch)
        {
            // TODO: Implement this method recursively
            // Hint: Check the first character and recursively process the rest
            // Base case: empty string (check with string.IsNullOrEmpty())
            // Consider: Use str.Substring(1) to get the rest of the string
            throw new NotImplementedException();
        }

        /// <summary>
        /// Exercise 7 (Advanced): Generate all permutations of a string
        /// Example: GetPermutations("ABC") should return ["ABC", "ACB", "BAC", "BCA", "CAB", "CBA"]
        /// Note: Order doesn't matter, but all unique permutations should be included
        /// </summary>
        /// <param name="str">The input string</param>
        /// <returns>List of all permutations of the string</returns>
        public static List<string> GetPermutations(string str)
        {
            var result = new List<string>();
            // TODO: Implement the recursive helper method below
            GetPermutationsHelper(str.ToCharArray(), 0, result);
            return result;
        }

        private static void GetPermutationsHelper(char[] arr, int index, List<string> result)
        {
            // TODO: Implement this helper method using backtracking
            // Hint: Swap characters at each position with all positions after it
            // Base case: when index reaches the end (arr.Length - 1), add the permutation to results
            // Don't forget to swap back (backtrack) after recursive call
            // You'll need a helper Swap method for swapping array elements
            throw new NotImplementedException();
        }

        /// <summary>
        /// Exercise 8 (Advanced): Solve the "Climbing Stairs" problem
        /// You can climb 1 or 2 steps at a time.
        /// In how many distinct ways can you climb n stairs?
        /// Example: ClimbingStairs(3) should return 3 (1+1+1, 1+2, 2+1)
        /// Example: ClimbingStairs(4) should return 5 (1+1+1+1, 1+1+2, 1+2+1, 2+1+1, 2+2)
        /// </summary>
        /// <param name="n">Number of stairs</param>
        /// <returns>Number of distinct ways to climb n stairs</returns>
        public static int ClimbingStairs(int n)
        {
            // TODO: Implement this method recursively
            // Hint: At each step, you can either take 1 step or 2 steps
            // This is similar to Fibonacci sequence
            // Base cases: n <= 0 returns 0, n == 1 returns 1, n == 2 returns 2
            // Note: This basic recursive solution will be slow for large n
            // Bonus: Can you optimize it with memoization?
            throw new NotImplementedException();
        }

        /// <summary>
        /// Exercise 9 (Bonus - Challenging): Implement a recursive solution to find all subsets of a set
        /// Example: GetSubsets([1, 2, 3]) should return [[], [1], [2], [3], [1,2], [1,3], [2,3], [1,2,3]]
        /// </summary>
        /// <param name="nums">The input array</param>
        /// <returns>List of all subsets</returns>
        public static List<List<int>> GetSubsets(int[] nums)
        {
            var result = new List<List<int>>();
            // TODO: Implement the recursive helper method below
            GetSubsetsHelper(nums, 0, new List<int>(), result);
            return result;
        }

        private static void GetSubsetsHelper(int[] nums, int index, List<int> current, List<List<int>> result)
        {
            // TODO: Implement this helper method
            // Hint: At each index, you have two choices: include the element or exclude it
            // Base case: when index reaches the end of array (nums.Length)
            // Remember to create a new list when adding to results: new List<int>(current)
            // Don't forget to backtrack after including an element!
            throw new NotImplementedException();
        }
    }
}
