// Leetcode: 424. Longest Repeating Character Replacement   --->   You are given a string s and an integer k. You can
// choose any character of the string and change it to any other uppercase English character. You can perform this
// operation at most k times.
// Return the length of the longest substring containing the same letter you can get after performing the above
// operations.

// Example 1:
// Input: s = "ABAB", k = 2
// Output: 4
// Explanation: Replace the two 'A's with two 'B's or vice versa.

// Example 2:
// Input: s = "AABABBA", k = 1
// Output: 4
// Explanation: Replace the one 'A' in the middle with 'B' and form "AABBBBA". The substring "BBBB" has the longest
// repeating letters, which is 4.

// Constraints: s consists of only uppercase English letters, so an array of size 26 can count them.

// Key idea: In a window, keep the letter that appears the MOST (maxFreq times) and change all the others.
//   Changes needed = window length - maxFreq.
//   The window is valid if (window length - maxFreq) <= k.
// e.g., "AABA": maxFreq = 3 ('A'), length 4, so 4 - 3 = 1 change is needed.


using System;

public class Solution
{
	// Brute force: Start a substring at every index i and extend it to the right, counting the letters.
	// While the substring is valid (length - maxFreq <= k), update the answer. Once it becomes invalid, it can only get
	// worse to the right, so stop.
	// T.C: O(n^2)
	// S.C: O(26) = O(1)
	public int CharacterReplacement_BruteForce(string s, int k)
	{
		int maxLen = 0;

		for (int i = 0; i < s.Length; i++)
		{
			int[] count = new int[26];
			int maxFreq = 0;
			for (int j = i; j < s.Length; j++)
			{
				count[s[j] - 'A']++;
				maxFreq = Math.Max(maxFreq, count[s[j] - 'A']);

				if ((j - i + 1) - maxFreq > k) break;   // needs too many changes
				maxLen = Math.Max(maxLen, j - i + 1);
			}
		}

		return maxLen;
	}

// ------------------------------------------------------------------------------

	// Better algorithm: Sliding window (same pattern as '18_LongestSubstringWithoutRepeatingCharacters.cs').
	// 1. Move 'right' one step at a time and count s[right].
	// 2. While the window needs more than k changes, remove s[left] from the counts and move 'left' ahead.
	//    After removing, maxFreq may go down, so find it again by scanning the 26 counts.
	// 3. The window is valid now: update the answer.
	// T.C: O(26n) = O(n)
	// S.C: O(26) = O(1)
	public int CharacterReplacement_Better(string s, int k)
	{
		int[] count = new int[26];
		int left = 0, maxLen = 0;

		for (int right = 0; right < s.Length; right++)
		{
			count[s[right] - 'A']++;

			while ((right - left + 1) - MaxOf(count) > k)
			{
				count[s[left] - 'A']--;
				left++;
			}

			maxLen = Math.Max(maxLen, right - left + 1);
		}

		return maxLen;
	}

	private int MaxOf(int[] count)
	{
		int max = 0;
		foreach (int c in count) max = Math.Max(max, c);
		return max;
	}

// ------------------------------------------------------------------------------

	// Optimal algorithm: Never make maxFreq smaller, and shrink with 'if' instead of 'while'.
	// Problem with the better version: The 26-letter scan on every step.
	// Why it is safe to keep an old (too big) maxFreq:
	// ● The answer only grows when a window with a BIGGER maxFreq appears. (maxLen <= maxFreq + k, always.)
	// ● With an old maxFreq, the window may look valid when it is not. But then the window just slides (left and right
	//   both move one step), so its length stays the same and maxLen does not wrongly grow.
	// ● So the window never shrinks. It only grows when a really better window is found, and slides otherwise.
	// T.C: O(n);   one pass
	// S.C: O(26) = O(1)
	public int CharacterReplacement(string s, int k)
	{
		int[] count = new int[26];
		int left = 0, maxFreq = 0, maxLen = 0;

		for (int right = 0; right < s.Length; right++)
		{
			count[s[right] - 'A']++;
			maxFreq = Math.Max(maxFreq, count[s[right] - 'A']);

			if ((right - left + 1) - maxFreq > k)   // invalid: slide the window by one
			{
				count[s[left] - 'A']--;
				left++;
			}

			maxLen = Math.Max(maxLen, right - left + 1);
		}

		return maxLen;
	}
}


class Program
{
	static void Main()
	{
		string s = "AABABBA";
		int k = 1;

		Console.WriteLine(new Solution().CharacterReplacement_BruteForce(s, k));   // o/p: 4
		Console.WriteLine(new Solution().CharacterReplacement_Better(s, k));       // o/p: 4
		Console.WriteLine(new Solution().CharacterReplacement(s, k));              // o/p: 4
	}
}
