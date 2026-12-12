// Leetcode: 143. Reorder List   --->   You are given the head of a singly linked-list. The list can be represented as:
//   L0 -> L1 -> ... -> Ln-1 -> Ln
// Reorder the list to be on the following form:
//   L0 -> Ln -> L1 -> Ln-1 -> L2 -> Ln-2 -> ...
// You may not modify the values in the list's nodes. Only nodes themselves may be changed.

// Example 1:
// Input: head = [1,2,3,4]
// Output: [1,4,2,3]

// Example 2:
// Input: head = [1,2,3,4,5]
// Output: [1,5,2,4,3]

// In simple words: take one node from the FRONT, then one from the BACK, then front, back ... until they meet.


using System;
using System.Collections.Generic;

public class ListNode
{
	public int val;
	public ListNode next;
	public ListNode(int val = 0, ListNode next = null) { this.val = val; this.next = next; }
}

public class Solution
{
	// Brute force: Copy the NODES into a List, so the back can be reached by index. Then relink them with two pointers:
	// i from the front, j from the back:  nodes[i] -> nodes[j] -> nodes[i + 1] -> nodes[j - 1] -> ...
	// T.C: O(n)
	// S.C: O(n);   for the List
	public void ReorderList_List(ListNode head)
	{
		if (head == null) return;

		List<ListNode> nodes = new List<ListNode>();
		for (ListNode t = head; t != null; t = t.next) nodes.Add(t);

		int i = 0, j = nodes.Count - 1;
		while (i < j)
		{
			nodes[i].next = nodes[j];
			i++;
			if (i == j) break;   // even length: the two pointers met
			nodes[j].next = nodes[i];
			j--;
		}
		nodes[i].next = null;   // the last node of the new order
	}

// ------------------------------------------------------------------------------

	// Optimal algorithm: Same 3 steps as '15_PalindromeLinkedList.cs', but the last step MERGES instead of comparing.
	// 1. Find the end of the first half with slow/fast pointers ('06_MiddleOfTheLinkedList.cs'), and cut the list there.
	// 2. Reverse the second half ('05_ReverseLinkedList.cs'). Now its first node is the old LAST node.
	// 3. Merge the two halves, taking one node from each in turn ('12_MergeTwoSortedLists.cs' style, but no comparing).
	// e.g., 1 2 3 4 5:  first half 1 2 3,  second half 4 5 -> reversed 5 4.  Merge: 1 5 2 4 3
	// T.C: O(n)
	// S.C: O(1)
	public void ReorderList(ListNode head)
	{
		if (head == null || head.next == null) return;

		// 1. End of the first half, then cut
		ListNode slow = head, fast = head;
		while (fast.next != null && fast.next.next != null)
		{
			slow = slow.next;
			fast = fast.next.next;
		}
		ListNode second = Reverse(slow.next);
		slow.next = null;

		// 2 + 3. Merge: first -> second -> first.next -> second.next ...
		ListNode first = head;
		while (second != null)   // the second half is never longer than the first
		{
			ListNode firstNext = first.next, secondNext = second.next;
			first.next = second;
			second.next = firstNext;
			first = firstNext;
			second = secondNext;
		}
	}

	private ListNode Reverse(ListNode head)
	{
		ListNode prev = null, curr = head;
		while (curr != null)
		{
			ListNode next = curr.next;
			curr.next = prev;
			prev = curr;
			curr = next;
		}
		return prev;
	}
}


class Program
{
	static ListNode Build(params int[] values)
	{
		ListNode dummy = new ListNode();
		ListNode tail = dummy;
		foreach (int v in values) { tail.next = new ListNode(v); tail = tail.next; }
		return dummy.next;
	}

	static string Print(ListNode head)
	{
		List<int> values = new List<int>();
		for (ListNode t = head; t != null; t = t.next) values.Add(t.val);
		return values.Count == 0 ? "(empty)" : string.Join(" -> ", values);
	}

	static void Main()
	{
		ListNode head1 = Build(1, 2, 3, 4, 5);
		new Solution().ReorderList_List(head1);
		Console.WriteLine(Print(head1));   // o/p: 1 -> 5 -> 2 -> 4 -> 3

		ListNode head2 = Build(1, 2, 3, 4, 5);
		new Solution().ReorderList(head2);
		Console.WriteLine(Print(head2));   // o/p: 1 -> 5 -> 2 -> 4 -> 3
	}
}
