using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("Captcha")]
    public class Captcha : EntityBase
    {
        public string Code { get; set; }

        public DateTime ExpiredAt { get; set; }

        public bool IsUsed { get; set; }
    }
}
