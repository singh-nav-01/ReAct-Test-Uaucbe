using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticPreprocessing")]
    public class UAUCAnalyticPreprocessing : EntityBase
    {
        public virtual UAUCReport Report { get; set; }

        public string People { get; set; }
        public string Entity { get; set; }
        public string Issue { get; set; }
        public string SpecLocation { get; set; }
        public string Activity { get; set; }
        public bool IsUpstream { get; set; }
    }
}
