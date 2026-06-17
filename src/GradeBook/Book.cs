namespace GradeBook
{
    // ABSTRACT CLASSES
    // An abstract class sits between a regular class and an interface:
    // - Like an interface: it CAN declare abstract members that subclasses MUST implement.
    // - Like a class: it CAN have concrete implemented members and constructors.
    // - Unlike an interface: it cannot be instantiated directly — you must subclass it.
    //
    // Book is abstract because we want to share common behavior (constructor, Name)
    // while forcing subclasses to decide HOW grades are stored and statistics are computed.
    public abstract class Book : NamedObject
    {
        // CALLING BASE CONSTRUCTORS
        // When a subclass is constructed, it must chain up to the parent constructor using ': base(...)'.
        // Here, Book doesn't add new constructor logic — it just passes 'name' up to NamedObject.
        // This ensures NamedObject's constructor runs and sets the Name property.
        protected Book(string name) : base(name)
        {
        }

        // ABSTRACT METHODS
        // 'abstract' means: "I declare this method exists, but I have no body therefore subclasses must implement it."
        // Any non-abstract class inheriting Book MUST override AddGrade and GetStatistics.
        public abstract void AddGrade(double grade);
        public abstract Statistics GetStatistics();
    }
}
