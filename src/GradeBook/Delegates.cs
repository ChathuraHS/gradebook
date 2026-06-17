namespace GradeBook
{
    // DELEGATES
    // A delegate is a type-safe function pointer — it defines a contract for what a method must look like
    // (its return type and parameters). Any method matching this signature can be stored and invoked via
    // this delegate. This is the foundation of events in C#.
    //
    // Syntax: public delegate <ReturnType> <DelegateName>(<Parameters>);
    //
    // Here: GradeAddedDelegate can point to any method that takes (object, EventArgs) and returns void.
    // 'object sender' = who raised the event (the book, in this case)
    // 'EventArgs args' = optional extra data sent with the event
    public delegate void GradeAddedDelegate(object sender, EventArgs args);
}
