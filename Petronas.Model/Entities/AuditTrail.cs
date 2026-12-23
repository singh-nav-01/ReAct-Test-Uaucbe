using System;

namespace Petronas.Model.Entities
{
    public class AuditTrail : EntityBase
    {
        public string TableName { get; set; }
        public Guid ItemId { get; set; }
        public string TrackChange { get; set; }
        public string TransactionId { get; set; }
    }
}
