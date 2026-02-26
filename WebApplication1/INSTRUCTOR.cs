using System.ComponentModel.DataAnnotations;
namespace AppAssignment
{
    public class INSTRUCTOR
    {
        [Key] public int INST_ID { get; set; }

        public string NAME { get; set; } = string.Empty;
    }
}