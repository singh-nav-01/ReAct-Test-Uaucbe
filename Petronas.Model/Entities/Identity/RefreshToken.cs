using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Identity
{
    [Table("RefreshToken")]
    public class RefreshToken : EntityBase
    {
        [Required]
        [MaxLength(50)]
        public string Subject { get; set; }
        public DateTime IssuedUtc { get; set; }
        public DateTime ExpiresUtc { get; set; }
        [Required]
        public string ProtectedTicket { get; set; }
        public string RefreshTokenId { get; set; }

        public Guid AuditClientId { get; set; }
        [ForeignKey("AuditClientId")]
        public virtual AuditClient AuditClient { get; set; }
    }
}