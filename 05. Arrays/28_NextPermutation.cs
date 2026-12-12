// Leetcode: 31. Next Permutation   --->   A permutation of an array of integers is an arrangement of its members into a
// sequence or linear order. The next permutation of an array is the next lexicographically greater permutation of its
// integers (the next one in "dictionary order"). If such an arrangement is not possible (the array is already the
// largest arrangement), rearrange it as the lowest possible order (i.e., sorted in ascending order).
// The replacement must be in place and use only constant extra memory.

// e.g., all permutations of [1,2,3] in sorted order:  123 -> 132 -> 213 -> 231 -> 312 -> 321 -> (back to) 123

// Example 1:
// Input: nums = [1,2,3]
// Output: [1,3,2]

// Example 2:
// Input: nums = [3,2,1]
// Output: [1,2,3]   (321 is the largest, so wrap around to the smallest)

// Example 3:
// Input: nums = [1,1,5]
// Output: [1,5,1]

// Brute force idea: Generate ALL permutations (see '10. Recursion/08_Permutations.cs'), sort them, find the current one,
// and return the one after it.
// Problem: n! permutations. For n = 12 that is already about 479 million arrangements. Far too slow, so it is not coded here.
// Note: C++ has a built-in std::next_permutation. C# has no built-in for it, so it must be written by hand.


using System;

public class Solution
{
	// Optimal algorithm: Change the array as little as possible, and only near its END.
	// e.g., nums = [2, 1, 5, 4, 3, 0, 0]
	// 1. Find the break point: from the right, the first index i where nums[i] < nums[i + 1].
	//    Everything after i is in DECREASING order (5 4 3 0 0), so it is already the biggest it can be. To get a bigger
	//    number, nums[i] itself must grow.        -> i = 1 (value 1)
	//    If there is no such i, the whole array is decreasing (the largest permutation): reverse it, done.
	// 2. Swap nums[i] with the SMALLEST number on its right that is still bigger than it. Since the right part is
	//    decreasing, that is the first number from the right that is > nums[i].   -> 3.   [2, 3, 5, 4, 1, 0, 0]
	// 3. The right part (after i) is still decreasing. Make it as small as possible by reversing it (decreasing ->
	//    increasing).                              -> [2, 3, 0, 0, 1, 4, 5]
	// T.C: O(3n) = O(n);   find the break point, find the swap partner, reverse
	// S.C: O(1)
	public void NextPermutation(int[] nums)
	{
		int n = nums.Length;

		// Step 1: find the break point
		int i = n - 2;
		while (i >= 0 && nums[i] >= nums[i + 1]) i--;

		if (i >= 0)
		{
			// Step 2: find the smallest bigger number on the right, and swap
			int j = n - 1;
			while (nums[j] <= nums[i]) j--;
			(nums[i], nums[j]) = (nums[j], nums[i]);
		}

		// Step 3: reverse the right part (if i = -1, this reverses the whole array)
		Array.Reverse(nums, i + 1, n - i - 1);
	}
}


class Program
{
	static void Main()
	{
		int[] nums = { 1, 2, 3 };

		new Solution().NextPermutation(nums);
		Console.WriteLine(string.Join(" ", nums));   // o/p: 1 3 2
	}
}
