using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("EventGridLog")]
    public class EventGridLog : EntityBase
    {
        public string Subject { get; set; }
        public string EventType { get; set; }
        public string Data { get; set; }
        public Guid? ReferenceId { get; set; }
        public string Log { get; set; }
    }
}