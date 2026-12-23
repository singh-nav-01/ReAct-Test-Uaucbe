using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticSubcategory")]
    public class UAUCAnalyticSubcategory : EntityBase
    {
        public virtual UAUCReport Report { get; set; }

        public string LopcCategory { get; set; }

        public string FireCategory { get; set; }

        public string FireCauses { get; set; }

        public string LopcSubcategories { get; set; }
    }
}