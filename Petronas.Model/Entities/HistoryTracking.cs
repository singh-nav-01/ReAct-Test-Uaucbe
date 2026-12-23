using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("HistoryTracking")]
    public class HistoryTracking : EntityBase
    {
        [Required]
        public Guid RecordId { get; set; }

        [Required]
        public string RecordType { get; set; }

        public string ObjectName { get; set; }
        public string SubObjectName { get; set; }
        public virtual ICollection<HistoryTrackingValue> HistoryTrackingValue { get; set; }
    }
}
