// Leetcode: 226. Invert Binary Tree   --->   Given the root of a binary tree, invert the tree, and return its root.
// Invert = make its MIRROR image: every node's left and right children swap places.

// Example 1:
// Input: root = [4,2,7,1,3,6,9]
//          4                    4
//        /   \                /   \
//       2     7     --->     7     2
//      / \   / \            / \   / \
//     1   3 6   9          9   6 3   1
// Output: [4,7,2,9,6,3,1]

// Example 2:
// Input: root = [2,1,3]
// Output: [2,3,1]

// Example 3:
// Input: root = []
// Output: []

// (Related: '06_SymmetricTree.cs' checks if a tree is ALREADY its own mirror.)


using System;
using System.Collections.Generic;

public class TreeNode
{
	public int val;
	public TreeNode left;
	public TreeNode right;
	public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
	{
		this.val = val; this.left = left; this.right = right;
	}
}

public class Solution
{
	// Approach 1 (Recursion / DFS): Swap the 2 children of the root, then invert the left subtree and the right subtree.
	// Trust the recursion to invert each subtree.
	// T.C: O(n);   every node is visited once
	// S.C: O(h);   recursion stack. h = log(n) for a balanced tree, h = n for a skewed tree.
	public TreeNode InvertTree(TreeNode root)
	{
		if (root == null) return null;

		(root.left, root.right) = (root.right, root.left);
		InvertTree(root.left);
		InvertTree(root.right);

		return root;
	}

// ------------------------------------------------------------------------------

	// Approach 2 (Level order / BFS): Visit every node with a queue (see '02_BinaryTreeTraversals.cs') and swap its
	// children. The order of visiting doesn't matter, as long as every node gets its swap once.
	// T.C: O(n)
	// S.C: O(w);   w = max width of the tree (the queue holds one level)
	public TreeNode InvertTree_BFS(TreeNode root)
	{
		if (root == null) return null;

		Queue<TreeNode> q = new Queue<TreeNode>();
		q.Enqueue(root);

		while (q.Count > 0)
		{
			TreeNode node = q.Dequeue();
			(node.left, node.right) = (node.right, node.left);

			if (node.left != null) q.Enqueue(node.left);
			if (node.right != null) q.Enqueue(node.right);
		}

		return root;
	}
}


class Program
{
	// Built fresh each time because InvertTree changes the tree.
	static TreeNode MakeTree()
	{
		TreeNode root = new TreeNode(4);
		root.left = new TreeNode(2, new TreeNode(1), new TreeNode(3));
		root.right = new TreeNode(7, new TreeNode(6), new TreeNode(9));
		return root;
	}

	// Level order values, to show the tree in one line.
	static string LevelOrder(TreeNode root)
	{
		List<int> values = new List<int>();
		Queue<TreeNode> q = new Queue<TreeNode>();
		if (root != null) q.Enqueue(root);

		while (q.Count > 0)
		{
			TreeNode node = q.Dequeue();
			values.Add(node.val);
			if (node.left != null) q.Enqueue(node.left);
			if (node.right != null) q.Enqueue(node.right);
		}
		return string.Join(" ", values);
	}

	static void Main()
	{
		Console.WriteLine(LevelOrder(new Solution().InvertTree(MakeTree())));       // o/p: 4 7 2 9 6 3 1
		Console.WriteLine(LevelOrder(new Solution().InvertTree_BFS(MakeTree())));   // o/p: 4 7 2 9 6 3 1
	}
}
