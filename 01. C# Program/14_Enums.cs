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

enum PlainPermission { None = 0, Read = 1, Write = 2, Execute = 4 }           // same, but without [Flags]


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


		// 7. [Flags] enum
		//
		// ● Problem: A normal enum variable holds only ONE name. e.g., today is Monday OR Tuesday, never both.
		//   But some things need MANY names at the same time. e.g., a user can have Read AND Write permission.
		//
		// ● Idea: Give each name its own bit, so many names can be "switched on" together in one number.
		//   A "flag" means an on/off switch. Each bit is one flag: 1 = on, 0 = off.
		//   That's why every value must be a power of 2 (1, 2, 4, 8, 16, ...): each one has exactly one bit on.
		//      Read    = 1 = 001
		//      Write   = 2 = 010
		//      Execute = 4 = 100
		//      Read | Write = 011 = 3   (both bits on)
		//   Note: If we used 1, 2, 3, then 3 (011) would mean both "Read | Write" and the 3rd name. Mixed up.
		//
		// ● What is [Flags]? Something written in [ ] above a type is called an "attribute". It is a label that gives
		//   extra information about the code. [Flags] tells C#: "values of this enum can be combined".
		//
		// ● What does [Flags] change? Only how the value is PRINTED (ToString).
		//   - With [Flags]:    Read | Write prints "Read, Write"
		//   - Without [Flags]: Read | Write prints "3", because no single name equals 3
		//   It does NOT give the names powers of 2. We must write 1, 2, 4, 8 ourselves.
		//
		// ● Working with flags (see bitwise operators in 05_Operators.cs):
		//   - Add a flag:    value | flag
		//   - Check a flag:  value.HasFlag(flag)
		//   - Remove a flag: value & ~flag
		//
		// ● Real example in .NET: FileAccess.ReadWrite, which is FileAccess.Read | FileAccess.Write.
		Permission myAccess = Permission.Read | Permission.Write;
		Console.WriteLine(myAccess);                                 // o/p: Read, Write
		Console.WriteLine(myAccess.HasFlag(Permission.Write));       // o/p: True
		Console.WriteLine(myAccess.HasFlag(Permission.Execute));     // o/p: False

		myAccess = myAccess & ~Permission.Write;                     // remove Write:  011 & 101 = 001
		Console.WriteLine(myAccess);                                 // o/p: Read

		//    Same values, but WITHOUT [Flags]: the combination still works, it only prints as a number.
		PlainPermission plain = PlainPermission.Read | PlainPermission.Write;
		Console.WriteLine(plain);                                    // o/p: 3
		Console.WriteLine(plain.HasFlag(PlainPermission.Write));     // o/p: True
	}
}
