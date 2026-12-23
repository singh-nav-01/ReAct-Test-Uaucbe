using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticNRDate")]
    public class UAUCAnalyticNRDate : UAUCAnalyticBase
    {
        [ForeignKey("Id")]
        public virtual UAUCReport Report { get; set; }
    }
}
