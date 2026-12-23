using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.MasterData
{
    [Table("MDKeywordMapping")]
    public class MDKeywordMapping : MdEntityBase
    {
        public string Name { get; set; }

        public Guid? MDKeywordId { get; set; }
        [ForeignKey("MDKeywordId")]
        public virtual MDKeyword MDKeyword { get; set; }
    }
}
