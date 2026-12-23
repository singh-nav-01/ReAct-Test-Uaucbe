using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.MasterData
{
    [Table("MDOrganization")]
    public class MDOrganization : MdEntityBase, ISingleEnterpriseBase
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string OrganizationStatus { get; set; }

        public string Code { get; set; }

        public string Type { get; set; }

        public string ShortName { get; set; }

        public string Description { get; set; }

        public string RegistrationNumber { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public string ContactNumber { get; set; }

        public string FaxNumber { get; set; }

        public string Url { get; set; }

        public string OrganizationType { get; set; }
        public Guid MDEnterpriseId { get; set; }
    }
}
