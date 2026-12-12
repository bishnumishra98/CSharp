// Leetcode: 417. Pacific Atlantic Water Flow   --->   An m x n island. heights[r][c] = height of the land at (r, c).
// The PACIFIC ocean touches the island's LEFT and TOP edges. The ATLANTIC ocean touches its RIGHT and BOTTOM edges.
// Rain water flows from a cell to a neighbouring cell (4 directions) if the neighbour's height is LESS THAN OR EQUAL to
// the current cell's height. Water can flow from any cell next to an ocean into that ocean.
// Return the list of cells from which rain water can flow to BOTH oceans.

// Example 1:
// Input: heights = [[1,2,2,3,5],
//                   [3,2,3,4,4],
//                   [2,4,5,3,1],
//                   [6,7,1,4,5],
//                   [5,1,1,2,4]]
// Output: [[0,4],[1,3],[1,4],[2,2],[3,0],[3,1],[4,0]]
// Explanation: e.g., from (2,2) (height 5): to the Pacific: 5 -> 4 -> 2 (left edge). To the Atlantic: 5 -> 3 -> 1 (right
// edge).

// Example 2:
// Input: heights = [[1]]
// Output: [[0,0]]   (a single cell touches all 4 edges)

// First understand '13_NumberOfEnclaves.cs': start a BFS from the BORDER cells, instead of from every cell.


using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
	private static readonly int[] dr = { -1, 0, 1, 0 }, dc = { 0, 1, 0, -1 };

	// Brute force idea: From EVERY cell, run a BFS/DFS downhill and check if it reaches both oceans.
	// Problem: n * m searches of O(n * m) each = O((n * m)^2). Far too slow for a 200 x 200 grid, so it is not coded here.

	// Algorithm (reverse the flow, multi-source BFS from each ocean):
	// Instead of asking "where can water from this cell go?", ask "which cells can send water INTO this ocean?".
	// ● Walk UPHILL from the ocean: from a cell, move to a neighbour whose height is >= the current height (water could
	//   flow from that neighbour down to here).
	// 1. Pacific BFS: start from every cell of the TOP row and LEFT column. Mark every cell reached in 'pacific'.
	// 2. Atlantic BFS: start from every cell of the BOTTOM row and RIGHT column. Mark the cells reached in 'atlantic'.
	// 3. The answer = the cells marked in BOTH.
	// T.C: O(n * m);   each BFS visits every cell at most once
	// S.C: O(n * m);   2 visited arrays + queue
	public IList<IList<int>> PacificAtlantic(int[][] heights)
	{
		int n = heights.Length, m = heights[0].Length;
		Queue<(int r, int c)> pacificStart = new Queue<(int r, int c)>();
		Queue<(int r, int c)> atlanticStart = new Queue<(int r, int c)>();

		for (int r = 0; r < n; r++)
		{
			pacificStart.Enqueue((r, 0));        // left column
			atlanticStart.Enqueue((r, m - 1));   // right column
		}
		for (int c = 0; c < m; c++)
		{
			pacificStart.Enqueue((0, c));        // top row
			atlanticStart.Enqueue((n - 1, c));   // bottom row
		}

		bool[,] pacific = Bfs(heights, pacificStart);
		bool[,] atlantic = Bfs(heights, atlanticStart);

		IList<IList<int>> result = new List<IList<int>>();
		for (int r = 0; r < n; r++)
		{
			for (int c = 0; c < m; c++)
			{
				if (pacific[r, c] && atlantic[r, c]) result.Add(new List<int> { r, c });
			}
		}
		return result;
	}

	// Marks every cell that can be reached UPHILL from the starting cells.
	private bool[,] Bfs(int[][] heights, Queue<(int r, int c)> q)
	{
		int n = heights.Length, m = heights[0].Length;
		bool[,] visited = new bool[n, m];
		foreach (var (r, c) in q) visited[r, c] = true;   // a corner cell may be added twice: harmless

		while (q.Count > 0)
		{
			var (r, c) = q.Dequeue();
			for (int k = 0; k < 4; k++)
			{
				int nr = r + dr[k], nc = c + dc[k];
				if (nr < 0 || nr >= n || nc < 0 || nc >= m || visited[nr, nc]) continue;
				if (heights[nr][nc] < heights[r][c]) continue;   // water can't flow uphill from there to here
				visited[nr, nc] = true;
				q.Enqueue((nr, nc));
			}
		}
		return visited;
	}
}


class Program
{
	static void Main()
	{
		int[][] heights =
		{
			new[] { 1, 2, 2, 3, 5 },
			new[] { 3, 2, 3, 4, 4 },
			new[] { 2, 4, 5, 3, 1 },
			new[] { 6, 7, 1, 4, 5 },
			new[] { 5, 1, 1, 2, 4 }
		};

		var cells = new Solution().PacificAtlantic(heights).Select(cell => $"[{cell[0]},{cell[1]}]");
		Console.WriteLine(string.Join(" ", cells));   // o/p: [0,4] [1,3] [1,4] [2,2] [3,0] [3,1] [4,0]
	}
}
