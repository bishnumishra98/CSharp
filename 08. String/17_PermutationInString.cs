// Leetcode: 567. Permutation in String   --->   Given two strings s1 and s2, return true if s2 contains a permutation
// of s1, or false otherwise.
// In other words, return true if one of s1's permutations is the substring of s2.

// Example 1:
// Input: s1 = "ab", s2 = "eidbaooo"
// Output: true
// Explanation: s2 contains one permutation of s1 ("ba").

// Example 2:
// Input: s1 = "ab", s2 = "eidboaoo"
// Output: false

// Constraints: s1 and s2 consist of lowercase English letters, so an array of size 26 can count them.

// Key idea: "A permutation of s1" = an ANAGRAM of s1 (same letters, same counts, any order; see '03_ValidAnagram.cs').
// So the question is: is there a window of length s1.Length in s2 whose letter counts equal the counts of s1 ?
// The window size is FIXED, like '05. Arrays/16_MaximumAverageSubarrayI.cs'.


using System;

public class Solution
{
	// Brute force: Check every window of length n1 in s2. For each one, count its letters from scratch and compare with
	// the counts of s1.
	// T.C: O((n2 - n1) * (n1 + 26)) = O(n1 * n2)
	// S.C: O(26) = O(1)
	public bool CheckInclusion_BruteForce(string s1, string s2)
	{
		int n1 = s1.Length, n2 = s2.Length;
		if (n1 > n2) return false;

		int[] need = new int[26];
		foreach (char c in s1) need[c - 'a']++;

		for (int start = 0; start + n1 <= n2; start++)
		{
			int[] window = new int[26];
			for (int i = start; i < start + n1; i++) window[s2[i] - 'a']++;

			if (SameCounts(need, window)) return true;
		}
		return false;
	}

	private bool SameCounts(int[] a, int[] b)
	{
		for (int i = 0; i < 26; i++)
		{
			if (a[i] != b[i]) return false;
		}
		return true;
	}

// ------------------------------------------------------------------------------

	// Optimal algorithm: Sliding window of fixed size n1.
	// Problem with brute force: Neighbouring windows share n1 - 1 letters, but they are counted again for every window.
	// Solution: When the window slides 1 step, only 1 letter enters (on the right) and 1 letter leaves (on the left).
	// 1. Count s1 in 'need', and the first n1 letters of s2 in 'window'.
	// 2. Slide: add s2[right], remove s2[right - n1]. After each slide, compare the two count arrays (26 steps).
	// e.g., s1 = "ab", s2 = "eidbaooo":  "ei" -> "id" -> "db" -> "ba"  (counts match: true)
	// T.C: O(26 * n2) = O(n2)
	// S.C: O(26) = O(1)
	public bool CheckInclusion(string s1, string s2)
	{
		int n1 = s1.Length, n2 = s2.Length;
		if (n1 > n2) return false;

		int[] need = new int[26], window = new int[26];
		for (int i = 0; i < n1; i++)
		{
			need[s1[i] - 'a']++;
			window[s2[i] - 'a']++;
		}
		if (SameCounts(need, window)) return true;

		for (int right = n1; right < n2; right++)
		{
			window[s2[right] - 'a']++;        // enters
			window[s2[right - n1] - 'a']--;   // leaves
			if (SameCounts(need, window)) return true;
		}
		return false;
	}
}


class Program
{
	static void Main()
	{
		string s1 = "ab", s2 = "eidbaooo";

		Console.WriteLine(new Solution().CheckInclusion_BruteForce(s1, s2));   // o/p: True
		Console.WriteLine(new Solution().CheckInclusion(s1, s2));              // o/p: True
	}
}
