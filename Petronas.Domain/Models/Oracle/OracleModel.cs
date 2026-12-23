using System;

namespace Petronas.Domain.Models
{
    public abstract class OracleModel
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public bool IsDeleted { get; set; }
        public Guid InsertedBy { get; set; }
        public DateTime InsertedAt { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool TrackEntityAudit { get; set; }
    }
}
