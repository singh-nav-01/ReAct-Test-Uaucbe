using System;

namespace Petronas.Domain.ViewModel
{
    public class QrCodeViewModel
    {
        public Guid Id { get; set; }

        public Guid? OpuId { get; set; }

        public string OpuName { get; set; }

        public Guid? LocationId { get; set; }

        public string LocationName { get; set; }

        public bool? IsEnterpriseActive { get; set; }
        public bool? IsLocationActive { get; set; }

        public DateTime QrCodeDate { get; set; }

        public string ActionBy { get; set; }

        public DateTime UpdatedAt { get; set; }

        public string UpdatedBy { get; set; }

        public string Active { get; set; }

        public bool? IsActive { get; set; }

        public string QrImageBase64 { get; set; }

        public string Remarks { get; set; }

        public string ContactPerson1Name { get; set; }

        public string ContactPerson1Number { get; set; }

        public string ContactPerson2Name { get; set; }

        public string ContactPerson2Number { get; set; }

        public string SetTemplateIn { get; set; }

        public string Url { get; set; }
    }
}
