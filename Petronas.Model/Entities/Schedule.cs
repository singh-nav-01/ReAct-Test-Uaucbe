using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("Schedule")]
    public class Schedule : EntityBase
    {
        [MaxLength(20)]
        public string Status { get; set; }

        public DateTime RunningTime { get; set; }
        public string Url { get; set; }

        [MaxLength(10)]
        public string Type { get; set; }
    }
}