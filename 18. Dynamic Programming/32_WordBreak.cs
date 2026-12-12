// Leetcode: 139. Word Break   --->   Given a string s and a dictionary of strings wordDict, return true if s can be
// segmented into a space-separated sequence of one or more dictionary words.
// Note that the same word in the dictionary may be reused multiple times in the segmentation.

// Example 1:
// Input: s = "leetcode", wordDict = ["leet","code"]
// Output: true   ("leet code")

// Example 2:
// Input: s = "applepenapple", wordDict = ["apple","pen"]
// Output: true   ("apple pen apple", "apple" is used twice)

// Example 3:
// Input: s = "catsandog", wordDict = ["cats","dog","sand","and","cat"]
// Output: false

// The recursion: f(i) = can the first i characters, s[0 .. i - 1], be split into dictionary words?
// The LAST word of the split ends at i. Try every place j where it could start:
//   f(i) = true if, for some j < i,  f(j) is true  AND  s[j .. i - 1] is a dictionary word
//   f(0) = true   (an empty string needs no words)
// (Like '31_MaximizeTheCutSegments.cs': cut the string into pieces, but a piece must be a dictionary WORD instead of a
//  fixed length.)
// Words go into a HashSet, so "is this a dictionary word?" is a quick lookup.


using System;
using System.Collections.Generic;

public class Solution
{
	// T.C: O(2^n);   every one of the n - 1 gaps can be a cut or not
	// S.C: O(n);   recursion stack
	public bool WordBreak_Recursion(string s, IList<string> wordDict)
	{
		return CanSplit(s.Length, s, new HashSet<string>(wordDict));
	}

	private bool CanSplit(int i, string s, HashSet<string> words)
	{
		if (i == 0) return true;

		for (int j = 0; j < i; j++)
		{
			if (words.Contains(s.Substring(j, i - j)) && CanSplit(j, s, words)) return true;
		}
		return false;
	}

// ------------------------------------------------------------------------------

	// T.C: O(n^3);   n states, n choices of j each, and each Substring + lookup costs O(n)
	// S.C: O(n)
	public bool WordBreak_Memoization(string s, IList<string> wordDict)
	{
		bool?[] dp = new bool?[s.Length + 1];   // null = not solved yet
		return CanSplit(s.Length, s, new HashSet<string>(wordDict), dp);
	}

	private bool CanSplit(int i, string s, HashSet<string> words, bool?[] dp)
	{
		if (i == 0) return true;
		if (dp[i] != null) return dp[i].Value;

		for (int j = 0; j < i; j++)
		{
			if (words.Contains(s.Substring(j, i - j)) && CanSplit(j, s, words, dp))
			{
				dp[i] = true;
				return true;
			}
		}
		dp[i] = false;
		return false;
	}

// ------------------------------------------------------------------------------

	// Tabulation, with one speed-up: a word can't be longer than the longest dictionary word (maxLen), so the last word
	// only needs to start at j >= i - maxLen.
	// No space optimization here: f(i) may need ANY earlier f(j), not just the last 1 or 2.
	// T.C: O(n * maxLen^2);   n states, maxLen choices of j, each Substring costs O(maxLen)
	// S.C: O(n)
	public bool WordBreak(string s, IList<string> wordDict)
	{
		HashSet<string> words = new HashSet<string>(wordDict);
		int maxLen = 0;
		foreach (string w in wordDict) maxLen = Math.Max(maxLen, w.Length);

		int n = s.Length;
		bool[] dp = new bool[n + 1];
		dp[0] = true;

		for (int i = 1; i <= n; i++)
		{
			for (int j = Math.Max(0, i - maxLen); j < i; j++)
			{
				if (dp[j] && words.Contains(s.Substring(j, i - j)))
				{
					dp[i] = true;
					break;   // one valid split is enough
				}
			}
		}
		return dp[n];
	}
}


class Program
{
	static void Main()
	{
		string s = "leetcode";
		List<string> wordDict = new List<string> { "leet", "code" };

		Console.WriteLine(new Solution().WordBreak_Recursion(s, wordDict));     // o/p: True
		Console.WriteLine(new Solution().WordBreak_Memoization(s, wordDict));   // o/p: True
		Console.WriteLine(new Solution().WordBreak(s, wordDict));               // o/p: True
	}
}
