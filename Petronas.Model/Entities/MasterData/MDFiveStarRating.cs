using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.MasterData
{
    [Table("MDFiveStarRating")]
    public class MDFiveStarRating : MdEntityBase
    {
        public string ReferenceNumber { get; set; }
        public int RunningNumber { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Guid? MDFiveStarTenantId { get; set; }
        [ForeignKey("MDFiveStarTenantId")]
        public virtual MDFiveStarTenant MDFiveStarTenant { get; set; }

        public virtual ICollection<FiveStarRatingSubmission> FiveStarRatingSubmissions { get; set; }
    }
}
