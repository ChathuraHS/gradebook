namespace GradeBook
{
    // CONCRETE CLASS — implements both Book (abstract class) and IBook (interface)
    //
    // MULTIPLE INHERITANCE NOTE:
    // C# does NOT support inheriting from multiple classes. However, a class CAN:
    //   1. Inherit from ONE class (Book here)
    //   2. Implement MULTIPLE interfaces
    //
    // InMemoryBook stores grades in RAM (a List<double>). A future DiskBook could store them on disk,
    // both implementing IBook so calling code doesn't need to change.
    //
    // DEFAULT ACCESS MODIFIER:
    // Without 'public', a class is 'internal' — accessible only within the same project/assembly.
    // 'public' makes it accessible to any project that references this one (e.g., GradeBook.Tests).
    public class InMemoryBook : Book, IBook
    {
        // CONSTRUCTOR CHAINING WITH ': base(name)'
        // InMemoryBook's constructor accepts a name, then calls Book's constructor via ': base(name)',
        // which in turn calls NamedObject's constructor. This is constructor chaining up the hierarchy.
        //
        // 'this' keyword: always implicitly available inside instance methods and constructors.
        // It refers to the current instance of the class.
        public InMemoryBook(string name) : base(name)
        {
            // List<T> — a generic, dynamically-sized collection.
            // <double> is the type argument — the list can only hold doubles (type safety).
            // Unlike arrays, Lists grow automatically as you Add() elements.
            grades = new List<double>();
        }

        // METHOD OVERLOADING
        // Two methods can share the same name if their PARAMETER TYPES differ (the signature).
        // The compiler picks the correct overload at compile time based on argument type.
        // Return type alone does NOT distinguish overloads.
        //
        // This overload accepts a letter grade (char) and maps it to a numeric value.
        public void AddGrade(char letter)
        {
            // SWITCH STATEMENT
            // Evaluates 'letter' against each case. The 'break' is mandatory to prevent fall-through —
            // without it, execution would continue into the next case (unlike some other languages).
            switch (letter)
            {
                case 'A':
                    AddGrade(90); // calls the double overload below
                    break;
                case 'B':
                    AddGrade(80);
                    break;
                case 'C':
                    AddGrade(70);
                    break;
                case 'D':
                    AddGrade(60);
                    break;
                case 'F':
                    AddGrade(50);
                    break;
                default:
                    AddGrade(0); // anything unrecognized scores 0
                    break;
            }
        }

        // OVERRIDE
        // 'override' means this method replaces the abstract definition from the base class.
        // The base class declared 'public abstract void AddGrade(double grade)' — this is the implementation.
        public override void AddGrade(double grade)
        {
            // VALIDATION with if/else
            // '&&' is the short-circuit AND operator: if the left side is false, the right side is
            // not evaluated at all (saving work and avoiding potential errors).
            // '&' (single ampersand) evaluates BOTH sides regardless — avoid it for boolean logic.
            if (grade <= 100 && grade >= 0)
            {
                grades.Add(grade);

                // EVENTS — null check before firing
                // 'GradeAdded' is an event (multicast delegate). Before invoking it, we check for null
                // because if no subscribers have attached, invoking null throws a NullReferenceException.
                //
                // Modern C# shorthand: GradeAdded?.Invoke(this, new EventArgs());
                // The ?. (null-conditional operator) only calls Invoke if GradeAdded is not null.
                if (GradeAdded != null)
                {
                    // 'this' = the sender (this book instance)
                    // EventArgs.Empty could also be used here since we send no extra data
                    GradeAdded(this, new EventArgs());
                }
            }
            else
            {
                // EXCEPTIONS
                // Throwing an exception immediately stops execution and unwinds the call stack
                // until a matching catch block is found (or the program crashes if none exists).
                //
                // ArgumentException is appropriate when a parameter value is invalid.
                // 'nameof(grade)' returns the STRING "grade" — useful so if you rename the variable,
                // the error message updates automatically (refactor-safe).
                // The $ prefix enables string interpolation: $"Invalid {nameof(grade)}" → "Invalid grade"
                throw new ArgumentException($"Invalid {nameof(grade)}");
            }
        }

        // EVENTS
        // 'event' keyword wraps a delegate field with add/remove accessors (like a property for delegates).
        // Outside this class, code can only += (subscribe) or -= (unsubscribe).
        // Only this class can invoke (fire) the event.
        //
        // This implements the event declared in IBook.
        public event GradeAddedDelegate GradeAdded;

        // GetStatistics — computes Low, High, Average, and Letter grade from the stored grades list.
        public override Statistics GetStatistics()
        {
            var result = new Statistics();

            // Initialize to extremes so any real grade immediately replaces them
            result.Low = double.MaxValue;   // start artificially high so Min() always wins
            result.High = double.MinValue;  // start artificially low so Max() always wins
            result.Average = 0.0;

            // WHILE LOOP (vs foreach / do-while)
            // while: checks condition BEFORE each iteration — may execute 0 times.
            // do-while: checks AFTER — always executes at least once.
            // foreach: cleaner when you don't need the index; while is used here to show index access.
            int i = 0;
            while (i < grades.Count)
            {
                result.Low     = Math.Min(grades[i], result.Low);
                result.High    = Math.Max(grades[i], result.High);
                result.Average += grades[i];
                i++;
            }

            result.Average = result.Average / grades.Count;

            // PATTERN-MATCHING SWITCH (C# 7+)
            // Instead of matching a constant, each case introduces a variable ('d') and applies a
            // boolean guard ('when d > 90.0'). This is called a 'case guard' or 'when clause'.
            // The compiler evaluates cases top-to-bottom and takes the FIRST matching one.
            switch (result.Average)
            {
                case var d when d > 90.0:
                    result.Letter = 'A';
                    break;
                case var d when d > 80.0:
                    result.Letter = 'B';
                    break;
                case var d when d > 70.0:
                    result.Letter = 'C';
                    break;
                case var d when d > 60.0:
                    result.Letter = 'D';
                    break;
                default:
                    result.Letter = 'F';
                    break;
            }

            return result;
        }

        // PRIVATE FIELD
        // Fields hold the actual data for an instance. Naming convention:
        // - Private fields: camelCase (grades)
        // - Public members: PascalCase (Name, AddGrade)
        // This field is private — callers must go through AddGrade() to mutate it (encapsulation).
        private List<double> grades;

        // CONST
        // A compile-time constant — its value is baked in at compile time and cannot change.
        // Implicitly static: there is only one CATEGORY shared across all instances (no 'static' needed).
        // Access it as InMemoryBook.CATEGORY (no instance required).
        public const string CATEGORY = "Science";
    }
}
