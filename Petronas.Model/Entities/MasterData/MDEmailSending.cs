using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDEmailSetting")]
    public class MDEmailSetting : MdEntityBase
    {
        public string SendingTime { get; set; }
        public string HourPeriods { get; set; }
        public Guid MDEnterpriseId { get; set; }
        [ForeignKey("MDEnterpriseId")]
        public virtual MDEnterprise MDEnterprise { get; set; }
    }
}
