// Leetcode: 9. Palindrome Number   --->   Given an integer x, return true if x is a palindrome, and false otherwise.
// (A palindrome reads the same from left to right and from right to left.)

// Example 1:
// Input: x = 121
// Output: true
// Explanation: 121 reads as 121 from left to right and from right to left.

// Example 2:
// Input: x = -121
// Output: false
// Explanation: From left to right, it reads -121. From right to left, it becomes 121-. Therefore it is not a palindrome.

// Example 3:
// Input: x = 10
// Output: false
// Explanation: Reads 01 from right to left. Therefore it is not a palindrome.


using System;

public class Solution
{
	// Brute force: Reverse the whole number, and compare it with the original.
	// 1. Negative numbers are never palindromes (because of the '-' sign). Return false.
	// 2. Reverse: Take the last digit (x % 10), add it to the end of 'rev' (rev * 10 + digit), remove it (x / 10).
	//    e.g., 121: rev = 1 -> 12 -> 121
	// 3. If rev == original, it's a palindrome.
	// Why 'long rev' ? Reversing a big int can go out of int range, e.g., 2147483647 -> 7463847412.
	// T.C: O(logn);   base 10, i.e., number of digits
	// S.C: O(1)
	public bool IsPalindrome(int x)
	{
		if (x < 0) return false;

		int original = x;   // keep a backup, as x becomes 0 in the loop
		long rev = 0;
		while (x != 0)
		{
			rev = rev * 10 + x % 10;
			x = x / 10;
		}

		return rev == original;
	}
}


class Program
{
	static void Main()
	{
		int x = 121;

		Console.WriteLine(new Solution().IsPalindrome(x));   // o/p: True
	}
}
