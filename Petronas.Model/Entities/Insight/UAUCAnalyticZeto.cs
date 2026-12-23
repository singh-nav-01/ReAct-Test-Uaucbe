using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticZeto")]
    public class UAUCAnalyticZeto : EntityBase
    {
        public UAUCAnalyticZeto()
        {
            IsActiveMisc = true;
        }

        public string ZetoDescription { get; set; }
        public byte[] Image { get; set; }

        // MISC
        public bool IsActiveMisc { get; set; }
        public byte[] MiscImage { get; set; }
    }
}
