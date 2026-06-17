namespace GradeBook
{
    // PLAIN DATA CLASS (no encapsulation by design)
    // Statistics is a simple data-holder used to return multiple computed values from GetStatistics().
    // C# methods can only return one value, so grouping related results into a class is a common pattern.
    //
    // Note: These are PUBLIC FIELDS (not properties). In production code you'd typically use
    // auto-properties ({ get; set; }), but public fields work fine for simple internal DTOs like this.
    public class Statistics
    {
        // Arithmetic average of all grades
        public double Average;

        // Highest grade recorded
        public double High;

        // Lowest grade recorded
        public double Low;

        // Letter grade corresponding to the average (A/B/C/D/F)
        public char Letter;
    }
}
