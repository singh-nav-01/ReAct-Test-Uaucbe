using System;
using System.ComponentModel.DataAnnotations;

namespace Petronas.Model.Entities
{
    public interface IOracleEntityBase
    {
        Guid Id { get; set; }
        bool IsDeleted { get; set; }
        DateTime InsertedAt { get; set; }
        DateTime UpdatedAt { get; set; }
    }

    public abstract class OracleEntityBase : IOracleEntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime InsertedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
