using Petronas.Model.Entities.Identity;
using Petronas.Model.Entities.MasterData;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("FiveStarRatingSubmission")]
    public class FiveStarRatingSubmission : EntityBase
    {
        public string ReferenceNumber { get; set; }
        public int RunningNumber { get; set; }
        public int Rate { get; set; }
        public string Comment { get; set; }

        public Guid? MDFiveStarRatingId { get; set; }
        [ForeignKey("MDFiveStarRatingId")]
        public virtual MDFiveStarRating MDFiveStarRating { get; set; }

        public Guid? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public string UserEmail { get; set; }

        public string ProductName { get; set; }
    }
}
