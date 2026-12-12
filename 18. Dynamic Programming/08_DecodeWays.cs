// Leetcode: 91. Decode Ways   --->   A message of letters A-Z is turned into numbers using the mapping:
//   'A' -> "1",  'B' -> "2",  ...,  'Z' -> "26"
// Given a string s of digits, return the number of ways to decode it back into letters. If it can not be decoded at
// all, return 0.

// Example 1:
// Input: s = "12"
// Output: 2   ("AB" (1 2) or "L" (12))

// Example 2:
// Input: s = "226"
// Output: 3   ("BZ" (2 26), "VF" (22 6) or "BBF" (2 2 6))

// Example 3:
// Input: s = "06"
// Output: 0   ("06" is not a letter, and a single "0" is not a letter either)

// Traps: '0' alone is NOT a letter. "06" is NOT "6". Only "10" to "26" work as 2-digit letters.

// The recursion: f(i) = the number of ways to decode the first i characters, s[0 .. i - 1].
// The last letter is made of either the last 1 digit or the last 2 digits:
//   One digit:    if s[i - 1] != '0'               ->  f(i - 1) ways
//   Two digits:   if s[i - 2 .. i - 1] is 10..26   ->  f(i - 2) ways
//   f(i) = sum of the valid choices
//   f(0) = 1   (an empty string has exactly one decoding: nothing),   f(1) uses only the one-digit choice
// (Like '02_ClimbingStairs.cs': 1 step or 2 steps. Here a step is allowed only if those digits form a letter.)


using System;

public class Solution
{
	// T.C: O(2^n)
	// S.C: O(n);   recursion stack
	public int NumDecodings_Recursion(string s)
	{
		return Ways(s.Length, s);
	}

	private int Ways(int i, string s)
	{
		if (i == 0) return 1;

		int ways = 0;
		if (s[i - 1] != '0') ways += Ways(i - 1, s);
		if (i >= 2 && IsTwoDigitLetter(s, i)) ways += Ways(i - 2, s);
		return ways;
	}

	// Is s[i - 2 .. i - 1] a number from 10 to 26 ?
	private bool IsTwoDigitLetter(string s, int i)
	{
		int num = (s[i - 2] - '0') * 10 + (s[i - 1] - '0');
		return num >= 10 && num <= 26;
	}

// ------------------------------------------------------------------------------

	// T.C: O(n)
	// S.C: O(n)
	public int NumDecodings_Memoization(string s)
	{
		int[] dp = new int[s.Length + 1];
		Array.Fill(dp, -1);
		return Ways(s.Length, s, dp);
	}

	private int Ways(int i, string s, int[] dp)
	{
		if (i == 0) return 1;
		if (dp[i] != -1) return dp[i];

		int ways = 0;
		if (s[i - 1] != '0') ways += Ways(i - 1, s, dp);
		if (i >= 2 && IsTwoDigitLetter(s, i)) ways += Ways(i - 2, s, dp);
		return dp[i] = ways;
	}

// ------------------------------------------------------------------------------

	// T.C: O(n)
	// S.C: O(n)
	public int NumDecodings_Tabulation(string s)
	{
		int n = s.Length;
		int[] dp = new int[n + 1];
		dp[0] = 1;

		for (int i = 1; i <= n; i++)
		{
			if (s[i - 1] != '0') dp[i] += dp[i - 1];
			if (i >= 2 && IsTwoDigitLetter(s, i)) dp[i] += dp[i - 2];
		}
		return dp[n];
	}

// ------------------------------------------------------------------------------

	// T.C: O(n)
	// S.C: O(1)
	public int NumDecodings_SpaceOptimized(string s)
	{
		int prev = 1, prev2 = 0;   // prev = f(i - 1), prev2 = f(i - 2)

		for (int i = 1; i <= s.Length; i++)
		{
			int curr = 0;
			if (s[i - 1] != '0') curr += prev;
			if (i >= 2 && IsTwoDigitLetter(s, i)) curr += prev2;

			prev2 = prev;
			prev = curr;
		}
		return prev;
	}
}


class Program
{
	static void Main()
	{
		string s = "226";

		Console.WriteLine(new Solution().NumDecodings_Recursion(s));        // o/p: 3
		Console.WriteLine(new Solution().NumDecodings_Memoization(s));      // o/p: 3
		Console.WriteLine(new Solution().NumDecodings_Tabulation(s));       // o/p: 3
		Console.WriteLine(new Solution().NumDecodings_SpaceOptimized(s));   // o/p: 3
	}
}
