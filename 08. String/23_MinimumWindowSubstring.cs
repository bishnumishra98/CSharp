// Leetcode: 76. Minimum Window Substring   --->   Given two strings s and t of lengths m and n respectively, return the
// minimum window substring of s such that every character in t (including duplicates) is included in the window. If
// there is no such substring, return the empty string "".
// The testcases will be generated such that the answer is unique.

// Example 1:
// Input: s = "ADOBECODEBANC", t = "ABC"
// Output: "BANC"
// Explanation: The minimum window substring "BANC" includes 'A', 'B', and 'C' from string t.

// Example 2:
// Input: s = "a", t = "a"
// Output: "a"

// Example 3:
// Input: s = "a", t = "aa"
// Output: ""
// Explanation: Both 'a's from t must be included in the window. Since the largest window of s only has one 'a', return
// an empty string.

// Constraints: s and t consist of uppercase and lowercase English letters (ASCII), so an array of size 128 can count them.

// Counting trick used in both methods:
// ● need[c] = how many more c's the window still needs. Start with the counts of t.
// ● missing = how many characters of t are still missing (starts at t.Length).
// When a character comes in and need[c] > 0, it was really needed, so missing--. When missing == 0, the window has all
// of t. (need[c] can go below 0: that just means the window has EXTRA c's.)


using System;

public class Solution
{
	// Brute force: Start a window at every index i, and extend it to the right until it contains all of t.
	// The first such window from i is the shortest one starting at i. Keep the shortest overall.
	// T.C: O(m^2);   m = s.Length (plus a 128-size copy for each start)
	// S.C: O(128) = O(1)
	public string MinWindow_BruteForce(string s, string t)
	{
		int[] tCount = new int[128];
		foreach (char c in t) tCount[c]++;

		int bestStart = -1, bestLen = int.MaxValue;

		for (int i = 0; i < s.Length; i++)
		{
			int[] need = (int[])tCount.Clone();
			int missing = t.Length;

			for (int j = i; j < s.Length; j++)
			{
				if (need[s[j]] > 0) missing--;
				need[s[j]]--;

				if (missing == 0)   // s[i..j] has all of t
				{
					if (j - i + 1 < bestLen) { bestLen = j - i + 1; bestStart = i; }
					break;   // a longer window from this i can't be better
				}
			}
		}

		return bestStart == -1 ? "" : s.Substring(bestStart, bestLen);
	}

// ------------------------------------------------------------------------------

	// Optimal algorithm: Sliding window (grow on the right, shrink on the left).
	// Problem with brute force: Every new start rebuilds the window from scratch.
	// Solution:
	// 1. Move 'right' to add s[right]. Update need[] and missing.
	// 2. While the window has all of t (missing == 0):
	//      ● Save it if it is the shortest so far.
	//      ● Remove s[left]: need[s[left]]++. If need becomes > 0, that character was really needed, so missing++.
	//      ● left++.
	// e.g., "ADOBECODEBANC", t = "ABC": [ADOBEC] -> shrink ... -> [CODEBA] -> ... -> [BANC]  (shortest = 4)
	// T.C: O(2m + n) = O(m + n);   each character of s is added once and removed at most once
	// S.C: O(128) = O(1)
	public string MinWindow(string s, string t)
	{
		int[] need = new int[128];
		foreach (char c in t) need[c]++;

		int missing = t.Length;
		int left = 0, bestStart = -1, bestLen = int.MaxValue;

		for (int right = 0; right < s.Length; right++)
		{
			if (need[s[right]] > 0) missing--;
			need[s[right]]--;

			while (missing == 0)
			{
				if (right - left + 1 < bestLen) { bestLen = right - left + 1; bestStart = left; }

				need[s[left]]++;
				if (need[s[left]] > 0) missing++;   // removed a needed character
				left++;
			}
		}

		return bestStart == -1 ? "" : s.Substring(bestStart, bestLen);
	}
}


class Program
{
	static void Main()
	{
		string s = "ADOBECODEBANC", t = "ABC";

		Console.WriteLine(new Solution().MinWindow_BruteForce(s, t));   // o/p: BANC
		Console.WriteLine(new Solution().MinWindow(s, t));              // o/p: BANC
	}
}
