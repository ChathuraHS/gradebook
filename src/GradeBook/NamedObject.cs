namespace GradeBook
{
    // INHERITANCE & BASE CLASSES
    // In .NET, every class ultimately derives from 'object' (System.Object), even if you don't write it.
    // Writing ': Object' explicitly is valid but redundant since it's implicit.
    //
    // NamedObject is a reusable base class for anything that has a Name.
    // By putting Name here, any subclass (Book, etc.) automatically gets it without re-declaring it.
    public class NamedObject
    {
        // CONSTRUCTORS
        // A constructor runs when 'new NamedObject(...)' is called.
        // It accepts a 'name' parameter and assigns it to the Name property.
        public NamedObject(string name)
        {
            Name = name;
        }

        // AUTO-IMPLEMENTED PROPERTY
        // Properties are the C# way to expose fields in a controlled way.
        // 'get; set;' tells the compiler to automatically manage the backing field.
        // This is equivalent to writing a private field + explicit get/set body manually.
        public string Name
        {
            get;
            set;
        }
    }
}
