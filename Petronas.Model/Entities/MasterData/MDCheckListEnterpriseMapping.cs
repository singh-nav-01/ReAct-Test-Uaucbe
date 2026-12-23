using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDCheckListEnterpriseMapping")]
    public class MDCheckListEnterpriseMapping : MdEntityBase
    {
        public string Name { get; set; }

        public string Action { get; set; }

        public Guid? MDEnterpriseId { get; set; }

        [ForeignKey("MDEnterpriseId")]
        public virtual MDEnterprise MdEnterprise { get; set; }

        public Guid? CheckListId { get; set; }

        [ForeignKey("CheckListId")]
        public virtual MDCheckList MdCheckList { get; set; }


    }
}
