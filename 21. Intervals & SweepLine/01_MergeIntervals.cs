// Leetcode: 56. Merge Intervals   --->   Given an array of intervals where intervals[i] = [start_i, end_i], merge all
// overlapping intervals, and return an array of the non-overlapping intervals that cover all the intervals in the input.

// Example 1:
// Input: intervals = [[1,3],[2,6],[8,10],[15,18]]
// Output: [[1,6],[8,10],[15,18]]
// Explanation: Since intervals [1,3] and [2,6] overlap, merge them into [1,6].

// Example 2:
// Input: intervals = [[1,4],[4,5]]
// Output: [[1,5]]
// Explanation: Intervals [1,4] and [4,5] are considered overlapping (they touch at 4).

// Example 3:
// Input: intervals = [[4,7],[1,4]]
// Output: [[1,7]]   (the input is NOT sorted)

// When do two intervals overlap ?  [a, b] and [c, d] overlap if  a <= d  AND  c <= b.
//   e.g., [1,3] and [2,6]: 1 <= 6 and 2 <= 3 -> overlap.     [1,3] and [8,10]: 8 <= 3 is false -> no overlap.
// After SORTING by start, it gets simpler: the next interval overlaps the last merged one if  next.start <= last.end.
// (Related: '20. Greedy Algorithm/09_InsertInterval.cs' merges ONE new interval into an already sorted list, and
//  '20. Greedy Algorithm/08_NonOverlappingIntervals.cs' REMOVES intervals instead of merging them.)


using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
	// Algorithm: Sort by start, then one pass.
	// 1. Sort the intervals by their start. Now intervals that overlap stand next to each other.
	// 2. Walk the sorted list, comparing each interval with the LAST interval in the answer:
	//    ● overlap (start <= last end):  grow the last one: last end = max(last end, this end).
	//      (max, because the new interval can be fully inside: [1,10] and [2,5] -> [1,10])
	//    ● no overlap:  it starts a new group, add it to the answer.
	// e.g., [1,3] [2,6] [8,10] [15,18]:  [1,3] -> [2,6] overlaps: [1,6] -> [8,10] new -> [15,18] new
	// T.C: O(n log n);   sorting. The pass itself is O(n).
	// S.C: O(n);   the answer (and the sort)
	public int[][] Merge(int[][] intervals)
	{
		Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));

		List<int[]> merged = new List<int[]>();
		foreach (int[] iv in intervals)
		{
			if (merged.Count > 0 && iv[0] <= merged[^1][1])
			{
				merged[^1][1] = Math.Max(merged[^1][1], iv[1]);   // overlap: grow the last interval
			}
			else
			{
				merged.Add(new[] { iv[0], iv[1] });   // a copy, so growing it later doesn't change the input interval
			}
		}

		return merged.ToArray();
	}
}


class Program
{
	static void Main()
	{
		int[][] intervals = { new[] { 1, 3 }, new[] { 2, 6 }, new[] { 8, 10 }, new[] { 15, 18 } };

		var merged = new Solution().Merge(intervals).Select(iv => $"[{iv[0]},{iv[1]}]");
		Console.WriteLine(string.Join(" ", merged));   // o/p: [1,6] [8,10] [15,18]
	}
}
