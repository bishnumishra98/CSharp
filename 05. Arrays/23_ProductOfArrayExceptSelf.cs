// Leetcode: 238. Product of Array Except Self   --->   Given an integer array nums, return an array answer such that
// answer[i] is equal to the product of all the elements of nums except nums[i].
// You must write an algorithm that runs in O(n) time and without using the division operation.

// Example 1:
// Input: nums = [1,2,3,4]
// Output: [24,12,8,6]
// Explanation: answer[0] = 2*3*4 = 24,  answer[1] = 1*3*4 = 12,  answer[2] = 1*2*4 = 8,  answer[3] = 1*2*3 = 6

// Example 2:
// Input: nums = [-1,1,0,-3,3]
// Output: [0,0,9,0,0]

// Follow up: Can you solve it in O(1) extra space? (The output array does not count as extra space.)

// Why no division ? The easy trick "total product / nums[i]" breaks when nums[i] is 0 (division by zero), and the
// interviewer wants the prefix / suffix idea below anyway.


using System;

public class Solution
{
	// Brute force: For every i, multiply all the other elements with a second loop.
	// T.C: O(n^2)
	// S.C: O(1);   ignoring the answer array
	public int[] ProductExceptSelf_BruteForce(int[] nums)
	{
		int n = nums.Length;
		int[] answer = new int[n];

		for (int i = 0; i < n; i++)
		{
			int product = 1;
			for (int j = 0; j < n; j++)
			{
				if (j != i) product *= nums[j];
			}
			answer[i] = product;
		}

		return answer;
	}

// ------------------------------------------------------------------------------

	// Better algorithm: Prefix and suffix products.
	// Problem with brute force: For every i, it multiplies almost the same numbers again and again.
	// Solution: "Everything except nums[i]" = (everything on its LEFT) * (everything on its RIGHT).
	// 1. prefix[i] = product of nums[0 .. i - 1]   (prefix[0] = 1, nothing on the left)
	// 2. suffix[i] = product of nums[i + 1 .. n - 1]   (suffix[n - 1] = 1, nothing on the right)
	// 3. answer[i] = prefix[i] * suffix[i]
	// e.g., nums   = [1,  2,  3,  4]
	//       prefix = [1,  1,  2,  6]
	//       suffix = [24, 12, 4,  1]
	//       answer = [24, 12, 8,  6]
	// T.C: O(n)
	// S.C: O(n);   2 extra arrays
	public int[] ProductExceptSelf_Better(int[] nums)
	{
		int n = nums.Length;
		int[] prefix = new int[n], suffix = new int[n], answer = new int[n];

		prefix[0] = 1;
		for (int i = 1; i < n; i++) prefix[i] = prefix[i - 1] * nums[i - 1];

		suffix[n - 1] = 1;
		for (int i = n - 2; i >= 0; i--) suffix[i] = suffix[i + 1] * nums[i + 1];

		for (int i = 0; i < n; i++) answer[i] = prefix[i] * suffix[i];

		return answer;
	}

// ------------------------------------------------------------------------------

	// Optimal algorithm (follow up): Same idea, but without the 2 extra arrays.
	// 1. Fill 'answer' with the prefix products (left to right).
	// 2. Walk right to left, keeping the suffix product in ONE variable, and multiply it into answer[i].
	// T.C: O(n)
	// S.C: O(1);   only the 'suffix' variable (the answer array does not count)
	public int[] ProductExceptSelf(int[] nums)
	{
		int n = nums.Length;
		int[] answer = new int[n];

		answer[0] = 1;
		for (int i = 1; i < n; i++) answer[i] = answer[i - 1] * nums[i - 1];   // answer[i] = product on the left

		int suffix = 1;   // product on the right of i
		for (int i = n - 1; i >= 0; i--)
		{
			answer[i] *= suffix;
			suffix *= nums[i];
		}

		return answer;
	}
}


class Program
{
	static void Main()
	{
		int[] nums = { 1, 2, 3, 4 };

		Console.WriteLine(string.Join(" ", new Solution().ProductExceptSelf_BruteForce(nums)));   // o/p: 24 12 8 6
		Console.WriteLine(string.Join(" ", new Solution().ProductExceptSelf_Better(nums)));       // o/p: 24 12 8 6
		Console.WriteLine(string.Join(" ", new Solution().ProductExceptSelf(nums)));              // o/p: 24 12 8 6
	}
}
