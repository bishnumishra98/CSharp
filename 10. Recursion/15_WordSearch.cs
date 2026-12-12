// Leetcode: 79. Word Search   --->   Given an m x n grid of characters board and a string word, return true if word
// exists in the grid.
// The word can be constructed from letters of sequentially adjacent cells, where adjacent cells are horizontally or
// vertically neighboring. The same letter cell may not be used more than once.

// Example 1:
// Input: board = [["A","B","C","E"],
//                 ["S","F","C","S"],
//                 ["A","D","E","E"]],  word = "ABCCED"
// Output: true   (A -> B -> C (right), C (down), E (down), D (left))

// Example 2:
// Input: board = (same as above), word = "SEE"
// Output: true

// Example 3:
// Input: board = (same as above), word = "ABCB"
// Output: false   (the 'B' at (0, 1) can not be used twice)

// Algorithm: Backtracking (same moves as '14_RatInAMaze.cs').
// 1. Try every cell as the starting cell of the word.
// 2. Search(i, j, k) = "can word[k..] be made starting at cell (i, j)?"
//    ● If k == word.Length, every letter is matched: true.
//    ● If (i, j) is outside the board, or board[i][j] != word[k]: false.
//    ● Else mark the cell as used, try all 4 neighbours for word[k + 1], and unmark it after coming back (backtrack),
//      so OTHER paths can still use it.
// Marking trick: Instead of a separate visited array, put '#' into the cell for a while. '#' never matches a letter of
// the word, so a used cell can't be picked again. Then put the letter back.


using System;

public class Solution
{
	private readonly int[] di = { 1, 0, 0, -1 };
	private readonly int[] dj = { 0, -1, 1, 0 };

	// T.C: O(m * n * 3^L);   L = word.Length. Every cell can start a path, and at each step at most 3 new directions
	//                        (it can't go back to the cell it came from).
	// S.C: O(L);   recursion depth (no visited array, thanks to the '#' trick)
	public bool Exist(char[][] board, string word)
	{
		for (int i = 0; i < board.Length; i++)
		{
			for (int j = 0; j < board[0].Length; j++)
			{
				if (Search(board, word, i, j, 0)) return true;
			}
		}
		return false;
	}

	private bool Search(char[][] board, string word, int i, int j, int k)
	{
		if (k == word.Length) return true;
		if (i < 0 || j < 0 || i >= board.Length || j >= board[0].Length || board[i][j] != word[k]) return false;

		char letter = board[i][j];
		board[i][j] = '#';   // mark as used

		bool found = false;
		for (int d = 0; d < 4 && !found; d++)
		{
			found = Search(board, word, i + di[d], j + dj[d], k + 1);
		}

		board[i][j] = letter;   // backtrack
		return found;
	}
}


class Program
{
	static void Main()
	{
		char[][] board =
		{
			new[] { 'A', 'B', 'C', 'E' },
			new[] { 'S', 'F', 'C', 'S' },
			new[] { 'A', 'D', 'E', 'E' }
		};

		Console.WriteLine(new Solution().Exist(board, "ABCCED"));   // o/p: True
	}
}
