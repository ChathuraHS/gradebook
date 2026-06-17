using System.Reflection;
using GradeBook;
using Xunit;

namespace GradeBook.Tests;

// DELEGATE TYPE DEFINED AT NAMESPACE LEVEL
// This delegate is local to the test project — it's used to demonstrate multicast delegates.
// Signature: takes a string, returns a string.
public delegate string WriteLogDelegate(string logMessage);

public class TypeTests
{
    // INSTANCE FIELD
    // 'count' is an instance variable — each TypeTests instance gets its own copy.
    // Tests in xUnit create a new instance per [Fact], so 'count' starts at 0 for each test.
    int count = 0;

    // MULTICAST DELEGATES
    // A delegate variable can hold references to MULTIPLE methods (it's a list of function pointers).
    // '+=' appends a method to the invocation list.
    // When the delegate is invoked, ALL attached methods run in order.
    // The return value is the result of the LAST method in the list.
    [Fact]
    public void WriteLogDelegateCanPointToMethod()
    {
        WriteLogDelegate log = ReturnMessage;   // first method
        log += ReturnMessage;                   // second (same method, added again — both run)
        log += ReturnMessage;                   // third
        log += IncrementCount;                  // fourth

        // Invoking 'log' runs all 4 attached methods. Each increments 'count'.
        var result = log("Hello");

        // 4 methods were invoked → count == 4
        Assert.Equal(4, count);
    }

    // These two methods match WriteLogDelegate's signature: (string) → string
    string ReturnMessage(string message)
    {
        count++;
        return message; // returns the message unchanged
    }

    string IncrementCount(string message)
    {
        count++;
        return message.ToLower(); // returns lowercase — this is the last method, so it's the delegate's return value
    }


    // VALUE TYPES vs REFERENCE TYPES
    // VALUE TYPES (int, double, bool, char, struct):
    //   - Stored directly on the stack (or inline in objects)
    //   - Passed BY VALUE — the method gets a COPY; changes don't affect the caller's variable
    //
    // REFERENCE TYPES (class, string, array, List):
    //   - The variable holds a REFERENCE (address) to heap-allocated memory
    //   - Passed by value too — but the VALUE is the reference (address), not the object itself
    //   - So you CAN mutate the object through the reference, but you CAN'T replace the reference

    [Fact]
    public void ValueTypesPassByValue()
    {
        var x = GetInt();       // x = 3
        SetInt(ref x);          // passes x by reference — SetInt can modify the caller's 'x'

        Assert.Equal(4, x);     // x is now 4 because ref let SetInt replace it
    }

    private void SetInt(ref int x)
    {
        // 'ref' allows modifying the caller's actual variable, not a local copy
        x = 4;
    }

    private int GetInt()
    {
        return 3;
    }


    // 'ref' PARAMETER — pass by reference explicitly
    // Adding 'ref' to a parameter means the method receives an alias to the caller's variable.
    // Changes to the parameter directly affect the caller's variable.
    // The caller must also write 'ref' at the call site (ref book1) — making it explicit.
    //
    // 'out' is similar but assumes the incoming reference is uninitialized (used for out-parameters).
    [Fact]
    public void CSharpCanPassByRef()
    {
        var book1 = GetBook("Book 1");
        GetBookSetName(ref book1, "New Name"); // 'ref' lets the method replace book1 itself

        Assert.Equal("New Name", book1.Name);
    }

    private void GetBookSetName(ref Book book, string name)
    {
        // Because 'ref' is used, assigning 'book = new Book(name)' replaces the CALLER's variable.
        // Without 'ref', this would only replace the local parameter — the caller's book1 unchanged.
        book = new InMemoryBook(name);
    }


    // PASS BY VALUE (default for reference types)
    // Even though Book is a reference type, without 'ref' the method receives a COPY of the reference.
    // Assigning 'book = new Book(name)' only updates the local copy of the reference — NOT book1.
    // book1 in the caller still points to the original object.
    [Fact]
    public void CSharpIsPassByValue()
    {
        var book1 = GetBook("Book 1");
        GetBookSetName(book1, "New Name"); // no 'ref' — the method can't replace book1

        Assert.Equal("Book 1", book1.Name); // book1 is unchanged
    }

    private void GetBookSetName(Book book, string name)
    {
        book = new InMemoryBook(name); // only replaces the local copy of the reference
    }


    // MUTATING THROUGH A REFERENCE
    // While you can't replace the caller's reference without 'ref',
    // you CAN still mutate the object it points to (since both caller and method share the same object).
    [Fact]
    public void CanChangeBookName()
    {
        var book1 = GetBook("Book 1");
        SetName(book1, "New Name"); // mutates the object book1 points to

        Assert.Equal("New Name", book1.Name); // reflected in the caller because same object
    }

    private void SetName(Book book, string name)
    {
        book.Name = name; // modifies a property on the shared object — caller sees this change
    }


    // STRINGS ARE IMMUTABLE REFERENCE TYPES
    // string is a reference type, but it behaves like a value type because strings are IMMUTABLE:
    // any "modification" (ToUpper, Trim, etc.) creates and returns a NEW string object.
    // The original is never changed. This makes strings safe to share across code.
    [Fact]
    public void StringsBehaveLikeValueTypes()
    {
        string name = "Chathura";
        string name2 = MakeUpperCase(name); // returns a NEW string; 'name' is untouched

        Assert.Equal("Chathura", name);    // original unchanged
        Assert.Equal("CHATHURA", name2);   // new string returned
    }

    private string MakeUpperCase(string parameter)
    {
        return parameter.ToUpper(); // creates a new string; parameter itself is not modified
    }


    // OBJECT IDENTITY vs EQUALITY
    // Assert.Equal   — checks if two values are equal (like ==)
    // Assert.Same    — checks if two variables point to the EXACT SAME object in memory (reference equality)
    // Assert.NotSame — the opposite: verifies they are DIFFERENT objects (even if equal in value)
    [Fact]
    public void GetBookReturnsDifferentObjects()
    {
        var book1 = GetBook("Book 1");
        var book2 = GetBook("Book 2");

        Assert.Equal("Book 1", book1.Name);
        Assert.Equal("Book 2", book2.Name);
        Assert.NotSame(book1, book2); // two separate heap allocations
    }

    [Fact]
    public void TwoVarsCanReferenceSameObject()
    {
        var book1 = GetBook("Book 1");
        var book2 = book1; // both variables now point to the SAME object

        Assert.Same(book1, book2);                          // same reference
        Assert.True(Object.ReferenceEquals(book1, book2)); // equivalent check using BCL method
    }

    // HELPER METHOD — not a test itself, just a factory used by the tests above
    Book GetBook(string name)
    {
        return new InMemoryBook(name);
    }
}
