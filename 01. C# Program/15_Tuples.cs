// ● Tuple: A tuple packs a few values together into one small group, without making a new class.
//          e.g., a student's name and marks: ("Alice", 90)
//          The values can be of different types. Write the types inside ( ), and the values inside ( ).
//
// ● Problem it solves: A method can return only ONE value. To return 2 values, we had to use 'out' parameters
//   (see 12_Methods.cs) or make a whole new class just to hold them. A tuple does it in one line.
//
// ● C++ vs C#:
//   C++ pair<int, int>             ->  C# (int, int)
//   C++ tuple<int, string, bool>   ->  C# (int, string, bool)


// 1. Creating and reading a tuple: The values are named Item1, Item2, Item3, ... by default.
(string, int) student = ("Alice", 90);

Console.WriteLine(student);         // o/p: (Alice, 90)
Console.WriteLine(student.Item1);   // o/p: Alice
Console.WriteLine(student.Item2);   // o/p: 90


// 2. Named tuple: Give each value a name, so the code reads better than Item1, Item2.
(string Name, int Marks) topper = ("Bob", 95);
Console.WriteLine(topper.Name + " got " + topper.Marks);   // o/p: "Bob got 95"

var point = (X: 3, Y: 4);                                  // names can also be written next to the values
Console.WriteLine(point.X + point.Y);                      // o/p: 7


// 3. Returning multiple values from a method
//    With 'out', it would be: void MinMax(int[] arr, out int min, out int max)
//    With a tuple, the method simply returns both values together.
(int Min, int Max) MinMax(int[] arr)
{
	int min = arr[0], max = arr[0];

	foreach (int x in arr)
	{
		if (x < min) min = x;
		if (x > max) max = x;
	}

	return (min, max);
}

var res = MinMax(new int[] { 4, 1, 7, 3 });
Console.WriteLine("Min: " + res.Min + ", Max: " + res.Max);   // o/p: "Min: 1, Max: 7"


// 4. Deconstruction: Split a tuple into separate variables in one line.
var (low, high) = MinMax(new int[] { 4, 1, 7, 3 });
Console.WriteLine(low + " " + high);   // o/p: "1 7"

//    Use '_' (discard) for a value you don't need.
var (_, biggest) = MinMax(new int[] { 4, 1, 7, 3 });
Console.WriteLine(biggest);            // o/p: 7


// 5. Swap 2 variables in one line (no temp variable needed)
int a = 2, b = 3;
(a, b) = (b, a);
Console.WriteLine(a + " " + b);   // o/p: "3 2"


// 6. Comparing: == checks the values one by one (Item1 with Item1, Item2 with Item2, ...).
var p1 = (1, 2);
var p2 = (1, 2);
Console.WriteLine(p1 == p2);   // o/p: True


// 7. Tuple is a value type: Copying a tuple copies its values (see 13_ValueTypesAndReferenceTypes.cs).
var p3 = p1;
p3.Item1 = 100;
Console.WriteLine(p1);   // o/p: (1, 2)     p1 did not change, because p3 is a separate copy
Console.WriteLine(p3);   // o/p: (100, 2)


// 8. Tuples in a List: Very useful in DSA, e.g., (row, col) of a cell in a grid, or (value, index) pairs.
var students = new List<(string Name, int Marks)> { ("Alice", 90), ("Bob", 75), ("Charlie", 85) };

foreach (var (name, marks) in students)
	Console.WriteLine(name + ": " + marks);   // o/p: "Alice: 90"  "Bob: 75"  "Charlie: 85"

//    Sort(): Sorts by Item1 first. If Item1 is the same, then by Item2. (Same as sorting a vector<pair> in C++.)
var pairs = new List<(int, int)> { (3, 1), (1, 5), (3, 0) };
pairs.Sort();
Console.WriteLine(string.Join(", ", pairs));   // o/p: (1, 5), (3, 0), (3, 1)


// ● Old way: The 'Tuple' class, e.g., Tuple.Create("Alice", 90). It is a reference type, its values can't be changed,
//   and the names are always Item1, Item2. Don't use it in new code; use the ( ) tuples shown above.
//
// ● When to use a tuple: For a small group of 2-3 values used in one place, e.g., returning 2 values from a method.
//   If the data is used in many places or has many fields, make a class (or record) instead. Its names are clearer.
