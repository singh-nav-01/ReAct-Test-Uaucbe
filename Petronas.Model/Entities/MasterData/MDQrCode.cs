using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDQrCode")]
    public class MDQrCode : EntityBase
    {
        public Guid OpuId { get; set; }

        public Guid LocationId { get; set; }

        public string Url { get; set; }

        public bool IsActive { get; set; }

        public string Remarks { get; set; }

        public string ContactPerson1Name { get; set; }

        public string ContactPerson1Number { get; set; }

        public string ContactPerson2Name { get; set; }

        public string ContactPerson2Number { get; set; }

        public string SetTemplateIn { get; set; }
    }
}

