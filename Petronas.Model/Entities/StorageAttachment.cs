using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    public class StorageAttachment : IEntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public string FileName { get; set; }

        public string Extension { get; set; }

        public string Mime { get; set; }

        public byte[] ContentFile { get; set; }

        public string DocumentName { get; set; }

        public string Meta { get; set; }

        public string AttachmentType { get; set; }

        public string DocumentType { get; set; }

        public string DocumentUrl { get; set; }

        public Guid? ReferenceId { get; set; }

        public bool IsDeleTable { get; set; }

        public string ReferenceType { get; set; }

        [Index]
        public bool IsDeleted { get; set; }

        public Guid InsertedById { get; set; }

        public DateTime InsertedAt { get; set; }

        public Guid UpdatedById { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool? IsAzureBlob { get; set; }
    }
}
