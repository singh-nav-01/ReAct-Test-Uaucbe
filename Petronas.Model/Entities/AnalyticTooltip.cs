using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("AnalyticTooltip")]
    public class AnalyticTooltip : EntityBase
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}

