namespace GradeBook
{
    // INTERFACES
    // An interface defines a contract — a set of members (methods, properties, events) that any
    // implementing class MUST provide. The interface itself has no implementation.
    //
    // Why use interfaces?
    // - They allow different classes to be used interchangeably (polymorphism).
    // - e.g., EnterGrades(IBook book) works with InMemoryBook, DiskBook, or any future book type
    //   as long as they implement IBook. The caller doesn't care about the concrete type.
    //
    // Access modifiers on interface members are omitted — they are implicitly public.
    public interface IBook
    {
        // Any IBook must support adding a grade
        void AddGrade(double grade);

        // Any IBook must be able to compute statistics
        Statistics GetStatistics();

        // Any IBook must expose its name (read-only from outside via the interface)
        string Name { get; }

        // EVENTS in interfaces
        // Declaring an event in an interface means every implementor must define and fire it.
        // This lets callers subscribe to the event without knowing the concrete class.
        event GradeAddedDelegate GradeAdded;
    }
}
