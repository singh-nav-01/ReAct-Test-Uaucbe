using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("EmailSent")]
    public class EmailSent : EntityBase
    {
        public Guid EmailId { get; set; }
        public DateTime SendDateTime { get; set; }
    }
}
