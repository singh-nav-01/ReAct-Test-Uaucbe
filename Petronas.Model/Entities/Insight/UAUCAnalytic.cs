using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalytic")]
    public class UAUCAnalytic : UAUCAnalyticBase
    {
        public virtual UAUCReport Report { get; set; }
    }
}
