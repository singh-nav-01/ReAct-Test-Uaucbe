using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model
{
    public interface IEntityBase
    {
        [Key]
        Guid Id { get; set; }

        [Index]
        bool IsDeleted { get; set; }

        Guid InsertedById { get; set; }

        DateTime InsertedAt { get; set; }

        Guid UpdatedById { get; set; }

        DateTime UpdatedAt { get; set; }
    }
}