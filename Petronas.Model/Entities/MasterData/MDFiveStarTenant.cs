using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.MasterData
{
    [Table("MDFiveStarTenant")]
    public class MDFiveStarTenant : MdEntityBase
    {
        public string TenantName { get; set; }

        public virtual ICollection<MDFiveStarRating> MDFiveStarRatings { get; set; }
    }
}
