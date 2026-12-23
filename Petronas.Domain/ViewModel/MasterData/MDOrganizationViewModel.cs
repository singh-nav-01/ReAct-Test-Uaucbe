using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class MDOrganizationViewModel
    {
        public Guid Id { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationShortName { get; set; }
        public string OrganizationType { get; set; }
        public string OrganizationCode { get; set; }
        public string Description { get; set; }
        public string OrganizationStatus { get; set; }
        public string RegistrationNumber { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string ContactNumber { get; set; }
        public string FaxNumber { get; set; }
        public string Url { get; set; }
    }
}
