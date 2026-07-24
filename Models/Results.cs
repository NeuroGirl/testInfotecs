using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace TestInfotecs.Models
{
    public class Results
    {
        [Key]
        public required string FileName { get; set; }
        public required float TimeDelta { get; set; }
        public required DateTimeOffset MinDateTime { get; set; }
        public required float MeanExecutionTime { get; set; }
        public required float MeanValue { get; set; }
        public required float MedianValue { get; set; }
        public required float MaxValue { get; set; }
        public required float MinValue { get; set; }
    }
}