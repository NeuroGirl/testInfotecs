using System.ComponentModel.DataAnnotations;

namespace TestInfotecs.Models
{
    public class Values
    {
        [Key]
        public required string FileName { get; set; }
        public required DateTimeOffset Date { get; set; }
        public required float ExecutionTime { get; set; } 
        public required float Value { get; set; }
    }
}