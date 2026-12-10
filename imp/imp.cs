// ref: Passes by reference. Changes inside the method do affect the outside. 
// Must be initialized before passing.
// out: Passes by reference, but used to return multiple values. Doesn't need to be initialized before passing, but must be assigned inside the method.
// in: Passes by reference but is read-only. Great for performance with large structs

// Static Local Functions: Prevents the inner function from using (capturing) variables from the outer function, improving performance.
static void Main()
{
    int num = 10;

    static void Display()
    {
        Console.WriteLine(num); // ERROR!
    }

    Display();
}

// Casting:
// Upcasting (Implicit): Animal a = new Dog(); (Always safe).
// Downcasting (Explicit): Dog d = (Dog)a; (Risky, throws exception if wrong).
// as operator: Dog d = a as Dog; (Safe. Returns null if the cast fails instead of crashing).
// is operator: if (a is Dog d) (Checks and casts safely in one line).

// Generic Constraints (where T : ...)

// Sometimes you want a generic type, but you need to guarantee the type has certain features.

// where T : class -> T must be a class (reference type).
// where T : struct -> T must be a struct (value type).
// where T : new() -> T must have a parameterless constructor.
// where T : IComparable<T> -> T must implement the IComparable interface 

// Important Rule: If the delegate returns a value (e.g., int), the multiLogger will return only 
// the result of the last method it executed. To get all results, use GetInvocationList().

matrix.GetLength(0); // Number of rows
matrix.GetLength(1); // Number of columns

// Quick Summary Comparison

// Feature	        2D Array ([,])	                    Jagged Array ([][])
// Shape	        Perfect Rectangle	                Ragged / Uneven
// Row lengths	    Must all be the same	            Can be completely different
// Memory	        Single contiguous block	            Multiple separate arrays
// Access Syntax	matrix[row, col]	                jagged[row][col]
// Looping	        matrix.GetLength(0) / GetLength(1)	jagged.Length / jagged[i].Length

// GC Modes
// - Workstation GC – Optimized for desktop applications.
// - Server GC – Optimized for high-throughput server applications.