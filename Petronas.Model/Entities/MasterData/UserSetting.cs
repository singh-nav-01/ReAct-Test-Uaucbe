using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UserSetting")]
    public class UserSetting : MdEntityBase
    {
        public string Type { get; set; }
        public string Name { get; set; }

        public int? Order { get; set; }
        public bool IsChecked { get; set; }
        public string Code { get; set; }
        public string NameDashboard { get; set; }
    }
}
