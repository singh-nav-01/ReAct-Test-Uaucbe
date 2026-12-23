using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("HistoryTrackingValue")]
    public class HistoryTrackingValue : EntityBase
    {
        [Required]
        public string ColumnName { get; set; }

        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string Action { get; set; }

        [Required]
        public Guid HistoryTrackingId { get; set; }
        [ForeignKey("HistoryTrackingId")]
        public virtual HistoryTracking HistoryTracking { get; set; }
    }
}
