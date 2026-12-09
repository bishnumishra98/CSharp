// ● In C#, data types are categorized into two main types: Value Types and Reference Types.

// ● Value Types: These types store the actual data directly in memory. When a value type is assigned to a new variable,
//                a copy of the value is created. Changes made to one variable do not affect the other.
//                - Examples of value types include int, float, double, char, bool, struct, enum (see 14_Enums.cs), etc.

// ● Reference Types: These types store a reference (or address) to the actual data in memory. When a reference type is assigned
//                    to a new variable, both variables point to the same data in memory. Changes made to one variable affect the other.
//					  - Examples of reference types include string, class, array, delegate, etc.

// ● Where are they kept in memory? (simple picture)
//   - Stack: A small, fast memory area. Local value-type variables (like 'int a = 10;' inside a method) live here.
//   - Heap:  A big memory area for objects. The data of a reference type lives here, and the variable keeps only its address.
//   Note: A value type that is part of an array or an object lives on the heap, together with that array or object.
//         The Garbage Collector cleans unused data from the heap for us.

// ● Quick comparison:
//                         Value Type                        Reference Type
//   ----------------------------------------------------------------------------------------------------
//   Variable stores       the actual data                   the address of the data
//   On copy (b = a)       the data is copied                the address is copied (both share 1 data)
//   Can be null?          No (unless nullable, e.g., int?)  Yes
//   Default value         0 / false / '\0'                  null
//   == compares           the values                        the addresses (string is special: compares text)


// 1. Value type copy: b gets its OWN copy of the value.
int a = 10;
int b = a;
b = 20;
Console.WriteLine("a = " + a + ", b = " + b);   // o/p: "a = 10, b = 20"     (a did not change)


// 2. Reference type copy: arr2 gets the SAME address, so both names point to one array.
int[] arr1 = { 1, 2, 3 };
int[] arr2 = arr1;
arr2[0] = 100;
Console.WriteLine(arr1[0]);   // o/p: 100     (arr1 changed too, because it is the same array)

//    To get a separate array, make a copy with Clone().
int[] arr3 = (int[])arr1.Clone();
arr3[0] = 5;
Console.WriteLine(arr1[0] + " " + arr3[0]);   // o/p: "100 5"


// 3. Passing to a method: A value type sends a copy. A reference type sends the address, so the method can change the data.
void ChangeNumber(int x)
{
	x = 99;   // changes only the method's copy
}

void ChangeArray(int[] nums)
{
	nums[0] = 99;   // changes the caller's array
}

int n = 1;
int[] nums = { 1, 2, 3 };
ChangeNumber(n);
ChangeArray(nums);
Console.WriteLine(n + " " + nums[0]);   // o/p: "1 99"
//    To let a method change a value type, pass it with 'ref' (see 12_Methods.cs).


// 4. == : Compares values for value types, but addresses for reference types.
int[] first = { 1, 2 };
int[] second = { 1, 2 };
Console.WriteLine(first == second);   // o/p: False     (same items, but 2 different arrays)


// 5. string is special: It is a reference type, but it acts like a value type.
//    I.  == compares the text, not the address.
//    II. It is immutable (can't be changed). So 's2 = "World"' makes a NEW string for s2; s1 is not touched.
string s1 = "Hello";
string s2 = s1;
s2 = "World";
Console.WriteLine(s1 + " " + s2);         // o/p: "Hello World"
Console.WriteLine("Hi" == "H" + "i");     // o/p: True


// ------------------------------------------------------------------------------

// ● object: The parent of every type in C#. So an 'object' variable can hold anything: int, string, array, etc.
//
// ● Boxing: Putting a value type into an 'object'. C# makes a new "box" on the heap and COPIES the value into it.
//           It happens automatically.
//
// ● Unboxing: Taking the value back out of the box. You must cast it, and the type must match exactly.
//
// ● Why care? Boxing is slow: every box is a new object on the heap (extra memory + a copy + more work for the
//   Garbage Collector). Doing it in a big loop makes the program slower.


// 6. Boxing and unboxing
int num = 10;
object boxed = num;         // boxing: the value 10 is copied into a box
int unboxed = (int)boxed;   // unboxing: the value is copied back out
Console.WriteLine(unboxed);   // o/p: 10

//    The box is a separate copy, so changing num does not change the box.
num = 50;
Console.WriteLine(boxed);     // o/p: 10

//    The cast must be the exact type that was boxed.
// long big = (long)boxed;          // Crash: InvalidCastException (the box holds an int, not a long)
long big = (long)(int)boxed;        // unbox as int first, then convert int to long
Console.WriteLine(big);       // o/p: 10


// 7. Problem: Old ArrayList stores everything as 'object', so every int put in it gets boxed.
var oldList = new System.Collections.ArrayList();
oldList.Add(1);                 // boxing
oldList.Add(2);                 // boxing
int sum = 0;
foreach (int x in oldList)      // unboxing: each item is cast from object back to int
	sum += x;
Console.WriteLine(sum);       // o/p: 3

//    Solution: List<int> (generic) stores ints directly. No boxing, no casting.
//    That's why we always use List<T> instead of ArrayList.
List<int> newList = new List<int> { 1, 2 };
Console.WriteLine(newList[0] + newList[1]);   // o/p: 3
