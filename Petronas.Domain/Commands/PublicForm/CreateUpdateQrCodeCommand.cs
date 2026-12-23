using System;

namespace Petronas.Domain.Commands
{
    public class CreateUpdateQrCodeCommand
    {
        public Guid Id { get; set; }

        public Guid OpuId { get; set; }

        public Guid LocationId { get; set; }

        public bool? IsActive { get; set; }

        public string Remarks { get; set; }

        public string ContactPerson1Name { get; set; }

        public string ContactPerson1Number { get; set; }

        public string ContactPerson2Name { get; set; }

        public string ContactPerson2Number { get; set; }

        public string SetTemplateIn { get; set; }
    }
}
