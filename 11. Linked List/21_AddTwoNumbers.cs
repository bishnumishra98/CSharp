// Leetcode: 2. Add Two Numbers   --->   You are given two non-empty linked lists representing two non-negative
// integers. The digits are stored in REVERSE order, and each of their nodes contains a single digit. Add the two numbers
// and return the sum as a linked list.
// You may assume the two numbers do not contain any leading zero, except the number 0 itself.

// Example 1:
// Input: l1 = [2,4,3], l2 = [5,6,4]
// Output: [7,0,8]
// Explanation: 342 + 465 = 807

// Example 2:
// Input: l1 = [0], l2 = [0]
// Output: [0]

// Example 3:
// Input: l1 = [9,9,9,9,9,9,9], l2 = [9,9,9,9]
// Output: [8,9,9,9,0,0,0,1]   (9999999 + 9999 = 10009998)

// Why is reverse order helpful ? We add numbers on paper from the LAST digit (the ones place). Here the list already
// starts with the last digit, so we can add while walking forward.
// (Next: '22_AddTwoNumbersII.cs' stores the digits in normal order, which is harder.)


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
	// Algorithm: Add digit by digit, like on paper.
	// 1. sum = digit1 + digit2 + carry. Write (sum % 10) in a new node, carry = sum / 10.
	// 2. Keep going while EITHER list has digits, OR a carry is left (e.g., 5 + 5 = 10 needs one extra node for the 1).
	//    When one list ends early, use 0 for its digit.
	// 3. A dummy node in front makes adding the first node the same as adding any other node.
	// e.g., 342 + 465:  2 + 5 = 7 -> [7].   4 + 6 = 10 -> 0, carry 1 -> [7, 0].   3 + 4 + 1 = 8 -> [7, 0, 8]
	// T.C: O(max(n1, n2))
	// S.C: O(1);   ignoring the answer list
	public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
	{
		ListNode dummy = new ListNode();
		ListNode tail = dummy;
		int carry = 0;

		while (l1 != null || l2 != null || carry > 0)
		{
			int sum = carry;
			if (l1 != null) { sum += l1.val; l1 = l1.next; }
			if (l2 != null) { sum += l2.val; l2 = l2.next; }

			tail.next = new ListNode(sum % 10);
			tail = tail.next;
			carry = sum / 10;
		}

		return dummy.next;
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
		Console.WriteLine(Print(new Solution().AddTwoNumbers(Build(2, 4, 3), Build(5, 6, 4))));   // o/p: 7 -> 0 -> 8
	}
}
