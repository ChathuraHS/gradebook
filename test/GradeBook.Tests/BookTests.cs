using GradeBook;
using Xunit;

namespace GradeBook.Tests;

// UNIT TESTS with xUnit
// xUnit is a popular .NET testing framework. Tests are plain methods decorated with [Fact].
// The test runner discovers and executes all [Fact] methods, reporting pass/fail.
//
// The ARRANGE / ACT / ASSERT pattern is the standard structure for a unit test:
//   Arrange: set up the objects and state needed
//   Act:     call the method under test
//   Assert:  verify the result matches expectations
public class BookTests
{
    // [Fact] ATTRIBUTE
    // Attributes are metadata attached to code elements (classes, methods, properties).
    // [Fact] signals to the xUnit test runner: "run this method as a test."
    // Attributes are always in square brackets and may take constructor arguments.
    [Fact]
    public void BookCalculatesStats()
    {
        // ARRANGE — create a book and add three known grades
        var book = new InMemoryBook("Chathura's GradeBook");
        book.AddGrade(70);
        book.AddGrade(80);
        book.AddGrade(90);

        // ACT — call the method being tested
        var result = book.GetStatistics();

        // ASSERT — verify each computed value
        // Assert.Equal(expected, actual, precision)
        // The third argument is the decimal precision for floating-point comparison
        // (avoids failures from tiny floating-point rounding differences like 80.0000001)
        Assert.Equal(80, result.Average, 1); // (70+80+90)/3 = 80
        Assert.Equal(90, result.High, 1);
        Assert.Equal(70, result.Low, 1);
        Assert.Equal('C', result.Letter);    // 80 average → 'C' (> 70, not > 80)
    }

    [Fact]
    public void AddGradeThrowsOnInvalidInput()
    {
        // Tests that AddGrade correctly rejects out-of-range values
        var book = new InMemoryBook("Test");

        // Assert.Throws<TException> verifies that the action throws the expected exception type.
        // The lambda '() => book.AddGrade(101)' is the code under test.
        Assert.Throws<ArgumentException>(() => book.AddGrade(101));
        Assert.Throws<ArgumentException>(() => book.AddGrade(-1));
    }

    [Fact]
    public void AddGradeAcceptsLetterGrade()
    {
        var book = new InMemoryBook("Test");
        book.AddGrade('A'); // should map to 90

        var stats = book.GetStatistics();
        Assert.Equal(90, stats.Average, 1);
        Assert.Equal('A', stats.Letter);
    }
}
