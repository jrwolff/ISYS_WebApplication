using System.ComponentModel.DataAnnotations;

namespace AppAssignment // Change to your actual namespace
{
    public class STUDENT
    {
        [Key]
        public int Student_ID { get; set; } // Matches SQL 'int'

        public string? NAME { get; set; }      // 'nchar(50)' - Nullable
        public string? MAJOR { get; set; }     // 'nchar(5)'
        public string? GRADE_LVL { get; set; } // 'nchar(2)'
        public short? AGE { get; set; }        // 'smallint' maps to C# 'short'
    }
}