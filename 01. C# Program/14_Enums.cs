// ● Enum (enumeration): A type that has a fixed set of named values. e.g., days of a week, order status, colors.
//   Each name is a constant number inside. By default, the first name is 0, the next is 1, and so on.
//
// ● Problem it solves: Without an enum, we use plain numbers or strings.
//   - Numbers: int status = 2;   What is 2? Nobody knows without reading other code. (These are called "magic numbers".)
//   - Strings: string status = "Shiped";   A typo compiles fine, and the bug shows up only when the program runs.
//   With an enum: Status status = Status.Shipped;   Easy to read, and a typo is a compile error.
//
// ● Enum is a value type (see 13_ValueTypesAndReferenceTypes.cs). Its default value is the name that equals 0.
//
// ● Naming: Use a singular name (Day, not Days). Declare the enum outside the class, so the whole program can use it.


using System;

enum Day { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }   // 0, 1, 2, 3, 4, 5, 6

enum StatusCode { Ok = 200, NotFound = 404, ServerError = 500 }               // our own numbers

[Flags]
enum Permission { None = 0, Read = 1, Write = 2, Execute = 4 }                // powers of 2 (see section 7)


class Program
{
	static void Main()
	{
		// 1. Creating and printing: Printing an enum gives its name, not its number.
		Day today = Day.Wednesday;
		Console.WriteLine(today);   // o/p: Wednesday


		// 2. Enum <-> int: Use a cast.
		Console.WriteLine((int)Day.Wednesday);         // o/p: 2
		Console.WriteLine((Day)4);                     // o/p: Friday
		Console.WriteLine((int)StatusCode.NotFound);   // o/p: 404

		//    Careful: Casting ANY int works, even one with no name. No error, it just prints the number.
		Console.WriteLine((Day)10);                    // o/p: 10
		Console.WriteLine(Enum.IsDefined((Day)10));    // o/p: False     (use IsDefined to check first)


		// 3. Enum with switch: A very common use.
		string type = today switch
		{
			Day.Saturday or Day.Sunday => "Weekend",
			_ => "Weekday"
		};
		Console.WriteLine(type);   // o/p: Weekday


		// 4. Comparing: Enums compare by their numbers.
		Console.WriteLine(today == Day.Wednesday);   // o/p: True
		Console.WriteLine(Day.Monday < Day.Friday);  // o/p: True     (0 < 4)


		// 5. Loop over all names: Enum.GetValues<T>()
		foreach (Day d in Enum.GetValues<Day>())
			Console.Write(d + " ");   // o/p: Monday Tuesday Wednesday Thursday Friday Saturday Sunday
		Console.WriteLine();


		// 6. String -> Enum: Useful when the value comes from user input or a file.
		//    - Enum.Parse<T>(str): Crashes if the name doesn't exist.
		//    - Enum.TryParse<T>(str, out value): Never crashes. Returns true/false. (Same idea as int.TryParse.)
		Day holiday = Enum.Parse<Day>("Sunday");
		Console.WriteLine(holiday);   // o/p: Sunday

		bool found = Enum.TryParse<Day>("Funday", out Day result);
		Console.WriteLine(found);     // o/p: False

		//    Enum -> String: ToString()
		string name = Day.Friday.ToString();
		Console.WriteLine(name);      // o/p: Friday


		// 7. [Flags] enum: Lets ONE variable hold many names together, e.g., a file can be Read AND Write.
		//    Each name must be a power of 2 (1, 2, 4, 8, ...), so each one uses its own bit:
		//    Read = 001, Write = 010, Execute = 100
		//    - Combine with | (bitwise OR):  Read | Write = 011
		//    - Check with HasFlag()
		//    (See bitwise operators in 05_Operators.cs.)
		Permission myAccess = Permission.Read | Permission.Write;
		Console.WriteLine(myAccess);                                 // o/p: Read, Write
		Console.WriteLine(myAccess.HasFlag(Permission.Write));       // o/p: True
		Console.WriteLine(myAccess.HasFlag(Permission.Execute));     // o/p: False

		myAccess = myAccess & ~Permission.Write;                     // remove Write:  011 & 101 = 001
		Console.WriteLine(myAccess);                                 // o/p: Read
	}
}
