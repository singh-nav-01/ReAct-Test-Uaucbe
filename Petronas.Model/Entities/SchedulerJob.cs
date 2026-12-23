using System;
using System.ComponentModel.DataAnnotations;

namespace Petronas.Model.Entities
{
    public class SchedulerJob : EntityBase
    {
        [MaxLength(10)]
        public string Status { get; set; }
        public DateTime RunningTime { get; set; }
        public Guid RecordId { get; set; }
        public string RecordType { get; set; }
        [MaxLength(50)]
        public string RecordAction { get; set; }

        public DateTime? RetryTime { get; set; }
        public string Log { get; set; }
        public int? RetryCount { get; set; } = 0;
    }
}
