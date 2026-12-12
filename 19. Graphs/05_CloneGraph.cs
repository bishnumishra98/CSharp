// Leetcode: 133. Clone Graph   --->   Given a reference of a node in a connected undirected graph, return a deep copy
// (clone) of the graph.
// Each node in the graph contains a value (int) and a list (List[Node]) of its neighbors.
// The node values are 1, 2, ..., n (node i has value i). The given node is always the node with value 1.

// Example 1:
// Input: adjList = [[2,4],[1,3],[2,4],[1,3]]   (adjList[i] = neighbours of node i + 1)
//     1 --- 2
//     |     |
//     4 --- 3
// Output: [[2,4],[1,3],[2,4],[1,3]]   (same shape, but every node is a NEW node)

// Example 2:
// Input: adjList = [[]]
// Output: [[]]   (one node, no neighbours)

// Example 3:
// Input: adjList = []
// Output: []   (no nodes)

// Why is it tricky ? The graph has CYCLES (1 -> 2 -> 3 -> 4 -> 1). Copying blindly would loop forever and make many
// copies of the same node. So remember which nodes are already copied: Dictionary<old node, its copy>. It works as the
// visited array too.
// (Same idea as '11. Linked List/23_CopyListWithRandomPointer.cs', but for a graph.)


using System;
using System.Collections.Generic;
using System.Linq;

public class Node
{
	public int val;
	public IList<Node> neighbors;
	public Node(int val) { this.val = val; neighbors = new List<Node>(); }
}

public class Solution
{
	// Approach 1 (DFS, see '04_DFSTraversalOfGraph.cs'):
	// Clone(node):
	// 1. If node is already copied, return its copy (this stops the cycles).
	// 2. Else make the copy and store it in the dictionary FIRST (before visiting the neighbours, because a neighbour
	//    may lead back to this node).
	// 3. Clone every neighbour, and add the copies to copy.neighbors.
	// T.C: O(n + m);   every node is copied once, every edge is walked once
	// S.C: O(n);   dictionary + recursion stack
	public Node CloneGraph(Node node)
	{
		if (node == null) return null;
		return Clone(node, new Dictionary<Node, Node>());
	}

	private Node Clone(Node node, Dictionary<Node, Node> copyOf)
	{
		if (copyOf.ContainsKey(node)) return copyOf[node];

		Node copy = new Node(node.val);
		copyOf[node] = copy;

		foreach (Node next in node.neighbors) copy.neighbors.Add(Clone(next, copyOf));
		return copy;
	}

// ------------------------------------------------------------------------------

	// Approach 2 (BFS, see '03_BFSTraversalOfGraph.cs'): Same dictionary, but walk the graph with a queue.
	// A node is copied (and put in the queue) the first time it is seen. When a node comes out of the queue, link its
	// copy to the copies of its neighbours.
	// T.C: O(n + m)
	// S.C: O(n);   dictionary + queue
	public Node CloneGraph_BFS(Node node)
	{
		if (node == null) return null;

		Dictionary<Node, Node> copyOf = new Dictionary<Node, Node>();
		copyOf[node] = new Node(node.val);

		Queue<Node> q = new Queue<Node>();
		q.Enqueue(node);

		while (q.Count > 0)
		{
			Node curr = q.Dequeue();
			foreach (Node next in curr.neighbors)
			{
				if (!copyOf.ContainsKey(next))   // first time seen: copy it, visit it later
				{
					copyOf[next] = new Node(next.val);
					q.Enqueue(next);
				}
				copyOf[curr].neighbors.Add(copyOf[next]);
			}
		}

		return copyOf[node];
	}
}


class Program
{
	// adjList[i] = neighbours of node i + 1. Returns node 1.
	static Node Build(int[][] adjList)
	{
		Node[] nodes = new Node[adjList.Length];
		for (int i = 0; i < adjList.Length; i++) nodes[i] = new Node(i + 1);
		for (int i = 0; i < adjList.Length; i++)
		{
			foreach (int v in adjList[i]) nodes[i].neighbors.Add(nodes[v - 1]);
		}
		return adjList.Length == 0 ? null : nodes[0];
	}

	// Walks the graph from 'start' and prints it as an adjacency list, sorted by node value.
	static string Print(Node start)
	{
		Dictionary<int, Node> seen = new Dictionary<int, Node>();
		Queue<Node> q = new Queue<Node>();
		if (start != null) { seen[start.val] = start; q.Enqueue(start); }

		while (q.Count > 0)
		{
			foreach (Node next in q.Dequeue().neighbors)
			{
				if (seen.TryAdd(next.val, next)) q.Enqueue(next);
			}
		}

		var lists = seen.Values.OrderBy(n => n.val).Select(n => "[" + string.Join(",", n.neighbors.Select(x => x.val)) + "]");
		return "[" + string.Join(",", lists) + "]";
	}

	static void Main()
	{
		int[][] adjList = { new[] { 2, 4 }, new[] { 1, 3 }, new[] { 2, 4 }, new[] { 1, 3 } };

		Console.WriteLine(Print(new Solution().CloneGraph(Build(adjList))));       // o/p: [[2,4],[1,3],[2,4],[1,3]]
		Console.WriteLine(Print(new Solution().CloneGraph_BFS(Build(adjList))));   // o/p: [[2,4],[1,3],[2,4],[1,3]]
	}
}
