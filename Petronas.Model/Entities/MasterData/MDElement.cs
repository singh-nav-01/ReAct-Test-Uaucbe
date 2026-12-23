using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.MasterData
{
    [Table("MDElement")]
    public class MDElement : MdEntityBase
    {
        public string OriginalWord { get; set; }
        public string Tag { get; set; }
        public string RootWord { get; set; }
        public string Element { get; set; }
    }
}
