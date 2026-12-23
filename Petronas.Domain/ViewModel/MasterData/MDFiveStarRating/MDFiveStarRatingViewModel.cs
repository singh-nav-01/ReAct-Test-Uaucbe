using System;

namespace Petronas.Domain.ViewModel
{
    public class MDFiveStarRatingViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ReferenceNumber { get; set; }
        public bool IsActive { get; set; }
        public string TenantName { get; set; }
        public Guid? TenantId { get; set; }
    }
}
