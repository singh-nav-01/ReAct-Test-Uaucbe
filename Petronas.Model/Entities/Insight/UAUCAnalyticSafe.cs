using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticSafe")]
    public class UAUCAnalyticSafe : EntityBase
    {
        public virtual UAUCReport Report { get; set; }

        [MaxLength(255)]
        public string Act1 { get; set; }

        [MaxLength(255)]
        public string Act2 { get; set; }

        [MaxLength(255)]
        public string Act3 { get; set; }

        [MaxLength(255)]
        public string Act4 { get; set; }

        [MaxLength(255)]
        public string Act5 { get; set; }

        [MaxLength(255)]
        public string Act6 { get; set; }

        [MaxLength(255)]
        public string Act7 { get; set; }

        [MaxLength(255)]
        public string Act8 { get; set; }

        [MaxLength(255)]
        public string Act9 { get; set; }

        [MaxLength(255)]
        public string Act10 { get; set; }
    }
}

