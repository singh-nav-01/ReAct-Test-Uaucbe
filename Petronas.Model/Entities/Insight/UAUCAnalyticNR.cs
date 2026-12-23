using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticNR")]
    public class UAUCAnalyticNR : UAUCAnalyticBase
    {
        public virtual UAUCReport Report { get; set; }
    }
}
