using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("Feedback")]
    public class Feedback : EntityBase
    {
        public string Comment { get; set; }
        public string Category { get; set; }
        public int Rating { get; set; }
        public int RunningNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string Status { get; set; }
    }
}

