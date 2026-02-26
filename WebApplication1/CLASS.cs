using System.ComponentModel.DataAnnotations;

namespace AppAssignment
{
    public class CLASS
    {
        [Key]
        public string CLASS_ID { get; set; } = string.Empty; // Matches SQL 'nchar(8)'

        public string? MTG_TIME { get; set; } // 'nchar(5)'
        public short? INST_ID { get; set; }   // 'smallint'
        public string? ROOM { get; set; }     // 'nchar(7)'
    }
}
