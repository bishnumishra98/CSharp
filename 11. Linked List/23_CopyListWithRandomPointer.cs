// Leetcode: 138. Copy List with Random Pointer   --->   A linked list of length n is given such that each node contains
// an additional random pointer, which could point to any node in the list, or null.
// Construct a deep copy of the list. The deep copy should consist of exactly n brand new nodes, where each new node has
// its value set to the value of its corresponding original node. Both the next and random pointer of the new nodes
// should point to new nodes in the copied list. None of the pointers in the new list should point to nodes in the
// original list. Return the head of the copied linked list.
// The list is shown as pairs [val, random_index], where random_index is the index of the node that random points to
// (or null).

// Example 1:
// Input: head = [[7,null],[13,0],[11,4],[10,2],[1,0]]
// Output: [[7,null],[13,0],[11,4],[10,2],[1,0]]   (same shape, but every node is a NEW node)

// Example 2:
// Input: head = [[1,1],[2,1]]
// Output: [[1,1],[2,1]]

// Why is it tricky ? Copying 'next' is easy: walk and copy. But 'random' may point to a node FURTHER ahead, whose copy
// does not exist yet. So we need a way to find "the copy of node X" for any X.


using System;
using System.Collections.Generic;

public class Node
{
	public int val;
	public Node next;
	public Node random;
	public Node(int val) { this.val = val; }
}

public class Solution
{
	// Approach 1: Dictionary from each old node to its copy.
	// 1. First pass: create a copy of every node, and store copyOf[old] = copy.
	// 2. Second pass: link the copies: copy.next = copyOf[old.next], copy.random = copyOf[old.random].
	// T.C: O(2n) = O(n)
	// S.C: O(n);   for the dictionary
	public Node CopyRandomList_Dictionary(Node head)
	{
		Dictionary<Node, Node> copyOf = new Dictionary<Node, Node>();
		for (Node t = head; t != null; t = t.next) copyOf[t] = new Node(t.val);

		for (Node t = head; t != null; t = t.next)
		{
			copyOf[t].next = t.next == null ? null : copyOf[t.next];
			copyOf[t].random = t.random == null ? null : copyOf[t.random];
		}

		return head == null ? null : copyOf[head];
	}

// ------------------------------------------------------------------------------

	// Approach 2 (optimal): Put each copy right after its original, so "the copy of X" is simply X.next. No dictionary.
	// 1. Weave:    A -> B -> C   becomes   A -> A' -> B -> B' -> C -> C'
	// 2. Random:   A'.random = A.random.next   (the node right after A.random is its copy)
	// 3. Unweave:  pull the copies out into their own list, and put the original list back as it was.
	// T.C: O(3n) = O(n)
	// S.C: O(1);   ignoring the new nodes (they are the answer)
	public Node CopyRandomList(Node head)
	{
		// Step 1: insert a copy after every node
		for (Node t = head; t != null; t = t.next.next)
		{
			Node copy = new Node(t.val);
			copy.next = t.next;
			t.next = copy;
		}

		// Step 2: set the random pointers of the copies
		for (Node t = head; t != null; t = t.next.next)
		{
			if (t.random != null) t.next.random = t.random.next;
		}

		// Step 3: separate the two lists
		Node dummy = new Node(0);
		Node tail = dummy;
		for (Node t = head; t != null; t = t.next)
		{
			Node copy = t.next;
			tail.next = copy;
			tail = copy;
			t.next = copy.next;   // restore the original list
		}

		return dummy.next;
	}
}


class Program
{
	// values[i] = value of node i,  randoms[i] = index of the node it points to (-1 = null)
	static Node Build(int[] values, int[] randoms)
	{
		Node[] nodes = new Node[values.Length];
		for (int i = 0; i < values.Length; i++) nodes[i] = new Node(values[i]);
		for (int i = 0; i < values.Length; i++)
		{
			if (i + 1 < values.Length) nodes[i].next = nodes[i + 1];
			if (randoms[i] != -1) nodes[i].random = nodes[randoms[i]];
		}
		return nodes.Length == 0 ? null : nodes[0];
	}

	// Prints the list as [val,random_index] pairs.
	static string Print(Node head)
	{
		Dictionary<Node, int> index = new Dictionary<Node, int>();
		int i = 0;
		for (Node t = head; t != null; t = t.next) index[t] = i++;

		List<string> parts = new List<string>();
		for (Node t = head; t != null; t = t.next)
		{
			parts.Add($"[{t.val},{(t.random == null ? "null" : index[t.random].ToString())}]");
		}
		return string.Join(" ", parts);
	}

	static void Main()
	{
		int[] values = { 7, 13, 11, 10, 1 };
		int[] randoms = { -1, 0, 4, 2, 0 };

		Console.WriteLine(Print(new Solution().CopyRandomList_Dictionary(Build(values, randoms))));
		// o/p: [7,null] [13,0] [11,4] [10,2] [1,0]
		Console.WriteLine(Print(new Solution().CopyRandomList(Build(values, randoms))));
		// o/p: [7,null] [13,0] [11,4] [10,2] [1,0]
	}
}
