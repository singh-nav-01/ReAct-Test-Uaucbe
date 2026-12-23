using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("QualityCheckingCriterria")]
    public class QualityCheckingCriteria : MdEntityBase
    {
        public virtual MDEnterprise BU { get; set; }
        public bool IsLocation { get; set; }
        public bool IsPeople { get; set; }
        public bool IsActivity { get; set; }
        public bool IsEntity { get; set; }
    }
}
