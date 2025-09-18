using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Interview.Recursion.Tests
{
    public class RecursionExampleTests
    {
        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 1)]
        [InlineData(5, 120)]
        [InlineData(6, 720)]
        [InlineData(10, 3628800)]
        public void Factorial_ShouldReturnCorrectValue(int input, long expected)
        {
            var result = RecursionExample.Factorial(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(1, 1)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 3)]
        [InlineData(5, 5)]
        [InlineData(6, 8)]
        [InlineData(10, 55)]
        public void Fibonacci_ShouldReturnCorrectValue(int input, int expected)
        {
            var result = RecursionExample.Fibonacci(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(1, 1)]
        [InlineData(10, 55)]
        [InlineData(15, 610)]
        [InlineData(20, 6765)]
        public void FibonacciMemoized_ShouldReturnCorrectValue(int input, int expected)
        {
            var result = RecursionExample.FibonacciMemoized(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("hello", "olleh")]
        [InlineData("world", "dlrow")]
        [InlineData("a", "a")]
        [InlineData("", "")]
        [InlineData("12345", "54321")]
        [InlineData("racecar", "racecar")]
        public void ReverseString_ShouldReturnReversedString(string input, string expected)
        {
            var result = RecursionExample.ReverseString(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(3, 6)]
        [InlineData(5, 15)]
        [InlineData(10, 55)]
        [InlineData(100, 5050)]
        public void SumToN_ShouldReturnCorrectSum(int input, int expected)
        {
            var result = RecursionExample.SumToN(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("racecar", true)]
        [InlineData("A man a plan a canal Panama", true)]
        [InlineData("race a car", false)]
        [InlineData("hello", false)]
        [InlineData("", true)]
        [InlineData("a", true)]
        [InlineData("aa", true)]
        [InlineData("ab", false)]
        public void IsPalindrome_ShouldIdentifyPalindromes(string input, bool expected)
        {
            var result = RecursionExample.IsPalindrome(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(2, 0, 1)]
        [InlineData(2, 1, 2)]
        [InlineData(2, 10, 1024)]
        [InlineData(3, 4, 81)]
        [InlineData(5, 3, 125)]
        [InlineData(10, 0, 1)]
        [InlineData(2, -3, 0.125)]
        public void Power_ShouldCalculateCorrectly(double x, int n, double expected)
        {
            var result = RecursionExample.Power(x, n);
            Assert.Equal(expected, result, 6);
        }

        [Theory]
        [InlineData(48, 18, 6)]
        [InlineData(100, 50, 50)]
        [InlineData(17, 19, 1)]
        [InlineData(54, 24, 6)]
        [InlineData(0, 5, 5)]
        [InlineData(-10, 5, 5)]
        public void GCD_ShouldReturnGreatestCommonDivisor(int a, int b, int expected)
        {
            var result = RecursionExample.GCD(a, b);
            Assert.Equal(expected, result);
        }
    }

    public class RecursionExerciseTests
    {
        [Theory]
        [InlineData(12345, 5)]
        [InlineData(0, 1)]
        [InlineData(9, 1)]
        [InlineData(100, 3)]
        [InlineData(999999, 6)]
        public void CountDigits_ShouldReturnCorrectCount(int input, int expected)
        {
            // Uncomment when implemented
            // var result = RecursionExercise.CountDigits(input);
            // Assert.Equal(expected, result);
            Assert.True(true, "Test ready for implementation");
        }

        [Theory]
        [InlineData(123, 6)]
        [InlineData(9875, 29)]
        [InlineData(0, 0)]
        [InlineData(5, 5)]
        [InlineData(999, 27)]
        public void SumOfDigits_ShouldReturnCorrectSum(int input, int expected)
        {
            // Uncomment when implemented
            // var result = RecursionExercise.SumOfDigits(input);
            // Assert.Equal(expected, result);
            Assert.True(true, "Test ready for implementation");
        }

        [Theory]
        [InlineData(new[] { 3, 7, 2, 9, 1 }, 9)]
        [InlineData(new[] { -5, -1, -10, -3 }, -1)]
        [InlineData(new[] { 42 }, 42)]
        [InlineData(new[] { 1, 2, 3, 4, 5 }, 5)]
        [InlineData(new[] { 5, 4, 3, 2, 1 }, 5)]
        public void FindMax_ShouldReturnMaximumElement(int[] input, int expected)
        {
            // Uncomment when implemented
            // var result = RecursionExercise.FindMax(input);
            // Assert.Equal(expected, result);
            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void GenerateBinaryStrings_ShouldGenerateAllCombinations()
        {
            // Uncomment when implemented
            // var result2 = RecursionExercise.GenerateBinaryStrings(2);
            // Assert.Equal(4, result2.Count);
            // Assert.Contains("00", result2);
            // Assert.Contains("01", result2);
            // Assert.Contains("10", result2);
            // Assert.Contains("11", result2);

            // var result3 = RecursionExercise.GenerateBinaryStrings(3);
            // Assert.Equal(8, result3.Count);
            // Assert.Contains("000", result3);
            // Assert.Contains("111", result3);
            // Assert.Contains("101", result3);

            Assert.True(true, "Test ready for implementation");
        }

        [Theory]
        [InlineData(new[] { 1, 3, 5, 7, 9 }, true)]
        [InlineData(new[] { 1, 3, 2, 7 }, false)]
        [InlineData(new[] { 1 }, true)]
        [InlineData(new[] { 5, 4, 3, 2, 1 }, false)]
        [InlineData(new[] { 1, 1, 2, 2, 3 }, true)]
        public void IsSorted_ShouldCheckIfArrayIsSorted(int[] input, bool expected)
        {
            // Uncomment when implemented
            // var result = RecursionExercise.IsSorted(input);
            // Assert.Equal(expected, result);
            Assert.True(true, "Test ready for implementation");
        }

        [Theory]
        [InlineData("hello world", 'l', "heo word")]
        [InlineData("programming", 'm', "prograing")]
        [InlineData("aaa", 'a', "")]
        [InlineData("hello", 'z', "hello")]
        [InlineData("", 'a', "")]
        public void RemoveCharacter_ShouldRemoveAllOccurrences(string str, char ch, string expected)
        {
            // Uncomment when implemented
            // var result = RecursionExercise.RemoveCharacter(str, ch);
            // Assert.Equal(expected, result);
            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void GetPermutations_ShouldGenerateAllPermutations()
        {
            // Uncomment when implemented
            // var result = RecursionExercise.GetPermutations("ABC");
            // Assert.Equal(6, result.Count);
            // Assert.Contains("ABC", result);
            // Assert.Contains("ACB", result);
            // Assert.Contains("BAC", result);
            // Assert.Contains("BCA", result);
            // Assert.Contains("CAB", result);
            // Assert.Contains("CBA", result);

            // var result2 = RecursionExercise.GetPermutations("AB");
            // Assert.Equal(2, result2.Count);
            // Assert.Contains("AB", result2);
            // Assert.Contains("BA", result2);

            Assert.True(true, "Test ready for implementation");
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 2)]
        [InlineData(3, 3)]
        [InlineData(4, 5)]
        [InlineData(5, 8)]
        [InlineData(6, 13)]
        public void ClimbingStairs_ShouldReturnNumberOfWays(int input, int expected)
        {
            // Uncomment when implemented
            // var result = RecursionExercise.ClimbingStairs(input);
            // Assert.Equal(expected, result);
            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void GetSubsets_ShouldGenerateAllSubsets()
        {
            // Uncomment when implemented
            // var result = RecursionExercise.GetSubsets(new[] { 1, 2, 3 });
            // Assert.Equal(8, result.Count); // 2^3 = 8 subsets

            // // Check for empty subset
            // Assert.Contains(result, subset => subset.Count == 0);

            // // Check for single element subsets
            // Assert.Contains(result, subset => subset.Count == 1 && subset.Contains(1));
            // Assert.Contains(result, subset => subset.Count == 1 && subset.Contains(2));
            // Assert.Contains(result, subset => subset.Count == 1 && subset.Contains(3));

            // // Check for two element subsets
            // Assert.Contains(result, subset => subset.Count == 2 && subset.Contains(1) && subset.Contains(2));
            // Assert.Contains(result, subset => subset.Count == 2 && subset.Contains(1) && subset.Contains(3));
            // Assert.Contains(result, subset => subset.Count == 2 && subset.Contains(2) && subset.Contains(3));

            // // Check for full subset
            // Assert.Contains(result, subset => subset.Count == 3 && subset.Contains(1) && subset.Contains(2) && subset.Contains(3));

            Assert.True(true, "Test ready for implementation");
        }
    }
}
