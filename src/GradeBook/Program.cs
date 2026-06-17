// PROGRAM ENTRY POINT — Top-level statements (C# 9+)
// C# 9 introduced "top-level statements": you can write executable code directly in a file
// without wrapping it in a class or a Main() method. The compiler generates the boilerplate for you.
// Only ONE file in a project may use top-level statements.
//
// In older C#, you'd write:
//   class Program { static void Main(string[] args) { ... } }
// Both are equivalent — the new syntax is just cleaner for small entry points.

using GradeBook;

// Instantiate an InMemoryBook via the concrete type (needed to access GradeAdded event)
var book = new InMemoryBook("Gradebook");

// EVENTS — SUBSCRIBING with '+='
// GradeAdded is an event (multicast delegate). '+=' attaches a listener method.
// Now whenever book.AddGrade() fires GradeAdded, OnGradeAdded() will be called.
// You can attach multiple listeners: book.GradeAdded += AnotherMethod; — all run in order.
// '-=' removes a listener.
book.GradeAdded += OnGradeAdded;

// EnterGrades takes an IBook — we pass InMemoryBook which implements IBook.
// This is POLYMORPHISM: the method doesn't need to know the concrete type.
EnterGrades(book);

var stats = book.GetStatistics();

// STRING INTERPOLATION — $"..." lets you embed expressions directly.
// {stats.Low} is evaluated at runtime and inserted into the string.
// :F1 would format a double to 1 decimal place if needed.
Console.WriteLine($"Lowest Grade:  {stats.Low}");
Console.WriteLine($"Highest Grade: {stats.High}");
Console.WriteLine($"Average Grade: {stats.Average:F1}");
Console.WriteLine($"Letter Grade:  {stats.Letter}");


// LOCAL FUNCTIONS (C# 7+)
// Functions declared inside another function (or at top-level in C# 9). They are only visible
// within the enclosing scope and can access local variables from the outer scope.
//
// Here 'book' is typed as IBook (the interface) — programming to an abstraction.
// This method would work with ANY IBook implementation (InMemoryBook, DiskBook, etc.).
static void EnterGrades(IBook book)
{
    // INFINITE LOOP with 'break'
    // while(true) runs forever. The only exit is an explicit 'break'.
    // This is a common pattern for REPL-style (read–eval–print loop) input loops.
    while (true)
    {
        Console.Write("Enter grade (or 'q' to quit): ");
        var input = Console.ReadLine();

        // Guard clause: exit early on sentinel value
        if (input == "q")
        {
            Console.WriteLine("Quitting...");
            break;
        }

        // TRY / CATCH / FINALLY — structured exception handling
        // try:     run code that might throw
        // catch:   handle a specific exception type; can have multiple catches for different types
        // finally: ALWAYS runs, whether an exception occurred or not (good for cleanup)
        //
        // Exception types are matched top-to-bottom. Always put more specific types before general ones.
        try
        {
            var grade = double.Parse(input); // throws FormatException if input isn't a number
            book.AddGrade(grade);            // throws ArgumentException if grade is out of 0–100 range
        }
        catch (ArgumentException ex)
        {
            // ex.Message gives the human-readable description set when the exception was thrown
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // No cleanup needed here, but finally is shown for completeness.
            // Common uses: closing file handles, database connections, releasing resources.
        }
    }
}

// EVENT HANDLER METHOD
// This method matches the GradeAddedDelegate signature: (object sender, EventArgs args) → void.
// 'sender' is the object that raised the event (the book). 'eventArgs' carries optional extra data.
// 'static' is required here because top-level functions in C# 9 are implicitly static.
static void OnGradeAdded(object sender, EventArgs eventArgs)
{
    Console.WriteLine("  [Event] Grade was added!");
}
